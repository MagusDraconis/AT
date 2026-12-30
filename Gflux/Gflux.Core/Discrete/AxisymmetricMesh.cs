namespace Gflux.Core.Discrete;

/// <summary>The solved axisymmetric potential on the (R, z) finite-volume mesh.</summary>
public sealed class AxisymmetricSolution
{
    public AxisymmetricMesh Mesh = null!;
    public double[] Phi = Array.Empty<double>();
    public int Iterations;
    public double Residual;

    public double At(int i, int j) => Phi[i * Mesh.NZ + j];

    /// <summary>Value and z-derivative of the axial potential (first radial column), 4-point Lagrange.</summary>
    public (double Value, double DValueDz) AxisAt(double z)
        => LagrangeUniform.Interpolate(AxisColumn(), Mesh.Z[0], Mesh.H, z);

    /// <summary>The first radial column Phi(0, z) (radial coordinate R_1 = h/2, the closest column to the axis).</summary>
    public double[] AxisColumn()
    {
        var col = new double[Mesh.NZ];
        for (int j = 0; j < Mesh.NZ; j++) col[j] = Phi[j];
        return col;
    }
}

/// <summary>4-point Lagrange interpolation and derivative of a uniformly sampled function.</summary>
public static class LagrangeUniform
{
    private static readonly double[] Nodes = { -1.0, 0.0, 1.0, 2.0 };

    public static (double Value, double DValue) Interpolate(double[] y, double start, double step, double x)
    {
        int n = y.Length;
        int k = (int)Math.Floor((x - start) / step);
        if (k < 1) k = 1;
        if (k > n - 3) k = n - 3;
        double t = (x - start) / step - k;          // in [0, 1) relative to node k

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
            double yy = y[k + j - 1];
            value += yy * num / den;

            double sSum = 0.0;
            for (int m = 0; m < 4; m++)
            {
                if (m == j) continue;
                double prod = 1.0;
                for (int q = 0; q < 4; q++)
                    if (q != j && q != m) prod *= (t - Nodes[q]);
                sSum += prod;
            }
            dvdt += yy * sSum / den;
        }
        return (value, dvdt / step);
    }
}

/// <summary>
/// Axisymmetric finite-volume mesh in (R, z) — the two-centre geometry for G02.
///
/// Cells are centred at R_i = (i + 1/2) h, z_j = zMin + (j + 1/2) h. The flux-form graph Laplacian
/// (per 2 pi of azimuth) of a cell is  (L Phi)_ij = sum_faces w (Phi_ij - Phi_face)  with
///     radial face (i + 1/2):  w = R_{i+1/2} h / h = (i + 1) h,
///     z      face (j + 1/2):  w = R_i h / h         = R_i,
/// which is the WeightedGraph of the cell adjacency with those conductances. The axis face R = 0 has
/// zero area and carries no edge.
///
/// Poisson equation (G = c = 1, sign convention Phi = + G M / r):
///     (L Phi)_ij = 4 pi sigma_ij R_i h^2  =:  b_ij,      b = 2 M for a point mass M in one cell.
/// The outer ring of cells (i = NR - 1) and the two z-end rings (j = 0, j = NZ - 1) are Dirichlet nodes.
/// </summary>
public sealed class AxisymmetricMesh
{
    public int NR { get; }
    public int NZ { get; }
    public double H { get; }
    /// <summary>Cell-centre radii R_i = (i + 1/2) h.</summary>
    public double[] R { get; }
    /// <summary>Cell-centre heights z_j = zMin + (j + 1/2) h.</summary>
    public double[] Z { get; }
    public WeightedGraph Graph { get; }
    public int[] FreeNodes { get; }
    public int[] BoundaryNodes { get; }
    public int NodeCount => NR * NZ;
    public double RMax => NR * H;
    public double ZMin => Z[0] - 0.5 * H;
    public double ZMax => Z[NZ - 1] + 0.5 * H;

    private AxisymmetricMesh(int nr, int nz, double h, double[] r, double[] z, WeightedGraph graph,
        int[] freeNodes, int[] boundaryNodes)
    {
        NR = nr; NZ = nz; H = h; R = r; Z = z; Graph = graph;
        FreeNodes = freeNodes; BoundaryNodes = boundaryNodes;
    }

    public int Index(int i, int j) => i * NZ + j;

    /// <summary>
    /// Return the cell-centre z-grid start nearest to <paramref name="approxZMin"/> such that
    /// <paramref name="z0"/> lies exactly on a cell centre (sources are placed on cell centres).
    /// </summary>
    public static double AlignZMin(double h, double z0, double approxZMin)
    {
        int j0 = (int)Math.Round((z0 - approxZMin) / h - 0.5);
        return z0 - (j0 + 0.5) * h;
    }

    public static AxisymmetricMesh Build(double h, double rMax, double zMin, double zMax)
    {
        int nr = (int)Math.Round(rMax / h);
        int nz = (int)Math.Round((zMax - zMin) / h);
        var r = new double[nr];
        for (int i = 0; i < nr; i++) r[i] = (i + 0.5) * h;
        var z = new double[nz];
        for (int j = 0; j < nz; j++) z[j] = zMin + (j + 0.5) * h;

        var graph = new WeightedGraph(nr * nz);
        int Idx(int i, int j) => i * nz + j;
        for (int i = 0; i < nr - 1; i++)
        {
            double w = (i + 1) * h;
            for (int j = 0; j < nz; j++) graph.AddEdge(Idx(i, j), Idx(i + 1, j), w);
        }
        for (int i = 0; i < nr; i++)
        {
            double w = r[i];
            for (int j = 0; j < nz - 1; j++) graph.AddEdge(Idx(i, j), Idx(i, j + 1), w);
        }

        var free = new List<int>();
        var bnd = new List<int>();
        for (int i = 0; i < nr; i++)
            for (int j = 0; j < nz; j++)
            {
                bool isBnd = i == nr - 1 || j == 0 || j == nz - 1;
                if (isBnd) bnd.Add(Idx(i, j)); else free.Add(Idx(i, j));
            }

        return new AxisymmetricMesh(nr, nz, h, r, z, graph, free.ToArray(), bnd.ToArray());
    }

    /// <summary>Solve the discrete Poisson equation with Dirichlet values on the outer ring of cells.</summary>
    public AxisymmetricSolution Solve(double[] source, double[] boundaryPhi, double tolerance = 1e-11,
        int maxIterations = 100_000)
    {
        int n = NodeCount;
        var free = FreeNodes;
        var bnd = BoundaryNodes;
        int nf = free.Length;

        var full = new double[n];
        var yf = new double[nf];
        double[] ApplyFree(double[] x)
        {
            Array.Clear(full, 0, n);
            for (int k = 0; k < nf; k++) full[free[k]] = x[k];
            var y = Graph.Apply(full);
            for (int k = 0; k < nf; k++) yf[k] = y[free[k]];
            return yf;
        }

        var bfull = new double[n];
        for (int k = 0; k < bnd.Length; k++) bfull[bnd[k]] = boundaryPhi[bnd[k]];
        var lb = Graph.Apply(bfull);
        var b = new double[nf];
        for (int k = 0; k < nf; k++) b[k] = source[free[k]] - lb[free[k]];

        var diag = new double[n];
        foreach (var (i, j, w) in Graph.Edges) { diag[i] += w; diag[j] += w; }
        var dinv = new double[nf];
        for (int k = 0; k < nf; k++) dinv[k] = 1.0 / diag[free[k]];
        double[] Precondition(double[] rr)
        {
            var zz = new double[nf];
            for (int k = 0; k < nf; k++) zz[k] = rr[k] * dinv[k];
            return zz;
        }

        var x0 = new double[nf];
        var (x, iters, res) = ConjugateGradient.SolvePreconditioned(ApplyFree, Precondition, b, x0, tolerance, maxIterations);

        var phi = new double[n];
        for (int k = 0; k < nf; k++) phi[free[k]] = x[k];
        for (int k = 0; k < bnd.Length; k++) phi[bnd[k]] = boundaryPhi[bnd[k]];
        return new AxisymmetricSolution { Mesh = this, Phi = phi, Iterations = iters, Residual = res };
    }

    /// <summary>Cell index (i, j) whose centre is nearest to the axis point (R = 0, z).</summary>
    public int AxisCell(double z)
    {
        int j = (int)Math.Round((z - ZMin) / H - 0.5);
        return Index(0, j);
    }

    /// <summary>Analytic two-point far field  sum_m M_m / sqrt(R^2 + (z - z_m)^2) used as Dirichlet data.</summary>
    public double[] AnalyticBoundary((double Z, double Mass)[] sources, double[]? masses = null)
    {
        var phi = new double[NodeCount];
        foreach (int idx in BoundaryNodes)
        {
            int i = idx / NZ, j = idx % NZ;
            double s = 0.0;
            for (int m = 0; m < sources.Length; m++)
            {
                double mass = masses is null ? sources[m].Mass : masses[m];
                double dz = Z[j] - sources[m].Z;
                s += mass / Math.Sqrt(R[i] * R[i] + dz * dz);
            }
            phi[idx] = s;
        }
        return phi;
    }
}
