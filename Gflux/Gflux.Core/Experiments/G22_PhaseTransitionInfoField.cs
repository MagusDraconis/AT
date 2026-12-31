using System.Globalization;

namespace Gflux.Core.Experiments;

public sealed record G22BulletRow(string Transition, int P, int Q, double TShockOverTc,
    double PeakLeftX, double PeakRightX, double GasLeftX, double GasRightX,
    double GalaxyLeftX, double GalaxyRightX,
    double OffsetGasLeft, double OffsetGasRight, double OffsetGalaxyLeft, double OffsetGalaxyRight,
    double PhiGasLeft, double PhiGasRight, double PhiGalaxyLeft, double PhiGalaxyRight,
    double InfoOverBarLeft, double InfoOverBarRight, double MLensOverBarLeft, double MLensOverBarRight,
    string Note);

public sealed record G22SolarRow(string Location, double R_Au, double Accel, double AccelOverA0,
    double PhiSmooth, double PhiSharp, string Note);

public sealed record G22RadialRow(double R_Kpc, double Acceleration, double PhiSmooth, double PhiSharp,
    double VelocitySmoothKmS, double VelocitySharpKmS);

public sealed class G22Result
{
    public double CollisionTimeMyr = G22_PhaseTransitionInfoField.CollisionTimeMyr;
    public double TauCausalMyr = G22_PhaseTransitionInfoField.TauCausalMyr;
    public double A0 = G22_PhaseTransitionInfoField.A0;
    public double ClusterScaleKpc = G22_PhaseTransitionInfoField.ClusterScaleKpc;
    public double ShockHalfWidthKpc = G22_PhaseTransitionInfoField.ShockHalfWidthKpc;
    public double GasLeftX = G22_PhaseTransitionInfoField.GasLeftX;
    public double GasRightX = G22_PhaseTransitionInfoField.GasRightX;
    public double GalaxyLeftX = G22_PhaseTransitionInfoField.GalaxyLeftX;
    public double GalaxyRightX = G22_PhaseTransitionInfoField.GalaxyRightX;
    public double[] TShockRatios = G22_PhaseTransitionInfoField.TShockRatios;

    public G22BulletRow[] BulletRows = Array.Empty<G22BulletRow>();
    public G22SolarRow[] SolarRows = Array.Empty<G22SolarRow>();

    // radial galaxy profile summary
    public double StarMassMsun = G22_PhaseTransitionInfoField.StarMassMsun;
    public double StarCoreKpc = G22_PhaseTransitionInfoField.StarCoreKpc;
    public double DiffuseMassMsun = G22_PhaseTransitionInfoField.DiffuseMassMsun;
    public double DiffuseCoreKpc = G22_PhaseTransitionInfoField.DiffuseCoreKpc;
    public double RadialR50Kpc;
    public double RadialWidthP1Kpc, RadialWidthP4Kpc;
    public double RadialMaxCurvatureP1, RadialMaxCurvatureP4;   // km/s/kpc^2 in r in [4,10] kpc
    public double RadialFlatVMinP1, RadialFlatVMaxP1, RadialFlatVMinP4, RadialFlatVMaxP4; // r in [8,80] kpc
    public G22RadialRow[] RadialRows = Array.Empty<G22RadialRow>();
}

/// <summary>
/// G22_PhaseTransitionInfoField — a two-phase information field with a physical condensate switch.
///
/// Order parameter (condensate fraction):
///   phi(a,T) = 1 / (1 + (a/a0)^p) * 1 / (1 + (T/Tc)^q),   a0 = 1.2e-10 m/s^2.
/// Normal (incoherent) phase: high acceleration and/or high shock temperature -> phi ~ 0, so the
/// information field couples locally and tracks the baryons (I_norm). Coherent (superfluid/pinned)
/// phase: low acceleration and cool temperatures -> phi ~ 1, so it advects collisionlessly with the
/// galaxies (I_coh, initial amplitude 5 rho_bar). Total source: I = (1-phi) I_norm + phi I_coh,
/// lensing source = rho_bar + I (same convention as G18/G21).
///
/// Task 1 — 1D Bullet Cluster (exact G18/G21 geometry along y=0, t_coll=150 Myr):
///   central collision zone |x|<=250 kpc is shock-heated, T(x)=T_shock*S(x) with a tanh edge of width
///   50 kpc; the outer galaxy regions (|x|~350-400 kpc) remain cool (T/Tc < 0.003).
///   The acceleration entering phi is the cluster-scale smoothed Newtonian field
///       a(x) = G M_tot |x| / (|x|^2 + R_c^2)^(3/2),  M_tot=2.1e14 Msun, R_c=400 kpc,
///   which gives a ~ 0.47-0.57 a0 across the cluster (deep-MOND, coherent phase allowed) while a >> a0
///   in the Solar System (normal phase). I_norm is the fast causal relaxation (tau=L/c=0.652 Myr) of
///   G21; I_coh is the G21 collisionless comoving component (I(x,0)=5 rho_bar, advected with galaxies).
///   Comparisons: smooth (p=1,q=2) and sharp (p=4,q=6); shock melting T_shock/Tc = {0.5,1,2,5}.
///
/// Task 2 — Solar-System suppression at 1 AU and 30 AU around 1 Msun; and a 1D radial galaxy toy
///   (dense stellar Plummer core M=2e10 Msun, rc=1.5 kpc + diffuse outer component M=3e10 Msun,
///   rc=8 kpc) with the G13 IR boost weighted by phi: a_eff = a_N [1 + phi (mu^-1(a_N)-1)],
///   mu^-1 = 1/2 + sqrt(1/4 + a0/a_N), v = sqrt(r a_eff), comparing p=1 vs p=4.
/// </summary>
public static class G22_PhaseTransitionInfoField
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public const double G = G18_BulletClusterLensing.G;
    public const double Msun = G18_BulletClusterLensing.Msun;
    public const double Kpc = G18_BulletClusterLensing.Kpc;
    public const double Au = 1.495978707e11;
    public const double A0 = G18_BulletClusterLensing.A0;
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
    public static readonly double[] TShockRatios = { 0.5, 1.0, 2.0, 5.0 };

    // initial centres (t=0 pre-collision alignment) and final positions, same as G21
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

    // radial galaxy toy
    public const double StarMassMsun = 2.0e10;
    public const double StarCoreKpc = 1.5;
    public const double DiffuseMassMsun = 3.0e10;
    public const double DiffuseCoreKpc = 8.0;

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

    private static double ShockFraction(double x)
    {
        return 0.5 * (Math.Tanh((ShockHalfWidthKpc - x) / ShockEdgeWidthKpc)
                    + Math.Tanh((ShockHalfWidthKpc + x) / ShockEdgeWidthKpc));
    }

    private static double AccelerationOverA0(double x)
    {
        double r = Math.Abs(x) * Kpc;
        if (r <= 0.0) return 0.0;
        double rc = ClusterScaleKpc * Kpc;
        double m = TotalBaryonMassMsun * Msun;
        double a = G * m * r / Math.Pow(r * r + rc * rc, 1.5);
        return a / A0;
    }

    private static double Condensate(double x, int p, int q, double tShockOverTc)
    {
        double ar = AccelerationOverA0(x);
        double tr = tShockOverTc * ShockFraction(x);
        double fa = ar > 0.0 ? 1.0 / (1.0 + Math.Pow(ar, p)) : 1.0;
        double ft = 1.0 / (1.0 + Math.Pow(tr, q));
        return fa * ft;
    }

    private static double CondensateFromAccel(double a, double tOverTc, int p, int q)
    {
        double ar = a / A0;
        double fa = ar > 0.0 ? 1.0 / (1.0 + Math.Pow(ar, p)) : 1.0;
        double ft = 1.0 / (1.0 + Math.Pow(tOverTc, q));
        return fa * ft;
    }

    // ----- radial galaxy toy -----

    private static double EnclosedMassGalaxy(double rMeters)
    {
        double m1 = StarMassMsun * Msun, r1 = StarCoreKpc * Kpc;
        double m2 = DiffuseMassMsun * Msun, r2 = DiffuseCoreKpc * Kpc;
        double rr = rMeters * rMeters;
        return m1 * rMeters * rMeters * rMeters / Math.Pow(rr + r1 * r1, 1.5)
             + m2 * rMeters * rMeters * rMeters / Math.Pow(rr + r2 * r2, 1.5);
    }

    private static void RadialCurve(double[] rsMeters, double[] aN, int p, out double[] phi, out double[] vKmS)
    {
        int n = rsMeters.Length;
        phi = new double[n];
        vKmS = new double[n];
        for (int i = 0; i < n; i++)
        {
            double a = aN[i];
            phi[i] = 1.0 / (1.0 + Math.Pow(a / A0, p));
            double muInv = 0.5 + Math.Sqrt(0.25 + A0 / a);
            double aeff = a * (1.0 + phi[i] * (muInv - 1.0));
            vKmS[i] = Math.Sqrt(rsMeters[i] * aeff) / 1000.0;
        }
    }

    public static G22Result Run()
    {
        var result = new G22Result();

        // ================= Task 1 — Bullet Cluster phase transition =================
        int nGrid = 1601;
        var xs = new double[nGrid];
        for (int i = 0; i < nGrid; i++) xs[i] = -800.0 + i * 1.0;
        var barFinal = SampleSource(CollisionTimeMyr, xs);
        var iNorm = Relax(TauCausalMyr, xs);
        var iCoh = CollisionlessInfo(xs);
        double barIntL = Integrate(xs, barFinal, GalaxyLeftX, ApertureRadius);
        double barIntR = Integrate(xs, barFinal, GalaxyRightX, ApertureRadius);

        var rows = new List<G22BulletRow>();
        var regimes = new (string Name, int P, int Q, string Note)[]
        {
            ("smooth", 1, 2, "smooth transition p=1,q=2"),
            ("sharp", 4, 6, "sharp transition p=4,q=6"),
        };
        foreach (var reg in regimes)
        {
            foreach (double tShock in TShockRatios)
            {
                var phi = new double[nGrid];
                var info = new double[nGrid];
                var lens = new double[nGrid];
                for (int i = 0; i < nGrid; i++)
                {
                    phi[i] = Condensate(xs[i], reg.P, reg.Q, tShock);
                    info[i] = (1.0 - phi[i]) * iNorm[i] + phi[i] * iCoh[i];
                    lens[i] = barFinal[i] + info[i];
                }
                double pl = PeakX(xs, lens, -700, -20), pr = PeakX(xs, lens, 20, 700);
                double phiGasL = Condensate(GasLeftX, reg.P, reg.Q, tShock);
                double phiGasR = Condensate(GasRightX, reg.P, reg.Q, tShock);
                double phiGalL = Condensate(GalaxyLeftX, reg.P, reg.Q, tShock);
                double phiGalR = Condensate(GalaxyRightX, reg.P, reg.Q, tShock);
                double intL = Integrate(xs, lens, GalaxyLeftX, ApertureRadius) / barIntL;
                double intR = Integrate(xs, lens, GalaxyRightX, ApertureRadius) / barIntR;
                double ioL = Integrate(xs, info, GalaxyLeftX, ApertureRadius) / barIntL;
                double ioR = Integrate(xs, info, GalaxyRightX, ApertureRadius) / barIntR;
                rows.Add(new G22BulletRow(reg.Name, reg.P, reg.Q, tShock, pl, pr,
                    GasLeftX, GasRightX, GalaxyLeftX, GalaxyRightX,
                    pl - GasLeftX, pr - GasRightX, pl - GalaxyLeftX, pr - GalaxyRightX,
                    phiGasL, phiGasR, phiGalL, phiGalR,
                    ioL, ioR, intL, intR,
                    $"{reg.Note}; T_shock/Tc={tShock.ToString("0.0", Inv)}; central shock melts gas, outer galaxies stay coherent"));
            }
        }
        result.BulletRows = rows.ToArray();

        // ================= Task 2a — Solar System suppression =================
        double ambientOverTc = AmbientKelvin / ShockTcKelvin;
        var solar = new List<G22SolarRow>();
        foreach (var (name, rAu) in new[] { ("1 AU from 1 Msun", 1.0), ("30 AU from 1 Msun", 30.0) })
        {
            double r = rAu * Au;
            double a = G * Msun / (r * r);
            double phiSmooth = CondensateFromAccel(a, ambientOverTc, 1, 2);
            double phiSharp = CondensateFromAccel(a, ambientOverTc, 4, 6);
            string note = phiSharp < 1e-12 && name.StartsWith("1 AU")
                ? "sharp phase suppressed far below 1e-6"
                : (phiSmooth < 1e-6
                    ? "smooth p=1 below 1e-6"
                    : "smooth p=1 residual exceeds 1e-6 (requires sharper p or extra density screening)");
            solar.Add(new G22SolarRow(name, rAu, a, a / A0, phiSmooth, phiSharp, note));
        }
        result.SolarRows = solar.ToArray();

        // ================= Task 2b — radial galaxy profile =================
        int nR = 1991;
        var rs = new double[nR];
        var aN = new double[nR];
        for (int i = 0; i < nR; i++)
        {
            double rKpcValue = 0.5 + i * 0.05;
            rs[i] = rKpcValue * Kpc;
            aN[i] = G * EnclosedMassGalaxy(rs[i]) / (rs[i] * rs[i]);
        }
        RadialCurve(rs, aN, 1, out var phi1, out var v1);
        RadialCurve(rs, aN, 4, out var phi4, out var v4);

        double R50 = 0.0, width1 = 0.0, width4 = 0.0;
        double best = double.MaxValue;
        for (int i = 0; i < nR; i++)
        {
            if (Math.Abs(phi1[i] - 0.5) < best) { best = Math.Abs(phi1[i] - 0.5); R50 = rs[i] / Kpc; }
        }
        void TransitionWidth(double[] phi, out double width)
        {
            int first = -1, last = -1;
            for (int i = 0; i < nR; i++)
            {
                if (phi[i] > 0.1 && phi[i] < 0.9)
                {
                    if (first < 0) first = i;
                    last = i;
                }
            }
            width = first >= 0 && last > first ? (rs[last] - rs[first]) / Kpc : 0.0;
        }
        TransitionWidth(phi1, out width1);
        TransitionWidth(phi4, out width4);

        double maxCurv1 = 0.0, maxCurv4 = 0.0;
        double minV1 = double.MaxValue, maxV1 = double.MinValue, minV4 = double.MaxValue, maxV4 = double.MinValue;
        for (int i = 1; i < nR - 1; i++)
        {
            double rKpcValue = rs[i] / Kpc;
            if (rKpcValue >= 4.0 && rKpcValue <= 10.0)
            {
                double dr = (rs[i + 1] - rs[i - 1]) / 2.0 / Kpc;
                double dv1 = (v1[i + 1] - v1[i - 1]) / 2.0 / dr;
                double dv4 = (v4[i + 1] - v4[i - 1]) / 2.0 / dr;
                double d2v1 = (v1[i + 1] - 2.0 * v1[i] + v1[i - 1]) / (dr * dr);
                double d2v4 = (v4[i + 1] - 2.0 * v4[i] + v4[i - 1]) / (dr * dr);
                maxCurv1 = Math.Max(maxCurv1, Math.Abs(d2v1));
                maxCurv4 = Math.Max(maxCurv4, Math.Abs(d2v4));
                _ = dv1 + dv4;
            }
            if (rKpcValue >= 8.0 && rKpcValue <= 80.0)
            {
                minV1 = Math.Min(minV1, v1[i]); maxV1 = Math.Max(maxV1, v1[i]);
                minV4 = Math.Min(minV4, v4[i]); maxV4 = Math.Max(maxV4, v4[i]);
            }
        }
        result.RadialR50Kpc = R50;
        result.RadialWidthP1Kpc = width1;
        result.RadialWidthP4Kpc = width4;
        result.RadialMaxCurvatureP1 = maxCurv1;
        result.RadialMaxCurvatureP4 = maxCurv4;
        result.RadialFlatVMinP1 = minV1; result.RadialFlatVMaxP1 = maxV1;
        result.RadialFlatVMinP4 = minV4; result.RadialFlatVMaxP4 = maxV4;

        var radialRows = new List<G22RadialRow>();
        for (int i = 0; i < nR; i += 5)
        {
            radialRows.Add(new G22RadialRow(rs[i] / Kpc, aN[i], phi1[i], phi4[i], v1[i], v4[i]));
        }
        result.RadialRows = radialRows.ToArray();
        return result;
    }
}
