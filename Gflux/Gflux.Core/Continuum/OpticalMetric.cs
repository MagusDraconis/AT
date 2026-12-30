namespace Gflux.Core.Continuum;

/// <summary>
/// Optical (Fermat / Randers) metric of the stationary Gullstrand–Painlevé river.
///
/// For ds^2 = -c^2 dt^2 + (dr + v(r) dt)^2 + r^2 dOmega^2 the light paths in the equatorial plane are geodesics
/// of the Riemannian optical metric (the Randers 1-form is closed because v = v(r)):
///     h_rr = 1 / (1 - v^2)^2,        h_phiphi = r^2 / (1 - v^2).          (c = 1)
///
/// Weak field: for a power-law flow v^2(r) = A r^{-m} the optical metric gives
///     alpha = A b^{-m} c(m),     c(m) = (1/2) [ m I1(m) + (m + 2) I2(m) ],
/// with  I1(m) = int du / (1 + u^2)^{(m+2)/2},  I2(m) = int u^2 du / (1 + u^2)^{(m+4)/2}.
/// Only m = 1 (v^2 = r_s / r, the GP river) gives the 1/b law with c(1) = 2 = 4GM/(c^2 b).
/// </summary>
public static class OpticalMetric
{
    public static double Hrr(double v2) => 1.0 / ((1.0 - v2) * (1.0 - v2));
    public static double Hphiphi(double r, double v2) => r * r / (1.0 - v2);

    /// <summary>Weak-field deflection coefficient c(m) of the flow family v^2 = A r^{-m}.</summary>
    public static double FlowPowerCoefficient(double m)
    {
        double i1 = TanIntegral((m + 2.0) / 2.0, 0);
        double i2 = TanIntegral((m + 4.0) / 2.0, 2);
        return 0.5 * (m * i1 + (m + 2.0) * i2);
    }

    private static double TanIntegral(double p, int q)
    {
        // u = tan t:  int u^q / (1 + u^2)^p du = int cos^{2p - 2 - q}(t) sin^q(t) dt
        int n = 100000;
        double s = 0.0;
        for (int i = 0; i <= n; i++)
        {
            double t = Math.PI * ((double)i / n - 0.5);
            double w = (i == 0 || i == n) ? 0.5 : 1.0;
            double c = Math.Abs(Math.Cos(t)), sn = Math.Abs(Math.Sin(t));
            s += w * Math.Pow(c, 2.0 * p - 2.0 - q) * Math.Pow(sn, q);
        }
        return s * Math.PI / n;
    }

    /// <summary>Weak-field deflection for the flow family: alpha = A b^{-m} c(m).</summary>
    public static double WeakFieldDeflection(double b, double m, double a = 1.0)
        => a * Math.Pow(b, -m) * FlowPowerCoefficient(m);

    /// <summary>Second-order Schwarzschild (GR) weak-field deflection: 2 r_s/b + (15 pi/16) (r_s/b)^2.</summary>
    public static double GRWeakFieldDeflection(double b) => 2.0 / b + 15.0 * Math.PI / (16.0 * b * b);

    /// <summary>Newtonian (Soldner) deflection with speed c: r_s / b.</summary>
    public static double SoldnerDeflection(double b) => 1.0 / b;
}
