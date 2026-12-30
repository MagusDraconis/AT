using Gflux.Core.Continuum;

namespace Gflux.Core.Benchmarks;

/// <summary>Weak-field deflection coefficient of the flow family v^2 = A r^{-m} (A = r_s when m = 1).</summary>
public static class FlowExponent
{
    /// <summary>The coefficient c(m) such that alpha = A b^{-m} c(m). c(1) = 2 exactly.</summary>
    public static double Coefficient(double m) => OpticalMetric.FlowPowerCoefficient(m);

    public static (double M, double Coefficient)[] Sweep()
        => new[] { 0.5, 1.0, 1.5, 2.0, 3.0 }.Select(m => (m, Coefficient(m))).ToArray();

    /// <summary>Deflection scaling for the family at fixed A = 1: alpha = b^{-m} c(m).</summary>
    public static double Deflection(double b, double m) => OpticalMetric.WeakFieldDeflection(b, m);
}
