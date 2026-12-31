using System.Globalization;
using Gflux.Core.Experiments;

namespace Gflux.Core.Experiments;

public sealed record SparcGalaxy(string Name, int HubbleType, double DistanceMpc, double InclinationDeg,
    double L36, double Reff, double SBeff, double Rdisk, double SBdisk, double MHI, double RHI,
    double Vflat, double eVflat, int Quality);

public sealed record SparcRotationPoint(double Rkpc, double Vobs, double eVobs, double Vgas, double Vdisk,
    double Vbul);

public sealed record ComaMember(double Ra, double Dec, double Z, double Vrest);

public sealed record ChandraCluster(string Name, double Z, double Tcl, double Lbol, double Lrad);

public sealed record ChandraProfileRow(string Name, double RinMpc, double RoutMpc, double Nelec, double TxKeV,
    double Mgrav);

public sealed record G13GalaxyRow(string Galaxy, int NPoints, double DistanceMpc, int Quality, double SBeff,
    double Chi2Newton, double Chi2NewtonRed, double Chi2Mond, double Chi2MondRed, double Chi2Verlinde,
    double Chi2VerlindeRed, double OuterVobsOverVbar);

public sealed record G13RotationRow(string Galaxy, double Rkpc, double Vobs, double eVobs, double Vgas,
    double Vdisk, double Vbul, double Vbar, double VNewton, double VMond, double VVerlinde);

public sealed record G13BtfRow(string Galaxy, double Vflat, double Mbar, double LogV, double LogM,
    double SBeff, int Quality);

public sealed record G13ComaRow(string Kind, string Label, double RadiusMpc, double Mass1e14Msun,
    double AccelMS2, double RatioPredOverObs, double MissingFactor, double Value, string Note);

public sealed class G13Result
{
    public bool HasExternalData;
    public string DataDirectory = "";
    public int SparcGalaxies, SparcCurveRows;
    public int ComaMembers, ChandraClusters, ChandraProfileClusters, ChandraProfileRows;
    public bool ComaPresentInChandra;
    public ChandraProfileRow[] ChandraProfileSample = Array.Empty<ChandraProfileRow>();

    public G13GalaxyRow[] GalaxyRows = Array.Empty<G13GalaxyRow>();
    public G13RotationRow[] RepresentativeCurves = Array.Empty<G13RotationRow>();
    public double MedianChi2Newton, MeanChi2Newton, MedianChi2Mond, MeanChi2Mond,
        MedianChi2Verlinde, MeanChi2Verlinde;
    public double OuterVelocityRatioMedian, OuterVelocityRatioMean, OuterVelocityRatioN;

    public G13BtfRow[] BtfRows = Array.Empty<G13BtfRow>();
    public double BtfrSlope, BtfrIntercept, BtfrScatter;
    public int BtfrN;
    public double SyntheticBtfrSlope;

    // solar-system safety (relative and absolute acceleration deviations)
    public double SolarEarthAN, SolarNeptuneAN;
    public double MondEarthAbs, MondEarthRel, MondNeptuneAbs, MondNeptuneRel;
    public double VerlindeEarthAbs, VerlindeEarthRel, VerlindeNeptuneAbs, VerlindeNeptuneRel;
    public double G12EarthRel, G12NeptuneRel;
    public double A0 = G13_GalaxyRotationAndClusters.A0;
    public double A0Verlinde = G13_GalaxyRotationAndClusters.A0Verlinde;

    // Coma cluster
    public double ComaMeanZ, ComaSigmaKmS, ComaR90Mpc, ComaMemberCountValue;
    public double ComaAN, ComaAMond, ComaMobsBenchmark, ComaMpredNewton, ComaMpredMond;
    public double ComaRatioNewton, ComaRatioMond, ComaMissingNewton, ComaMissingMond;
    public double ComaOuterMobs, ComaOuterRatioNewton, ComaOuterRatioMond,
        ComaOuterMissingNewton, ComaOuterMissingMond;
    public G13ComaRow[] ComaRows = Array.Empty<G13ComaRow>();
}

/// <summary>
/// G13_GalaxyRotationAndClusters — IR / cosmic scale: real SPARC rotation curves and the Coma Cluster.
///
/// Task 1 — direct parsers for the external ../Data/ folder (never copied into Gflux):
///   SPARC_Lelli2016c.mrt          (175 galaxies: distance, luminosity L[3.6], M_HI, V_flat, quality)
///   MassModels_Lelli2016c.mrt     (3391 rotation-curve points: R, Vobs, e_Vobs, Vgas, Vdisk, Vbul)
///   coma_v3344_ready.csv          (689 Coma member galaxies: RA, Dec, z, v_rest)
///   Coma_Cluster_Chandra_temperature_accept_main.tab / all_profiles.dat (241-242 cluster sample,
///                                 radial profiles Rin, Rout, nelec, T_X, M_grav; Coma itself is absent
///                                 from this ACCEPT sample, so the Coma check uses the member catalog
///                                 plus the clean hydrostatic benchmark M_bar=1.5e14 Msun, R=1 Mpc).
/// A compact deterministic synthetic spiral + LSB dwarf fallback is built in for dotnet test without ../Data/.
///
/// Task 2 — field laws on SPARC (Upsilon_disk=0.5, Upsilon_bulge=0.7 at 3.6 um):
///   baryonic Newtonian / G12 time-deficit: a_N = v_bar^2 / r  (v_c = v_bar; G12 correction O(GM/rc^2))
///   Gflux cosmic IR floor: a = a_N/2 + sqrt(a_N^2/4 + a_N a0), a0 = 1.2e-10 m/s^2
///   Verlinde-style apparent DM: M_D = sqrt(c H0 r^2 M_bar / 6G), a_D = sqrt(a_N a0V), a0V = c H0/6.
/// Batch chi2 uses V_pred from r a = V^2 and the observed Vobs/e_Vobs; BTFR uses M_bar = 0.5 L[3.6] + 1.33 M_HI.
///
/// Task 3 — Coma: member velocity dispersion sigma_los, projected R90, hydrostatic benchmark ratios.
///
/// Task 4 — solar-system safety: the exact deviations of the IR floor and Verlinde profile at 1 AU and 30 AU.
/// </summary>
public static class G13_GalaxyRotationAndClusters
{
    public const double Kpc = 3.0856775814913673e19;
    public const double Mpc = 3.0856775814913673e22;
    public const double G = 6.67430e-11;
    public const double Msun = 1.98847e30;
    public const double AU = 1.495978707e11;
    public const double C = 299792458.0;
    public const double A0 = 1.2e-10;                    // MOND-like IR acceleration floor [m/s^2]
    public const double H0KmS = 70.0;
    public const double H0 = H0KmS * 1000.0 / Mpc;        // 2.2685e-18 s^-1
    public const double A0Verlinde = C * H0 / 6.0;        // c H0 / 6 = 1.1335e-10 m/s^2
    public const double UpsilonDisk = 0.5;
    public const double UpsilonBulge = 0.7;
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    // ------------------------------------------------------------------------------------------------
    // Locate ../Data relative to the Gflux solution (or an ancestor); never copy the files
    // ------------------------------------------------------------------------------------------------

    public static string? FindDataDirectory()
    {
        var candidates = new List<string>();
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            candidates.Add(Path.Combine(dir.FullName, "Data"));
            candidates.Add(Path.GetFullPath(Path.Combine(dir.FullName, "..", "Data")));
            dir = dir.Parent;
        }
        candidates.Add(Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, "..", "Data")));
        foreach (var c in candidates.Distinct())
            if (File.Exists(Path.Combine(c, "SPARC_Lelli2016c.mrt")) &&
                File.Exists(Path.Combine(c, "MassModels_Lelli2016c.mrt")))
                return c;
        return null;
    }

    // ------------------------------------------------------------------------------------------------
    // Parsers
    // ------------------------------------------------------------------------------------------------

    public static List<SparcGalaxy> ParseSparcGalaxies(string path)
    {
        var list = new List<SparcGalaxy>();
        foreach (string line in File.ReadLines(path))
        {
            var p = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (p.Length < 18) continue;
            if (!int.TryParse(p[1], NumberStyles.Integer, Inv, out int type)) continue;
            if (!double.TryParse(p[2], NumberStyles.Float, Inv, out double dist)) continue;
            if (!double.TryParse(p[5], NumberStyles.Float, Inv, out double inc)) continue;
            if (!double.TryParse(p[7], NumberStyles.Float, Inv, out double l36)) continue;
            if (!double.TryParse(p[10], NumberStyles.Float, Inv, out double sbeff)) continue;
            if (!double.TryParse(p[12], NumberStyles.Float, Inv, out double sbdisk)) continue;
            if (!double.TryParse(p[13], NumberStyles.Float, Inv, out double mhi)) continue;
            if (!double.TryParse(p[15], NumberStyles.Float, Inv, out double vflat)) continue;
            if (!double.TryParse(p[16], NumberStyles.Float, Inv, out double evflat)) continue;
            if (!int.TryParse(p[17], NumberStyles.Integer, Inv, out int q)) continue;
            double reff = double.TryParse(p[9], NumberStyles.Float, Inv, out double re) ? re : 0.0;
            double rdisk = double.TryParse(p[11], NumberStyles.Float, Inv, out double rd) ? rd : 0.0;
            double rhi = double.TryParse(p[14], NumberStyles.Float, Inv, out double rh) ? rh : 0.0;
            list.Add(new SparcGalaxy(p[0], type, dist, inc, l36, reff, sbeff, rdisk, sbdisk, mhi, rhi,
                vflat, evflat, q));
        }
        return list;
    }

    public static Dictionary<string, List<SparcRotationPoint>> ParseMassModels(string path)
    {
        var groups = new Dictionary<string, List<SparcRotationPoint>>();
        foreach (string line in File.ReadLines(path))
        {
            var p = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (p.Length != 10) continue;
            double[] v = new double[9];
            bool ok = true;
            for (int i = 0; i < 9; i++)
                if (!double.TryParse(p[i + 1], NumberStyles.Float, Inv, out v[i])) { ok = false; break; }
            if (!ok) continue;
            // D, R, Vobs, e_Vobs, Vgas, Vdisk, Vbul, SBdisk, SBbul
            var pt = new SparcRotationPoint(v[1], v[2], v[3], v[4], v[5], v[6]);
            if (!groups.TryGetValue(p[0], out var list))
            {
                list = new List<SparcRotationPoint>();
                groups[p[0]] = list;
            }
            list.Add(pt);
        }
        return groups;
    }

    public static List<ComaMember> ParseComaMembers(string path)
    {
        var rows = new List<ComaMember>();
        var lines = File.ReadAllLines(path);
        if (lines.Length == 0) return rows;
        var header = lines[0].Split(',');
        int iRa = Array.IndexOf(header, "ra");
        int iDec = Array.IndexOf(header, "dec");
        int iZ = Array.IndexOf(header, "z");
        int iV = Array.IndexOf(header, "v_rest");
        for (int i = 1; i < lines.Length; i++)
        {
            var p = lines[i].Split(',');
            if (p.Length <= Math.Max(Math.Max(iRa, iDec), Math.Max(iZ, iV))) continue;
            if (!double.TryParse(p[iRa], NumberStyles.Float, Inv, out double ra)) continue;
            if (!double.TryParse(p[iDec], NumberStyles.Float, Inv, out double dec)) continue;
            if (!double.TryParse(p[iZ], NumberStyles.Float, Inv, out double z)) continue;
            if (!double.TryParse(p[iV], NumberStyles.Float, Inv, out double v)) continue;
            rows.Add(new ComaMember(ra, dec, z, v));
        }
        return rows;
    }

    public static List<ChandraCluster> ParseChandraMain(string path)
    {
        var rows = new List<ChandraCluster>();
        foreach (string raw in File.ReadLines(path))
        {
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("#")) continue;
            var p = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (p.Length < 9) continue;
            if (!double.TryParse(p[3], NumberStyles.Float, Inv, out double z)) continue;
            if (!double.TryParse(p[7], NumberStyles.Float, Inv, out double tcl)) continue;
            if (!double.TryParse(p[8], NumberStyles.Float, Inv, out double lbol)) continue;
            if (!double.TryParse(p[^1], NumberStyles.Float, Inv, out double lrad)) lrad = 0.0;
            rows.Add(new ChandraCluster(p[0], z, tcl, lbol, lrad));
        }
        return rows;
    }

    public static List<ChandraProfileRow> ParseChandraProfiles(string path)
    {
        var rows = new List<ChandraProfileRow>();
        foreach (string raw in File.ReadLines(path))
        {
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("#")) continue;
            var p = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (p.Length < 14) continue;
            if (!double.TryParse(p[1], NumberStyles.Float, Inv, out double rin)) continue;
            if (!double.TryParse(p[2], NumberStyles.Float, Inv, out double rout)) continue;
            if (!double.TryParse(p[3], NumberStyles.Float, Inv, out double ne)) continue;
            if (!double.TryParse(p[11], NumberStyles.Float, Inv, out double mgrav)) continue;
            if (!double.TryParse(p[13], NumberStyles.Float, Inv, out double tx)) continue;
            rows.Add(new ChandraProfileRow(p[0], rin, rout, ne, tx, mgrav));
        }
        return rows;
    }

    // ------------------------------------------------------------------------------------------------
    // Built-in deterministic synthetic galaxies (fallback when ../Data is missing)
    // ------------------------------------------------------------------------------------------------

    public static (List<SparcGalaxy> Galaxies, Dictionary<string, List<SparcRotationPoint>> Curves)
        BuildSyntheticSample()
    {
        var galaxies = new List<SparcGalaxy>();
        var curves = new Dictionary<string, List<SparcRotationPoint>>();

        // Milky-Way-like high-surface-brightness spiral
        {
            const string name = "Synthetic_Spiral";
            double[] radii = { 0.5, 1.0, 2.0, 3.5, 5.0, 7.0, 10.0, 13.0, 16.0 };
            var pts = new List<SparcRotationPoint>();
            foreach (double r in radii)
            {
                double vdisk = 165.0 * Math.Sqrt(1.0 - Math.Exp(-r / 2.2));
                double vgas = 35.0 * Math.Sqrt(1.0 - Math.Exp(-r / 5.0));
                double vbul = 0.0;
                double vb2 = BaryonicV2(vgas, vdisk, vbul);
                double vobs = PredictedMondVelocity(vb2, r * Kpc);
                vobs += 0.8 * Math.Sin(r * 1.7);
                pts.Add(new SparcRotationPoint(r, vobs, 2.0, vgas, vdisk, vbul));
            }
            curves[name] = pts;
            galaxies.Add(new SparcGalaxy(name, 4, 10.0, 60.0, 20.0, 2.0, 200.0, 1.5, 1500.0, 5.0, 8.0,
                165.0, 4.0, 1));
        }
        // Low-surface-brightness gas-rich dwarf
        {
            const string name = "Synthetic_LSB";
            double[] radii = { 0.3, 0.6, 1.0, 1.5, 2.0, 2.8, 3.6, 4.5 };
            var pts = new List<SparcRotationPoint>();
            foreach (double r in radii)
            {
                double vdisk = 22.0 * Math.Sqrt(1.0 - Math.Exp(-r / 1.0));
                double vgas = 34.0 * Math.Sqrt(1.0 - Math.Exp(-r / 1.4));
                double vbul = 0.0;
                double vb2 = BaryonicV2(vgas, vdisk, vbul);
                double vobs = PredictedMondVelocity(vb2, r * Kpc);
                vobs += 0.5 * Math.Cos(r * 2.1);
                pts.Add(new SparcRotationPoint(r, vobs, 1.5, vgas, vdisk, vbul));
            }
            curves[name] = pts;
            galaxies.Add(new SparcGalaxy(name, 10, 4.0, 65.0, 0.05, 0.8, 20.0, 0.4, 70.0, 0.3, 3.0,
                42.0, 2.0, 1));
        }
        return (galaxies, curves);
    }

    /// <summary>Deterministic synthetic BTFR sweep: M_bar = 10^m, V_flat = (G M_bar a0)^(1/4).</summary>
    public static List<G13BtfRow> BuildSyntheticBtfSweep()
    {
        var rows = new List<G13BtfRow>();
        for (int i = 0; i < 12; i++)
        {
            double logM = 7.0 + 0.4 * i;                  // log10(M_sun) = 7.0 .. 11.4
            double mSun = Math.Pow(10.0, logM);
            double massKg = mSun * Msun;
            double v = Math.Pow(G * massKg * A0, 0.25) / 1000.0;
            double logV = Math.Log10(v);
            rows.Add(new G13BtfRow($"Synthetic_BTFR_{i}", v, mSun / 1e9, logV, logM, 0.0, 1));
        }
        return rows;
    }

    // ------------------------------------------------------------------------------------------------
    // Field-law predictions
    // ------------------------------------------------------------------------------------------------

    public static double BaryonicV2(double vgas, double vdisk, double vbul)
        => Math.Abs(vgas) * vgas + UpsilonDisk * Math.Abs(vdisk) * vdisk + UpsilonBulge * Math.Abs(vbul) * vbul;

    public static double PredictedNewtonVelocity(double vbar2, double rM)
        => Math.Sqrt(Math.Max(0.0, vbar2) * 1e6) / 1000.0;

    public static double PredictedMondVelocity(double vbar2, double rM)
    {
        double u = Math.Max(0.0, vbar2) * 1e6;            // (m/s)^2
        double v2 = 0.5 * (u + Math.Sqrt(u * u + 4.0 * u * rM * A0));
        return Math.Sqrt(v2) / 1000.0;
    }

    public static double PredictedVerlindeVelocity(double vbar2, double rM)
    {
        double u = Math.Max(0.0, vbar2) * 1e6;
        double v2 = u + Math.Sqrt(u * rM * A0Verlinde);
        return Math.Sqrt(v2) / 1000.0;
    }

    private static double Median(double[] x)
    {
        if (x.Length == 0) return double.NaN;
        var s = (double[])x.Clone();
        Array.Sort(s);
        int n = s.Length;
        return n % 2 == 1 ? s[n / 2] : 0.5 * (s[n / 2 - 1] + s[n / 2]);
    }

    private static double Mean(double[] x) => x.Length == 0 ? double.NaN : x.Average();

    private static G13GalaxyRow EvaluateGalaxy(SparcGalaxy? meta, string name, List<SparcRotationPoint> pts)
    {
        double cN = 0.0, cM = 0.0, cV = 0.0;
        int n = 0;
        double outerRatioSum = 0.0;
        int outerCount = 0;
        for (int i = 0; i < pts.Count; i++)
        {
            var p = pts[i];
            if (p.eVobs <= 0.0 || !(p.Vobs > 0.0)) continue;
            double vb2 = BaryonicV2(p.Vgas, p.Vdisk, p.Vbul);
            double rM = p.Rkpc * Kpc;
            double vN = PredictedNewtonVelocity(vb2, rM);
            double vM = PredictedMondVelocity(vb2, rM);
            double vV = PredictedVerlindeVelocity(vb2, rM);
            cN += Math.Pow((p.Vobs - vN) / p.eVobs, 2);
            cM += Math.Pow((p.Vobs - vM) / p.eVobs, 2);
            cV += Math.Pow((p.Vobs - vV) / p.eVobs, 2);
            n++;
            if (i >= pts.Count - 2 && vb2 > 0.0)
            {
                outerRatioSum += p.Vobs / Math.Sqrt(vb2);
                outerCount++;
            }
        }
        if (n == 0) n = 1;
        double outer = outerCount > 0 ? outerRatioSum / outerCount : double.NaN;
        return new G13GalaxyRow(name, n, meta?.DistanceMpc ?? 0.0, meta?.Quality ?? 0, meta?.SBeff ?? 0.0,
            cN, cN / n, cM, cM / n, cV, cV / n, outer);
    }

    private static G13RotationRow MakeRotationRow(string galaxy, SparcRotationPoint p)
    {
        double vb2 = BaryonicV2(p.Vgas, p.Vdisk, p.Vbul);
        double rM = p.Rkpc * Kpc;
        return new G13RotationRow(galaxy, p.Rkpc, p.Vobs, p.eVobs, p.Vgas, p.Vdisk, p.Vbul,
            Math.Sqrt(Math.Max(0.0, vb2)), PredictedNewtonVelocity(vb2, rM),
            PredictedMondVelocity(vb2, rM), PredictedVerlindeVelocity(vb2, rM));
    }

    private static (double Slope, double Intercept, double Scatter) FitLine(IReadOnlyList<(double X, double Y)> pts)
    {
        int n = pts.Count;
        double mx = pts.Average(p => p.X), my = pts.Average(p => p.Y);
        double sxx = pts.Sum(p => (p.X - mx) * (p.X - mx));
        double sxy = pts.Sum(p => (p.X - mx) * (p.Y - my));
        double slope = sxy / sxx;
        double intercept = my - slope * mx;
        double ss = pts.Sum(p => Math.Pow(p.Y - (intercept + slope * p.X), 2));
        double scatter = n > 2 ? Math.Sqrt(ss / (n - 2)) : 0.0;
        return (slope, intercept, scatter);
    }

    // ------------------------------------------------------------------------------------------------
    // Solar-system safety
    // ------------------------------------------------------------------------------------------------

    private static void SolarCheck(G13Result r)
    {
        double aEarth = G * Msun / (AU * AU);
        double aNeptune = G * Msun / (30.0 * AU * 30.0 * AU);
        r.SolarEarthAN = aEarth;
        r.SolarNeptuneAN = aNeptune;
        r.MondEarthAbs = 0.5 * aEarth + Math.Sqrt(0.25 * aEarth * aEarth + aEarth * A0) - aEarth;
        r.MondEarthRel = r.MondEarthAbs / aEarth;
        r.MondNeptuneAbs = 0.5 * aNeptune + Math.Sqrt(0.25 * aNeptune * aNeptune + aNeptune * A0) - aNeptune;
        r.MondNeptuneRel = r.MondNeptuneAbs / aNeptune;
        r.VerlindeEarthAbs = Math.Sqrt(aEarth * A0Verlinde);
        r.VerlindeEarthRel = r.VerlindeEarthAbs / aEarth;
        r.VerlindeNeptuneAbs = Math.Sqrt(aNeptune * A0Verlinde);
        r.VerlindeNeptuneRel = r.VerlindeNeptuneAbs / aNeptune;
        // G12 time-deficit metric: a/a_N = 1/alpha^2 = 1/(1 - r_s/r), r_s = 2GM/c^2
        double rsAU = 2.0 * G * Msun / (C * C) / AU;
        double rsNep = rsAU / 30.0;
        r.G12EarthRel = 1.0 / (1.0 - rsAU) - 1.0;
        r.G12NeptuneRel = 1.0 / (1.0 - rsNep) - 1.0;
    }

    // ------------------------------------------------------------------------------------------------
    // Entry point
    // ------------------------------------------------------------------------------------------------

    public static G13Result Run()
    {
        var result = new G13Result();
        result.DataDirectory = FindDataDirectory() ?? "(missing: synthetic fallback)";
        result.HasExternalData = FindDataDirectory() is not null;

        List<SparcGalaxy> galaxies;
        Dictionary<string, List<SparcRotationPoint>> curves;
        List<ComaMember> members = new();
        if (result.HasExternalData)
        {
            string dir = result.DataDirectory;
            galaxies = ParseSparcGalaxies(Path.Combine(dir, "SPARC_Lelli2016c.mrt"));
            curves = ParseMassModels(Path.Combine(dir, "MassModels_Lelli2016c.mrt"));
            string comaPath = Path.Combine(dir, "coma_v3344_ready.csv");
            if (File.Exists(comaPath)) members = ParseComaMembers(comaPath);
            string mainPath = Path.Combine(dir, "Coma_Cluster_Chandra_temperature_accept_main.tab");
            string profPath = Path.Combine(dir, "Coma_Cluster_Chandra_temperature_all_profiles.dat");
            var clusters = File.Exists(mainPath) ? ParseChandraMain(mainPath) : new List<ChandraCluster>();
            var profiles = File.Exists(profPath) ? ParseChandraProfiles(profPath) : new List<ChandraProfileRow>();
            result.ChandraClusters = clusters.Count;
            result.ChandraProfileRows = profiles.Count;
            result.ChandraProfileClusters = profiles.Select(p => p.Name).Distinct().Count();
            result.ComaPresentInChandra = profiles.Any(p => p.Name.Contains("coma", StringComparison.OrdinalIgnoreCase))
                || clusters.Any(c => c.Name.Contains("coma", StringComparison.OrdinalIgnoreCase));
            result.ChandraProfileSample = profiles.Take(4).ToArray();
            result.ComaMembers = members.Count;
        }
        else
        {
            (galaxies, curves) = BuildSyntheticSample();
        }

        result.SparcGalaxies = galaxies.Count;
        result.SparcCurveRows = curves.Sum(kv => kv.Value.Count);

        var metaByName = galaxies.GroupBy(g => g.Name).ToDictionary(g => g.Key, g => g.First());
        var galaxyRows = new List<G13GalaxyRow>();
        var rotationRows = new List<G13RotationRow>();
        var outerRatios = new List<double>();

        // representative galaxies: high-SB spiral and LSB dwarf
        string[] repNames = result.HasExternalData
            ? new[] { "NGC3198", "NGC2403", "DDO154", "UGC01281" }
            : new[] { "Synthetic_Spiral", "Synthetic_LSB" };

        foreach (var kv in curves)
        {
            var pts = kv.Value;
            metaByName.TryGetValue(kv.Key, out var meta);
            var row = EvaluateGalaxy(meta, kv.Key, pts);
            galaxyRows.Add(row);
            if (pts.Count >= 5 && !double.IsNaN(row.OuterVobsOverVbar))
                outerRatios.Add(row.OuterVobsOverVbar);
            if (repNames.Contains(kv.Key))
                foreach (var p in pts) rotationRows.Add(MakeRotationRow(kv.Key, p));
        }

        // evaluate all galaxies with >=5 valid points for the statistics; keep all rows in result
        var statRows = galaxyRows.Where(x => x.NPoints >= 5).ToArray();
        result.GalaxyRows = galaxyRows.ToArray();
        result.RepresentativeCurves = rotationRows.ToArray();
        result.MedianChi2Newton = Median(statRows.Select(x => x.Chi2NewtonRed).ToArray());
        result.MeanChi2Newton = Mean(statRows.Select(x => x.Chi2NewtonRed).ToArray());
        result.MedianChi2Mond = Median(statRows.Select(x => x.Chi2MondRed).ToArray());
        result.MeanChi2Mond = Mean(statRows.Select(x => x.Chi2MondRed).ToArray());
        result.MedianChi2Verlinde = Median(statRows.Select(x => x.Chi2VerlindeRed).ToArray());
        result.MeanChi2Verlinde = Mean(statRows.Select(x => x.Chi2VerlindeRed).ToArray());
        result.OuterVelocityRatioMedian = Median(outerRatios.ToArray());
        result.OuterVelocityRatioMean = Mean(outerRatios.ToArray());
        result.OuterVelocityRatioN = outerRatios.Count;

        // BTFR on the real SPARC flat-velocity sample; synthetic sweep always checked
        var btfRows = new List<G13BtfRow>();
        var fitPts = new List<(double X, double Y)>();
        foreach (var g in galaxies)
        {
            if (g.Vflat <= 0.0 || g.L36 <= 0.0 || g.MHI < 0.0) continue;
            double mbar = 0.5 * g.L36 + 1.33 * g.MHI;
            if (mbar <= 0.0) continue;
            double logV = Math.Log10(g.Vflat), logM = Math.Log10(mbar);
            btfRows.Add(new G13BtfRow(g.Name, g.Vflat, mbar, logV, logM, g.SBeff, g.Quality));
            if (g.Quality <= 1) fitPts.Add((logV, logM));
        }
        var syntheticBtf = BuildSyntheticBtfSweep();
        var synthFit = FitLine(syntheticBtf.Select(x => (x.LogV, x.LogM)).ToList());
        result.SyntheticBtfrSlope = synthFit.Slope;
        if (result.HasExternalData)
        {
            var fit = FitLine(fitPts);
            result.BtfrSlope = fit.Slope;
            result.BtfrIntercept = fit.Intercept;
            result.BtfrScatter = fit.Scatter;
            result.BtfrN = fitPts.Count;
            result.BtfRows = btfRows.Concat(syntheticBtf).ToArray();
        }
        else
        {
            result.BtfrSlope = synthFit.Slope;
            result.BtfrIntercept = synthFit.Intercept;
            result.BtfrScatter = synthFit.Scatter;
            result.BtfrN = syntheticBtf.Count;
            result.BtfRows = syntheticBtf.ToArray();
        }

        // Task 3 — Coma cluster
        double sigmaKmS = 950.0, meanZ = 0.0, r90Mpc = 1.0;
        double memberCount = 0.0;
        if (members.Count > 0)
        {
            memberCount = members.Count;
            meanZ = members.Average(m => m.Z);
            double meanV = members.Average(m => m.Vrest);
            double varV = members.Sum(m => Math.Pow(m.Vrest - meanV, 2)) / (members.Count - 1);
            sigmaKmS = Math.Sqrt(varV);
            // projected angular radii from the median centre, converted with cz/H0 (~99.6 Mpc)
            double raMed = Median(members.Select(m => m.Ra).ToArray());
            double decMed = Median(members.Select(m => m.Dec).ToArray());
            double cosDec = Math.Cos(decMed * Math.PI / 180.0);
            var theta = members.Select(m =>
            {
                double dra = (m.Ra - raMed) * cosDec;
                double ddec = m.Dec - decMed;
                return Math.Sqrt(dra * dra + ddec * ddec) * Math.PI / 180.0;
            }).ToArray();
            Array.Sort(theta);
            double theta90 = theta[(int)Math.Min(theta.Length - 1, Math.Round(0.9 * (theta.Length - 1)))];
            double distMpc = (C / 1000.0) * meanZ / H0KmS;      // cz/H0 in Mpc
            r90Mpc = theta90 * distMpc;
        }
        result.ComaMemberCountValue = memberCount;
        result.ComaMeanZ = meanZ;
        result.ComaSigmaKmS = sigmaKmS;
        result.ComaR90Mpc = r90Mpc;

        const double mBarBenchmark1e14 = 1.5;          // 1.5e14 Msun
        const double rBenchmarkMpc = 1.0;
        double mBar = mBarBenchmark1e14 * 1e14 * Msun;
        double rBench = rBenchmarkMpc * Mpc;
        double aN = G * mBar / (rBench * rBench);
        double aMond = 0.5 * aN + Math.Sqrt(0.25 * aN * aN + aN * A0);
        double mMondPred = mBar * (aMond / aN);         // M_pred = M_bar * a_MOND/a_N
        double mObsBenchmark = 3.0 * rBench * Math.Pow(sigmaKmS * 1000.0, 2) / G;
        result.ComaAN = aN;
        result.ComaAMond = aMond;
        result.ComaMpredNewton = mBar;
        result.ComaMpredMond = mMondPred;
        result.ComaMobsBenchmark = mObsBenchmark;
        result.ComaRatioNewton = mBar / mObsBenchmark;
        result.ComaRatioMond = mMondPred / mObsBenchmark;
        result.ComaMissingNewton = mObsBenchmark / mBar;
        result.ComaMissingMond = mObsBenchmark / mMondPred;

        // outer member extent: same baryonic benchmark at R90 (documented as the recovered cluster extent)
        double rOuter = r90Mpc * Mpc;
        double mObsOuter = 3.0 * rOuter * Math.Pow(sigmaKmS * 1000.0, 2) / G;
        result.ComaOuterMobs = mObsOuter;
        result.ComaOuterRatioNewton = mBar / mObsOuter;
        result.ComaOuterRatioMond = mMondPred / mObsOuter;
        result.ComaOuterMissingNewton = mObsOuter / mBar;
        result.ComaOuterMissingMond = mObsOuter / mMondPred;

        result.ComaRows = new[]
        {
            new G13ComaRow("member_catalog", "n_members", 0, 0, 0, 0, 0, memberCount,
                "coma_v3344_ready.csv rows"),
            new G13ComaRow("member_catalog", "sigma_los_kms", 0, 0, 0, 0, 0, sigmaKmS,
                "line-of-sight velocity dispersion"),
            new G13ComaRow("member_catalog", "r90_Mpc", 0, 0, 0, 0, 0, r90Mpc,
                "90th percentile projected radius, cz/H0 distance"),
            new G13ComaRow("benchmark", "M_bar", rBenchmarkMpc, mBarBenchmark1e14, aN, 0, 0, mBarBenchmark1e14,
                "hydrostatic benchmark M_bar=1.5e14 Msun, R=1 Mpc"),
            new G13ComaRow("benchmark", "a_MOND", rBenchmarkMpc, mBarBenchmark1e14, aMond,
                aMond / aN, 0, aMond, "IR-transition acceleration at benchmark"),
            new G13ComaRow("benchmark", "M_obs_dyn", rBenchmarkMpc, mObsBenchmark / (1e14 * Msun), 0,
                0, 0, mObsBenchmark / (1e14 * Msun), "3 R sigma_los^2 / G"),
            new G13ComaRow("model", "newtonian_R1Mpc", rBenchmarkMpc, mBarBenchmark1e14, aN,
                result.ComaRatioNewton, result.ComaMissingNewton, mBarBenchmark1e14,
                "pure baryonic / G12 time-deficit"),
            new G13ComaRow("model", "mond_a0_R1Mpc", rBenchmarkMpc, mMondPred / (1e14 * Msun), aMond,
                result.ComaRatioMond, result.ComaMissingMond, mMondPred / (1e14 * Msun),
                "IR floor a0=1.2e-10"),
            new G13ComaRow("model", "newtonian_R90", r90Mpc, mBarBenchmark1e14, aN,
                result.ComaOuterRatioNewton, result.ComaOuterMissingNewton, mBarBenchmark1e14,
                "member extent R90"),
            new G13ComaRow("model", "mond_a0_R90", r90Mpc, mMondPred / (1e14 * Msun), aMond,
                result.ComaOuterRatioMond, result.ComaOuterMissingMond, mMondPred / (1e14 * Msun),
                "IR floor at member extent R90"),
            new G13ComaRow("chandra_sample", "clusters", 0, 0, 0, 0, 0, result.ChandraClusters,
                "accept_main rows parsed"),
            new G13ComaRow("chandra_sample", "profile_clusters", 0, 0, 0, 0, 0, result.ChandraProfileClusters,
                "all_profiles distinct clusters"),
            new G13ComaRow("chandra_sample", "profile_rows", 0, 0, 0, 0, 0, result.ChandraProfileRows,
                "all_profiles radial rows parsed"),
            new G13ComaRow("chandra_sample", "coma_present", 0, 0, 0, 0, 0,
                result.ComaPresentInChandra ? 1 : 0,
                "Coma absent from ACCEPT sample -> member catalog + hydrostatic benchmark"),
        };

        SolarCheck(result);
        return result;
    }
}
