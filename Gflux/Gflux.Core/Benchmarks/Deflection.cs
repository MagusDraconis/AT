using Gflux.Core.Integrators;

namespace Gflux.Core.Benchmarks;

/// <summary>Result of tracing one null geodesic with impact parameter b (in units of r_s).</summary>
public sealed record DeflectionResult(double B, double Alpha, double PhiTotal, double RMin, double Windings,
    bool Captured);

/// <summary>
/// Exact Schwarzschild null ray tracer in the GP river metric (r_s = c = 1).
/// The GP null Hamiltonian gives the orbit equation
///     u'' + u = (3/2) r_s u^2,      u = 1/r,  u' = du/dphi,
/// integrated with RK4. No force law enters: only the metric (the flow v = sqrt(r_s/r)).
/// </summary>
public static class Deflection
{
    /// <summary>Critical impact parameter b_c = 3 sqrt(3)/2 r_s (maximum of u^2(1 - u) at u = 2/3).</summary>
    public static double CriticalB => 1.5 * Math.Sqrt(3.0);

    /// <summary>Photon sphere r = 3M = 1.5 r_s.</summary>
    public static double PhotonSphereRadius => 1.5;

    private static (double U, double W) Field(double u, double w) => (w, -u + 1.5 * u * u);

    /// <summary>
    /// Integrate the orbit from u = 0, u' = 1/b until the ray escapes (u crosses 0 again) or is captured
    /// (u crosses 2/3 upward).
    /// </summary>
    public static DeflectionResult Deflect(double b, double h = 1e-3, int maxSteps = 20_000_000)
    {
        if (b <= CriticalB) return new DeflectionResult(b, double.NaN, double.NaN, 1.5, double.NaN, true);

        double u = 0.0, w = 1.0 / b, phi = 0.0, uMax = 0.0;
        for (int i = 0; i < maxSteps; i++)
        {
            var (un, wn) = Rk4.Step(Field, u, w, h);
            if (un > uMax) uMax = un;
            if (i > 2 && un <= 0.0 && wn < 0.0)
            {
                double frac = u / (u - un);
                double phiEnd = phi + frac * h;
                return new DeflectionResult(b, phiEnd - Math.PI, phiEnd, 1.0 / uMax, phiEnd / (2.0 * Math.PI), false);
            }
            if (un >= 2.0 / 3.0 && wn > 0.0)
                return new DeflectionResult(b, double.NaN, phi + h, 1.5, double.NaN, true);
            u = un; w = wn; phi += h;
        }
        return new DeflectionResult(b, double.NaN, phi, 1.0 / uMax, phi / (2.0 * Math.PI), true);
    }

    /// <summary>
    /// Turning radius r_min of an escaping ray: the smaller root in (0, 2/3] of u^2 (1 - u) = 1/b^2.
    /// At b = b_c the root is u = 2/3, so r_min = 1.5 r_s (the photon sphere).
    /// </summary>
    public static double TurningRadius(double b)
    {
        if (b < CriticalB) return double.NaN;
        double target = 1.0 / (b * b);
        double lo = 0.0, hi = 2.0 / 3.0;
        for (int i = 0; i < 200; i++)
        {
            double mid = 0.5 * (lo + hi);
            double f = mid * mid * (1.0 - mid) - target;
            if (f < 0.0) lo = mid; else hi = mid;
        }
        return 1.0 / (0.5 * (lo + hi));
    }

    /// <summary>Impact parameter with deflection exactly pi (the 180-degree retro-lensing ray).</summary>
    public static double RetroLensingB()
    {
        double lo = CriticalB + 1e-3, hi = 4.0;
        for (int i = 0; i < 60; i++)
        {
            double mid = 0.5 * (lo + hi);
            if (Deflect(mid).Alpha > Math.PI) lo = mid; else hi = mid;
        }
        return 0.5 * (lo + hi);
    }
}
