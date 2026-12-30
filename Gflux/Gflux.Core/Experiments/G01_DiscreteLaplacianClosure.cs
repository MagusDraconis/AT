using Gflux.Core.Benchmarks;
using Gflux.Core.Continuum;
using Gflux.Core.Discrete;
using Gflux.Core.Integrators;

namespace Gflux.Core.Experiments;

/// <summary>One deflection comparison row of G01: solved discrete potential against exact Schwarzschild.</summary>
public sealed record G01DeflectionRow(double B, double AlphaSolved, double AlphaGr, double RelativeError,
    double AlphaTimesB, double GrWeakField);

/// <summary>The G01 milestone result: every number is measured from the solved discrete potential.</summary>
public sealed class G01Result
{
    public FibonacciShellGraph Graph = null!;
    public PoissonSolution Solution = null!;

    /// <summary>max |Phi(r)*r - 0.5| / 0.5 over the grid radii in [1.2, 300].</summary>
    public double MaxRelDeviationPhiTimesR;
    /// <summary>log-log slope of Phi(r) vs r over [10, 300] (expect -1).</summary>
    public double PotentialSlope;
    /// <summary>m in v^2 = A r^{-m} with v^2 = 2 Phi, over [10, 300] (expect 1).</summary>
    public double MExponent;

    /// <summary>Photon-sphere radius from the maximum of u^2 (1 - v^2(1/u)).</summary>
    public double PhotonSphereRadius;
    /// <summary>Critical impact parameter b_c = 1 / sqrt(max).</summary>
    public double CriticalB;
    public double PhotonSphereGr = 1.5;
    public double CriticalBGr => 1.5 * Math.Sqrt(3.0);

    public G01DeflectionRow[] DeflectionRows = Array.Empty<G01DeflectionRow>();

    /// <summary>The leading weak-field coefficient (alpha - 15 pi/16 / b^2) * b at b = 100 (expect 2).</summary>
    public double LeadingDeflectionCoefficient;

    /// <summary>Error of the solved graph potential at r = 10 and at r = 100 (relative to 0.5/r).</summary>
    public double GraphRelErrorAt10, GraphRelErrorAt100;
    /// <summary>Error of the old hard-coded radial sum Phi(R) = sum 1/R'^2 at r = 10 and r = 100 (relative to 1/r).</summary>
    public double HardCodedSumRelErrorAt10, HardCodedSumRelErrorAt100;
}

/// <summary>
/// G01_DiscreteLaplacianClosure: the first new milestone of Gflux.
///
/// Replaces the hard-coded radial sum Phi(R) = sum_{R' >= R} 1/R'^2 with the DISCRETE GRAPH LAPLACIAN
/// Poisson solve (Delta Phi = -rho) on the graded isotropic Fibonacci-shell graph (FibonacciShellGraph /
/// DiscretePoisson). The flow velocity is coupled to the solved potential by the local energy balance
///     v^2 = 2 Phi        (kinetic energy = potential drop),
/// and the ray tracer uses the resulting v(r) through the general GP null orbit equation
///     u'' = -u (1 - v^2(1/u)) - (1/2) dv^2/dr ,     u = 1/r.
/// The deflection coefficient, photon-sphere radius and m-exponent are measured from the solved potential
/// and compared with the exact GP/GR baselines (Deflection) and with the old hard-coded sum.
/// </summary>
public static class G01_DiscreteLaplacianClosure
{
    public const double SourceCharge = 2.0 * Math.PI;   // Q = 4 pi GM = 2 pi r_s  (so Phi ~ 0.5 / r)

    public static G01Result Run(int shells = 1400, double ds = 0.01, double r0 = 1.0)
    {
        var graph = FibonacciShellGraph.Build(shells, ds, r0);
        var sol = DiscretePoisson.SolveFibonacciShells(graph, SourceCharge);

        var result = new G01Result { Graph = graph, Solution = sol };

        // ---- 1. the solved potential against the 1/r law ----
        double maxDev = 0.0;
        var rs = new List<double>(); var lphi = new List<double>(); var lv2 = new List<double>();
        for (int k = 0; k <= shells; k++)
        {
            double r = graph.R[k];
            if (r >= 1.2 && r <= 300.0)
                maxDev = Math.Max(maxDev, Math.Abs(sol.Phi[k] * r - 0.5) / 0.5);
            if (r >= 10.0 && r <= 300.0)
            {
                rs.Add(r);
                lphi.Add(sol.Phi[k]);
                lv2.Add(sol.V2[k]);
            }
        }
        result.MaxRelDeviationPhiTimesR = maxDev;

        result.PotentialSlope = Slope(rs, lphi);
        result.MExponent = -Slope(rs, lv2);

        result.GraphRelErrorAt10 = RelDev(sol.PhiAt(10.0), 0.5 / 10.0);
        result.GraphRelErrorAt100 = RelDev(sol.PhiAt(100.0), 0.5 / 100.0);
        result.HardCodedSumRelErrorAt10 = HardCodedSumRelError(10.0);
        result.HardCodedSumRelErrorAt100 = HardCodedSumRelError(100.0);

        // ---- 2. photon sphere and critical impact parameter from the solved flow ----
        (result.PhotonSphereRadius, result.CriticalB) = PhotonSphereAndCriticalB(sol);

        // ---- 3. deflection with the solved flow against the exact Schwarzschild tracer ----
        double[] bs = { 50.0, 100.0 };
        var rows = new List<G01DeflectionRow>();
        foreach (double b in bs)
        {
            var (alphaSolved, _, _) = DeflectSolved(sol, b);
            var gr = Deflection.Deflect(b);
            rows.Add(new G01DeflectionRow(b, alphaSolved, gr.Alpha, RelDev(alphaSolved, gr.Alpha), alphaSolved * b,
                OpticalMetric.GRWeakFieldDeflection(b)));
        }
        result.DeflectionRows = rows.ToArray();

        // leading coefficient: remove the known second-order term 15 pi / 16 b^2 at b = 100
        var row100 = rows.Single(r => Math.Abs(r.B - 100.0) < 1e-9);
        result.LeadingDeflectionCoefficient =
            (row100.AlphaSolved - 15.0 * Math.PI / (16.0 * 100.0 * 100.0)) * 100.0;

        return result;
    }

    private static double RelDev(double measured, double reference) => Math.Abs(measured - reference) / Math.Abs(reference);

    private static double Slope(IReadOnlyList<double> x, IReadOnlyList<double> y)
    {
        int n = x.Count;
        double mx = 0, my = 0;
        for (int i = 0; i < n; i++) { mx += Math.Log(x[i]); my += Math.Log(y[i]); }
        mx /= n; my /= n;
        double sxy = 0, sxx = 0;
        for (int i = 0; i < n; i++)
        {
            double dx = Math.Log(x[i]) - mx, dy = Math.Log(y[i]) - my;
            sxy += dx * dy; sxx += dx * dx;
        }
        return sxy / sxx;
    }

    /// <summary>Relative error of the old hard-coded sum Phi(R) = sum_{R'>=R} 1/R'^2 against 1/R.</summary>
    public static double HardCodedSumRelError(double r)
    {
        double s = 0.0;
        int terms = 20000;
        for (int k = 0; k < terms; k++) { double rr = r + k; s += 1.0 / (rr * rr); }
        s += 1.0 / (r + terms);
        return Math.Abs(s * r - 1.0);
    }

    /// <summary>Photon sphere and critical impact parameter for the solved (1D radial) flow.</summary>
    public static (double PhotonSphere, double CriticalB) PhotonSphereAndCriticalB(PoissonSolution sol)
        => PhotonSphereAndCriticalB(r => sol.V2AndDerivative(r).V2);

    /// <summary>
    /// Find the maximum of f(r) = (1 - v^2(r)) / r^2 for a flow v^2(r): the photon sphere r_ph and
    /// b_c = 1 / sqrt(max f). Only the flow table is used (no analytic formula enters).
    /// </summary>
    public static (double PhotonSphere, double CriticalB) PhotonSphereAndCriticalB(Func<double, double> v2At,
        double lo = 1.0005, double hi = 8.0)
    {
        double bestR = 1.5, bestF = -1.0;
        int n = 40000;
        for (int i = 0; i <= n; i++)
        {
            double r = lo * Math.Pow(hi / lo, (double)i / n);
            double f = (1.0 - v2At(r)) / (r * r);
            if (f > bestF) { bestF = f; bestR = r; }
        }
        // bracket the maximum around the best sample and refine by golden-section search
        double a = bestR * 0.99, c = bestR * 1.01;
        double gr = 0.5 * (Math.Sqrt(5.0) - 1.0);
        double x1 = c - gr * (c - a), x2 = a + gr * (c - a);
        double f1 = (1.0 - v2At(x1)) / (x1 * x1);
        double f2 = (1.0 - v2At(x2)) / (x2 * x2);
        for (int i = 0; i < 100; i++)
        {
            if (f1 < f2)
            {
                a = x1; x1 = x2; f1 = f2; x2 = a + gr * (c - a);
                f2 = (1.0 - v2At(x2)) / (x2 * x2);
            }
            else
            {
                c = x2; x2 = x1; f2 = f1; x1 = c - gr * (c - a);
                f1 = (1.0 - v2At(x1)) / (x1 * x1);
            }
        }
        double rPh = 0.5 * (a + c);
        double fMax = (1.0 - v2At(rPh)) / (rPh * rPh);
        return (rPh, 1.0 / Math.Sqrt(fMax));
    }

    /// <summary>Ray tracing with the solved flow (v^2 table from the discrete Poisson solution).</summary>
    public static (double Alpha, double RMin, bool Captured) DeflectSolved(PoissonSolution sol, double b,
        double tolerance = 1e-12, int maxSteps = 2_000_000)
        => DeflectFlow(r => sol.V2AndDerivative(r), b, tolerance, maxSteps);

    /// <summary>
    /// Ray tracing with any flow v^2(r): the general GP null orbit equation
    ///     u'' = -u (1 - v^2(1/u)) - (1/2) dv^2/dr
    /// integrated with the adaptive RK4 stepper. <paramref name="flow"/> returns (v^2, dv^2/dr).
    /// </summary>
    public static (double Alpha, double RMin, bool Captured) DeflectFlow(Func<double, (double V2, double DV2Dr)> flow,
        double b, double tolerance = 1e-12, int maxSteps = 2_000_000)
    {
        double u = 0.0, w = 1.0 / b, phi = 0.0, uMax = 0.0;
        double h = 1e-3;

        (double U, double W) field(double uu, double ww)
        {
            if (uu <= 0.0) return (ww, 0.0);
            double r = 1.0 / uu;
            var (v2, dv2) = flow(r);
            return (ww, -uu * (1.0 - v2) - 0.5 * dv2);
        }

        for (int i = 0; i < maxSteps; i++)
        {
            double hUsed = h;
            var (un, wn, hNext, ok) = Rk4.AdaptiveStep(field, u, w, hUsed, tolerance);
            h = hNext;
            if (!ok) continue;
            if (un > uMax) uMax = un;
            if (i > 2 && un <= 0.0 && wn < 0.0)
            {
                double frac = u / (u - un);
                double phiEnd = phi + frac * hUsed;
                return (phiEnd - Math.PI, 1.0 / uMax, false);
            }
            if (un > 0.7 && wn > 0.0)
                return (double.NaN, 1.0 / uMax, true);
            u = un; w = wn; phi += hUsed;
        }
        return (double.NaN, 1.0 / uMax, true);
    }
}
