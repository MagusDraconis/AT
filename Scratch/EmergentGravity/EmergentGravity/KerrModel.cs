namespace EmergentGravity;

/// <summary>A prograde/retrograde light-loop Sagnac measurement in the Kerr equatorial plane (M = 1 units).</summary>
public sealed record KerrLoopRow(double R, double A, double M, double TPrograde, double TRetrograde,
    double DeltaT, double WeakField, double ExactFormula, double RelErrExact, double RatioToWeak);

/// <summary>The prograde and retrograde equatorial photon orbits for spin chi = a/M.</summary>
public sealed record KerrPhotonRow(double Chi, double A, double RPrograde, double RRetrograde,
    double BPrograde, double BRetrograde, double ProgradeRErr, double RetrogradeRErr);

/// <summary>
/// Rotation: the Kerr equatorial plane and an explicit "quantized twist" check.
///
/// Kerr metric in Boyer–Lindquist coordinates, equatorial plane (G = c = 1, M as length):
///   ds^2 = -(1 - 2M/r) dt^2 - (4 M a / r) dt dphi + (r^2 + a^2 + 2 M a^2 / r) dphi^2.
/// A circular light loop at fixed r: g_tt + 2 g_tphi Omega + g_phiphi Omega^2 = 0, giving two angular
/// speeds (prograde / retrograde) and hence two travel times t_+ = 2 pi / |Omega_+|.
/// Exact result (derived by hand and checked here):
///   Delta t = t_retro - t_pro = 8 pi M a / [ r (1 - 2M/r) ]    (all a, equatorial circular loop).
/// </summary>
public static class KerrModel
{
    public static KerrLoopRow Loop(double r, double a, double m = 1.0)
    {
        double gtt = -(1.0 - 2.0 * m / r);
        double gtp = -2.0 * m * a / r;
        double gpp = r * r + a * a + 2.0 * m * a * a / r;
        double disc = gtp * gtp - gtt * gpp;
        double omP = (-gtp + Math.Sqrt(disc)) / gpp;      // positive (prograde)
        double omM = (-gtp - Math.Sqrt(disc)) / gpp;      // negative (retrograde)
        double tP = 2.0 * Math.PI / Math.Abs(omP);
        double tM = 2.0 * Math.PI / Math.Abs(omM);
        double delta = tM - tP;
        double weak = 8.0 * Math.PI * m * a / r;
        double exact = 8.0 * Math.PI * m * a / (r * (1.0 - 2.0 * m / r));
        return new KerrLoopRow(r, a, m, tP, tM, delta, weak, exact,
            Math.Abs(exact) < 1e-300 ? 0.0 : Math.Abs(delta - exact) / Math.Abs(exact), delta / weak);
    }

    /// <summary>Equatorial circular photon orbits: r = 2M{1 + cos[(2/3) arccos(-+a/M)]}.</summary>
    public static KerrPhotonRow PhotonOrbits(double chi, double m = 1.0)
    {
        double a = chi * m;
        double rPro = 2.0 * m * (1.0 + Math.Cos((2.0 / 3.0) * Math.Acos(-chi)));
        double rRetro = 2.0 * m * (1.0 + Math.Cos((2.0 / 3.0) * Math.Acos(chi)));
        double bPro = ImpactOf(rPro, a, m, +1.0);
        double bRetro = ImpactOf(rRetro, a, m, -1.0);
        return new KerrPhotonRow(chi, a, rPro, rRetro, bPro, bRetro,
            Math.Abs(RDerivative(rPro, a, bPro, m)) / Math.Abs(bPro),
            Math.Abs(RDerivative(rRetro, a, bRetro, m)) / Math.Abs(bRetro));
    }

    private static double ImpactOf(double r, double a, double m, double s)
    {
        double delta = r * r - 2.0 * m * r + a * a;
        double sq = Math.Sqrt(delta);
        return (r * r + a * a + s * a * sq) / (a + s * sq);
    }

    /// <summary>The equatorial Kerr radial potential R(r) = (r^2 + a^2 - a b)^2 - Delta (b - a)^2.</summary>
    public static double R(double r, double a, double b, double m = 1.0)
    {
        double delta = r * r - 2.0 * m * r + a * a;
        return Math.Pow(r * r + a * a - a * b, 2) - delta * (b - a) * (b - a);
    }

    /// <summary>dR/dr, evaluated by central differences: zero on a circular photon orbit.</summary>
    public static double RDerivative(double r, double a, double b, double m = 1.0)
    {
        double h = 1e-6 * Math.Max(1.0, r);
        return (R(r + h, a, b, m) - R(r - h, a, b, m)) / (2.0 * h);
    }

    // --------------------------------------------------------------------------------------------------
    // The quantized twist: circulation quantized in integer steps of h/m.
    // --------------------------------------------------------------------------------------------------

    public const double H = 6.62607015e-34;      // J s
    public const double Hbar = 1.054571817e-34;  // J s
    public const double CSi = 299_792_458.0;     // m/s
    public const double GSi = 6.67430e-11;       // m^3 kg^-1 s^-2
    public const double MsunKg = 1.98847e30;     // kg

    /// <summary>
    /// A loop of light around a circulation with quantized strength Gamma_n = n h / m (n integer steps):
    /// the two directions have travel times 2 pi r / (c -+ v), so the Sagnac delay is 2 Gamma / c^2
    /// = 2 n h / (m c^2), linear in the integer step n.
    /// </summary>
    public static double CirculationDelaySeconds(int n, double massKg) => 2.0 * n * H / (massKg * CSi * CSi);

    /// <summary>The circulation quantum h/m in m^2/s.</summary>
    public static double CirculationQuantum(double massKg) => H / massKg;

    /// <summary>
    /// The frame-dragging Sagnac delay for a Kerr mass with spin a (m): Delta t = 8 pi (GM/c^3) a / r.
    /// A quantized spin changes a in steps of Delta a = hbar / (M c).
    /// </summary>
    public static double FrameDraggingDelaySeconds(double aMeters, double rMeters, double massKg)
        => 8.0 * Math.PI * (GSi * massKg / (CSi * CSi * CSi)) * aMeters / rMeters;

    /// <summary>The spin quantum step Delta a = hbar / (M c) in metres, and the Sagnac step it causes at radius r.</summary>
    public static (double StepMeters, double DelayStepSeconds) SpinQuantumStep(double massKg, double rMeters)
    {
        double da = Hbar / (massKg * CSi);
        return (da, FrameDraggingDelaySeconds(da, rMeters, massKg));
    }
}
