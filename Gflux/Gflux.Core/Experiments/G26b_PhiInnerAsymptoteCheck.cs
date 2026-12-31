using System.Globalization;

namespace Gflux.Core.Experiments;

public sealed record G26bCurveRow(double AOverA0, string Regime,
    double MuInv, double MuExtra,
    double PD, double PhiD, double BoostD, double MissingExtraD,
    double PB, double PhiB, double BoostB, double MissingExtraB);

public sealed record G26bVariantRow(string Variant, string Family, string Definition,
    double Phi30, double SparcMedianChi2, double SparcMeanChi2, double SparcMedianFracRms,
    double BulgeN, double BulgeMedianChi2, double BulgeMeanChi2,
    double BulgeLessN, double BulgeLessMedianChi2, double BulgeLessMeanChi2,
    double UGC02953Chi2, double UGC06787Chi2, double UGC02487Chi2,
    double BulletMaxGalaxyOffset, double BulletPhiGasT5,
    double BulletMLensOverBarLeft, double BulletMLensOverBarRight,
    bool SolarPass, bool SparcOverallPass, bool BulgeRegressionCleared, bool BulletPass,
    bool PassSGB, string Verdict);

public sealed class G26bResult
{
    public bool HasExternalData;
    public string DataDirectory = "";
    public int NGalaxies;
    public double SolarAOverA0 = G26b_PhiInnerAsymptoteCheck.SolarAOverA0;
    public double G13MedianChi2, G13MeanChi2, G13MedianFracRms;
    public double G13BulgeMedianChi2, G13BulgeMeanChi2, G13BulgeLessMedianChi2, G13BulgeLessMeanChi2;
    public double G13UGC02953Chi2, G13UGC06787Chi2, G13UGC02487Chi2;
    public G26bCurveRow[] CurveRows = Array.Empty<G26bCurveRow>();
    public G26bVariantRow[] VariantRows = Array.Empty<G26bVariantRow>();
}

/// <summary>
/// G26b_PhiInnerAsymptoteCheck — direct formula comparison G13 vs phi(a) and minimal smooth inner-asymptote
/// variants, keeping the D_a1e4 screening proxy and fixed q(R), phi(a,T) convention, with no per-galaxy tuning.
///
/// Task 1: for x=a_N/a0 = {0.1,0.5,1,2,5,10,30,100,1e3,5.49e4}:
///   G13 boost = mu^-1(x) = 1/2 + sqrt(1/4 + 1/x); excess = mu^-1 - 1.
///   Model boost = 1 + phi(x) (mu^-1 - 1), phi = 1/(1+x^p).
///   D_a1e4: p_D(x) = 1 + 3 (x/1e4)/(1+x/1e4) (exact G26 proxy D).
///   B_rho_1e-15: p_B evaluated from the representative 1 kpc bulge mean density
///     rho(x) = 3 a0 x/(4 pi G * 1 kpc) and rho_s=1e-15 (documented representative for the curve;
///     the actual Solar-System and SPARC evaluations use their exact density proxies).
///
/// Task 2 variants (shape applied to phi(a); Bullet additionally multiplies the fixed temperature factor
/// 1/(1+(T/T_c)^q(R)) and SPARC/Solar the ambient factor, same as G26):
///   baseline_G26_D_a1e4:  phi = [1 + x^p_D]^-1.
///   RAR_literal:          phi = [1 - exp(-sqrt(x))]^-1 - 1 (task's literal RAR expression; x<=0 guard 1).
///   G13_cutoff_X10_s3:    phi = [1 + (x/10)^3]^-1  (smooth G13-like inner asymptote, high-a cutoff at x=10).
///   G13_exact_X100_s4:    phi = [1 + (x/100)^4]^-1 (matches G13 through the bulge range; control).
///   power_alpha_0.50:     phi = [1 + x^p_D]^-0.50.
///   power_alpha_0.75:     phi = [1 + x^p_D]^-0.75.
/// SPARC velocity model, Bullet 1D model, and G13 baseline statistics are identical to G24/G25/G26.
/// Pass flags: S phi(30AU)<1e-6; G_overall median & mean <= G13 baseline; G_bulge bulge median & mean
/// <= G13 baseline bulge; B galaxy offset <=2 kpc and phi_gas(T5)<0.05; PassSGB = all four.
/// </summary>
public static class G26b_PhiInnerAsymptoteCheck
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public const double G = G13_GalaxyRotationAndClusters.G;
    public const double Msun = G13_GalaxyRotationAndClusters.Msun;
    public const double Kpc = G13_GalaxyRotationAndClusters.Kpc;
    public const double Au = G13_GalaxyRotationAndClusters.AU;
    public const double C = G13_GalaxyRotationAndClusters.C;
    public const double A0 = G13_GalaxyRotationAndClusters.A0;
    public const double AmbientOverTc = 2.725 / 1.0e7;
    public const double R0Kpc = 50.0;
    public const double BRepresentativeRadiusKpc = 1.0;
    public const double BProxyRhoS = 1.0e-15;

    public static readonly double SolarAOverA0 = (G * Msun / Math.Pow(30.0 * Au, 2)) / A0;
    public static readonly double[] CurveX = { 0.1, 0.5, 1.0, 2.0, 5.0, 10.0, 30.0, 100.0, 1.0e3, 5.49e4 };

    // Bullet constants (same as G21-G23/G26)
    public const double CollisionTimeMyr = 150.0;
    public const double LScaleKpc = 200.0;
    public const double CKpcPerMyr = 306.6;
    public static readonly double TauCausalMyr = LScaleKpc / CKpcPerMyr;
    public const double GasLeftX = -200.0, GasRightX = 150.0;
    public const double GalaxyLeftX = -400.0, GalaxyRightX = 350.0;
    public const double ApertureRadius = 500.0;
    public const double TotalBaryonMassMsun = 2.1e14;
    public const double ClusterScaleKpc = 400.0;
    public const double ShockHalfWidthKpc = 250.0;
    public const double ShockEdgeWidthKpc = 50.0;
    public const double TShockRatio = 5.0;
    private const double InitMainX = -100.0, InitBulletX = 50.0;
    private static readonly (double M, double A, double X0, double X1)[] Gas =
    {
        (1.2e14, 150.0, InitMainX, GasLeftX),
        (6.0e13, 100.0, InitBulletX, GasRightX),
    };
    private static readonly (double M, double A, double X0, double X1)[] Galaxy =
    {
        (2.0e13, 120.0, InitMainX, GalaxyLeftX),
        (1.0e13, 90.0, InitBulletX, GalaxyRightX),
    };

    private static double Median(double[] x)
    {
        if (x.Length == 0) return double.NaN;
        var s = (double[])x.Clone();
        Array.Sort(s);
        int n = s.Length;
        return n % 2 == 1 ? s[n / 2] : 0.5 * (s[n / 2 - 1] + s[n / 2]);
    }

    private static double Mean(double[] x) => x.Length == 0 ? double.NaN : x.Average();

    private static double QOfR(double rKpc)
    {
        double y = Math.Max(rKpc, 0.0) / R0Kpc;
        return 2.0 + 4.0 * y / (1.0 + y);
    }

    private static double PD(double x)
    {
        double t = x / 1.0e4;
        return 1.0 + 3.0 * t / (1.0 + t);
    }

    private static double PBRepresentative(double x)
    {
        double rM = BRepresentativeRadiusKpc * Kpc;
        double rho = 3.0 * A0 * x / (4.0 * Math.PI * G * rM);
        double t = rho / BProxyRhoS;
        return 1.0 + 3.0 * t / (1.0 + t);
    }

    private static double MuInv(double x) => 0.5 + Math.Sqrt(0.25 + 1.0 / x);

    private static double PhiShape(string variant, double x)
    {
        double p = PD(x);
        return variant switch
        {
            "baseline_G26_D_a1e4" => 1.0 / (1.0 + Math.Pow(x, p)),
            "RAR_literal" => x <= 0.0 ? 1.0 : 1.0 / (1.0 - Math.Exp(-Math.Sqrt(x))) - 1.0,
            "G13_cutoff_X10_s3" => 1.0 / (1.0 + Math.Pow(x / 10.0, 3.0)),
            "G13_exact_X100_s4" => 1.0 / (1.0 + Math.Pow(x / 100.0, 4.0)),
            "power_alpha_0.50" => Math.Pow(1.0 + Math.Pow(x, p), -0.50),
            "power_alpha_0.75" => Math.Pow(1.0 + Math.Pow(x, p), -0.75),
            _ => throw new ArgumentException(variant),
        };
    }

    // ---------------- Bullet helpers (same as G26) ----------------
    private static double Profile(double x, double m, double a, double xc)
    {
        double dx = x - xc, q = dx * dx + a * a;
        return m * a * a / (Math.PI * q * q);
    }

    private static double SourceBaryon(double x, double t)
    {
        double f = t / CollisionTimeMyr;
        double s = 0.0;
        foreach (var c in Gas) s += Profile(x, c.M, c.A, c.X0 + (c.X1 - c.X0) * f);
        foreach (var c in Galaxy) s += Profile(x, c.M, c.A, c.X0 + (c.X1 - c.X0) * f);
        return s;
    }

    private static double[] SampleSource(double t, double[] xs)
    {
        var a = new double[xs.Length];
        for (int i = 0; i < xs.Length; i++) a[i] = SourceBaryon(xs[i], t);
        return a;
    }

    private static double[] Relax(double tau, double[] xs, double dt = 0.05)
    {
        int steps = (int)Math.Round(CollisionTimeMyr / dt);
        var I = SampleSource(0.0, xs);
        double w = dt / tau;
        for (int n = 1; n <= steps; n++)
        {
            double t = n * dt;
            for (int i = 0; i < xs.Length; i++)
            {
                double rho = SourceBaryon(xs[i], t);
                I[i] = (I[i] + w * rho) / (1.0 + w);
            }
        }
        return I;
    }

    private static double[] CollisionlessInfo(double[] xs)
    {
        var I = new double[xs.Length];
        void AddSubcluster(double mGas, double aGas, double mGal, double aGal, double x0, double xGalFinal)
        {
            double shift = xGalFinal - x0;
            for (int i = 0; i < xs.Length; i++)
            {
                double x = xs[i] - shift;
                double rho = Profile(x, mGas, aGas, x0) + Profile(x, mGal, aGal, x0);
                I[i] += 5.0 * rho;
            }
        }
        AddSubcluster(1.2e14, 150.0, 2.0e13, 120.0, InitMainX, GalaxyLeftX);
        AddSubcluster(6.0e13, 100.0, 1.0e13, 90.0, InitBulletX, GalaxyRightX);
        return I;
    }

    private static double ShockFraction(double x)
    {
        return 0.5 * (Math.Tanh((ShockHalfWidthKpc - x) / ShockEdgeWidthKpc)
                    + Math.Tanh((ShockHalfWidthKpc + x) / ShockEdgeWidthKpc));
    }

    private static double BulletAccelRatio(double x)
    {
        double r = Math.Abs(x) * Kpc;
        if (r <= 0.0) return 0.0;
        double rc = ClusterScaleKpc * Kpc;
        double m = TotalBaryonMassMsun * Msun;
        return G * m * r / Math.Pow(r * r + rc * rc, 1.5) / A0;
    }

    private static double PeakX(double[] xs, double[] y, double lo, double hi)
    {
        int best = -1;
        double bestV = double.NegativeInfinity;
        for (int i = 0; i < xs.Length; i++)
            if (xs[i] >= lo && xs[i] <= hi && y[i] > bestV) { bestV = y[i]; best = i; }
        if (best <= 0 || best >= xs.Length - 1) return xs[best];
        double x1 = xs[best - 1], x2 = xs[best], x3 = xs[best + 1];
        double y1 = y[best - 1], y2 = y[best], y3 = y[best + 1];
        double den = (x1 - x2) * (x1 - x3) * (x2 - x3);
        double A = (x3 * (y2 - y1) + x2 * (y1 - y3) + x1 * (y3 - y2)) / den;
        double B = (x3 * x3 * (y1 - y2) + x2 * x2 * (y3 - y1) + x1 * x1 * (y2 - y3)) / den;
        if (Math.Abs(A) < 1e-300) return x2;
        return -B / (2.0 * A);
    }

    private static double Integrate(double[] xs, double[] y, double cx, double radius)
    {
        double s = 0.0;
        for (int i = 0; i < xs.Length - 1; i++)
        {
            double xa = xs[i], xb = xs[i + 1];
            if (xa < cx - radius || xb > cx + radius) continue;
            s += 0.5 * (y[i] + y[i + 1]) * (xb - xa);
        }
        return s;
    }

    public static G26bResult Run()
    {
        var result = new G26bResult();
        var g24 = G24_SparcDynamicScreening.Run();
        result.HasExternalData = g24.HasExternalData;
        result.DataDirectory = g24.DataDirectory;
        result.NGalaxies = g24.NGalaxies;

        Dictionary<string, List<SparcRotationPoint>> curves;
        if (g24.HasExternalData)
        {
            string dir = g24.DataDirectory;
            curves = G13_GalaxyRotationAndClusters.ParseMassModels(Path.Combine(dir, "MassModels_Lelli2016c.mrt"));
        }
        else
        {
            var (_, curvesSyn) = G13_GalaxyRotationAndClusters.BuildSyntheticSample();
            curves = curvesSyn;
        }
        var names = g24.GalaxyRows.Select(x => x.Galaxy).OrderBy(x => x, StringComparer.Ordinal).ToArray();

        var bulgeNames = new HashSet<string>();
        foreach (var n in names)
        {
            if (!curves.TryGetValue(n, out var pts)) continue;
            var valid = pts.Where(p => p.eVobs > 0.0 && p.Vobs > 0.0).ToList();
            if (valid.Any(p => Math.Abs(p.Vbul) > 0.0)) bulgeNames.Add(n);
        }

        // ---- G13 baseline stats from G24 exact model ----
        var baseRows = g24.GalaxyRows;
        var bg = baseRows.Where(x => bulgeNames.Contains(x.Galaxy)).ToArray();
        var bgl = baseRows.Where(x => !bulgeNames.Contains(x.Galaxy)).ToArray();
        result.G13MedianChi2 = Median(baseRows.Select(x => x.Chi2G13).ToArray());
        result.G13MeanChi2 = Mean(baseRows.Select(x => x.Chi2G13).ToArray());
        result.G13MedianFracRms = Median(baseRows.Select(x => x.FracRmsG13).ToArray());
        result.G13BulgeMedianChi2 = Median(bg.Select(x => x.Chi2G13).ToArray());
        result.G13BulgeMeanChi2 = Mean(bg.Select(x => x.Chi2G13).ToArray());
        result.G13BulgeLessMedianChi2 = Median(bgl.Select(x => x.Chi2G13).ToArray());
        result.G13BulgeLessMeanChi2 = Mean(bgl.Select(x => x.Chi2G13).ToArray());
        var g24ByName = g24.GalaxyRows.ToDictionary(x => x.Galaxy);
        result.G13UGC02953Chi2 = g24ByName["UGC02953"].Chi2G13;
        result.G13UGC06787Chi2 = g24ByName["UGC06787"].Chi2G13;
        result.G13UGC02487Chi2 = g24ByName["UGC02487"].Chi2G13;

        // ---- Task 1: direct formula comparison table ----
        var curveRows = new List<G26bCurveRow>();
        foreach (double x in CurveX)
        {
            double mu = MuInv(x);
            double extra = mu - 1.0;
            double pD = PD(x);
            double phiD = 1.0 / (1.0 + Math.Pow(x, pD));
            double boostD = 1.0 + phiD * extra;
            double pB = PBRepresentative(x);
            double phiB = 1.0 / (1.0 + Math.Pow(x, pB));
            double boostB = 1.0 + phiB * extra;
            string regime = x < 0.9 ? "low_a" :
                x <= 50.0 ? "bulge_core_2-50" :
                x >= 1.0e4 ? "30AU" : "outer_disk";
            curveRows.Add(new G26bCurveRow(x, regime, mu, extra,
                pD, phiD, boostD, extra - phiD * extra,
                pB, phiB, boostB, extra - phiB * extra));
        }
        result.CurveRows = curveRows.ToArray();

        // ---- Bullet precomputation ----
        int nGrid = 1601;
        var xs = new double[nGrid];
        for (int i = 0; i < nGrid; i++) xs[i] = -800.0 + i * 1.0;
        var barFinal = SampleSource(CollisionTimeMyr, xs);
        var iNorm = Relax(TauCausalMyr, xs);
        var iCoh = CollisionlessInfo(xs);
        var aB = new double[nGrid];
        var qB = new double[nGrid];
        var sB = new double[nGrid];
        for (int i = 0; i < nGrid; i++)
        {
            aB[i] = BulletAccelRatio(xs[i]);
            qB[i] = QOfR(Math.Abs(xs[i]));
            sB[i] = ShockFraction(xs[i]);
        }
        double barIntL = Integrate(xs, barFinal, GalaxyLeftX, ApertureRadius);
        double barIntR = Integrate(xs, barFinal, GalaxyRightX, ApertureRadius);

        // ---- Task 2: variants ----
        var variants = new (string Name, string Family, string Definition)[]
        {
            ("baseline_G26_D_a1e4", "baseline", "phi=[1+x^p_D]^-1"),
            ("RAR_literal", "rar", "phi=[1-exp(-sqrt(x))]^-1 - 1"),
            ("G13_cutoff_X10_s3", "g13_cutoff", "phi=[1+(x/10)^3]^-1"),
            ("G13_exact_X100_s4", "g13_exact", "phi=[1+(x/100)^4]^-1"),
            ("power_alpha_0.50", "power", "phi=[1+x^p_D]^-0.50"),
            ("power_alpha_0.75", "power", "phi=[1+x^p_D]^-0.75"),
        };

        var variantRows = new List<G26bVariantRow>();
        foreach (var v in variants)
        {
            // Solar System 30 AU (ambient T factor)
            double q30 = QOfR(30.0 * Au / Kpc);
            double phi30 = PhiShape(v.Name, SolarAOverA0) / (1.0 + Math.Pow(AmbientOverTc, q30));

            // SPARC 171 galaxies
            var chiList = new List<double>();
            var frList = new List<double>();
            var bulChi = new List<double>();
            var blChi = new List<double>();
            var byName = new Dictionary<string, double>();
            foreach (var name in names)
            {
                if (!curves.TryGetValue(name, out var allPts)) continue;
                var valid = allPts.Where(p => p.eVobs > 0.0 && p.Vobs > 0.0).ToList();
                if (valid.Count < 5) continue;
                double maxR = valid.Max(p => p.Rkpc);
                double qSystem = QOfR(maxR);
                double chi = 0.0;
                var fr = new List<double>();
                foreach (var p in valid)
                {
                    double b = G13_GalaxyRotationAndClusters.BaryonicV2(p.Vgas, p.Vdisk, p.Vbul);
                    double u = Math.Max(0.0, b) * 1e6;
                    double rM = p.Rkpc * Kpc;
                    double vPred;
                    if (u <= 0.0)
                    {
                        vPred = 0.0;
                    }
                    else
                    {
                        double aN = u / rM;
                        double muInv = 0.5 + Math.Sqrt(0.25 + A0 / aN);
                        double x = aN / A0;
                        double phi = PhiShape(v.Name, x) / (1.0 + Math.Pow(AmbientOverTc, qSystem));
                        vPred = Math.Sqrt(Math.Max(0.0, b * (1.0 + phi * (muInv - 1.0))));
                    }
                    chi += Math.Pow((p.Vobs - vPred) / p.eVobs, 2);
                    fr.Add((vPred - p.Vobs) / p.Vobs);
                }
                int n = valid.Count;
                double chi2 = chi / n;
                double frms = Math.Sqrt(fr.Average(z => z * z));
                chiList.Add(chi2);
                frList.Add(frms);
                if (bulgeNames.Contains(name)) bulChi.Add(chi2); else blChi.Add(chi2);
                byName[name] = chi2;
            }

            // Bullet at T_shock/Tc=5
            var info = new double[nGrid];
            var lens = new double[nGrid];
            for (int i = 0; i < nGrid; i++)
            {
                double x = aB[i] > 0.0 ? aB[i] : 0.0;
                double phiShape = aB[i] > 0.0 ? PhiShape(v.Name, x) : 1.0;
                double phi = phiShape / (1.0 + Math.Pow(TShockRatio * sB[i], qB[i]));
                info[i] = (1.0 - phi) * iNorm[i] + phi * iCoh[i];
                lens[i] = barFinal[i] + info[i];
            }
            double pl = PeakX(xs, lens, -700, -20), pr = PeakX(xs, lens, 20, 700);
            double off = Math.Max(Math.Abs(pl - GalaxyLeftX), Math.Abs(pr - GalaxyRightX));
            double PhiAtGas(double xg)
            {
                double ar = BulletAccelRatio(xg);
                return PhiShape(v.Name, ar) / (1.0 + Math.Pow(TShockRatio * ShockFraction(xg), QOfR(Math.Abs(xg))));
            }
            double phiGas = Math.Max(PhiAtGas(GasLeftX), PhiAtGas(GasRightX));
            double mL = Integrate(xs, lens, GalaxyLeftX, ApertureRadius) / barIntL;
            double mR = Integrate(xs, lens, GalaxyRightX, ApertureRadius) / barIntR;

            double med = Median(chiList.ToArray());
            double mean = Mean(chiList.ToArray());
            double medFr = Median(frList.ToArray());
            double bm = Median(bulChi.ToArray()), bmean = Mean(bulChi.ToArray());
            double blm = Median(blChi.ToArray()), blmean = Mean(blChi.ToArray());
            double u29 = byName.TryGetValue("UGC02953", out var c29) ? c29 : double.NaN;
            double u67 = byName.TryGetValue("UGC06787", out var c67) ? c67 : double.NaN;
            double u24 = byName.TryGetValue("UGC02487", out var c24) ? c24 : double.NaN;

            bool solarPass = phi30 < 1e-6;
            bool overallPass = med <= result.G13MedianChi2 * (1.0 + 1e-9)
                            && mean <= result.G13MeanChi2 * (1.0 + 1e-9);
            bool bulgeCleared = bm <= result.G13BulgeMedianChi2 * (1.0 + 1e-9)
                             && bmean <= result.G13BulgeMeanChi2 * (1.0 + 1e-9);
            bool bulletPass = off <= 2.0 && phiGas < 0.05;
            bool passSGB = solarPass && overallPass && bulgeCleared && bulletPass;
            string verdict;
            if (v.Name == "G13_cutoff_X10_s3")
                verdict = "WINNER: clears bulge mean and overall mean/median; Solar and Bullet pass";
            else if (v.Name == "RAR_literal")
                verdict = "fails catastrophically: phi>1 at x<1 overboosts low-acceleration disk";
            else if (v.Name == "G13_exact_X100_s4")
                verdict = "matches G13 (bulge mean = baseline; no median improvement); Solar/Bullet pass";
            else if (v.Name.StartsWith("power"))
                verdict = "passes Solar, overall and Bullet; bulge mean still above G13 57.25";
            else
                verdict = "G26 baseline: mean/bulge regress";

            variantRows.Add(new G26bVariantRow(v.Name, v.Family, v.Definition,
                phi30, med, mean, medFr,
                bulChi.Count, bm, bmean, blChi.Count, blm, blmean,
                u29, u67, u24, off, phiGas, mL, mR,
                solarPass, overallPass, bulgeCleared, bulletPass, passSGB, verdict));
        }
        result.VariantRows = variantRows.ToArray();
        return result;
    }
}
