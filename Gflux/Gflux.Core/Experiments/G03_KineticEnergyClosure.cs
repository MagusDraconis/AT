using Gflux.Core.Benchmarks;
using Gflux.Core.Discrete;

namespace Gflux.Core.Experiments;

/// <summary>One boundary-condition study row: the outer boundary carries a non-zero flow v_inf^2 = c0.</summary>
public sealed record G03BoundaryRow(double VInfSquared, bool HasHorizon, double HorizonRadius, double PhotonSphere,
    double CriticalB, double DeflectionAt100, double BackgroundSweep, double DeflectionRelative);

public sealed class G03Result
{
    public FibonacciShellGraph Graph = null!;
    public PoissonSolution Solution = null!;

    public double[] R = Array.Empty<double>();
    public double[] Phi = Array.Empty<double>();
    public double[] TwoPhi = Array.Empty<double>();
    /// <summary>The dynamically integrated flow-speed-squared table W = v^2 (never built from sqrt(2 Phi)).</summary>
    public double[] W = Array.Empty<double>();

    public int IntegrationSteps;
    /// <summary>max |W/(2 Phi) - 1| over the grid radii in [1.5, 300].</summary>
    public double MaxRatioDeviation;
    public double RatioAt10, RatioAt100;

    public double MExponentDynamic;    // v^2 = W(r) slope over [10, 300]
    public double MExponentPotential;  // 2 Phi(r) slope over [10, 300]

    public double PhotonSphere, CriticalB;
    public double DeflectionAt100, DeflectionGrAt100, DeflectionRelError, LeadingCoefficient;
    public double GrPhotonSphere = 1.5;
    public double GrCriticalB => 1.5 * Math.Sqrt(3.0);

    public G03BoundaryRow[] Boundary = Array.Empty<G03BoundaryRow>();
}

/// <summary>
/// G03_KineticEnergyClosure.
///
/// G01 turned the solved potential into a flow speed by the identification v^2 = 2 Phi. Here the flow is
/// instead integrated dynamically from the local gradient of the solved potential (G01):
///     dW/dr = 2 dPhi/dr ,      W = v^2 ,      boundary condition  W(r_max) = v_inf^2 (v -> 0 at infinity),
/// which is the energy integral of the local Euler/Newton equation  v dv/dr = dPhi/dr  (the acceleration
/// of the flow equals the gradient of the potential). The integration runs inward from the outer boundary
/// node using ONLY the tabulated potential Phi and its interpolation derivative (LogGridCubic); no
/// Math.Sqrt(2 Phi) appears in the solver. The result W(r) is then compared with 2 Phi(r), fitted for its
/// m-exponent and used in the GP null-orbit tracer to obtain the light deflection coefficient.
///
/// The boundary-condition study integrates the same ODE with W(r_max) = c0 != 0 and shows that the closure
/// 1/2 v^2 = Phi is equivalent to the choice c0 = 0 (v -> 0 at infinity).
/// </summary>
public static class G03_KineticEnergyClosure
{
    public static G03Result Run(int shells = 1400, double ds = 0.01, double r0 = 1.0)
    {
        var graph = FibonacciShellGraph.Build(shells, ds, r0);
        var sol = DiscretePoisson.SolveFibonacciShells(graph, G01_DiscreteLaplacianClosure.SourceCharge);
        var W = IntegrateFlow(sol, graph, 0.0);

        var result = new G03Result { Graph = graph, Solution = sol, W = W, IntegrationSteps = graph.Shells };
        int K = graph.Shells;
        result.R = (double[])graph.R.Clone();
        result.Phi = (double[])sol.Phi.Clone();
        result.TwoPhi = (double[])sol.V2.Clone();

        // ---- ratio W / (2 Phi) ----
        double maxDev = 0.0;
        var rsForFit = new List<double>();
        var lw = new List<double>();
        var l2phi = new List<double>();
        for (int k = 0; k <= K; k++)
        {
            double r = graph.R[k];
            if (r >= 1.5 && r <= 300.0 && Math.Abs(sol.V2[k]) > 1e-12)
                maxDev = Math.Max(maxDev, Math.Abs(W[k] / sol.V2[k] - 1.0));
            if (r >= 10.0 && r <= 300.0)
            {
                rsForFit.Add(r);
                lw.Add(W[k]);
                l2phi.Add(sol.V2[k]);
            }
        }
        result.MaxRatioDeviation = maxDev;
        result.RatioAt10 = WAt(sol, graph, W, 10.0) / (2.0 * sol.PhiAt(10.0));
        result.RatioAt100 = WAt(sol, graph, W, 100.0) / (2.0 * sol.PhiAt(100.0));
        result.MExponentDynamic = -Slope(rsForFit, lw);
        result.MExponentPotential = -Slope(rsForFit, l2phi);

        // ---- optics from the dynamically integrated flow ----
        double r0g = graph.R0, dsg = graph.Ds;
        (double V2, double DV2) FlowFromW(double r)
        {
            var e = LogGridCubic.Evaluate(W, r0g, dsg, r);
            return (e.Value, e.DValueDr);
        }
        (result.PhotonSphere, result.CriticalB) =
            G01_DiscreteLaplacianClosure.PhotonSphereAndCriticalB(r => LogGridCubic.Evaluate(W, r0g, dsg, r).Value);

        var ray = G01_DiscreteLaplacianClosure.DeflectFlow(FlowFromW, 100.0);
        result.DeflectionAt100 = ray.Alpha;
        var gr = Deflection.Deflect(100.0);
        result.DeflectionGrAt100 = gr.Alpha;
        result.DeflectionRelError = Math.Abs(ray.Alpha - gr.Alpha) / gr.Alpha;
        result.LeadingCoefficient = (ray.Alpha - 15.0 * Math.PI / (16.0 * 100.0 * 100.0)) * 100.0;

        // ---- boundary-condition study: W(r_max) = c0 != 0 ----
        var rows = new List<G03BoundaryRow>();
        foreach (double c0 in new[] { 0.0, 0.01, 0.05 })
        {
            var Wc = c0 == 0.0 ? W : IntegrateFlow(sol, graph, c0);
            (double V2, double DV2) FlowC(double r)
            {
                var e = LogGridCubic.Evaluate(Wc, r0g, dsg, r);
                return (e.Value, e.DValueDr);
            }
            double V2AtC(double r) => LogGridCubic.Evaluate(Wc, r0g, dsg, r).Value;

            bool hasHorizon = V2AtC(graph.R0) >= 1.0;
            double horizon = double.NaN;
            if (hasHorizon)
            {
                double lo = graph.R0, hi = graph.R[K];
                for (int i = 0; i < 200; i++)
                {
                    double mid = 0.5 * (lo + hi);
                    if (V2AtC(mid) >= 1.0) lo = mid; else hi = mid;
                }
                horizon = 0.5 * (lo + hi);
            }

            var (rPh, bC) = G01_DiscreteLaplacianClosure.PhotonSphereAndCriticalB(V2AtC);
            var rayC = G01_DiscreteLaplacianClosure.DeflectFlow(FlowC, 100.0);
            double sweep = Math.PI / Math.Sqrt(1.0 - c0);        // background (mass-free) sweep: a cone
            double phiEnd = rayC.Alpha + Math.PI;
            rows.Add(new G03BoundaryRow(c0, hasHorizon, horizon, rPh, bC, rayC.Alpha, sweep, phiEnd - sweep));
        }
        result.Boundary = rows.ToArray();
        return result;
    }

    /// <summary>
    /// Integrate  dW/dr = 2 dPhi/dr  (W = v^2) inward from the outermost node, where W = vInfSquared.
    /// The integrand 2 r dPhi/dr is taken from the tabulated solved potential only (LogGridCubic derivative);
    /// RK4 in t = ln(r / r0) with the grid spacing ds as step.
    /// </summary>
    public static double[] IntegrateFlow(PoissonSolution sol, FibonacciShellGraph graph, double vInfSquared)
    {
        int K = graph.Shells;
        double r0 = graph.R0, ds = graph.Ds;
        var w = new double[K + 1];
        w[K] = vInfSquared;

        double Force(double t)
        {
            double r = r0 * Math.Exp(t);
            double dphi = LogGridCubic.Evaluate(sol.Phi, r0, ds, r).DValueDr;
            return 2.0 * r * dphi;                     // dW/dt = 2 r dPhi/dr
        }

        for (int k = K - 1; k >= 0; k--)
        {
            double tHi = Math.Log(graph.R[k + 1] / r0);
            double h = -ds;
            double k1 = Force(tHi);
            double k2 = Force(tHi + 0.5 * h);
            double k4 = Force(tHi + h);
            w[k] = w[k + 1] + h / 6.0 * (k1 + 4.0 * k2 + k4);
        }
        return w;
    }

    private static double WAt(PoissonSolution sol, FibonacciShellGraph graph, double[] w, double r)
        => LogGridCubic.Evaluate(w, graph.R0, graph.Ds, r).Value;

    private static double Slope(IReadOnlyList<double> x, IReadOnlyList<double> y)
    {
        int n = x.Count;
        double sx = 0, sy = 0, sxy = 0, sxx = 0;
        for (int i = 0; i < n; i++)
        {
            double lx = Math.Log(x[i]), ly = Math.Log(y[i]);
            sx += lx; sy += ly; sxy += lx * ly; sxx += lx * lx;
        }
        double mx = sx / n, my = sy / n;
        return (sxy - n * mx * my) / (sxx - n * mx * mx);
    }
}
