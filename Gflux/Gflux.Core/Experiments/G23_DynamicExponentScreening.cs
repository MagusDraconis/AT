using System.Globalization;

namespace Gflux.Core.Experiments;

public sealed record G23SolarRow(string RhoSName, double RhoS, string Location, double R_Au,
    double Density, double Accel, double AccelOverA0, double P, double Q, double Phi, string Note);

public sealed record G23RadialRow(double R_Kpc, double Acceleration, double Density, double P, double Q,
    double Phi, double VelocityKmS);

public sealed record G23BulletRow(string RhoSName, double RhoS, double TShockOverTc,
    double PeakLeftX, double PeakRightX, double GasLeftX, double GasRightX,
    double GalaxyLeftX, double GalaxyRightX,
    double OffsetGasLeft, double OffsetGasRight, double OffsetGalaxyLeft, double OffsetGalaxyRight,
    double PhiGasLeft, double PhiGasRight, double PhiGalaxyLeft, double PhiGalaxyRight,
    double PGasLeft, double PGasRight, double PGalaxyLeft, double PGalaxyRight,
    double QGasLeft, double QGasRight, double QGalaxyLeft, double QGalaxyRight,
    double InfoOverBarLeft, double InfoOverBarRight, double MLensOverBarLeft, double MLensOverBarRight,
    string Note);

public sealed record G23SensitivityRow(string RhoSName, double RhoS,
    double SolarP1AU, double SolarP30AU, double SolarPhi30AU,
    double GalaxyPMin, double GalaxyPMax, double GalaxyWidthKpc, double GalaxyMaxCurvature,
    double GalaxyFlatVMin, double GalaxyFlatVMax,
    double BulletPGasLeft, double BulletQGasLeft, double BulletPGalaxyLeft, double BulletQGalaxyLeft,
    double BulletPhiGasT5, double BulletMaxGalaxyOffset,
    double BulletMLensOverBarLeft, double BulletMLensOverBarRight,
    bool SolarPass, bool GalaxyPass, bool BulletPass, bool AllPass, string Note);

public sealed class G23Result
{
    public double Gamma = G23_DynamicExponentScreening.Gamma;
    public double PMin = G23_DynamicExponentScreening.PMin, PMax = G23_DynamicExponentScreening.PMax;
    public double QMin = G23_DynamicExponentScreening.QMin, QMax = G23_DynamicExponentScreening.QMax;
    public double R0Kpc = G23_DynamicExponentScreening.R0Kpc;
    public double A0 = G23_DynamicExponentScreening.A0;
    public double ShockTcKelvin = G23_DynamicExponentScreening.ShockTcKelvin;
    public double AmbientKelvin = G23_DynamicExponentScreening.AmbientKelvin;
    public double[] RhoSValues = G23_DynamicExponentScreening.RhoSValues;
    public double SweetRhoS = G23_DynamicExponentScreening.SweetRhoS;
    public bool PStrictlyMonotonic, QStrictlyMonotonic;

    public double CollisionTimeMyr = G23_DynamicExponentScreening.CollisionTimeMyr;
    public double TauCausalMyr = G23_DynamicExponentScreening.TauCausalMyr;
    public double GasLeftX = G23_DynamicExponentScreening.GasLeftX;
    public double GasRightX = G23_DynamicExponentScreening.GasRightX;
    public double GalaxyLeftX = G23_DynamicExponentScreening.GalaxyLeftX;
    public double GalaxyRightX = G23_DynamicExponentScreening.GalaxyRightX;

    public G23SolarRow[] SolarRows = Array.Empty<G23SolarRow>();
    public G23BulletRow[] BulletRows = Array.Empty<G23BulletRow>();
    public G23SensitivityRow[] SensitivityRows = Array.Empty<G23SensitivityRow>();
    public G23RadialRow[] RadialRows = Array.Empty<G23RadialRow>();

    // sweet-spot radial summary
    public double RadialR50Kpc;
    public double RadialWidthKpc;
    public double RadialMaxCurvature;
    public double RadialFlatVMin, RadialFlatVMax;
    public double RadialPMin, RadialPMax;
}

/// <summary>
/// G23_DynamicExponentScreening — one smooth monotonic dynamic law (p(rho), q(R)) replaces the
/// constant exponents of G22, with no piecewise switches.
///
///   p(rho) = p_min + (p_max-p_min) * x/(1+x),   x = (rho/rho_s)^gamma,
///            p_min=1.0, p_max=4.0, gamma=1.0, rho_s in {1e-20,1e-18,1e-16} kg/m^3.
///   q(R)   = q_min + (q_max-q_min) * y/(1+y),   y = R/R0,
///            q_min=2.0, q_max=6.0, R0=50 kpc.
/// Both are strictly increasing functions of their arguments (p'(rho)>0, q'(R)>0).
///
/// Order parameter phi(a,T) = 1/(1+(a/a0)^p(rho)) * 1/(1+(T/Tc)^q(R)), a0=1.2e-10 m/s^2.
/// Density proxies (clearly stated):
///   - Solar System: enclosed mean density rho_mean = M_sun / ((4/3) pi r^3) at 1 AU and 30 AU
///     (a local mean-density proxy, NOT the very low solar-wind particle density); ambient T=2.725 K,
///     Tc=1e7 K, R = r in kpc.
///   - Galaxy radial toy: local 3D Plummer density of the G22 stellar core + diffuse halo; R = r;
///     a(r) is the G22 Newtonian acceleration, phi enters the G13 IR boost
///     a_eff = a_N [1 + phi (mu^-1(a_N)-1)], v = sqrt(r a_eff).
///   - Bullet Cluster: local 3D Plummer baryon density at final positions; R = |x|; the acceleration
///     in phi is the G22 cluster-scale smoothed field a(x)=G M_tot |x|/(|x|^2+R_c^2)^(3/2), R_c=400 kpc;
///     T(x)=T_shock*S(x) with the G22 250 kpc shock profile; I=(1-phi)I_norm+phi I_coh, lens=rho_bar+I.
/// </summary>
public static class G23_DynamicExponentScreening
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public const double G = G18_BulletClusterLensing.G;
    public const double Msun = G18_BulletClusterLensing.Msun;
    public const double Kpc = G18_BulletClusterLensing.Kpc;
    public const double Au = 1.495978707e11;
    public const double A0 = G18_BulletClusterLensing.A0;
    public const double PMin = 1.0, PMax = 4.0;
    public const double QMin = 2.0, QMax = 6.0;
    public const double Gamma = 1.0;
    public const double R0Kpc = 50.0;
    public const double CollisionTimeMyr = 150.0;
    public const double LScaleKpc = 200.0;
    public const double CKpcPerMyr = 306.6;
    public static readonly double TauCausalMyr = LScaleKpc / CKpcPerMyr;
    public const double GasLeftX = G18_BulletClusterLensing.GasLeftX;
    public const double GasRightX = G18_BulletClusterLensing.GasRightX;
    public const double GalaxyLeftX = G18_BulletClusterLensing.GalaxyLeftX;
    public const double GalaxyRightX = G18_BulletClusterLensing.GalaxyRightX;
    public const double ApertureRadius = 500.0;
    public const double TotalBaryonMassMsun = 2.1e14;
    public const double ClusterScaleKpc = 400.0;
    public const double ShockHalfWidthKpc = 250.0;
    public const double ShockEdgeWidthKpc = 50.0;
    public const double ShockTcKelvin = 1.0e7;
    public const double AmbientKelvin = 2.725;
    public static readonly double[] RhoSValues = { 1.0e-20, 1.0e-18, 1.0e-16 };
    public const double SweetRhoS = 1.0e-18;
    public static readonly double[] TShockRatios = { 0.5, 1.0, 2.0, 5.0 };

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

    public const double StarMassMsun = 2.0e10;
    public const double StarCoreKpc = 1.5;
    public const double DiffuseMassMsun = 3.0e10;
    public const double DiffuseCoreKpc = 8.0;

    public static double POfRho(double rho, double rhoS)
    {
        double x = Math.Pow(Math.Max(rho, 0.0) / rhoS, Gamma);
        return PMin + (PMax - PMin) * x / (1.0 + x);
    }

    public static double QOfR(double rKpc)
    {
        double y = Math.Max(rKpc, 0.0) / R0Kpc;
        return QMin + (QMax - QMin) * y / (1.0 + y);
    }

    private static double ShockFraction(double x)
    {
        return 0.5 * (Math.Tanh((ShockHalfWidthKpc - x) / ShockEdgeWidthKpc)
                    + Math.Tanh((ShockHalfWidthKpc + x) / ShockEdgeWidthKpc));
    }

    private static double ClusterAccelerationOverA0(double x)
    {
        double r = Math.Abs(x) * Kpc;
        if (r <= 0.0) return 0.0;
        double rc = ClusterScaleKpc * Kpc;
        double m = TotalBaryonMassMsun * Msun;
        return G * m * r / Math.Pow(r * r + rc * rc, 1.5) / A0;
    }

    private static double SolarEnclosedMeanDensity(double rMeters)
    {
        return Msun / (4.0 / 3.0 * Math.PI * rMeters * rMeters * rMeters);
    }

    private static double Plummer3DDensity(double rMeters, double mMetersKg, double aMeters)
    {
        double aa = aMeters * aMeters;
        return 3.0 * mMetersKg * aa / (4.0 * Math.PI * Math.Pow(rMeters * rMeters + aa, 2.5));
    }

    private static double GalaxyDensity(double rMeters)
    {
        return Plummer3DDensity(rMeters, StarMassMsun * Msun, StarCoreKpc * Kpc)
             + Plummer3DDensity(rMeters, DiffuseMassMsun * Msun, DiffuseCoreKpc * Kpc);
    }

    private static double EnclosedMassGalaxy(double rMeters)
    {
        double m1 = StarMassMsun * Msun, r1 = StarCoreKpc * Kpc;
        double m2 = DiffuseMassMsun * Msun, r2 = DiffuseCoreKpc * Kpc;
        double rr = rMeters * rMeters;
        return m1 * rMeters * rMeters * rMeters / Math.Pow(rr + r1 * r1, 1.5)
             + m2 * rMeters * rMeters * rMeters / Math.Pow(rr + r2 * r2, 1.5);
    }

    private static double Profile(double x, double m, double a, double xc)
    {
        double dx = x - xc, q = dx * dx + a * a;
        return m * a * a / (Math.PI * q * q);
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

    private static double BulletPhi(double x, double tShock, double p, double q)
    {
        double ar = ClusterAccelerationOverA0(x);
        double tr = tShock * ShockFraction(x);
        double fa = ar > 0.0 ? 1.0 / (1.0 + Math.Pow(ar, p)) : 1.0;
        double ft = 1.0 / (1.0 + Math.Pow(tr, q));
        return fa * ft;
    }

    private static void ComputeRadial(double rhoS, double[] rs, double[] aN,
        out double[] pArr, out double[] phis, out double[] vKmS,
        out double width, out double maxCurv, out double flatMin, out double flatMax,
        out double pMin, out double pMax)
    {
        int n = rs.Length;
        pArr = new double[n];
        phis = new double[n];
        vKmS = new double[n];
        double ambientOverTc = AmbientKelvin / ShockTcKelvin;
        pMin = double.MaxValue; pMax = double.MinValue;
        for (int i = 0; i < n; i++)
        {
            double rho = GalaxyDensity(rs[i]);
            double p = POfRho(rho, rhoS);
            double q = QOfR(rs[i] / Kpc);
            double a = aN[i];
            pArr[i] = p;
            pMin = Math.Min(pMin, p); pMax = Math.Max(pMax, p);
            double ft = 1.0 / (1.0 + Math.Pow(ambientOverTc, q));
            phis[i] = 1.0 / (1.0 + Math.Pow(a / A0, p)) * ft;
            double muInv = 0.5 + Math.Sqrt(0.25 + A0 / a);
            double aeff = a * (1.0 + phis[i] * (muInv - 1.0));
            vKmS[i] = Math.Sqrt(rs[i] * aeff) / 1000.0;
        }
        int first = -1, last = -1;
        for (int i = 0; i < n; i++)
        {
            if (phis[i] > 0.1 && phis[i] < 0.9)
            {
                if (first < 0) first = i;
                last = i;
            }
        }
        width = first >= 0 && last > first ? (rs[last] - rs[first]) / Kpc : 0.0;
        maxCurv = 0.0;
        flatMin = double.MaxValue; flatMax = double.MinValue;
        for (int i = 1; i < n - 1; i++)
        {
            double rKpc = rs[i] / Kpc;
            if (rKpc >= 4.0 && rKpc <= 10.0)
            {
                double dr = (rs[i + 1] - rs[i - 1]) / 2.0 / Kpc;
                double d2v = (vKmS[i + 1] - 2.0 * vKmS[i] + vKmS[i - 1]) / (dr * dr);
                maxCurv = Math.Max(maxCurv, Math.Abs(d2v));
            }
            if (rKpc >= 8.0 && rKpc <= 80.0)
            {
                flatMin = Math.Min(flatMin, vKmS[i]);
                flatMax = Math.Max(flatMax, vKmS[i]);
            }
        }
    }

    public static G23Result Run()
    {
        var result = new G23Result();

        // ---- monotonicity check ----
        bool pMono = true, qMono = true;
        double prevP = -1.0;
        for (int i = 0; i <= 200; i++)
        {
            double rho = 1e-25 * Math.Pow(10.0, i * 0.1);
            double p = POfRho(rho, SweetRhoS);
            if (p <= prevP) pMono = false;
            prevP = p;
        }
        double prevQ = -1.0;
        for (int i = 0; i <= 200; i++)
        {
            double R = i * 5.0;
            double q = QOfR(R);
            if (q <= prevQ) qMono = false;
            prevQ = q;
        }
        result.PStrictlyMonotonic = pMono;
        result.QStrictlyMonotonic = qMono;

        // ---- Bullet precomputation ----
        int nGrid = 1601;
        var xs = new double[nGrid];
        for (int i = 0; i < nGrid; i++) xs[i] = -800.0 + i * 1.0;
        var barFinal = SampleSource(CollisionTimeMyr, xs);
        var iNorm = Relax(TauCausalMyr, xs);
        var iCoh = CollisionlessInfo(xs);
        var rhoBullet = new double[nGrid];
        for (int i = 0; i < nGrid; i++) rhoBullet[i] = BulletDensity(xs[i]);
        double barIntL = Integrate(xs, barFinal, GalaxyLeftX, ApertureRadius);
        double barIntR = Integrate(xs, barFinal, GalaxyRightX, ApertureRadius);

        // ---- galaxy radial grid ----
        int nR = 1991;
        var rs = new double[nR];
        var aN = new double[nR];
        for (int i = 0; i < nR; i++)
        {
            double rKpc = 0.5 + i * 0.05;
            rs[i] = rKpc * Kpc;
            aN[i] = G * EnclosedMassGalaxy(rs[i]) / (rs[i] * rs[i]);
        }

        double ambientOverTc = AmbientKelvin / ShockTcKelvin;
        var solarRows = new List<G23SolarRow>();
        var bulletRows = new List<G23BulletRow>();
        var sensitivity = new List<G23SensitivityRow>();
        G23RadialRow[] sweetRadialRows = Array.Empty<G23RadialRow>();

        foreach (double rhoS in RhoSValues)
        {
            string name = rhoS.ToString("0.0e0", Inv);

            // ---- Solar System ----
            double p1 = 0.0, p30 = 0.0, phi30 = 0.0;
            foreach (var (loc, rAu) in new[] { ("1 AU from 1 Msun", 1.0), ("30 AU from 1 Msun", 30.0) })
            {
                double r = rAu * Au;
                double density = SolarEnclosedMeanDensity(r);
                double a = G * Msun / (r * r);
                double p = POfRho(density, rhoS);
                double q = QOfR(r / Kpc);
                double phi = 1.0 / (1.0 + Math.Pow(a / A0, p))
                           * 1.0 / (1.0 + Math.Pow(ambientOverTc, q));
                if (rAu < 2.0) p1 = p; else { p30 = p; phi30 = phi; }
                string solarNote = phi < 1e-6
                    ? "enclosed mean-density proxy drives p->4; phi suppressed below 1e-6"
                    : "phi above 1e-6";
                solarRows.Add(new G23SolarRow(name, rhoS, loc, rAu, density, a, a / A0, p, q, phi, solarNote));
            }

            // ---- Galaxy radial toy ----
            ComputeRadial(rhoS, rs, aN, out var pArr, out var phisArr, out var vArr,
                out double width, out double maxCurv, out double flatMin, out double flatMax,
                out double radPMin, out double radPMax);
            if (Math.Abs(rhoS - SweetRhoS) < 1e-30)
            {
                result.RadialR50Kpc = 0.0;
                double best = double.MaxValue;
                for (int i = 0; i < nR; i++)
                    if (Math.Abs(phisArr[i] - 0.5) < best) { best = Math.Abs(phisArr[i] - 0.5); result.RadialR50Kpc = rs[i] / Kpc; }
                result.RadialWidthKpc = width;
                result.RadialMaxCurvature = maxCurv;
                result.RadialFlatVMin = flatMin;
                result.RadialFlatVMax = flatMax;
                result.RadialPMin = radPMin;
                result.RadialPMax = radPMax;
                var rr = new List<G23RadialRow>();
                for (int i = 0; i < nR; i += 5)
                {
                    double rKpc = rs[i] / Kpc;
                    double rho = GalaxyDensity(rs[i]);
                    double q = QOfR(rKpc);
                    rr.Add(new G23RadialRow(rKpc, aN[i], rho, pArr[i], q, phisArr[i], vArr[i]));
                }
                sweetRadialRows = rr.ToArray();
            }

            // ---- Bullet Cluster ----
            double maxGalOff = 0.0, bulletPhiGasT5 = 0.0;
            double pGasLAtT5 = 0.0, qGasLAtT5 = 0.0, pGalLAtT5 = 0.0, qGalLAtT5 = 0.0;
            double mBarLAtT5 = 0.0, mBarRAtT5 = 0.0;
            foreach (double tShock in TShockRatios)
            {
                var phiGrid = new double[nGrid];
                var info = new double[nGrid];
                var lens = new double[nGrid];
                for (int i = 0; i < nGrid; i++)
                {
                    double p = POfRho(rhoBullet[i], rhoS);
                    double q = QOfR(Math.Abs(xs[i]));
                    phiGrid[i] = BulletPhi(xs[i], tShock, p, q);
                    info[i] = (1.0 - phiGrid[i]) * iNorm[i] + phiGrid[i] * iCoh[i];
                    lens[i] = barFinal[i] + info[i];
                }
                double pl = PeakX(xs, lens, -700, -20), pr = PeakX(xs, lens, 20, 700);
                double glP = POfRho(BulletDensity(GasLeftX), rhoS);
                double grP = POfRho(BulletDensity(GasRightX), rhoS);
                double galLP = POfRho(BulletDensity(GalaxyLeftX), rhoS);
                double galRP = POfRho(BulletDensity(GalaxyRightX), rhoS);
                double glQ = QOfR(Math.Abs(GasLeftX)), grQ = QOfR(Math.Abs(GasRightX));
                double galLQ = QOfR(Math.Abs(GalaxyLeftX)), galRQ = QOfR(Math.Abs(GalaxyRightX));
                double phiGL = BulletPhi(GasLeftX, tShock, glP, glQ);
                double phiGR = BulletPhi(GasRightX, tShock, grP, grQ);
                double phiGalL = BulletPhi(GalaxyLeftX, tShock, galLP, galLQ);
                double phiGalR = BulletPhi(GalaxyRightX, tShock, galRP, galRQ);
                double intL = Integrate(xs, lens, GalaxyLeftX, ApertureRadius) / barIntL;
                double intR = Integrate(xs, lens, GalaxyRightX, ApertureRadius) / barIntR;
                double ioL = Integrate(xs, info, GalaxyLeftX, ApertureRadius) / barIntL;
                double ioR = Integrate(xs, info, GalaxyRightX, ApertureRadius) / barIntR;
                double offGL = pl - GalaxyLeftX, offGR = pr - GalaxyRightX;
                maxGalOff = Math.Max(maxGalOff, Math.Max(Math.Abs(offGL), Math.Abs(offGR)));
                if (Math.Abs(tShock - 5.0) < 1e-9)
                {
                    bulletPhiGasT5 = Math.Max(phiGL, phiGR);
                    pGasLAtT5 = glP; qGasLAtT5 = glQ; pGalLAtT5 = galLP; qGalLAtT5 = galLQ;
                    mBarLAtT5 = intL; mBarRAtT5 = intR;
                }
                bulletRows.Add(new G23BulletRow(name, rhoS, tShock, pl, pr,
                    GasLeftX, GasRightX, GalaxyLeftX, GalaxyRightX,
                    pl - GasLeftX, pr - GasRightX, offGL, offGR,
                    phiGL, phiGR, phiGalL, phiGalR,
                    glP, grP, galLP, galRP, glQ, grQ, galLQ, galRQ,
                    ioL, ioR, intL, intR,
                    $"p(rho),q(R) dynamic; T_shock/Tc={tShock.ToString("0.0", Inv)}; no piecewise switches"));
            }

            bool solarPass = phi30 < 1e-6;
            bool galaxyPass = maxCurv <= 2.0;
            bool bulletPass = maxGalOff <= 2.0 && bulletPhiGasT5 < 1e-3;
            bool allPass = solarPass && galaxyPass && bulletPass;
            string note = allPass
                ? (Math.Abs(rhoS - SweetRhoS) < 1e-30
                    ? "sweet spot: solar p=4, galaxy smooth (curv<=2), Bullet peaks locked and gas melted"
                    : "passes all three targets")
                : "residual tension";
            sensitivity.Add(new G23SensitivityRow(name, rhoS, p1, p30, phi30,
                radPMin, radPMax, width, maxCurv, flatMin, flatMax,
                pGasLAtT5, qGasLAtT5, pGalLAtT5, qGalLAtT5,
                bulletPhiGasT5, maxGalOff, mBarLAtT5, mBarRAtT5,
                solarPass, galaxyPass, bulletPass, allPass, note));
        }

        result.SolarRows = solarRows.ToArray();
        result.BulletRows = bulletRows.ToArray();
        result.SensitivityRows = sensitivity.ToArray();
        result.RadialRows = sweetRadialRows;
        return result;
    }
}
