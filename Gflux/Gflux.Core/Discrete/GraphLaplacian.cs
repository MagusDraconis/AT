namespace Gflux.Core.Discrete;

/// <summary>
/// A weighted graph Laplacian L, defined matrix-free:  (L x)_i = sum_j w_ij (x_i - x_j).
/// Edges are undirected and carry a conductance w.
/// </summary>
public sealed class WeightedGraph
{
    public int Nodes { get; }
    private readonly List<(int I, int J, double W)> _edges = new();

    public WeightedGraph(int nodes) => Nodes = nodes;

    public IReadOnlyList<(int I, int J, double W)> Edges => _edges;

    public void AddEdge(int i, int j, double w) => _edges.Add((i, j, w));

    /// <summary>y = L x (full node vector).</summary>
    public double[] Apply(double[] x)
    {
        var y = new double[Nodes];
        foreach (var (i, j, w) in _edges)
        {
            double d = w * (x[i] - x[j]);
            y[i] += d;
            y[j] -= d;
        }
        return y;
    }
}

/// <summary>Conjugate-gradient solver for symmetric positive-definite systems A x = b (matrix-free).</summary>
public static class ConjugateGradient
{
    public static (double[] X, int Iterations, double Residual) Solve(Func<double[], double[]> applyA,
        double[] b, double[] x0, double tolerance = 1e-12, int maxIterations = 200_000)
    {
        int n = b.Length;
        var x = (double[])x0.Clone();
        var r = new double[n];
        var ax = applyA(x);
        double bNorm = 0.0;
        for (int i = 0; i < n; i++) { r[i] = b[i] - ax[i]; bNorm += b[i] * b[i]; }
        bNorm = Math.Sqrt(bNorm);
        var p = (double[])r.Clone();
        double rsOld = r.Sum(v => v * v);
        int iter = 0;
        for (; iter < maxIterations; iter++)
        {
            var ap = applyA(p);
            double pAp = p.Zip(ap, (a, c) => a * c).Sum();
            if (pAp <= 0.0) break;
            double alpha = rsOld / pAp;
            for (int i = 0; i < n; i++) { x[i] += alpha * p[i]; r[i] -= alpha * ap[i]; }
            double rsNew = r.Sum(v => v * v);
            if (Math.Sqrt(rsNew) / Math.Max(bNorm, 1e-300) <= tolerance) { iter++; break; }
            double beta = rsNew / rsOld;
            for (int i = 0; i < n; i++) p[i] = r[i] + beta * p[i];
            rsOld = rsNew;
        }
        var finalAx = applyA(x);
        double res = 0.0, b2 = 0.0;
        for (int i = 0; i < n; i++) { double d = finalAx[i] - b[i]; res += d * d; b2 += b[i] * b[i]; }
        res = Math.Sqrt(res) / Math.Max(Math.Sqrt(b2), 1e-300);
        return (x, iter, res);
    }

    /// <summary>
    /// Jacobi-preconditioned conjugate gradient for SPD systems with a strongly varying diagonal
    /// (the graded shell graph has conductances spanning six decades). <paramref name="precondition"/>
    /// returns M^{-1} r for the diagonal preconditioner M = diag(A).
    /// </summary>
    public static (double[] X, int Iterations, double Residual) SolvePreconditioned(
        Func<double[], double[]> applyA, Func<double[], double[]> precondition,
        double[] b, double[] x0, double tolerance = 1e-12, int maxIterations = 200_000)
    {
        int n = b.Length;
        var x = (double[])x0.Clone();
        var ax = applyA(x);
        var r = new double[n];
        var z = new double[n];
        double bNorm = 0.0;
        for (int i = 0; i < n; i++) { r[i] = b[i] - ax[i]; bNorm += b[i] * b[i]; }
        bNorm = Math.Sqrt(bNorm);

        z = precondition(r);
        var p = (double[])z.Clone();
        double rzOld = 0.0;
        for (int i = 0; i < n; i++) rzOld += r[i] * z[i];

        int iter = 0;
        for (; iter < maxIterations; iter++)
        {
            var ap = applyA(p);
            double pAp = 0.0;
            for (int i = 0; i < n; i++) pAp += p[i] * ap[i];
            if (pAp <= 0.0) break;
            double alpha = rzOld / pAp;
            double rNorm = 0.0;
            for (int i = 0; i < n; i++) { x[i] += alpha * p[i]; r[i] -= alpha * ap[i]; rNorm += r[i] * r[i]; }
            if (Math.Sqrt(rNorm) / Math.Max(bNorm, 1e-300) <= tolerance) { iter++; break; }
            z = precondition(r);
            double rzNew = 0.0;
            for (int i = 0; i < n; i++) rzNew += r[i] * z[i];
            double beta = rzNew / rzOld;
            for (int i = 0; i < n; i++) p[i] = z[i] + beta * p[i];
            rzOld = rzNew;
        }
        var finalAx = applyA(x);
        double res = 0.0, b2 = 0.0;
        for (int i = 0; i < n; i++) { double d = finalAx[i] - b[i]; res += d * d; b2 += b[i] * b[i]; }
        res = Math.Sqrt(res) / Math.Max(Math.Sqrt(b2), 1e-300);
        return (x, iter, res);
    }
}
