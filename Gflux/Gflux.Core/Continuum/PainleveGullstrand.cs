namespace Gflux.Core.Continuum;

/// <summary>One radius row of the river propagation-speed table.</summary>
public sealed record OneWayRow(double R, double VFlow,
    double CoordInward, double CoordOutward,
    double LocalInward, double LocalOutward,
    double RoundTripProperSpeed, double Residual,
    double CoordRoundTrip, double ProperRoundTrip);

/// <summary>
/// Gullstrand–Painlevé (GP) "river" metric (geometric units, c = 1, r_s = 1):
///   ds^2 = -c^2 dt^2 + (dr + v(r) dt)^2 + r^2 dOmega^2,     v(r) = c sqrt(r_s / r) = sqrt(2GM/r).
///
/// Radial null rays obey  dr/dt = c - v  (outward) and  dr/dt = -(c + v)  (inward).
/// Measured with static-observer proper distance and proper time the one-way speeds are
/// c/(1 + u) and c/(1 - u) with u = v/c; their HARMONIC MEAN is exactly c, so the round trip is c.
/// </summary>
public static class PainleveGullstrand
{
    public const double C = 1.0;
    public const double Rs = 1.0;

    /// <summary>River speed v(r) = sqrt(r_s / r) (c = 1).</summary>
    public static double RiverSpeed(double r) => Math.Sqrt(Rs / r);

    /// <summary>Inward coordinate speed dr/dt = -(c + v); magnitude c + v.</summary>
    public static double CoordInward(double r) => C + RiverSpeed(r);

    /// <summary>Outward coordinate speed dr/dt = c - v; vanishes at the horizon r = r_s.</summary>
    public static double CoordOutward(double r) => C - RiverSpeed(r);

    /// <summary>Local static-observer one-way speed inward: c / (1 - u).</summary>
    public static double LocalInward(double r) => C / (1.0 - RiverSpeed(r) / C);

    /// <summary>Local static-observer one-way speed outward: c / (1 + u).</summary>
    public static double LocalOutward(double r) => C / (1.0 + RiverSpeed(r) / C);

    /// <summary>
    /// Measure the one-way speeds and the round trip over a small proper interval [r, r + fraction*r].
    /// </summary>
    public static OneWayRow Speeds(double r, double fraction = 1e-6)
    {
        double v = RiverSpeed(r);
        double u = v / C;
        double coordIn = C + v, coordOut = C - v;
        double localIn = 1.0 / (1.0 - u), localOut = 1.0 / (1.0 + u);

        double dr = fraction * r;
        double dl = dr / Math.Sqrt(1.0 - u * u);          // proper radial length
        double dtOut = dr / coordOut;                     // GP coordinate time, outward leg
        double dtIn = dr / coordIn;                       // GP coordinate time, inward leg
        double dtau = Math.Sqrt(1.0 - u * u) * (dtOut + dtIn);   // static-observer proper time
        double roundTripSpeed = 2.0 * dl / dtau;
        return new OneWayRow(r, v, coordIn, coordOut, localIn, localOut,
            roundTripSpeed, Math.Abs(roundTripSpeed - C), dtOut + dtIn, dtau);
    }

    /// <summary>The convective acceleration of the river: a = v dv/dr = -GM/r^2 (magnitude 1/(2 r^2)).</summary>
    public static double RiverAcceleration(double r) => -Rs / (2.0 * r * r);
}
