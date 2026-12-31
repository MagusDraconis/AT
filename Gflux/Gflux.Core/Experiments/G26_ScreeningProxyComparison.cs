using System.Globalization;

namespace Gflux.Core.Experiments;

public sealed record G26ProxyRow(string Proxy, string Family, string ParamName, double ParamValue,
    double SolarP30, double SolarPhi30,
    double SparcMedianChi2, double SparcMeanChi2, double SparcMedianFracRms,
    double SparcMedianCurv, double SparcMaxCurv,
    int BulgeN, double BulgeMedianChi2, double BulgeMeanChi2,
    int BulgeLessN, double BulgeLessMedianChi2, double BulgeLessMeanChi2,
    int PInner15N, double PInner15MedianChi2, double PInner15MeanChi2,
    double UGC02953Chi2, double UGC06787Chi2, double UGC02487Chi2,
    double UGC02953PInner, double UGC06787PInner, double UGC02487PInner,
    double BulletPeakLeftX, double BulletPeakRightX, double BulletMaxGalaxyOffset,
    double BulletPhiGasT5, double BulletMLensOverBarLeft, double BulletMLensOverBarRight,
    double BulletPMin, double BulletPMax,
    bool SolarPass, bool SparcOverallPass, bool BulgeRegressionCleared, bool BulletPass,
    bool PassSGB, string Note);

public sealed class G26Result
{
    public bool HasExternalData;
    public string DataDirectory = "";
    public int NGalaxies;
    public double SolarAOverA0 = G26_ScreeningProxyComparison.SolarAOverA0;
    public double SolarRho = G26_ScreeningProxyComparison.SolarRho30AU;
    public double SolarPhiOverC2 = G26_ScreeningProxyComparison.SolarPhiOverC2_30AU;
    public double G13MedianChi2, G13MeanChi2, G13MedianFracRms, G13MedianCurv;
    public double G13BulgeMedianChi2, G13BulgeMeanChi2, G13BulgeLessMedianChi2, G13BulgeLessMeanChi2;
    public double G13PInner15MedianChi2, G13PInner15MeanChi2;
    public double G13UGC02953Chi2, G13UGC06787Chi2, G13UGC02487Chi2;
    public G26ProxyRow[] ProxyRows = Array.Empty<G26ProxyRow>();
    public G26ProxyRow[] AllRows => ProxyRows;
}

/// <summary>
/// G26_ScreeningProxyComparison — controlled head-to-head comparison of physical screening proxies for
/// the running exponent p(.) with the G23 q(R) and phi(a,T) form fixed (no piecewise switches, no tuning).
///
/// Proxies (p = 1 + 3 x/(1+x)):
///   A rho: enclosed mean density rho=3M_bar(<r)/(4 pi r^3), rho_s=1e-18 kg/m^3 (G23/G24 baseline).
///   B rho: same with higher thresholds rho_s=1e-15 and 1e-14 kg/m^3.
///   C phi: compactness |Phi|/c^2 with Phi=GM(<r)/r, threshold Phi_s/c^2=1e-10, 1e-9, 1e-8.
///          In SPARC Phi/c^2 = v_bar^2/c^2; in the Bullet cluster the smoothed Plummer potential
///          Phi=G M_tot/sqrt(r^2+R_c^2) (R_c=400 kpc); in the Solar System Phi=G M_sun/r.
///   D acc: acceleration ratio a/a0 divided by a_s/a0 = 1e2, 1e3, 1e4; Bullet a(x) is the G22 cluster-scale
///          smoothed acceleration; SPARC a_N=v_bar^2/r; Solar System a=G M_sun/r^2.
/// For each proxy: phi = [1+(a/a0)^p]^-1 [1+(T/T_c)^q(R)]^-1, q(R)=2+4(R/50 kpc)/(1+R/50 kpc)
/// (SPARC R = outermost measured radius, ambient T/T_c=2.725/1e7; Bullet R=|x|, T=5*S(x) at the
/// T_shock/Tc=5 benchmark; Solar System R=r in kpc, ambient T).
/// SPARC velocity: v^2 = v_bar^2 [1 + phi (mu^-1(a_N)-1)] (same as G24/G25).
/// Bullet: I=(1-phi)I_norm+phi I_coh, lens=rho_bar+I (same as G21-G23), grid -800..800 kpc dx=1 kpc.
///
/// Pass flags (explicit):
///   SolarPass: phi(30 AU) < 1e-6.
///   SparcOverallPass: overall median and mean chi2/dof <= G13 baseline (11.349909 / 37.497556).
///   BulgeRegressionCleared: bulge (N=32) median and mean chi2/dof <= G13 baseline bulge (32.134 / 57.247).
///   BulletPass: max galaxy offset <=2 kpc and max phi_gas(T_shock/Tc=5) < 0.05.
///   PassSGB = SolarPass && SparcOverallPass && BulgeRegressionCleared && BulletPass (strict all-scale).
/// The console/CSV also report S, G_overall, G_bulge, B separately so the overall and bulge criteria are
/// not conflated.
/// </summary>
public static class G26_ScreeningProxyComparison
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

    // Solar System 30 AU
    public static readonly double SolarAOverA0 =
        (G * Msun / Math.Pow(30.0 * Au, 2)) / A0;
    public static readonly double SolarRho30AU =
        Msun / (4.0 / 3.0 * Math.PI * Math.Pow(30.0 * Au, 3));
    public static readonly double SolarPhiOverC2_30AU =
        G * Msun / (30.0 * Au * C * C);

    // Bullet Cluster geometry (G18/G21/G22/G23)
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

    private sealed record ProxyDef(string Name, string Family, string ParamName, double ParamValue);

    private static readonly ProxyDef[] Proxies =
    {
        new("A_rho_1e-18", "rho", "rho_s_kg_m3", 1.0e-18),
        new("B_rho_1e-15", "rho", "rho_s_kg_m3", 1.0e-15),
        new("B_rho_1e-14", "rho", "rho_s_kg_m3", 1.0e-14),
        new("C_phi_1e-10", "phi", "Phi_s_over_c2", 1.0e-10),
        new("C_phi_1e-9", "phi", "Phi_s_over_c2", 1.0e-9),
        new("C_phi_1e-8", "phi", "Phi_s_over_c2", 1.0e-8),
        new("D_a_1e2", "acc", "a_s_over_a0", 1.0e2),
        new("D_a_1e3", "acc", "a_s_over_a0", 1.0e3),
        new("D_a_1e4", "acc", "a_s_over_a0", 1.0e4),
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

    private static double POfProxy(string family, double param, double rho, double phiC2, double aRatio)
    {
        double x = family switch
        {
            "rho" => rho / param,
            "phi" => phiC2 / param,
            _ => aRatio / param,
        };
        return 1.0 + 3.0 * x / (1.0 + x);
    }

    private static double PhiFactor(double aRatio, double p, double q)
    {
        double fa = aRatio > 0.0 ? 1.0 / (1.0 + Math.Pow(aRatio, p)) : 1.0;
        double ft = 1.0 / (1.0 + Math.Pow(AmbientOverTc, q));
        return fa * ft;
    }

    private static (double P, double Phi) SolarAt30AU(ProxyDef d)
    {
        double aRatio = SolarAOverA0;
        double p = POfProxy(d.Family, d.ParamValue, SolarRho30AU, SolarPhiOverC2_30AU, aRatio);
        double q = QOfR(30.0 * Au / Kpc);
        double phi = PhiFactor(aRatio, p, q);
        return (p, phi);
    }

    // ---------------- Bullet Cluster helpers ----------------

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

    private static double Plummer3DDensity(double rMeters, double mMetersKg, double aMeters)
    {
        double aa = aMeters * aMeters;
        return 3.0 * mMetersKg * aa / (4.0 * Math.PI * Math.Pow(rMeters * rMeters + aa, 2.5));
    }

    private static double BulletDensity(double xKpc)
    {
        double s = 0.0;
        foreach (var c in Gas)
        {
            double dx = (xKpc - c.X1) * Kpc;
            s += Plummer3DDensity(dx, c.M * Msun, c.A * Kpc);
        }
        foreach (var c in Galaxy)
        {
            double dx = (xKpc - c.X1) * Kpc;
            s += Plummer3DDensity(dx, c.M * Msun, c.A * Kpc);
        }
        return s;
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

    private static double BulletPhiOverC2(double x)
    {
        double r = Math.Abs(x) * Kpc;
        double rc = ClusterScaleKpc * Kpc;
        double m = TotalBaryonMassMsun * Msun;
        return G * m / Math.Sqrt(r * r + rc * rc) / (C * C);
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

    // ---------------- SPARC helpers ----------------

    private sealed class GalaxyProxyStats
    {
        public string Name = "";
        public double Chi2, FracRms, Curv, PInner, POuter;
        public bool HasBulge;
    }

    public static G26Result Run()
    {
        var result = new G26Result();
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

        var g24ByName = g24.GalaxyRows.ToDictionary(x => x.Galaxy);
        var names = g24.GalaxyRows.Select(x => x.Galaxy).OrderBy(x => x, StringComparer.Ordinal).ToArray();

        var bulgeNames = new HashSet<string>();
        foreach (var n in names)
        {
            if (!curves.TryGetValue(n, out var pts)) continue;
            var valid = pts.Where(p => p.eVobs > 0.0 && p.Vobs > 0.0).ToList();
            if (valid.Any(p => Math.Abs(p.Vbul) > 0.0)) bulgeNames.Add(n);
        }
        var pInner15Names = new HashSet<string>(g24.GalaxyRows.Where(x => x.PInner >= 1.5).Select(x => x.Galaxy));

        // ---- G13 baseline reference statistics (from G24 exact G13 model) ----
        var baseRows = g24.GalaxyRows;
        result.G13MedianChi2 = Median(baseRows.Select(x => x.Chi2G13).ToArray());
        result.G13MeanChi2 = Mean(baseRows.Select(x => x.Chi2G13).ToArray());
        result.G13MedianFracRms = Median(baseRows.Select(x => x.FracRmsG13).ToArray());
        result.G13MedianCurv = Median(baseRows.Select(x => x.MaxCurvG13).ToArray());
        var bg = baseRows.Where(x => bulgeNames.Contains(x.Galaxy)).ToArray();
        var bgl = baseRows.Where(x => !bulgeNames.Contains(x.Galaxy)).ToArray();
        var bp = baseRows.Where(x => pInner15Names.Contains(x.Galaxy)).ToArray();
        result.G13BulgeMedianChi2 = Median(bg.Select(x => x.Chi2G13).ToArray());
        result.G13BulgeMeanChi2 = Mean(bg.Select(x => x.Chi2G13).ToArray());
        result.G13BulgeLessMedianChi2 = Median(bgl.Select(x => x.Chi2G13).ToArray());
        result.G13BulgeLessMeanChi2 = Mean(bgl.Select(x => x.Chi2G13).ToArray());
        result.G13PInner15MedianChi2 = Median(bp.Select(x => x.Chi2G13).ToArray());
        result.G13PInner15MeanChi2 = Mean(bp.Select(x => x.Chi2G13).ToArray());
        result.G13UGC02953Chi2 = g24ByName["UGC02953"].Chi2G13;
        result.G13UGC06787Chi2 = g24ByName["UGC06787"].Chi2G13;
        result.G13UGC02487Chi2 = g24ByName["UGC02487"].Chi2G13;

        // ---- Bullet precomputation ----
        int nGrid = 1601;
        var xs = new double[nGrid];
        for (int i = 0; i < nGrid; i++) xs[i] = -800.0 + i * 1.0;
        var barFinal = SampleSource(CollisionTimeMyr, xs);
        var iNorm = Relax(TauCausalMyr, xs);
        var iCoh = CollisionlessInfo(xs);
        var rhoB = new double[nGrid];
        var phiB = new double[nGrid];
        var aB = new double[nGrid];
        var qB = new double[nGrid];
        var sB = new double[nGrid];
        for (int i = 0; i < nGrid; i++)
        {
            rhoB[i] = BulletDensity(xs[i]);
            phiB[i] = BulletPhiOverC2(xs[i]);
            aB[i] = BulletAccelRatio(xs[i]);
            qB[i] = QOfR(Math.Abs(xs[i]));
            sB[i] = ShockFraction(xs[i]);
        }
        double barIntL = Integrate(xs, barFinal, GalaxyLeftX, ApertureRadius);
        double barIntR = Integrate(xs, barFinal, GalaxyRightX, ApertureRadius);

        // ---- evaluate all proxies ----
        var rows = new List<G26ProxyRow>();
        foreach (var def in Proxies)
        {
            var (solarP, solarPhi) = SolarAt30AU(def);
            var stats = new List<GalaxyProxyStats>();
            var statsByName = new Dictionary<string, GalaxyProxyStats>();
            foreach (var name in names)
            {
                if (!curves.TryGetValue(name, out var allPts)) continue;
                var valid = allPts.Where(p => p.eVobs > 0.0 && p.Vobs > 0.0).ToList();
                if (valid.Count < 5) continue;
                double maxR = valid.Max(p => p.Rkpc);
                double qSystem = QOfR(maxR);
                bool hasBulge = valid.Any(p => Math.Abs(p.Vbul) > 0.0);

                double chi = 0.0;
                var fr = new List<double>();
                var ps = new List<double>();
                var rCurv = new List<double>();
                var vCurv = new List<double>();
                var ratCurv = new List<double>();
                double pFirst = 1.0, pLast = 1.0;
                bool first = true;
                foreach (var p in valid)
                {
                    double b = G13_GalaxyRotationAndClusters.BaryonicV2(p.Vgas, p.Vdisk, p.Vbul);
                    double u = Math.Max(0.0, b) * 1e6;
                    double rM = p.Rkpc * Kpc;
                    double vPred;
                    double pVal;
                    double aRatio;
                    if (u <= 0.0)
                    {
                        vPred = 0.0; pVal = 1.0; aRatio = double.NaN;
                    }
                    else
                    {
                        double aN = u / rM;
                        double muInv = 0.5 + Math.Sqrt(0.25 + A0 / aN);
                        double rho = 3.0 * u / (4.0 * Math.PI * G * rM * rM);
                        double phiC2 = u / (C * C);
                        aRatio = aN / A0;
                        pVal = POfProxy(def.Family, def.ParamValue, rho, phiC2, aRatio);
                        double phi = PhiFactor(aRatio, pVal, qSystem);
                        vPred = Math.Sqrt(Math.Max(0.0, b * (1.0 + phi * (muInv - 1.0))));
                    }
                    chi += Math.Pow((p.Vobs - vPred) / p.eVobs, 2);
                    fr.Add((vPred - p.Vobs) / p.Vobs);
                    ps.Add(pVal);
                    if (first) { pFirst = pVal; first = false; }
                    pLast = pVal;
                    if (!double.IsNaN(aRatio))
                    {
                        rCurv.Add(p.Rkpc); vCurv.Add(vPred); ratCurv.Add(aRatio);
                    }
                }
                int n = valid.Count;
                double chi2 = chi / n;
                double frms = Math.Sqrt(fr.Average(x => x * x));
                double curv = G24_SparcDynamicScreening.MaxCurvature(rCurv, vCurv, ratCurv);
                var st = new GalaxyProxyStats
                {
                    Name = name, Chi2 = chi2, FracRms = frms, Curv = curv,
                    PInner = pFirst, POuter = pLast, HasBulge = hasBulge,
                };
                stats.Add(st);
                statsByName[name] = st;
            }

            var allSt = stats.ToArray();
            var bulgeSt = allSt.Where(x => x.HasBulge).ToArray();
            var bulgeLessSt = allSt.Where(x => !x.HasBulge).ToArray();
            var p15St = allSt.Where(x => pInner15Names.Contains(x.Name)).ToArray();
            double med = Median(allSt.Select(x => x.Chi2).ToArray());
            double mean = Mean(allSt.Select(x => x.Chi2).ToArray());
            double medFr = Median(allSt.Select(x => x.FracRms).ToArray());
            double medCurv = Median(allSt.Select(x => x.Curv).ToArray());
            double maxCurv = allSt.Max(x => x.Curv);
            double bulMed = Median(bulgeSt.Select(x => x.Chi2).ToArray());
            double bulMean = Mean(bulgeSt.Select(x => x.Chi2).ToArray());
            double blMed = Median(bulgeLessSt.Select(x => x.Chi2).ToArray());
            double blMean = Mean(bulgeLessSt.Select(x => x.Chi2).ToArray());
            double p15Med = Median(p15St.Select(x => x.Chi2).ToArray());
            double p15Mean = Mean(p15St.Select(x => x.Chi2).ToArray());

            double u29 = statsByName.TryGetValue("UGC02953", out var s29) ? s29.Chi2 : double.NaN;
            double u67 = statsByName.TryGetValue("UGC06787", out var s67) ? s67.Chi2 : double.NaN;
            double u24 = statsByName.TryGetValue("UGC02487", out var s24) ? s24.Chi2 : double.NaN;
            double p29 = statsByName.TryGetValue("UGC02953", out var t29) ? t29.PInner : 0.0;
            double p67 = statsByName.TryGetValue("UGC06787", out var t67) ? t67.PInner : 0.0;
            double p24 = statsByName.TryGetValue("UGC02487", out var t24) ? t24.PInner : 0.0;

            // Bullet evaluation for this proxy
            var phiGrid = new double[nGrid];
            var info = new double[nGrid];
            var lens = new double[nGrid];
            double pMinB = double.MaxValue, pMaxB = double.MinValue;
            for (int i = 0; i < nGrid; i++)
            {
                double pVal = POfProxy(def.Family, def.ParamValue, rhoB[i], phiB[i], aB[i]);
                if (aB[i] > 0.0) { pMinB = Math.Min(pMinB, pVal); pMaxB = Math.Max(pMaxB, pVal); }
                double fa = aB[i] > 0.0 ? 1.0 / (1.0 + Math.Pow(aB[i], pVal)) : 1.0;
                double ft = 1.0 / (1.0 + Math.Pow(TShockRatio * sB[i], qB[i]));
                phiGrid[i] = fa * ft;
                info[i] = (1.0 - phiGrid[i]) * iNorm[i] + phiGrid[i] * iCoh[i];
                lens[i] = barFinal[i] + info[i];
            }
            double pl = PeakX(xs, lens, -700, -20), pr = PeakX(xs, lens, 20, 700);
            double maxOff = Math.Max(Math.Abs(pl - GalaxyLeftX), Math.Abs(pr - GalaxyRightX));
            double PhiAtGas(double x)
            {
                double rho = BulletDensity(x);
                double phc = BulletPhiOverC2(x);
                double ar = BulletAccelRatio(x);
                double pv = POfProxy(def.Family, def.ParamValue, rho, phc, ar);
                double fa = ar > 0.0 ? 1.0 / (1.0 + Math.Pow(ar, pv)) : 1.0;
                double ft = 1.0 / (1.0 + Math.Pow(TShockRatio * ShockFraction(x), QOfR(Math.Abs(x))));
                return fa * ft;
            }
            double phiGas = Math.Max(PhiAtGas(GasLeftX), PhiAtGas(GasRightX));
            double mL = Integrate(xs, lens, GalaxyLeftX, ApertureRadius) / barIntL;
            double mR = Integrate(xs, lens, GalaxyRightX, ApertureRadius) / barIntR;

            bool solarPass = solarPhi < 1e-6;
            bool overallPass = med <= result.G13MedianChi2 * (1.0 + 1e-9)
                            && mean <= result.G13MeanChi2 * (1.0 + 1e-9);
            bool bulgeCleared = bulMed <= result.G13BulgeMedianChi2 * (1.0 + 1e-9)
                             && bulMean <= result.G13BulgeMeanChi2 * (1.0 + 1e-9);
            bool bulletPass = maxOff <= 2.0 && phiGas < 0.05;
            bool passSGB = solarPass && overallPass && bulgeCleared && bulletPass;

            string note;
            if (passSGB) note = "passes S/G/B including bulge";
            else if (def.Family == "phi") note = "compactness: p_bulge exceeds p_solar; potential confuses dense bulges with Solar System";
            else if (def.Family == "rho" && def.ParamValue > 1e-18) note = "threshold shift separates p in Solar System but p~1 limit still suppresses boost at high a/a0 in bulges";
            else if (def.Family == "acc") note = "acceleration ratio separates Solar System from bulges in p, but p~1 limit still suppresses boost in dense cores";
            else note = "G23 baseline: mean and bulge regression remain";

            rows.Add(new G26ProxyRow(def.Name, def.Family, def.ParamName, def.ParamValue,
                solarP, solarPhi, med, mean, medFr, medCurv, maxCurv,
                bulgeSt.Length, bulMed, bulMean, bulgeLessSt.Length, blMed, blMean,
                p15St.Length, p15Med, p15Mean,
                u29, u67, u24, p29, p67, p24,
                pl, pr, maxOff, phiGas, mL, mR, pMinB, pMaxB,
                solarPass, overallPass, bulgeCleared, bulletPass, passSGB, note));
        }
        result.ProxyRows = rows.ToArray();
        return result;
    }
}
