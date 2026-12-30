namespace Gflux.Core.Discrete;

/// <summary>The solved potential on the Fibonacci shell graph.</summary>
public sealed class PoissonSolution
{
    public FibonacciShellGraph Graph = null!;
    public double[] Phi = Array.Empty<double>();     // potential per shell node (last node = 0, Dirichlet)
    public double[] V2 = Array.Empty<double>();      // 2 Phi  (the flow speed squared, v^2 = 2 Phi)
    public double SourceCharge;
    public int Iterations;
    public double Residual;

    public double PhiAt(double r) => LogGridCubic.Evaluate(Phi, Graph.R0, Graph.Ds, r).Value;

    /// <summary>v^2(r) = 2 Phi(r) and its radial derivative dv^2/dr, interpolated from the solved table.</summary>
    public (double V2, double DV2Dr) V2AndDerivative(double r)
        => LogGridCubic.Evaluate(V2, Graph.R0, Graph.Ds, r);
}

/// <summary>
/// G01: the discrete Poisson equation  Delta Phi = -rho  on the isotropic Fibonacci-shell graph,
/// replacing the hard-coded radial sum Phi(R) = sum_{R' >= R} 1/R'^2 of the prototype.
///
/// Graph Laplacian:  (L Phi)_k = c_{k-1/2} (Phi_k - Phi_{k-1}) + c_{k+1/2} (Phi_k - Phi_{k+1}),
/// with the Fibonacci conductances c_{k+1/2} = N_{k+1/2} h_k (see FibonacciShellGraph).
///
/// The source is one charge Q on the innermost shell (node 0): (L Phi)_0 = Q; every other interior node has
/// no charge: (L Phi)_k = 0 (the flux is conserved across each shell); the outermost node is grounded:
/// Phi_K = 0 (Dirichlet). The linear system is symmetric positive definite and is solved by conjugate gradient.
/// </summary>
public static class DiscretePoisson
{
    /// <summary>Point charge <paramref name="sourceCharge"/> on the innermost shell (G01).</summary>
    public static PoissonSolution SolveFibonacciShells(FibonacciShellGraph g, double sourceCharge,
        double tolerance = 1e-13, int maxIterations = 200_000)
        => SolveFibonacciShells(g, new[] { sourceCharge }, tolerance, maxIterations);

    /// <summary>
    /// General source: <paramref name="source"/>[k] is the charge on shell k (b_k = 4 pi * mass in shell k).
    /// Zero source on the outer nodes; node K is grounded.
    /// </summary>
    public static PoissonSolution SolveFibonacciShells(FibonacciShellGraph g, double[] source,
        double tolerance = 1e-13, int maxIterations = 200_000)
    {
        int K = g.Shells;                 // nodes 0..K; node K is Dirichlet (Phi = 0)
        int free = K;                     // unknowns 0..K-1

        var graph = new WeightedGraph(K + 1);
        for (int k = 0; k < K; k++) graph.AddEdge(k, k + 1, g.Conductance[k]);

        double[] ApplyFree(double[] x)
        {
            var full = new double[K + 1];
            Array.Copy(x, full, free);
            // full[K] = 0 (Dirichlet)
            var y = graph.Apply(full);
            var yf = new double[free];
            Array.Copy(y, yf, free);
            return yf;
        }

        var b = new double[free];
        double total = 0.0;
        for (int k = 0; k < free; k++) { b[k] = k < source.Length ? source[k] : 0.0; total += b[k]; }
        var x0 = new double[free];
        // start from the linear (harmonic) initial guess 1/r, which is exact in the continuum
        for (int k = 0; k < free; k++) x0[k] = total / (4.0 * Math.PI * g.R[k]) - total / (4.0 * Math.PI * g.R[K]);

        // Jacobi preconditioner: the diagonal of the free block (the conductances span ~6 decades)
        var diag = new double[free];
        for (int k = 0; k < free; k++)
            diag[k] = (k > 0 ? g.Conductance[k - 1] : 0.0) + g.Conductance[k];
        double[] Precondition(double[] r)
        {
            var z = new double[free];
            for (int k = 0; k < free; k++) z[k] = r[k] / diag[k];
            return z;
        }

        var (x, iterations, residual) = ConjugateGradient.SolvePreconditioned(ApplyFree, Precondition, b, x0, tolerance, maxIterations);

        var phi = new double[K + 1];
        Array.Copy(x, phi, free);
        phi[K] = 0.0;
        var v2 = new double[K + 1];
        for (int k = 0; k <= K; k++) v2[k] = 2.0 * phi[k];

        return new PoissonSolution
        {
            Graph = g, Phi = phi, V2 = v2, SourceCharge = total,
            Iterations = iterations, Residual = residual,
        };
    }
}
