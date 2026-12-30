namespace Gflux.Core.Integrators;

/// <summary>
/// Classical fourth-order Runge–Kutta stepper for a first-order 2-vector system
///     du/dphi = w,   dw/dphi = F(u, w),
/// plus an adaptive step controlled by step doubling (Richardson error estimate).
/// </summary>
public static class Rk4
{
    public delegate (double U, double W) Field(double u, double w);

    /// <summary>One classical RK4 step of size h.</summary>
    public static (double U, double W) Step(Field f, double u, double w, double h)
    {
        var (k1u, k1w) = f(u, w);
        var (k2u, k2w) = f(u + 0.5 * h * k1u, w + 0.5 * h * k1w);
        var (k3u, k3w) = f(u + 0.5 * h * k2u, w + 0.5 * h * k2w);
        var (k4u, k4w) = f(u + h * k3u, w + h * k3w);
        return (u + h / 6.0 * (k1u + 2.0 * k2u + 2.0 * k3u + k4u),
                w + h / 6.0 * (k1w + 2.0 * k2w + 2.0 * k3w + k4w));
    }

    /// <summary>
    /// One adaptive RK4 step (step doubling). The error of the full step is (two half-steps - one full step)/15.
    /// If the error exceeds the tolerance the step is rejected and a smaller h is proposed.
    /// </summary>
    public static (double U, double W, double HNext, bool Accepted) AdaptiveStep(Field f, double u, double w,
        double h, double tolerance)
    {
        var big = Step(f, u, w, h);
        var half = Step(f, u, w, 0.5 * h);
        var two = Step(f, half.U, half.W, 0.5 * h);
        double err = Math.Max(Math.Abs(two.U - big.U), Math.Abs(two.W - big.W)) / 15.0;

        if (err <= tolerance || h <= 1e-10)
        {
            double factor = err > 1e-300 ? 0.9 * Math.Pow(tolerance / err, 0.2) : 4.0;
            double hNext = Math.Clamp(h * Math.Clamp(factor, 0.5, 4.0), 1e-9, 0.05);
            return (two.U, two.W, hNext, true);
        }
        double shrink = 0.9 * Math.Pow(tolerance / err, 0.25);
        return (u, w, Math.Max(1e-9, h * Math.Clamp(shrink, 0.1, 0.5)), false);
    }
}
