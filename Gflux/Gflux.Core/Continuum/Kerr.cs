namespace Gflux.Core.Continuum;

/// <summary>A prograde/retrograde circular light-loop Sagnac measurement in the Kerr equatorial plane.</summary>
public sealed record KerrLoopRow(double R, double A, double M, double TPrograde, double TRetrograde,
    double DeltaT, double WeakField, double ExactFormula, double RelErrExact);

/// <summary>The prograde and retrograde equatorial photon orbits for spin chi = a / M.</summary>
public sealed record KerrPhotonRow(double Chi, double A, double RPrograde, double RRetrograde,
    double BPrograde, double BRetrograde);

/// <summary>
/// Kerr equatorial plane (G = c = 1, M a length):
///   ds^2 = -(1 - 2M/r) dt^2 - (4 M a / r) dt dphi + (r^2 + a^2 + 2 M a^2 / r) dphi^2.
/// A circular light loop at radius r has angular speeds  Omega_+- = (-g_tphi +- sqrt(g_tphi^2 - g_tt g_phiphi)) / g_phiphi.
/// Exact Sagnac delay (all a):
///   Delta t = t_retro - t_pro = 8 pi M a / [ r (1 - 2M/r) ].
/// Equatorial photon orbits:  r_ph = 2M { 1 + cos[(2/3) arccos(-+ a/M)] }  (prograde -, retrograde +).
/// </summary>
public static class Kerr
{
    public static KerrLoopRow EquatorialLoop(double r, double a, double m = 1.0)
    {
        double gtt = -(1.0 - 2.0 * m / r);
        double gtp = -2.0 * m * a / r;
        double gpp = r * r + a * a + 2.0 * m * a * a / r;
        double disc = gtp * gtp - gtt * gpp;
        double omP = (-gtp + Math.Sqrt(disc)) / gpp;
        double omM = (-gtp - Math.Sqrt(disc)) / gpp;
        double tP = 2.0 * Math.PI / Math.Abs(omP);
        double tM = 2.0 * Math.PI / Math.Abs(omM);
        double delta = tM - tP;
        double weak = 8.0 * Math.PI * m * a / r;
        double exact = SagnacExact(r, a, m);
        return new KerrLoopRow(r, a, m, tP, tM, delta, weak, exact,
            Math.Abs(exact) < 1e-300 ? 0.0 : Math.Abs(delta - exact) / Math.Abs(exact));
    }

    /// <summary>Exact equatorial circular-loop Sagnac delay: 8 pi M a / [r (1 - 2M/r)].</summary>
    public static double SagnacExact(double r, double a, double m = 1.0)
        => 8.0 * Math.PI * m * a / (r * (1.0 - 2.0 * m / r));

    /// <summary>Equatorial circular photon orbits and their critical impact parameters.</summary>
    public static KerrPhotonRow PhotonOrbits(double chi, double m = 1.0)
    {
        double a = chi * m;
        double rPro = 2.0 * m * (1.0 + Math.Cos((2.0 / 3.0) * Math.Acos(-chi)));
        double rRetro = 2.0 * m * (1.0 + Math.Cos((2.0 / 3.0) * Math.Acos(chi)));
        double bPro = ImpactOf(rPro, a, m, +1.0);
        double bRetro = ImpactOf(rRetro, a, m, -1.0);
        return new KerrPhotonRow(chi, a, rPro, rRetro, bPro, bRetro);
    }

    private static double ImpactOf(double r, double a, double m, double s)
    {
        double delta = r * r - 2.0 * m * r + a * a;
        double sq = Math.Sqrt(delta);
        return (r * r + a * a + s * a * sq) / (a + s * sq);
    }

    /// <summary>Equatorial Kerr radial potential R(r) = (r^2 + a^2 - a b)^2 - Delta (b - a)^2.</summary>
    public static double RadialPotential(double r, double a, double b, double m = 1.0)
    {
        double delta = r * r - 2.0 * m * r + a * a;
        return Math.Pow(r * r + a * a - a * b, 2) - delta * (b - a) * (b - a);
    }

    /// <summary>dR/dr by central differences; zero on a circular photon orbit.</summary>
    public static double RadialPotentialDerivative(double r, double a, double b, double m = 1.0)
    {
        double h = 1e-6 * Math.Max(1.0, r);
        return (RadialPotential(r + h, a, b, m) - RadialPotential(r - h, a, b, m)) / (2.0 * h);
    }
}
