namespace Gflux.Core.Integrators;

/// <summary>
/// Adaptive classical RK4 (step doubling, Richardson error estimate) for an n-component first-order system
/// y' = f(y). Companion to <see cref="Rk4"/> (which is specialised to the 2-component orbit system).
/// </summary>
public static class Rk4Vector
{
    public delegate void Field(double[] y, double[] dy);

    /// <summary>One classical RK4 step of size h.</summary>
    public static void Step(Field f, double[] y, double h, double[] yOut)
    {
        int n = y.Length;
        var k1 = new double[n];
        var k2 = new double[n];
        var k3 = new double[n];
        var k4 = new double[n];
        var yt = new double[n];
        f(y, k1);
        for (int i = 0; i < n; i++) yt[i] = y[i] + 0.5 * h * k1[i];
        f(yt, k2);
        for (int i = 0; i < n; i++) yt[i] = y[i] + 0.5 * h * k2[i];
        f(yt, k3);
        for (int i = 0; i < n; i++) yt[i] = y[i] + h * k3[i];
        f(yt, k4);
        for (int i = 0; i < n; i++) yOut[i] = y[i] + h / 6.0 * (k1[i] + 2.0 * k2[i] + 2.0 * k3[i] + k4[i]);
    }

    /// <summary>
    /// One adaptive step: if the step-doubling error is within <paramref name="tol"/> the state y is updated
    /// in place and true is returned; otherwise y is left untouched and a smaller hNext is proposed.
    /// </summary>
    public static bool AdaptiveStep(Field f, double[] y, double h, double tol, out double hNext, double hMax = 50.0)
    {
        int n = y.Length;
        var big = new double[n];
        var yh = new double[n];
        var two = new double[n];
        Step(f, y, h, big);
        Step(f, y, 0.5 * h, yh);
        Step(f, yh, 0.5 * h, two);
        double err = 0.0;
        for (int i = 0; i < n; i++) err = Math.Max(err, Math.Abs(two[i] - big[i]));
        err /= 15.0;

        if (err <= tol || h <= 1e-10)
        {
            Array.Copy(two, y, n);
            double factor = err > 1e-300 ? 0.9 * Math.Pow(tol / err, 0.2) : 4.0;
            hNext = Math.Clamp(h * Math.Clamp(factor, 0.5, 4.0), 1e-9, hMax);
            return true;
        }
        double shrink = 0.9 * Math.Pow(tol / err, 0.25);
        hNext = Math.Max(1e-9, h * Math.Clamp(shrink, 0.1, 0.5));
        return false;
    }
}
