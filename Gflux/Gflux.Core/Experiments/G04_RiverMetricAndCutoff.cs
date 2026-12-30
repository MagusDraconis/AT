using Gflux.Core.Benchmarks;
using Gflux.Core.Continuum;
using Gflux.Core.Discrete;

namespace Gflux.Core.Experiments;

/// <summary>One radius row: the acoustic (Unruh) metric derived from the solved flow and the measured speeds.</summary>
public sealed record AcousticMetricRow(double R, double V, double Gtt, double Gtr, double Grr, double Gphiphi,
    double DtauDt, double CoordInward, double CoordOutward, double LocalInward, double LocalOutward,
    double RoundTripLocal, double RoundTripResidual, double MetricNullOutward, double MetricNullInward,
    double NullResidual);

/// <summary>Shapiro delay of a ray grazing at impact parameter b between r = rRef and r = rRef.</summary>
public sealed record ShapiroRow(double B, double RRef, double DelayFlow, double DelayGr, double DelayWeak,
    double RelErrFlowVsGr, double RelErrWeakVsGr);

/// <summary>Regularized-core self-gravity: grid-refinement study at fixed physical core radius.</summary>
public sealed record G04CoreSelfGravityRow(double CoreRadius, double H, bool Converged, int Iterations, double Residual,
    double SourceMass, double FieldMass, double MassAmplification, double AnalyticHardCore, double AnalyticUniformSphere,
    double EffectiveCoefficient);

/// <summary>Coupling sweep at fixed core radius r0 = 2 r_s, h = 0.5 r_s (runaway threshold).</summary>
public sealed record G04CouplingRow(double CoreRadius, double H, double Lambda, bool Converged, int Iterations,
    double Residual, double MassAmplification);

/// <summary>Interior structure and optics of the linear regularized core (shell graph, r = 0.01 .. 4.85e6).</summary>
public sealed record G04CoreStructureRow(double CoreRadius, bool HasHorizon, double HorizonRadius, double InnerRadius,
    double V2Inner, double PhotonSphere, double CriticalB,
    double DeflectionAt2p5, double GrDeflectionAt2p5, double DeflectionAt3, double GrDeflectionAt3,
    double DeflectionAt10, double GrDeflectionAt10, double DeflectionAt100, double GrDeflectionAt100);

public sealed class G04Result
{
    public FibonacciShellGraph FlowGraph = null!;
    public PoissonSolution Flow = null!;
    public double[] W = Array.Empty<double>();
    public double HorizonRadius;
    public double HorizonV2Residual;
    public AcousticMetricRow[] Metric = Array.Empty<AcousticMetricRow>();
    public ShapiroRow[] Shapiro = Array.Empty<ShapiroRow>();
    public G04CoreSelfGravityRow[] CoreSelfGravity = Array.Empty<G04CoreSelfGravityRow>();
    public G04CouplingRow[] Coupling = Array.Empty<G04CouplingRow>();
    public G04CoreStructureRow[] CoreStructure = Array.Empty<G04CoreStructureRow>();
}

/// <summary>
/// G04_RiverMetricAndCutoff.
///
/// Part A — acoustic (Unruh) river metric from the solved flow field. The flow speed v(r) = sqrt(W(r)) comes
/// from the G03 dynamical integration (W = v^2 obtained from dW/dr = 2 dPhi/dr with W(inf) = 0), NOT from a
/// hard-coded GP profile. The effective metric is the Unruh fluid metric for an irrotational inflow
/// v_fluid = -v(r) r-hat with local signal speed c = 1:
///     g_00 = -(c^2 - v^2),  g_0r = -v_fluid,r = +v,  g_rr = 1,  g_phiphi = r^2,
/// (conformal density factor dropped: null rays are conformally invariant). The null cone of that metric is
/// solved numerically and compared with the propagation update rule xdot = v_fluid + c n_hat, which gives the
/// coordinate speeds c - v (outward) and c + v (inward). The static observer's proper time rate
/// dtau/dt = sqrt(-g_00)/c and the radar-distance local speeds c/(1 -+ u) and round trip c are measured by
/// integrating the two one-way coordinate times over a small interval. The horizon (v = c), where the table
/// ends (r = 1), is located by extrapolating W(r) = 1. The Shapiro delay (coordinate travel time in excess of
/// the flat straight line) is integrated from the solved flow and compared with exact Schwarzschild (the
/// analytic GP flow in the same quadrature).
///
/// Part B — regularized core: a uniform-density sphere of radius r0 replaces the point mass. The non-linear
/// self-gravity (lambda |grad Phi|^2 / 8pi) is re-run on the axisymmetric mesh for h = 1 and 0.5 at fixed r0,
/// to test grid convergence and the analytic estimate 1/(1 - lambda M/(2 r0)); a coupling sweep locates the
/// runaway threshold. The linear Poisson solution on the graded shell graph (r from 0.01) gives the interior
/// potential: horizon (v = c), photon sphere, b_c and light deflection for rays with b > r0.
/// </summary>
public static class G04_RiverMetricAndCutoff
{
    public const double C = 1.0;
    public const double TotalMass = 0.5;
    /// <summary>
    /// Reference radius of the Shapiro delay: rRef / r_max = 8.3e-4, so the grounded outer boundary of the
    /// G01 graph (Phi(r_max) = 0, a boundary term -M r / r_max) contributes < 1e-4 to the delay.
    /// </summary>
    public const double ShapiroRefRadius = 1.0e3;

    public static readonly double[] SampleRadii =
        { 1.0, 1.01, 1.1, 1.25, 1.5, 2.0, 3.0, 5.0, 10.0, 50.0, 100.0, 500.0, 1000.0 };

    public static G04Result Run()
    {
        var result = new G04Result();

        // ---------------- flow from the G01 Poisson solve + G03 dynamical integration ----------------
        var graph = FibonacciShellGraph.Build(1400, 0.01, 1.0);
        var sol = DiscretePoisson.SolveFibonacciShells(graph, G01_DiscreteLaplacianClosure.SourceCharge);
        var W = G03_KineticEnergyClosure.IntegrateFlow(sol, graph, 0.0);
        result.FlowGraph = graph;
        result.Flow = sol;
        result.W = W;
        double r0 = graph.R0, ds = graph.Ds;

        double V2At(double r) => LogGridCubic.Evaluate(W, r0, ds, r).Value;
        double VAt(double r) => Math.Sqrt(Math.Max(V2At(r), 0.0));

        // ---------------- horizon: v = c ----------------
        result.HorizonRadius = FindHorizon(W, r0, ds);
        result.HorizonV2Residual = Math.Abs(ExtrapolatedV2(W, r0, ds, result.HorizonRadius) - 1.0);

        // ---------------- acoustic metric rows ----------------
        var metricRows = new List<AcousticMetricRow>();
        foreach (double r in SampleRadii)
        {
            double v = VAt(r);
            var (gtt, gtr, grr, gpp) = UnruhAcousticMetric(r, -v, C);
            double disc = gtr * gtr - grr * gtt;
            double lambdaOut = (-gtr + Math.Sqrt(disc)) / grr;    // dr/dt of the outgoing null ray
            double lambdaIn = (-gtr - Math.Sqrt(disc)) / grr;     // dr/dt of the incoming null ray
            double coordOut = C - v;                              // update rule  xdot = v_fluid + c n_hat
            double coordIn = C + v;
            var (localIn, localOut, roundTrip) = MeasureLocalSpeeds(VAt, r, 1e-8 * r, C);
            metricRows.Add(new AcousticMetricRow(r, v, gtt, gtr, grr, gpp,
                Math.Sqrt(-gtt) / C, coordIn, coordOut, localIn, localOut, roundTrip,
                Math.Abs(roundTrip - C), lambdaOut, -lambdaIn,
                Math.Max(Math.Abs(lambdaOut - coordOut), Math.Abs(-lambdaIn - coordIn))));
        }
        result.Metric = metricRows.ToArray();

        // ---------------- Shapiro delay ----------------
        var shapiroRows = new List<ShapiroRow>();
        foreach (double b in new[] { 10.0, 100.0 })
        {
            (double V2, double DV2) flow(double r) => LogGridCubic.Evaluate(W, r0, ds, r);
            double delayFlow = ShapiroFromFlow(flow, b, ShapiroRefRadius).Delay;
            double delayGr = ShapiroFromFlow(r => (1.0 / r, -1.0 / (r * r)), b, ShapiroRefRadius).Delay;
            double delayWeak = Math.Log(4.0 * ShapiroRefRadius * ShapiroRefRadius / (b * b));
            shapiroRows.Add(new ShapiroRow(b, ShapiroRefRadius, delayFlow, delayGr, delayWeak,
                Math.Abs(delayFlow - delayGr) / Math.Abs(delayGr),
                Math.Abs(delayWeak - delayGr) / Math.Abs(delayGr)));
        }
        result.Shapiro = shapiroRows.ToArray();

        // ---------------- part B: regularized core ----------------
        result.CoreSelfGravity = RunCoreSelfGravity();
        result.Coupling = RunCouplingThreshold();
        result.CoreStructure = RunCoreStructure();
        return result;
    }

    // ------------------------------------------------------------------------------------------------
    // Part A: Unruh acoustic metric and the ray update rule
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Unruh acoustic metric for an irrotational radial flow with radial fluid velocity vr (negative = inward)
    /// and local signal speed c:  g_00 = -(c^2 - v.v), g_0r = -vr, g_rr = 1, g_phiphi = r^2.
    /// </summary>
    public static (double Gtt, double Gtr, double Grr, double Gphiphi) UnruhAcousticMetric(double r, double vr, double c)
        => (-(c * c - vr * vr), -vr, 1.0, r * r);

    /// <summary>
    /// Measured local static-frame speeds over [r, r + delta]: the two one-way coordinate times are obtained
    /// by integrating the update-rule speeds (dt = dr/(c - v) outward, dr/(c + v) inward), converted to the
    /// static observer's proper time dtau = sqrt(1 - v^2/c^2) dt; the radar distance is dl = c (tau_out+tau_in)/2.
    /// </summary>
    public static (double LocalInward, double LocalOutward, double RoundTrip) MeasureLocalSpeeds(
        Func<double, double> vAt, double r, double delta, double c = 1.0)
    {
        double dtOut = Simpson(x => 1.0 / (c - vAt(x)), r, r + delta, 400);
        double dtIn = Simpson(x => 1.0 / (c + vAt(x)), r, r + delta, 400);
        double u = vAt(r) / c;
        double proper = Math.Sqrt(1.0 - u * u);
        double tauOut = proper * dtOut, tauIn = proper * dtIn;
        double radarDistance = c * (tauOut + tauIn) / 2.0;
        return (radarDistance / tauIn, radarDistance / tauOut, 2.0 * radarDistance / (tauOut + tauIn));
    }

    private static double Simpson(Func<double, double> f, double a, double b, int n)
    {
        double h = (b - a) / n;
        double sum = f(a) + f(b);
        for (int i = 1; i < n; i++) sum += (i % 2 == 0 ? 2.0 : 4.0) * f(a + i * h);
        return sum * h / 3.0;
    }

    /// <summary>
    /// Cubic Lagrange extrapolation of a table given on the integer nodes t = offset, offset+1, offset+2,
    /// offset+3, evaluated at arbitrary t (t = ln(r/r0)/ds). offset = 1 skips the source node r0, whose
    /// value carries the O(h/r) discretization error of the Poisson solution.
    /// </summary>
    public static double ExtrapolateCubic(double[] table, double t, int offset = 0)
    {
        double v = 0.0;
        for (int j = 0; j < 4; j++)
        {
            double num = 1.0, den = 1.0;
            for (int m = 0; m < 4; m++)
            {
                if (m == j) continue;
                num *= (t - (offset + m));
                den *= (j - m);
            }
            v += table[offset + j] * num / den;
        }
        return v;
    }

    /// <summary>v^2 extrapolated below the inner grid radius r0 (cubic in t = ln(r/r0)/ds, source node skipped).</summary>
    public static double ExtrapolatedV2(double[] w, double r0, double ds, double r)
        => ExtrapolateCubic(w, Math.Log(r / r0) / ds, 1);

    /// <summary>Horizon radius where v(r) = c (W = 1), found by extrapolating the flow table below r0.</summary>
    public static double FindHorizon(double[] w, double r0, double ds)
    {
        double F(double t) => ExtrapolateCubic(w, t, 1) - 1.0;
        double hi = 1.0;
        if (F(hi) >= 0.0) return r0 * Math.Exp(hi * ds);
        double lo = 0.0;
        for (int i = 0; i < 80 && F(lo) < 0.0; i++) lo -= 0.05;
        for (int i = 0; i < 200; i++)
        {
            double mid = 0.5 * (lo + hi);
            if (F(mid) > 0.0) lo = mid; else hi = mid;
        }
        return r0 * Math.Exp(0.5 * (lo + hi) * ds);
    }

    /// <summary>
    /// Shapiro delay between r = rRef and r = rRef for a ray with impact parameter b in the flow v^2(r).
    /// The two legs of the orbit are symmetric except for the river term v dr, which cancels, so
    ///     Delta t = 2 int_{r_min}^{rRef} dt/dr dr - 2 sqrt(rRef^2 - b^2),
    ///     dt/dr   = sqrt(1 + (1 - v^2) r^2 (dphi/dr)^2) / (1 - v^2)
    /// with (u')^2 = 1/b^2 - u^2 (1 - v^2). With r = r_min + s^2 the turning-point singularity is removed:
    /// the integrand in s is 2 sqrt(A_min / D) / (1 - v^2), A = (1 - v^2)/r^2, D = (A_min - A)/s^2.
    /// </summary>
    public static (double Delay, double RMin, double V2Min, double Flat) ShapiroFromFlow(
        Func<double, (double V2, double DV2Dr)> flow, double b, double rRef, int intervals = 4000)
    {
        var (rPh, _) = G01_DiscreteLaplacianClosure.PhotonSphereAndCriticalB(r => flow(r).V2);
        double HOf(double r) => r / Math.Sqrt(1.0 - flow(r).V2);
        double lo = rPh, hi = rRef;
        for (int i = 0; i < 200; i++)
        {
            double mid = 0.5 * (lo + hi);
            if (HOf(mid) < b) lo = mid; else hi = mid;
        }
        double rMin = 0.5 * (lo + hi);
        var (v2m, dv2m) = flow(rMin);
        double aMin = (1.0 - v2m) / (rMin * rMin);
        double sMax = Math.Sqrt(rRef - rMin);

        double Integrand(double s)
        {
            double r = rMin + s * s;
            double v2 = flow(r).V2;
            double d;
            if (s <= 1e-12)
                d = 2.0 * (1.0 - v2m) / (rMin * rMin * rMin) + dv2m / (rMin * rMin);
            else
                d = (1.0 - v2) * (r + rMin) / (r * r * rMin * rMin) + (v2 - v2m) / (s * s * rMin * rMin);
            return 2.0 * Math.Sqrt(aMin / d) / (1.0 - v2);
        }

        int n = intervals;
        double hs = sMax / n;
        double sum = Integrand(0.0) + Integrand(sMax);
        for (int i = 1; i < n; i++) sum += (i % 2 == 0 ? 2.0 : 4.0) * Integrand(i * hs);
        double integral = sum * hs / 3.0;
        double flat = 2.0 * Math.Sqrt(rRef * rRef - b * b);
        return (2.0 * integral - flat, rMin, v2m, flat);
    }

    // ------------------------------------------------------------------------------------------------
    // Part B: regularized core
    // ------------------------------------------------------------------------------------------------

    private static G04CoreSelfGravityRow[] RunCoreSelfGravity()
    {
        var rows = new List<G04CoreSelfGravityRow>();
        foreach (double rCore in new[] { 0.25, 0.5, 1.0, 2.0 })
        {
            foreach (double h in new[] { 1.0, 0.5 })
            {
                double zMin = AxisymmetricMesh.AlignZMin(h, 0.0, -20.0);
                var mesh = AxisymmetricMesh.Build(h, 20.0, zMin, zMin + 40.0);
                var matter = SelfGravity.UniformSphereSource(mesh, rCore, TotalMass);
                var outcome = SelfGravity.Solve(mesh, matter, 1.0);
                double hardCore = rCore > 0.5 * TotalMass ? 1.0 / (1.0 - 0.5 * TotalMass / rCore) : double.PositiveInfinity;
                double uniform = rCore > 0.6 * TotalMass ? 1.0 / (1.0 - 0.6 * TotalMass / rCore) : double.PositiveInfinity;
                double cEff = (1.0 - 1.0 / outcome.MassAmplification) * rCore / TotalMass;
                rows.Add(new G04CoreSelfGravityRow(rCore, h, outcome.Converged, outcome.Iterations, outcome.Residual,
                    outcome.SourceMass, outcome.FieldMass, outcome.MassAmplification, hardCore, uniform, cEff));
            }
        }
        return rows.ToArray();
    }

    private static G04CouplingRow[] RunCouplingThreshold()
    {
        const double rCore = 2.0, h = 0.5;
        var zMin = AxisymmetricMesh.AlignZMin(h, 0.0, -20.0);
        var mesh = AxisymmetricMesh.Build(h, 20.0, zMin, zMin + 40.0);
        var matter = SelfGravity.UniformSphereSource(mesh, rCore, TotalMass);
        var rows = new List<G04CouplingRow>();
        foreach (double lambda in new[] { 1.0, 2.0, 4.0, 6.0, 6.2, 6.4, 7.0 })
        {
            var outcome = SelfGravity.Solve(mesh, matter, lambda);
            rows.Add(new G04CouplingRow(rCore, h, lambda, outcome.Converged, outcome.Iterations, outcome.Residual,
                outcome.MassAmplification));
        }
        return rows.ToArray();
    }

    private static G04CoreStructureRow[] RunCoreStructure()
    {
        var g = FibonacciShellGraph.Build(2000, 0.01, 0.01);       // r from 0.01 to 4.85e6
        int K = g.Shells;
        double rGr = g.R0, ds = g.Ds;

        double[] bValues = { 2.5, 3.0, 10.0, 100.0 };
        double[] grDeflection = new double[bValues.Length];
        for (int i = 0; i < bValues.Length; i++)
            grDeflection[i] = Deflection.Deflect(bValues[i]).Alpha;   // NaN when captured

        var rows = new List<G04CoreStructureRow>();
        foreach (double rCore in new[] { 0.25, 0.5, 1.0, 2.0 })
        {
            var source = new double[K + 1];
            double vol = rCore * rCore * rCore;
            for (int k = 0; k < K; k++)
            {
                if (g.R[k] >= rCore) break;
                double rhi = Math.Min(g.R[k + 1], rCore);
                source[k] += 4.0 * Math.PI * TotalMass * (rhi * rhi * rhi - g.R[k] * g.R[k] * g.R[k]) / vol;
            }
            var sol = DiscretePoisson.SolveFibonacciShells(g, source);
            var v2 = sol.V2;

            bool hasHorizon = false;
            double horizon = double.NaN;
            for (int k = 0; k < K; k++)
            {
                if (v2[k] >= 1.0 && v2[k + 1] < 1.0)
                {
                    double t = (1.0 - v2[k]) / (v2[k + 1] - v2[k]);
                    horizon = g.R[k] * Math.Pow(g.R[k + 1] / g.R[k], t);
                    hasHorizon = true;
                    break;
                }
            }

            double V2At(double r) => LogGridCubic.Evaluate(v2, rGr, ds, r).Value;
            (double rPh, double bC) = G01_DiscreteLaplacianClosure.PhotonSphereAndCriticalB(V2At, rGr * 1.0005, 8.0);
            (double V2, double DV2) Flow(double r) => LogGridCubic.Evaluate(v2, rGr, ds, r);

            double d25 = G01_DiscreteLaplacianClosure.DeflectFlow(Flow, bValues[0]).Alpha;
            double d3 = G01_DiscreteLaplacianClosure.DeflectFlow(Flow, bValues[1]).Alpha;
            double d10 = G01_DiscreteLaplacianClosure.DeflectFlow(Flow, bValues[2]).Alpha;
            double d100 = G01_DiscreteLaplacianClosure.DeflectFlow(Flow, bValues[3]).Alpha;

            rows.Add(new G04CoreStructureRow(rCore, hasHorizon, horizon, g.R[0], v2[0], rPh, bC,
                d25, grDeflection[0], d3, grDeflection[1], d10, grDeflection[2], d100, grDeflection[3]));
        }
        return rows.ToArray();
    }
}
