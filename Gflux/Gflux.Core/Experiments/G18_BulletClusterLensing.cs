using System.Globalization;

namespace Gflux.Core.Experiments;

public sealed record G18ModelRow(string Model, double PeakLeftX, double PeakRightX, double GasLeftX, double GasRightX,
    double GalaxyLeftX, double GalaxyRightX, double PeakLeftOffsetFromGas, double PeakRightOffsetFromGas,
    double PeakLeftOffsetFromGalaxy, double PeakRightOffsetFromGalaxy, double PeakLeftKappa, double PeakRightKappa,
    double PeakLeftOverBar, double PeakRightOverBar, double MLensOverMBarLeft, double MLensOverMBarRight);

public sealed record G18ProfileRow(double X, double KappaBar, double KappaMond, double KappaCdm,
    double AlphaBarX, double AlphaEffX);

public sealed class G18Result
{
    public G18ModelRow[] Models = Array.Empty<G18ModelRow>();
    public G18ProfileRow[] Profile = Array.Empty<G18ProfileRow>();
    public double SigmaCrit = G18_BulletClusterLensing.SigmaCrit;
    public double A0 = G18_BulletClusterLensing.A0;
    public double ApertureRadius = G18_BulletClusterLensing.ApertureRadius;
    public double GasLeftX = G18_BulletClusterLensing.GasLeftX;
    public double GasRightX = G18_BulletClusterLensing.GasRightX;
    public double GalaxyLeftX = G18_BulletClusterLensing.GalaxyLeftX;
    public double GalaxyRightX = G18_BulletClusterLensing.GalaxyRightX;
}

/// <summary>
/// G18_BulletClusterLensing — 2D projected Bullet Cluster (1E 0657-558) toy model.
///
/// Two merging subclusters along the x-axis in kpc:
///   main:   gas 1.2e14 Msun at x=-200 (rc=150 kpc); galaxies 2.0e13 Msun at x=-400 (rc=120 kpc)
///   bullet: gas 6.0e13 Msun at x=+150 (rc=100 kpc); galaxies 1.0e13 Msun at x=+350 (rc=90 kpc)
///
/// Each component is a projected Plummer lens:
///   Sigma(R) = M a^2 / (pi (R^2+a^2)^2),  kappa = Sigma/Sigma_crit,
///   alpha_i(R) = M R / (pi Sigma_crit (R^2+a^2))  (scaled deflection in kpc, radial away from the centre).
/// The sum of the four components gives the exact baryonic convergence and deflection alpha_bar.
///
/// Three models:
///   1. baryonic Newtonian / GR: kappa = kappa_bar.
///   2. baryonic Gflux IR / MOND-like lensing: local Newtonian acceleration magnitude
///        a_N(r) = sum_i |G M_i (r-r_i) / ((|r-r_i|^2+a_i^2)^{3/2})|  (3D Plummer field magnitude,
///        summed component-wise to avoid the artificial zero between the two subclusters),
///      boost mu^{-1}(a_N) = 1/2 + sqrt(1/4 + a0/a_N), a0=1.2e-10 m/s^2,
///      alpha_eff = mu^{-1}(a_N) alpha_bar, and kappa_eff = (1/2) div alpha_eff (finite differences).
///   3. CDM reference: add collisionless DM Plummer halos at the galaxy peaks with M_DM = 5 x M_bar
///      (main 7.0e14 Msun at x=-400, rc=120 kpc; bullet 3.5e14 Msun at x=+350, rc=90 kpc).
///
/// Fiducial Sigma_crit = 2.5e9 Msun/kpc^2 (z_l~0.3, z_s~1); peak positions and mass ratios are independent
/// of Sigma_crit.
/// </summary>
public static class G18_BulletClusterLensing
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public const double G = 6.67430e-11;
    public const double Msun = 1.98847e30;
    public const double Kpc = 3.0856775814913673e19;
    public const double A0 = 1.2e-10;                    // m/s^2
    public const double SigmaCrit = 2.5e9;               // Msun / kpc^2 (fiducial lensing geometry)
    public const double GasLeftX = -200.0, GasRightX = 150.0;
    public const double GalaxyLeftX = -400.0, GalaxyRightX = 350.0;
    public const double ApertureRadius = 500.0;

    // (M [Msun], core a [kpc], centre x [kpc]) at y=0
    private static readonly (double M, double A, double X)[] GasComponents =
    {
        (1.2e14, 150.0, GasLeftX),
        (6.0e13, 100.0, GasRightX),
    };
    private static readonly (double M, double A, double X)[] GalaxyComponents =
    {
        (2.0e13, 120.0, GalaxyLeftX),
        (1.0e13, 90.0, GalaxyRightX),
    };
    private static readonly (double M, double A, double X)[] BarComponents =
        GasComponents.Concat(GalaxyComponents).ToArray();

    // DM = 5 x baryonic mass of each subcluster, centred on the collisionless galaxy peaks
    private static readonly (double M, double A, double X)[] DmComponents =
    {
        (7.0e14, 120.0, GalaxyLeftX),
        (3.5e14, 90.0, GalaxyRightX),
    };
    private static readonly (double M, double A, double X)[] CdmComponents =
        BarComponents.Concat(DmComponents).ToArray();

    private static double SigmaComponent(double m, double a, double x0, double x, double y)
    {
        double dx = x - x0, r2 = dx * dx + y * y;
        double d = r2 + a * a;
        return m * a * a / (Math.PI * d * d);
    }

    public static double KappaBar(double x, double y)
    {
        double s = 0.0;
        foreach (var c in BarComponents) s += SigmaComponent(c.M, c.A, c.X, x, y);
        return s / SigmaCrit;
    }

    public static double KappaCdm(double x, double y)
    {
        double s = 0.0;
        foreach (var c in CdmComponents) s += SigmaComponent(c.M, c.A, c.X, x, y);
        return s / SigmaCrit;
    }

    public static (double Ax, double Ay) AlphaBar(double x, double y)
    {
        double ax = 0.0, ay = 0.0;
        foreach (var c in BarComponents)
        {
            double dx = x - c.X, r2 = dx * dx + y * y, r = Math.Sqrt(r2);
            if (r < 1e-12) continue;
            double mag = c.M * r / (Math.PI * SigmaCrit * (r2 + c.A * c.A));
            ax += mag * dx / r;
            ay += mag * y / r;
        }
        return (ax, ay);
    }

    /// <summary>Local Newtonian acceleration magnitude [m/s^2]: sum of the 3D Plummer component field magnitudes.</summary>
    public static double AccelerationNewton(double x, double y)
    {
        double sum = 0.0;
        foreach (var c in BarComponents)
        {
            double dx = x - c.X, r2 = dx * dx + y * y, r = Math.Sqrt(r2);
            double q = r2 + c.A * c.A;
            sum += G * c.M * Msun * r / (Math.Pow(q, 1.5) * Kpc * Kpc);
        }
        return sum;
    }

    public static double MuInverse(double aN) => 0.5 + Math.Sqrt(0.25 + A0 / Math.Max(aN, 1e-30));

    public static (double Ax, double Ay) AlphaEffective(double x, double y)
    {
        var (ax, ay) = AlphaBar(x, y);
        double f = MuInverse(AccelerationNewton(x, y));
        return (ax * f, ay * f);
    }

    /// <summary>Effective MOND-like convergence kappa_eff = (1/2) div alpha_eff by central differences.</summary>
    public static double KappaEffective(double x, double y, double h = 2.0)
    {
        var (axp, _) = AlphaEffective(x + h, y);
        var (axm, _) = AlphaEffective(x - h, y);
        var (_, ayp) = AlphaEffective(x, y + h);
        var (_, aym) = AlphaEffective(x, y - h);
        return 0.5 * ((axp - axm) / (2.0 * h) + (ayp - aym) / (2.0 * h));
    }

    private static double FindPeak(Func<double, double> f, double lo, double hi, double step = 1.0)
    {
        double bestX = lo, bestF = double.NegativeInfinity;
        int n = (int)Math.Round((hi - lo) / step);
        for (int i = 0; i <= n; i++)
        {
            double x = lo + i * step;
            double v = f(x);
            if (v > bestF) { bestF = v; bestX = x; }
        }
        double a = bestX - step, b = bestX + step;
        const double gr = 0.6180339887498949;
        double c = b - gr * (b - a), d = a + gr * (b - a);
        for (int it = 0; it < 90; it++)
        {
            if (f(c) < f(d)) { a = c; c = d; d = a + gr * (b - a); }
            else { b = d; d = c; c = b - gr * (b - a); }
        }
        return 0.5 * (a + b);
    }

    /// <summary>Aperture integral of kappa over a circle of radius R centred at (cx, 0) using polar quadrature.</summary>
    public static double ApertureIntegral(Func<double, double, double> kappa, double cx,
        double radius = ApertureRadius, int nr = 160, int nt = 240)
    {
        double sum = 0.0;
        double dr = radius / nr, dth = 2.0 * Math.PI / nt;
        for (int i = 0; i < nr; i++)
        {
            double r = (i + 0.5) * dr;
            for (int j = 0; j < nt; j++)
            {
                double th = (j + 0.5) * dth;
                double x = cx + r * Math.Cos(th), y = r * Math.Sin(th);
                sum += kappa(x, y) * r;
            }
        }
        return sum * dr * dth;
    }

    private static G18ModelRow MakeRow(string model, Func<double, double> profileX, double barPeakLeft,
        double barPeakRight, double ratioLeft, double ratioRight)
    {
        double pl = FindPeak(profileX, -650.0, -50.0, 2.0);
        double pr = FindPeak(profileX, 50.0, 650.0, 2.0);
        double kl = profileX(pl), kr = profileX(pr);
        return new G18ModelRow(model, pl, pr, GasLeftX, GasRightX, GalaxyLeftX, GalaxyRightX,
            pl - GasLeftX, pr - GasRightX, pl - GalaxyLeftX, pr - GalaxyRightX,
            kl, kr, kl / barPeakLeft, kr / barPeakRight, ratioLeft, ratioRight);
    }

    public static G18Result Run()
    {
        var result = new G18Result();

        // baryonic model first (needed for peak amplitude ratios)
        double barLeft = FindPeak(x => KappaBar(x, 0.0), -650.0, -50.0, 2.0);
        double barRight = FindPeak(x => KappaBar(x, 0.0), 50.0, 650.0, 2.0);
        double barKL = KappaBar(barLeft, 0.0), barKR = KappaBar(barRight, 0.0);

        // aperture integrals of the baryonic reference
        double barApl = ApertureIntegral(KappaBar, GalaxyLeftX);
        double barApr = ApertureIntegral(KappaBar, GalaxyRightX);

        double mondApl = ApertureIntegral((x, y) => KappaEffective(x, y), GalaxyLeftX);
        double mondApr = ApertureIntegral((x, y) => KappaEffective(x, y), GalaxyRightX);
        double cdmApl = ApertureIntegral(KappaCdm, GalaxyLeftX);
        double cdmApr = ApertureIntegral(KappaCdm, GalaxyRightX);

        var rows = new[]
        {
            MakeRow("baryonic_newtonian", x => KappaBar(x, 0.0), barKL, barKR,
                barApl / barApl, barApr / barApr),
            MakeRow("gflux_ir_mond", x => KappaEffective(x, 0.0), barKL, barKR,
                mondApl / barApl, mondApr / barApr),
            MakeRow("cdm_reference", x => KappaCdm(x, 0.0), barKL, barKR,
                cdmApl / barApl, cdmApr / barApr),
        };
        result.Models = rows;

        // profile along the collision axis y=0
        var prof = new List<G18ProfileRow>();
        for (double x = -800.0; x <= 700.0 + 1e-9; x += 5.0)
        {
            var (abx, _) = AlphaBar(x, 0.0);
            var (aex, _) = AlphaEffective(x, 0.0);
            prof.Add(new G18ProfileRow(x, KappaBar(x, 0.0), KappaEffective(x, 0.0), KappaCdm(x, 0.0), abx, aex));
        }
        result.Profile = prof.ToArray();
        return result;
    }
}
