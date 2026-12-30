namespace Gflux.Core.Continuum;

/// <summary>
/// Schwarzschild reference quantities (geometric units, c = 1, r_s = 2GM/c^2 = 1).
/// These are the established GR benchmarks the emergent model is compared against.
/// </summary>
public static class Schwarzschild
{
    public const double C = 1.0;
    public const double Rs = 1.0;          // Schwarzschild radius (length unit)
    public const double Gm = Rs / 2.0;     // GM/c^2 = r_s / 2

    /// <summary>Static-observer clock-rate factor sqrt(1 - r_s / r).</summary>
    public static double TimeDilation(double r) => Math.Sqrt(1.0 - Rs / r);

    /// <summary>Gravitational redshift 1 + z = 1 / sqrt(1 - r_s / r).</summary>
    public static double RedshiftOnePlus(double r) => 1.0 / TimeDilation(r);

    /// <summary>Newtonian acceleration GM / r^2 (positive magnitude).</summary>
    public static double GmOverR2(double r) => Gm / (r * r);
}
