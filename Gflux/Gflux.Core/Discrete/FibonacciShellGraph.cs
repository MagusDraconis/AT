namespace Gflux.Core.Discrete;

/// <summary>
/// The isotropic Fibonacci-shell spherical graph (radially graded).
///
/// Shells k = 0..K sit at radii r_k = r0 * exp(k * ds); the local radial step is h_k = r_{k+1} - r_k.
/// Each shell carries N_k = round(4 pi r_k^2 / h_k^2) Fibonacci points (one point per cell of area h_k^2);
/// the interface between shells k and k+1 carries N_{k+1/2} = round(4 pi r_{k+1/2}^2 / h_k^2) points.
/// Because the sampling is isotropic (Fibonacci sphere), the shell graph is the rotational quotient of the
/// point graph: the weighted graph Laplacian of the shell graph uses edge conductances
///     c_{k+1/2} = N_{k+1/2} * h_k,
/// which in the continuum is  c_{k+1/2} (Phi_k - Phi_{k+1}) = 4 pi r^2 (Phi_k - Phi_{k+1}) / h : the physical flux.
/// </summary>
public sealed class FibonacciShellGraph
{
    /// <summary>Number of shell edges K (the graph has K + 1 nodes, indices 0..K).</summary>
    public int Shells { get; }
    public double Ds { get; }
    public double R0 { get; }

    /// <summary>Shell radii r_k, k = 0..K.</summary>
    public double[] R { get; }
    /// <summary>Local radial step h_k = r_{k+1} - r_k, k = 0..K-1.</summary>
    public double[] H { get; }
    /// <summary>Fibonacci point count N_k on shell k, k = 0..K.</summary>
    public double[] NodeCount { get; }
    /// <summary>Interface counts N_{k+1/2}, k = 0..K-1.</summary>
    public double[] InterfaceCount { get; }
    /// <summary>Conductances c_{k+1/2} = N_{k+1/2} * h_k, k = 0..K-1.</summary>
    public double[] Conductance { get; }

    private FibonacciShellGraph(int shells, double ds, double r0, double[] r, double[] h,
        double[] nodeCount, double[] interfaceCount, double[] conductance)
    {
        Shells = shells; Ds = ds; R0 = r0; R = r; H = h;
        NodeCount = nodeCount; InterfaceCount = interfaceCount; Conductance = conductance;
    }

    /// <summary>Number of Fibonacci points on a sphere of radius <paramref name="radius"/> with cell size <paramref name="spacing"/>.</summary>
    public static int FibonacciSphereCount(double radius, double spacing)
    {
        double n = 4.0 * Math.PI * radius * radius / (spacing * spacing);
        return Math.Max(4, (int)Math.Round(n));
    }

    public static FibonacciShellGraph Build(int shells = 1400, double ds = 0.01, double r0 = 1.0)
    {
        var r = new double[shells + 1];
        for (int k = 0; k <= shells; k++) r[k] = r0 * Math.Exp(k * ds);

        var h = new double[shells];
        for (int k = 0; k < shells; k++) h[k] = r[k + 1] - r[k];

        var nodeCount = new double[shells + 1];
        for (int k = 0; k <= shells; k++)
        {
            double localStep = k < shells ? h[k] : h[shells - 1];
            nodeCount[k] = FibonacciSphereCount(r[k], localStep);
        }

        var interfaceCount = new double[shells];
        var conductance = new double[shells];
        for (int k = 0; k < shells; k++)
        {
            double rMid = 0.5 * (r[k] + r[k + 1]);
            interfaceCount[k] = FibonacciSphereCount(rMid, h[k]);
            conductance[k] = interfaceCount[k] * h[k];
        }
        return new FibonacciShellGraph(shells, ds, r0, r, h, nodeCount, interfaceCount, conductance);
    }
}
