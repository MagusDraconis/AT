namespace Gflux.Core.Discrete;

/// <summary>
/// 4-point Lagrange interpolation on the geometric grid r_k = r0 * exp(k * ds), in the variable
/// t = ln(r / r0) / ds. Returns the value and its derivative d(value)/dr.
/// </summary>
public static class LogGridCubic
{
    private static readonly double[] Nodes = { -1.0, 0.0, 1.0, 2.0 };

    public static (double Value, double DValueDr) Evaluate(double[] values, double r0, double ds, double r)
    {
        int kMax = values.Length - 1;
        if (r <= r0) return (values[0], 0.0);
        double s = Math.Log(r / r0) / ds;
        if (s >= kMax) return (values[kMax], 0.0);

        int k = (int)Math.Floor(s);
        if (k < 1) k = 1;
        if (k > kMax - 2) k = kMax - 2;
        double t = s - k;

        double value = 0.0, dvdt = 0.0;
        for (int j = 0; j < 4; j++)
        {
            double num = 1.0, den = 1.0;
            for (int m = 0; m < 4; m++)
            {
                if (m == j) continue;
                num *= (t - Nodes[m]);
                den *= (Nodes[j] - Nodes[m]);
            }
            double y = values[k + j - 1];
            value += y * num / den;

            // derivative of the Lagrange basis: (sum_m prod_{q != j, m} (t - t_q)) / den
            double sSum = 0.0;
            for (int m = 0; m < 4; m++)
            {
                if (m == j) continue;
                double prod = 1.0;
                for (int q = 0; q < 4; q++)
                    if (q != j && q != m) prod *= (t - Nodes[q]);
                sSum += prod;
            }
            dvdt += y * sSum / den;
        }
        return (value, dvdt / (ds * r));
    }
}
