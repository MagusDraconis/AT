namespace EmergentGravity;

/// <summary>Result of tracing one null geodesic with impact parameter b (in units of r_s).</summary>
public sealed record DeflectionResult(double B, double Alpha, double PhiTotal, double RMin, double Windings,
    bool Captured);

/// <summary>
/// Null ray tracing in the Gullstrand–Painlevé river metric
///   ds^2 = -dt^2 + (dr + v(r) dt)^2 + r^2 dphi^2,   v(r) = sqrt(r_s/r)   (r_s = c = 1).
///
/// The GP null Hamiltonian gives the orbit equation
///   u'' + u = (3/2) r_s u^2,      u = 1/r,   u' = du/dphi,
/// which is integrated with RK4 in phi. No force law appears: only the metric (the flow speed) enters.
/// </summary>
public static class RayTracing
{
    /// <summary>Critical impact parameter b_c = 3 sqrt(3)/2 r_s (from max of u^2 (1 - r_s u) at u = 2/(3 r_s)).</summary>
    public static double CriticalB => 1.5 * Math.Sqrt(3.0);

    /// <summary>Photon sphere r = 3M = 1.5 r_s.</summary>
    public static double PhotonSphereRadius => 1.5;

    private static double F(double u) => -u + 1.5 * u * u;   // u'' with r_s = 1

    /// <summary>
    /// Integrate the orbit from u = 0, u' = 1/b at phi = 0 until the ray crosses u = 0 again (escape) or
    /// crosses u = 2/3 upward (capture, since u^2(1-u) has its maximum 4/27 = 1/b_c^2 there).
    /// </summary>
    public static DeflectionResult Deflect(double b, double h = 1e-3, int maxSteps = 20_000_000)
    {
        if (b <= CriticalB) return new DeflectionResult(b, double.NaN, double.NaN, 1.5, double.NaN, true);

        double u = 0.0, w = 1.0 / b, phi = 0.0;
        double uMax = 0.0;

        for (int i = 0; i < maxSteps; i++)
        {
            double k1u = w, k1w = F(u);
            double k2u = w + 0.5 * h * k1w, k2w = F(u + 0.5 * h * k1u);
            double k3u = w + 0.5 * h * k2w, k3w = F(u + 0.5 * h * k2u);
            double k4u = w + h * k3w, k4w = F(u + h * k3u);
            double un = u + h / 6.0 * (k1u + 2 * k2u + 2 * k3u + k4u);
            double wn = w + h / 6.0 * (k1w + 2 * k2w + 2 * k3w + k4w);
            if (un > uMax) uMax = un;

            if (i > 2 && un <= 0.0 && wn < 0.0)
            {
                // linear interpolation of the second zero crossing
                double frac = u / (u - un);
                double phiEnd = phi + frac * h;
                double alpha = phiEnd - Math.PI;
                return new DeflectionResult(b, alpha, phiEnd, 1.0 / uMax, phiEnd / (2.0 * Math.PI), false);
            }
            if (un >= 2.0 / 3.0 && wn > 0.0)
                return new DeflectionResult(b, double.NaN, phi + h, 1.5, double.NaN, true);

            u = un; w = wn; phi += h;
        }
        return new DeflectionResult(b, double.NaN, phi, 1.0 / uMax, phi / (2.0 * Math.PI), true);
    }

    /// <summary>
    /// The turning radius r_min for an escaping ray: the smaller root in (0, 2/3] of u^2 (1 - u) = 1/b^2.
    /// At b = b_c the root is u = 2/3, i.e. r_min = 1.5 r_s: the photon sphere.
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

    /// <summary>Impact parameter for which the deflection is exactly pi (the 180-degree retro-lensing ray).</summary>
    public static double RetroLensingB()
    {
        double lo = CriticalB + 1e-3, hi = 4.0;   // alpha(lo) > pi > alpha(hi)
        for (int i = 0; i < 60; i++)
        {
            double mid = 0.5 * (lo + hi);
            var r = Deflect(mid);
            if (r.Alpha > Math.PI) lo = mid; else hi = mid;
        }
        return 0.5 * (lo + hi);
    }

    /// <summary>Second-order weak-field Schwarzschild deflection: 2 r_s/b + (15 pi/16) (r_s/b)^2.</summary>
    public static double WeakFieldAlpha(double b) => 2.0 / b + 15.0 * Math.PI / (16.0 * b * b);

    /// <summary>Newtonian (Soldner, 1801) corpuscle deflection with speed c: r_s / b.</summary>
    public static double SoldnerAlpha(double b) => 1.0 / b;
}
