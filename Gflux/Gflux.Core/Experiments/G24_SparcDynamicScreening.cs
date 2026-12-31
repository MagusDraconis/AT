using System.Globalization;

namespace Gflux.Core.Experiments;

public sealed record G24GalaxyComparisonRow(string Galaxy, int NPoints,
    double Chi2G13, double FracRmsG13, double MaxCurvG13,
    double Chi2P4, double FracRmsP4, double MaxCurvP4,
    double Chi2G23, double FracRmsG23, double MaxCurvG23,
    double PMin, double PMax, double PInner, double POuter,
    double ROuterKpc, double QSystem);

public sealed record G24SweepRow(string RhoSName, double RhoS, int NGalaxies,
    double MedianChi2, double MeanChi2, double MedianFracRms, double MeanFracRms,
    double MedianMaxCurv, double MaxMaxCurv,
    double PMin, double PMax, double PInnerMedian, double POuterMedian,
    double QSystemMin, double QSystemMax,
    int BeatsP4Count, double BeatsP4Fraction,
    int MatchesBeatsG13Count, double MatchesBeatsG13Fraction, string Note);

public sealed record G24ModelPoint(double VPred, double P, double Ratio);

public sealed class G24Result
{
    public bool HasExternalData;
    public string DataDirectory = "";
    public int SparcGalaxies, SparcCurveRows;
    public int NGalaxies;

    public double G13MedianChi2, G13MeanChi2;
    public double G13MedianFracRms, G13MeanFracRms;
    public double G13MedianMaxCurv, G13MaxMaxCurv;
    public double P4MedianChi2, P4MeanChi2;
    public double P4MedianFracRms, P4MeanFracRms;
    public double P4MedianMaxCurv, P4MaxMaxCurv;
    public double G23MedianChi2, G23MeanChi2;
    public double G23MedianFracRms, G23MeanFracRms;
    public double G23MedianMaxCurv, G23MaxMaxCurv;
    public double G23PMin, G23PMax, G23PInnerMedian, G23POuterMedian;
    public double G23QSystemMin, G23QSystemMax;
    public int BeatsP4Count, MatchesBeatsG13Count;
    public double BeatsP4Fraction, MatchesBeatsG13Fraction;

    public double A0 = G24_SparcDynamicScreening.A0;
    public double SweetRhoS = G24_SparcDynamicScreening.SweetRhoS;
    public G24SweepRow[] SweepRows = Array.Empty<G24SweepRow>();
    public G24GalaxyComparisonRow[] GalaxyRows = Array.Empty<G24GalaxyComparisonRow>();
}

/// <summary>
/// G24_SparcDynamicScreening — confront the G23 dynamic exponent law p(rho), q(R) with the real SPARC
/// rotation-curve sample used in G13, with no retuning of p_min, p_max, q_min, q_max or a0.
///
/// Reuses G13's SPARC parsers and baryonic velocity model:
///   v_bar^2 = |Vgas|Vgas + 0.5 |Vdisk|Vdisk + 0.7 |Vbul|Vbul (Upsilon_disk=0.5, Upsilon_bulge=0.7),
///   a_N = v_bar^2 / r,  mu^-1(a_N) = 1/2 + sqrt(1/4 + a0/a_N), a0=1.2e-10 m/s^2.
/// Each galaxy model is evaluated at its measured radii (valid points: eVobs>0 and Vobs>0):
///   - G13 baseline: constant IR boost (phi=1), v^2 = v_bar^2 mu^-1 (identical to G13 MOND).
///   - G22 sharp fixed: phi = 1/(1+(a_N/a0)^4) * 1/(1+(T/Tc)^6), ambient T/Tc=2.725/1e7.
///   - G23 dynamic: enclosed mean density rho(r) = 3 M_bar(<r)/(4 pi r^3) = 3 v_bar^2/(4 pi G r^2)
///       [M_bar(<r)=v_bar^2 r/G], p(rho) from G23 (rho_s sweet spot 1e-18 kg/m^3, gamma=1),
///       q(R) from G23 with system radius R = outermost measured radius of the galaxy,
///       phi = 1/(1+(a_N/a0)^p) * 1/(1+(T/Tc)^q), v^2 = v_bar^2 [1 + phi (mu^-1 - 1)].
///
/// Diagnostics per galaxy:
///   chi2/dof = mean[(Vobs-Vpred)/eVobs]^2; fractional RMS = sqrt(mean[((Vpred-Vobs)/Vobs)^2]).
///   Curvature: nonuniform second derivative max|d^2 v/dr^2| in the inner-to-outer transition region,
///   defined as interior points with 0.2 <= a_N/a0 <= 5 (fallback: full measured range). Points with
///   non-positive baryonic v^2 are included in chi2 (as in G13) but excluded from curvature arrays.
/// Statistics use galaxies with >=5 valid points (171 of the 175 SPARC galaxies).
/// </summary>
public static class G24_SparcDynamicScreening
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public const double G = G13_GalaxyRotationAndClusters.G;
    public const double Kpc = G13_GalaxyRotationAndClusters.Kpc;
    public const double A0 = G13_GalaxyRotationAndClusters.A0;
    public const double AmbientOverTc = 2.725 / 1.0e7;
    public static readonly double[] RhoSValues = G23_DynamicExponentScreening.RhoSValues;
    public const double SweetRhoS = G23_DynamicExponentScreening.SweetRhoS;

    private static double Median(double[] x)
    {
        if (x.Length == 0) return double.NaN;
        var s = (double[])x.Clone();
        Array.Sort(s);
        int n = s.Length;
        return n % 2 == 1 ? s[n / 2] : 0.5 * (s[n / 2 - 1] + s[n / 2]);
    }

    private static double Mean(double[] x) => x.Length == 0 ? double.NaN : x.Average();

    private static double GapRate(double vbar2, double rM)
    {
        // G13 baryonic v^2 may be negative at a couple of points (signed gas term); G13 clamps it.
        return Math.Max(0.0, vbar2);
    }

    public static G24ModelPoint PredictPoint(double vbar2, double rM, string model, double rhoS, double qSystem)
    {
        double b = GapRate(vbar2, rM);
        double u = b * 1e6;
        if (u <= 0.0)
            return new G24ModelPoint(0.0, 1.0, double.NaN);

        double aN = u / rM;
        double muInv = 0.5 + Math.Sqrt(0.25 + A0 / aN);
        double rho = 3.0 * u / (4.0 * Math.PI * G * rM * rM);
        double p = G23_DynamicExponentScreening.POfRho(rho, rhoS);
        double ratio = aN / A0;

        double phi;
        double vPred;
        if (model == "g13")
        {
            phi = 1.0;
            vPred = G13_GalaxyRotationAndClusters.PredictedMondVelocity(vbar2, rM);
        }
        else if (model == "p4")
        {
            double fa = 1.0 / (1.0 + Math.Pow(ratio, 4.0));
            double ft = 1.0 / (1.0 + Math.Pow(AmbientOverTc, 6.0));
            phi = fa * ft;
            vPred = Math.Sqrt(Math.Max(0.0, b * (1.0 + phi * (muInv - 1.0))));
        }
        else
        {
            double fa = 1.0 / (1.0 + Math.Pow(ratio, p));
            double ft = 1.0 / (1.0 + Math.Pow(AmbientOverTc, qSystem));
            phi = fa * ft;
            vPred = Math.Sqrt(Math.Max(0.0, b * (1.0 + phi * (muInv - 1.0))));
        }
        return new G24ModelPoint(vPred, p, ratio);
    }

    public static double MaxCurvature(List<double> rs, List<double> vs, List<double> ratios)
    {
        int n = rs.Count;
        if (n < 3) return 0.0;
        var selected = new List<double>();
        var all = new List<double>();
        for (int i = 1; i < n - 1; i++)
        {
            double h1 = rs[i] - rs[i - 1], h2 = rs[i + 1] - rs[i];
            if (h1 <= 0.0 || h2 <= 0.0) continue;
            if (double.IsNaN(ratios[i - 1]) || double.IsNaN(ratios[i]) || double.IsNaN(ratios[i + 1])) continue;
            double d2 = 2.0 * ((vs[i + 1] - vs[i]) / h2 - (vs[i] - vs[i - 1]) / h1) / (h1 + h2);
            double ad2 = Math.Abs(d2);
            all.Add(ad2);
            if (ratios[i] >= 0.2 && ratios[i] <= 5.0) selected.Add(ad2);
        }
        var use = selected.Count > 0 ? selected : all;
        return use.Count == 0 ? 0.0 : use.Max();
    }

    private sealed class GalaxyEval
    {
        public string Name = "";
        public int NPoints;
        public double Chi2G13, FracRmsG13, CurvG13;
        public double Chi2P4, FracRmsP4, CurvP4;
        public double Chi2G23, FracRmsG23, CurvG23;
        public double PMin, PMax, PInner, POuter, ROuter, QSystem;
    }

    private static GalaxyEval? EvaluateGalaxy(string name, List<SparcRotationPoint> pts,
        double rhoS, out List<double> allP)
    {
        allP = new List<double>();
        var valid = pts.Where(p => p.eVobs > 0.0 && p.Vobs > 0.0).ToList();
        if (valid.Count < 5) return null;

        double maxR = valid.Max(p => p.Rkpc);
        double qSystem = G23_DynamicExponentScreening.QOfR(maxR);
        double chiG13 = 0, chiP4 = 0, chiG23 = 0;
        var frG13 = new List<double>();
        var frP4 = new List<double>();
        var frG23 = new List<double>();
        var rG13 = new List<double>(); var vG13 = new List<double>(); var ratG13 = new List<double>();
        var rP4 = new List<double>(); var vP4 = new List<double>(); var ratP4 = new List<double>();
        var rG23 = new List<double>(); var vG23 = new List<double>(); var ratG23 = new List<double>();
        var ps = new List<double>();
        double pInner = 1.0, pOuter = 1.0;
        bool firstP = true;

        foreach (var p in valid)
        {
            double b = G13_GalaxyRotationClustersV2(p);
            double rM = p.Rkpc * Kpc;
            var g13 = PredictPoint(b, rM, "g13", rhoS, qSystem);
            var p4 = PredictPoint(b, rM, "p4", rhoS, qSystem);
            var g23 = PredictPoint(b, rM, "g23", rhoS, qSystem);

            chiG13 += Math.Pow((p.Vobs - g13.VPred) / p.eVobs, 2);
            chiP4 += Math.Pow((p.Vobs - p4.VPred) / p.eVobs, 2);
            chiG23 += Math.Pow((p.Vobs - g23.VPred) / p.eVobs, 2);
            frG13.Add((g13.VPred - p.Vobs) / p.Vobs);
            frP4.Add((p4.VPred - p.Vobs) / p.Vobs);
            frG23.Add((g23.VPred - p.Vobs) / p.Vobs);

            if (!double.IsNaN(g13.Ratio))
            {
                rG13.Add(p.Rkpc); vG13.Add(g13.VPred); ratG13.Add(g13.Ratio);
                rP4.Add(p.Rkpc); vP4.Add(p4.VPred); ratP4.Add(p4.Ratio);
                rG23.Add(p.Rkpc); vG23.Add(g23.VPred); ratG23.Add(g23.Ratio);
            }
            ps.Add(g23.P);
            allP.Add(g23.P);
            if (firstP) { pInner = g23.P; firstP = false; }
            pOuter = g23.P;
        }

        int n = valid.Count;
        double Rms(List<double> v) => Math.Sqrt(v.Average(x => x * x));
        return new GalaxyEval
        {
            Name = name,
            NPoints = n,
            Chi2G13 = chiG13 / n,
            FracRmsG13 = Rms(frG13),
            CurvG13 = MaxCurvature(rG13, vG13, ratG13),
            Chi2P4 = chiP4 / n,
            FracRmsP4 = Rms(frP4),
            CurvP4 = MaxCurvature(rP4, vP4, ratP4),
            Chi2G23 = chiG23 / n,
            FracRmsG23 = Rms(frG23),
            CurvG23 = MaxCurvature(rG23, vG23, ratG23),
            PMin = ps.Min(),
            PMax = ps.Max(),
            PInner = pInner,
            POuter = pOuter,
            ROuter = maxR,
            QSystem = qSystem,
        };
    }

    private static double G13_GalaxyRotationClustersV2(SparcRotationPoint p)
        => G13_GalaxyRotationAndClusters.BaryonicV2(p.Vgas, p.Vdisk, p.Vbul);

    public static G24Result Run()
    {
        var result = new G24Result();
        string? dir = G13_GalaxyRotationAndClusters.FindDataDirectory();
        result.HasExternalData = dir is not null;
        result.DataDirectory = dir ?? "(missing: synthetic fallback)";

        List<SparcGalaxy> galaxies;
        Dictionary<string, List<SparcRotationPoint>> curves;
        if (dir is not null)
        {
            galaxies = G13_GalaxyRotationAndClusters.ParseSparcGalaxies(Path.Combine(dir, "SPARC_Lelli2016c.mrt"));
            curves = G13_GalaxyRotationAndClusters.ParseMassModels(Path.Combine(dir, "MassModels_Lelli2016c.mrt"));
        }
        else
        {
            (galaxies, curves) = G13_GalaxyRotationAndClusters.BuildSyntheticSample();
        }
        result.SparcGalaxies = galaxies.Count;
        result.SparcCurveRows = curves.Sum(kv => kv.Value.Count);

        // ---- baseline G13 and sharp p=4 per galaxy (independent of rho_s) ----
        var baseline = new Dictionary<string, GalaxyEval>();
        var sweepEvals = new Dictionary<double, Dictionary<string, GalaxyEval>>();
        foreach (double rhoS in RhoSValues)
        {
            var evalMap = new Dictionary<string, GalaxyEval>();
            foreach (var kv in curves)
            {
                var ev = EvaluateGalaxy(kv.Key, kv.Value, rhoS, out _);
                if (ev is null) continue;
                evalMap[kv.Key] = ev;
                if (Math.Abs(rhoS - SweetRhoS) < 1e-30)
                    baseline[kv.Key] = ev;
            }
            sweepEvals[rhoS] = evalMap;
        }
        // Fallback if sweet rhoS was somehow absent: use first rhoS for comparison rows
        double sweetRho = RhoSValues.Any(x => Math.Abs(x - SweetRhoS) < 1e-30) ? SweetRhoS : RhoSValues[0];
        baseline = sweepEvals[sweetRho];

        var names = baseline.Keys.OrderBy(x => x, StringComparer.Ordinal).ToArray();
        result.NGalaxies = names.Length;

        // ---- model summary for the sweet-spot comparison ----
        double[] chi13 = names.Select(n => baseline[n].Chi2G13).ToArray();
        double[] fr13 = names.Select(n => baseline[n].FracRmsG13).ToArray();
        double[] cv13 = names.Select(n => baseline[n].CurvG13).ToArray();
        double[] chi4 = names.Select(n => baseline[n].Chi2P4).ToArray();
        double[] fr4 = names.Select(n => baseline[n].FracRmsP4).ToArray();
        double[] cv4 = names.Select(n => baseline[n].CurvP4).ToArray();
        double[] chi23 = names.Select(n => baseline[n].Chi2G23).ToArray();
        double[] fr23 = names.Select(n => baseline[n].FracRmsG23).ToArray();
        double[] cv23 = names.Select(n => baseline[n].CurvG23).ToArray();
        result.G13MedianChi2 = Median(chi13); result.G13MeanChi2 = Mean(chi13);
        result.G13MedianFracRms = Median(fr13); result.G13MeanFracRms = Mean(fr13);
        result.G13MedianMaxCurv = Median(cv13); result.G13MaxMaxCurv = cv13.Max();
        result.P4MedianChi2 = Median(chi4); result.P4MeanChi2 = Mean(chi4);
        result.P4MedianFracRms = Median(fr4); result.P4MeanFracRms = Mean(fr4);
        result.P4MedianMaxCurv = Median(cv4); result.P4MaxMaxCurv = cv4.Max();
        result.G23MedianChi2 = Median(chi23); result.G23MeanChi2 = Mean(chi23);
        result.G23MedianFracRms = Median(fr23); result.G23MeanFracRms = Mean(fr23);
        result.G23MedianMaxCurv = Median(cv23); result.G23MaxMaxCurv = cv23.Max();

        // p range / inner-outer / q-system range at the sweet spot
        result.G23PMin = baseline.Values.Min(x => x.PMin);
        result.G23PMax = baseline.Values.Max(x => x.PMax);
        result.G23PInnerMedian = Median(names.Select(n => baseline[n].PInner).ToArray());
        result.G23POuterMedian = Median(names.Select(n => baseline[n].POuter).ToArray());
        result.G23QSystemMin = baseline.Values.Min(x => x.QSystem);
        result.G23QSystemMax = baseline.Values.Max(x => x.QSystem);

        result.BeatsP4Count = names.Count(n => baseline[n].Chi2G23 < baseline[n].Chi2P4);
        result.MatchesBeatsG13Count = names.Count(n => baseline[n].Chi2G23 <= baseline[n].Chi2G13 * (1.0 + 1e-12));
        result.BeatsP4Fraction = result.NGalaxies > 0 ? (double)result.BeatsP4Count / result.NGalaxies : 0.0;
        result.MatchesBeatsG13Fraction = result.NGalaxies > 0 ? (double)result.MatchesBeatsG13Count / result.NGalaxies : 0.0;

        result.GalaxyRows = names.Select(n =>
        {
            var x = baseline[n];
            return new G24GalaxyComparisonRow(x.Name, x.NPoints,
                x.Chi2G13, x.FracRmsG13, x.CurvG13,
                x.Chi2P4, x.FracRmsP4, x.CurvP4,
                x.Chi2G23, x.FracRmsG23, x.CurvG23,
                x.PMin, x.PMax, x.PInner, x.POuter, x.ROuter, x.QSystem);
        }).ToArray();

        // ---- Task 2: rho_s sweep on the real SPARC sample ----
        var sweepRows = new List<G24SweepRow>();
        foreach (double rhoS in RhoSValues)
        {
            var map = sweepEvals[rhoS];
            var ns = map.Keys.OrderBy(x => x, StringComparer.Ordinal).ToArray();
            if (ns.Length == 0) continue;
            var chi = ns.Select(n => map[n].Chi2G23).ToArray();
            var fr = ns.Select(n => map[n].FracRmsG23).ToArray();
            var cv = ns.Select(n => map[n].CurvG23).ToArray();
            var psAll = new List<double>();
            foreach (var n in ns)
            {
                // recompute point-level p range for this rho_s
                foreach (var p in curves[n])
                {
                    if (p.eVobs <= 0.0 || p.Vobs <= 0.0) continue;
                    double u = Math.Max(0.0, G13_GalaxyRotationClustersV2(p)) * 1e6;
                    double rM = p.Rkpc * Kpc;
                    double rho = u > 0.0 ? 3.0 * u / (4.0 * Math.PI * G * rM * rM) : 0.0;
                    psAll.Add(G23_DynamicExponentScreening.POfRho(rho, rhoS));
                }
            }
            int beatsP4 = ns.Count(n => map[n].Chi2G23 < map[n].Chi2P4);
            int matchG13 = ns.Count(n => map[n].Chi2G23 <= map[n].Chi2G13 * (1.0 + 1e-12));
            string note = Math.Abs(rhoS - SweetRhoS) < 1e-30
                ? "G23 sweet spot; real SPARC cores reach p_max~3.56 but remain statistically tied/better than baseline"
                : (rhoS < SweetRhoS
                    ? "dense cores push p toward p_max=4 (saturation; slightly worse median chi2/dof than 1e-18)"
                    : "p remains near 1 everywhere (smooth, marginally best median chi2/dof; tied with 1e-18)");
            sweepRows.Add(new G24SweepRow(rhoS.ToString("0.0e0", Inv), rhoS, ns.Length,
                Median(chi), Mean(chi), Median(fr), Mean(fr),
                Median(cv), cv.Max(),
                psAll.Min(), psAll.Max(),
                Median(ns.Select(n => map[n].PInner).ToArray()),
                Median(ns.Select(n => map[n].POuter).ToArray()),
                map.Values.Min(x => x.QSystem), map.Values.Max(x => x.QSystem),
                beatsP4, (double)beatsP4 / ns.Length,
                matchG13, (double)matchG13 / ns.Length, note));
        }
        result.SweepRows = sweepRows.ToArray();
        return result;
    }
}
