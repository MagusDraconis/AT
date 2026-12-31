using System.Globalization;
using Gflux.Core.Benchmarks;
using Gflux.Core.Continuum;
using Gflux.Core.Experiments;

namespace Gflux.Tests;

/// <summary>
/// Gflux baseline regression tests: the established GR / GP benchmarks (locked in from the EmergentGravity
/// prototype, commits bba3a1a1 &amp; 65392e4f) plus the first Gflux milestone G01_DiscreteLaplacianClosure.
/// Units: geometric, r_s = c = 1 unless stated.
/// </summary>
public sealed class BenchmarkTests
{
    private readonly ITestOutputHelper _output;

    public BenchmarkTests(ITestOutputHelper output) => _output = output;

    private static string F(double v, int d = 6) => v.ToString("F" + d, CultureInfo.InvariantCulture);
    private static string E(double v, int d = 3) => v.ToString("E" + d, CultureInfo.InvariantCulture);

    // =====================================================================================================
    // 1. GP_OneWayRoundTrip
    // =====================================================================================================
    [Fact]
    public void GP_OneWayRoundTrip()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("GP_OneWayRoundTrip  (Gullstrand-Painleve river, r_s = c = 1)");
        sb.AppendLine("   r/r_s    v_flow   c_in_coord  c_out_coord   c_in_local  c_out_local  round-trip    |rt - c|");
        double[] radii = { 1.01, 1.1, 1.25, 1.5, 2.0, 3.0, 5.0, 10.0, 50.0, 100.0, 500.0, 1000.0 };
        var rows = radii.Select(r => PainleveGullstrand.Speeds(r)).ToArray();
        foreach (var x in rows)
            sb.AppendLine($"   {F(x.R, 3),7}  {F(x.VFlow, 6)}  {F(x.CoordInward, 6),9}  {F(x.CoordOutward, 6),10}   {F(x.LocalInward, 6),9}  {F(x.LocalOutward, 6),10}   {F(x.RoundTripProperSpeed, 9)}  {E(x.Residual)}");
        _output.WriteLine(sb.ToString());

        // the round trip is c exactly at every radius
        Assert.All(rows, x => Assert.True(x.Residual < 1e-12, $"r={x.R}: residual {x.Residual}"));
        // local one-way speeds are reciprocal: 1/c_in + 1/c_out = 2/c
        Assert.All(rows, x => Assert.True(Math.Abs(1.0 / x.LocalInward + 1.0 / x.LocalOutward - 2.0) < 1e-12));
        // coordinate speeds: c + v inward, c - v outward, summing to 2c
        Assert.All(rows, x => Assert.True(Math.Abs(x.CoordInward + x.CoordOutward - 2.0) < 1e-12));
        Assert.All(rows, x => Assert.True(x.CoordInward > 1.0 && x.CoordOutward < 1.0));
        // horizon: the outward coordinate speed vanishes as r -> r_s
        Assert.True(PainleveGullstrand.Speeds(1.0001).CoordOutward < 1e-3);
        // photon sphere: v = sqrt(2/3)
        Assert.Equal(Math.Sqrt(2.0 / 3.0), PainleveGullstrand.RiverSpeed(1.5), 9);
    }

    // =====================================================================================================
    // 2. GR_LightDeflectionFactor2
    // =====================================================================================================
    [Fact]
    public void GR_LightDeflectionFactor2()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("GR_LightDeflectionFactor2  (exact Schwarzschild tracer u'' + u = (3/2) u^2, r_s = 1)");
        sb.AppendLine("   b/r_s      alpha_num    weak 2/b+15pi/16b^2   Soldner 1/b   alpha/Soldner");
        double[] bs = { 10.0, 20.0, 50.0, 100.0, 200.0, 1000.0 };
        foreach (double b in bs)
        {
            var r = Deflection.Deflect(b);
            sb.AppendLine($"   {F(b, 1),7}  {F(r.Alpha, 6),10}  {F(OpticalMetric.GRWeakFieldDeflection(b), 9),20}  {F(OpticalMetric.SoldnerDeflection(b), 7),10}  {F(r.Alpha / OpticalMetric.SoldnerDeflection(b), 5),12}");
        }
        _output.WriteLine(sb.ToString());

        var far = Deflection.Deflect(1000.0);
        Assert.InRange(far.Alpha * 1000.0, 2.002, 2.004);   // -> 2 = 4GM/(c^2 b)
        Assert.InRange(far.Alpha / OpticalMetric.SoldnerDeflection(1000.0), 2.002, 2.004);
        double c2 = (far.Alpha - 2.0 / 1000.0) * 1e6;
        Assert.InRange(c2, 15.0 * Math.PI / 16.0 - 0.01, 15.0 * Math.PI / 16.0 + 0.02);
        Assert.Equal(2.0, OpticalMetric.FlowPowerCoefficient(1.0), 6);
    }

    // =====================================================================================================
    // 3. GR_PhotonSphereAndRetroLensing
    // =====================================================================================================
    [Fact]
    public void GR_PhotonSphereAndRetroLensing()
    {
        double bc = Deflection.CriticalB;
        Assert.Equal(1.5 * Math.Sqrt(3.0), bc, 9);
        Assert.Equal(1.5, Deflection.TurningRadius(bc), 6);
        Assert.Equal(1.5, Deflection.PhotonSphereRadius, 12);

        double bPi = Deflection.RetroLensingB();
        var piRay = Deflection.Deflect(bPi);
        _output.WriteLine($"   b_c = {F(bc, 9)},  r_min(b_c) = {F(Deflection.TurningRadius(bc), 9)}");
        _output.WriteLine($"   b_pi = {F(bPi, 6)},  alpha(b_pi) = {F(piRay.Alpha, 6)},  r_min(b_pi) = {F(Deflection.TurningRadius(bPi), 6)}");

        Assert.Equal(Math.PI, piRay.Alpha, 3);
        Assert.InRange(bPi, 2.678, 2.679);
        Assert.InRange(Deflection.TurningRadius(bPi), 1.760, 1.761);
        Assert.True(Deflection.Deflect(bc - 0.01).Captured);
        // deflection decreases with impact parameter
        Assert.True(Deflection.Deflect(2.7).Alpha > Deflection.Deflect(3.0).Alpha);
    }

    // =====================================================================================================
    // 4. Kerr_SagnacDelay
    // =====================================================================================================
    [Fact]
    public void Kerr_SagnacDelay()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("Kerr_SagnacDelay  (equatorial circular light loop, M = 1)");
        sb.AppendLine("   r/M  a/M      t_pro       t_retro      Delta t      8piMa/r      exact 8piMa/[r(1-2M/r)]   rel.err");
        foreach (double chi in new[] { 0.0, 0.3, 0.5, 0.9 })
        {
            foreach (double r in new[] { 6.0, 20.0 })
            {
                var row = Kerr.EquatorialLoop(r, chi);
                sb.AppendLine($"   {F(r, 0),4}  {F(chi, 2)}  {F(row.TPrograde, 6),10}  {F(row.TRetrograde, 6),10}  {F(row.DeltaT, 6),10}  {F(row.WeakField, 6),10}  {F(row.ExactFormula, 6),22}  {E(row.RelErrExact)}");
            }
        }
        _output.WriteLine(sb.ToString());

        Assert.Equal(0.0, Kerr.EquatorialLoop(20.0, 0.0).DeltaT, 12);
        Assert.All(new[] { 0.0, 0.3, 0.5, 0.9 }, chi =>
        {
            var row = Kerr.EquatorialLoop(20.0, chi);
            Assert.True(row.RelErrExact < 1e-12, $"chi={chi}: {row.RelErrExact}");
        });
        var weak = Kerr.EquatorialLoop(20.0, 0.5);
        Assert.True(weak.TPrograde < weak.TRetrograde);          // prograde light is faster
        Assert.Equal(weak.ExactFormula, weak.DeltaT, 10);         // exact 8 pi M a / [r (1 - 2M/r)]

        // Kerr equatorial photon orbits
        var sch = Kerr.PhotonOrbits(0.0);
        Assert.Equal(3.0, sch.RPrograde, 12);
        Assert.Equal(3.0, sch.RRetrograde, 12);
        Assert.Equal(3.0 * Math.Sqrt(3.0), sch.BPrograde, 9);
        Assert.Equal(-3.0 * Math.Sqrt(3.0), sch.BRetrograde, 9);
        var p = Kerr.PhotonOrbits(0.5);
        Assert.Equal(2.3472963553, p.RPrograde, 6);
        Assert.Equal(3.5320888862, p.RRetrograde, 6);
        Assert.True(Math.Abs(Kerr.RadialPotentialDerivative(p.RPrograde, p.A, p.BPrograde)) < 1e-6);
        Assert.True(Math.Abs(Kerr.RadialPotentialDerivative(p.RRetrograde, p.A, p.BRetrograde)) < 1e-5);
    }

    // =====================================================================================================
    // 5. FlowExponent_Sensitivity
    // =====================================================================================================
    [Fact]
    public void FlowExponent_Sensitivity()
    {
        var sweep = FlowExponent.Sweep();
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("FlowExponent_Sensitivity  (weak-field deflection coefficient c(m) for v^2 = A r^-m)");
        foreach (var (m, c) in sweep) sb.AppendLine($"   m = {F(m, 1)}   c(m) = {F(c, 6)}   alpha ~ b^-{F(m, 1)}");
        _output.WriteLine(sb.ToString());

        Assert.Equal(2.0, FlowExponent.Coefficient(1.0), 6);            // the only m with the GR 1/b law
        Assert.InRange(FlowExponent.Coefficient(0.5), 1.79, 1.80);
        Assert.InRange(FlowExponent.Coefficient(1.5), 2.18, 2.19);
        Assert.InRange(FlowExponent.Coefficient(2.0), 2.35, 2.36);
        Assert.InRange(FlowExponent.Coefficient(3.0), 2.66, 2.67);

        // and the scaling with b changes with m
        double b = 100.0;
        double c1 = FlowExponent.Deflection(b, 1.0) * b;      // ~ 2
        double c2 = FlowExponent.Deflection(b, 2.0) * b * b;  // ~ 2.356
        Assert.InRange(c1, 1.99, 2.01);
        Assert.InRange(c2, 2.35, 2.36);
    }

    // =====================================================================================================
    // 6. G01_DiscreteLaplacianClosure
    // =====================================================================================================
    [Fact]
    public void G01_DiscreteLaplacianClosure()
    {
        var r = Gflux.Core.Experiments.G01_DiscreteLaplacianClosure.Run();

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G01_DiscreteLaplacianClosure  (discrete graph Laplacian Poisson solve on the Fibonacci-shell graph)");
        sb.AppendLine($"   graph: {r.Graph.Shells} shells, ds = {F(r.Graph.Ds, 3)}, r0 = {F(r.Graph.R0, 2)}, r_max = {E(r.Graph.R[r.Graph.Shells])}");
        sb.AppendLine($"   CG: {r.Solution.Iterations} iterations, relative residual {E(r.Solution.Residual)}");
        sb.AppendLine($"   max |Phi*r - 0.5|/0.5 over [1.2, 300]      : {E(r.MaxRelDeviationPhiTimesR)}");
        sb.AppendLine($"   log-log slope of Phi(r) over [10, 300]      : {F(r.PotentialSlope, 6)}   (expect -1)");
        sb.AppendLine($"   m exponent of v^2 = 2 Phi over [10, 300]    : {F(r.MExponent, 6)}   (expect 1)");
        sb.AppendLine($"   photon sphere r_ph                          : {F(r.PhotonSphereRadius, 6)}   (GR 1.5, rel.err {E(Math.Abs(r.PhotonSphereRadius - 1.5) / 1.5)})");
        sb.AppendLine($"   critical impact parameter b_c               : {F(r.CriticalB, 6)}   (GR 2.598076, rel.err {E(Math.Abs(r.CriticalB - r.CriticalBGr) / r.CriticalBGr)})");
        sb.AppendLine($"   leading deflection coefficient at b=100      : {F(r.LeadingDeflectionCoefficient, 6)}   (GR 2)");
        sb.AppendLine("   deflection from the solved flow vs exact Schwarzschild:");
        foreach (var row in r.DeflectionRows)
            sb.AppendLine($"     b = {F(row.B, 0),5}: alpha_solved = {F(row.AlphaSolved, 8)}   alpha_GR = {F(row.AlphaGr, 8)}   rel.err = {E(row.RelativeError)}");
        sb.AppendLine($"   potential error at r=10   : graph {E(r.GraphRelErrorAt10)}  vs old hard-coded sum {E(r.HardCodedSumRelErrorAt10)}");
        sb.AppendLine($"   potential error at r=100  : graph {E(r.GraphRelErrorAt100)}  vs old hard-coded sum {E(r.HardCodedSumRelErrorAt100)}");
        _output.WriteLine(sb.ToString());

        // 1. Phi(r) ~ 1/r emerges from the discrete graph Laplacian solve
        Assert.True(r.Solution.Residual < 1e-10, $"CG residual {r.Solution.Residual}");
        Assert.True(r.MaxRelDeviationPhiTimesR < 1e-3, $"max rel dev {r.MaxRelDeviationPhiTimesR}");
        Assert.InRange(r.PotentialSlope, -1.002, -0.998);
        Assert.InRange(r.MExponent, 0.998, 1.002);

        // 2. the graph potential is far cleaner than the old hard-coded sum (1/(2r) error)
        Assert.True(r.GraphRelErrorAt10 < r.HardCodedSumRelErrorAt10 / 50.0);
        Assert.True(r.HardCodedSumRelErrorAt10 > 0.03);

        // 3. photon sphere and critical impact parameter from the solved flow
        Assert.True(Math.Abs(r.PhotonSphereRadius - 1.5) / 1.5 < 1e-3, $"r_ph {r.PhotonSphereRadius}");
        Assert.True(Math.Abs(r.CriticalB - r.CriticalBGr) / r.CriticalBGr < 1e-3, $"b_c {r.CriticalB}");

        // 4. deflection from the solved flow matches the exact Schwarzschild tracer
        Assert.All(r.DeflectionRows, row => Assert.True(row.RelativeError < 5e-4,
            $"b={row.B}: solved {row.AlphaSolved} vs GR {row.AlphaGr}, rel err {row.RelativeError}"));
        Assert.InRange(r.LeadingDeflectionCoefficient, 1.999, 2.002);
    }

    // =====================================================================================================
    // 7. G02_TwoBodyAndSelfGravity
    // =====================================================================================================
    [Fact]
    public void G02_TwoBodyAndSelfGravity()
    {
        var r = Gflux.Core.Experiments.G02_TwoBodyAndSelfGravity.Run();

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G02_TwoBodyAndSelfGravity  (axisymmetric finite-volume mesh, WeightedGraph Laplacian)");
        sb.AppendLine("linear two-body, h = 0.5 r_s:");
        foreach (var row in new[] { r.EarthMoon, r.EqualMass })
        {
            sb.AppendLine($"  {row.Case,-20} M1/M2 = {F(row.Ratio, 1),6}  d = {F(row.D, 1)}");
            sb.AppendLine($"    saddle z* measured {F(row.SaddleMeasured, 6)}  analytic d/(1+sqrt(M2/M1)) {F(row.SaddleAnalytic, 6)}  rel.err {E(row.SaddleRelError)}");
            sb.AppendLine($"    Phi(z*)  measured {F(row.PotentialMeasured, 8)}  analytic M1/z*+M2/(d-z*) {F(row.PotentialAnalytic, 8)}  rel.err {E(row.PotentialRelError)}");
            sb.AppendLine($"    grad Phi at the analytic saddle {E(row.GradientAtAnalyticSaddle)}  (Phi(z*) != 0)");
            sb.AppendLine($"    CG {row.Iterations} iterations, residual {E(row.Residual)}");
        }
        sb.AppendLine($"  linear superposition residual |Phi12 - (Phi1+Phi2)| / max|Phi| = {E(r.SuperpositionResidual)}");
        sb.AppendLine();
        sb.AppendLine($"non-linear self-gravity (field energy source  lambda |grad Phi|^2 / 8pi), two-body h = 1, linear z* = {F(r.LinearH1.SaddleMeasured, 5)}, Phi = {F(r.LinearH1.PotentialMeasured, 8)}:");
        sb.AppendLine("  lambda  converged  iters    residual   field mass  M_eff/M    z*_linear   z*_nonlin    shift    Phi_linear   Phi_nonlin  rel.shift");
        foreach (var row in r.TwoBodyNonlinear)
            sb.AppendLine($"  {F(row.Lambda, 2),5}   {row.Converged,-5}  {row.Iterations,5}   {E(row.Residual),8}  {E(row.FieldMass),9}  {F(row.MassAmplification, 4),8}  {F(row.SaddleLinear, 5),9}  {F(row.SaddleNonlinear, 5),9}  {F(row.SaddleShift, 5),8}  {F(row.PotentialLinear, 6),9}  {F(row.PotentialNonlinear, 6),9}  {F(row.PotentialRelShift, 4),8}");
        sb.AppendLine();
        sb.AppendLine("single-source self-gravity: coupling / cutoff dependence (M = 0.5)");
        sb.AppendLine("   case    h     lambda  lambda/h  converged iters   residual   field mass  M_eff/M    Phi(r=10) lin  nonlin   rel.shift   slope lin     slope nonlin");
        foreach (var row in r.SelfGravity)
            sb.AppendLine($"  {row.Case,-5} {F(row.H, 2),4}  {F(row.Lambda, 3),7}  {F(row.Lambda / row.H, 3),7}   {row.Converged,-5}  {row.Iterations,4}  {E(row.Residual),9}  {E(row.FieldMass),9}  {F(row.MassAmplification, 4),7}  {F(row.PotentialLinear, 6),12}  {F(row.PotentialNonlinear, 6),8}  {F(row.PotentialRelShift, 4),8}  {F(row.SlopeLinear, 5),9}  {F(row.SlopeNonlinear, 5),9}");
        _output.WriteLine(sb.ToString());

        // --- linear two-body: the discrete saddle matches the analytic formula ---
        Assert.True(r.EarthMoon.SaddleRelError < 1e-3, $"earth-moon saddle rel err {r.EarthMoon.SaddleRelError}");
        Assert.True(r.EarthMoon.PotentialRelError < 1e-4, $"earth-moon potential rel err {r.EarthMoon.PotentialRelError}");
        Assert.True(r.EarthMoon.PotentialMeasured > 0.99 * r.EarthMoon.PotentialAnalytic);   // Phi(z*) strictly non-zero
        Assert.True(Math.Abs(r.EarthMoon.GradientAtAnalyticSaddle) < 1e-6,
            $"grad Phi at the analytic saddle {r.EarthMoon.GradientAtAnalyticSaddle}");
        Assert.True(r.EarthMoon.Residual < 1e-10);
        Assert.True(r.EqualMass.SaddleRelError < 1e-5, $"equal-mass saddle rel err {r.EqualMass.SaddleRelError}");
        Assert.True(r.EqualMass.PotentialRelError < 1e-4);
        Assert.True(r.SuperpositionResidual < 1e-9, $"superposition residual {r.SuperpositionResidual}");

        // --- non-linear self-gravity: convergence, mass amplification and saddle shift ---
        var nl1 = r.TwoBodyNonlinear.Single(x => Math.Abs(x.Lambda - 1.0) < 1e-12);
        Assert.True(nl1.Converged, "non-linear two-body iteration (lambda = 1) did not converge");
        Assert.True(nl1.Iterations <= 100, $"iterations {nl1.Iterations}");
        Assert.True(nl1.Residual < 1e-7, $"convergence residual {nl1.Residual}");
        Assert.True(nl1.MassAmplification > 1.2, $"mass amplification {nl1.MassAmplification}");
        Assert.True(nl1.SaddleShift > 0.5, $"saddle shift {nl1.SaddleShift}");            // moves toward the lighter mass
        Assert.True(nl1.PotentialRelShift > 0.2, $"potential shift {nl1.PotentialRelShift}");
        // the smallest coupling shifts far less than lambda = 1
        var nlSmall = r.TwoBodyNonlinear.OrderBy(x => x.Lambda).First();
        Assert.True(nlSmall.SaddleShift < 0.3 * nl1.SaddleShift);
        Assert.True(nlSmall.MassAmplification < nl1.MassAmplification);

        // --- single source: the fixed point depends on lambda / h (cutoff), not on lambda alone ---
        Gflux.Core.Experiments.G02SelfGravityRow Row(double h, double lam) =>
            r.SelfGravity.First(x => Math.Abs(x.H - h) < 1e-12 && Math.Abs(x.Lambda - lam) < 1e-12);
        var a = Row(1.0, 0.5);
        var b = Row(0.5, 0.25);                               // same lambda / h
        Assert.True(a.Converged && b.Converged);
        Assert.True(Math.Abs(a.MassAmplification - b.MassAmplification) / a.MassAmplification < 0.01,
            $"lambda/h scaling: {a.MassAmplification} vs {b.MassAmplification}");
        var c1 = Row(1.0, 1.0);
        var c2 = Row(0.5, 1.0);                               // same lambda, halved h
        Assert.True(c1.Converged && c2.Converged);
        Assert.True(c2.MassAmplification > 1.5 * c1.MassAmplification,
            $"cutoff dependence: h=1 -> {c1.MassAmplification}, h=0.5 -> {c2.MassAmplification}");
        Assert.False(Row(1.0, 3.0).Converged, "lambda/h = 3 should have no fixed point");
        Assert.False(Row(0.5, 2.0).Converged, "lambda/h = 4 should have no fixed point");

        // --- radial slope: the 1/r law survives, the amplitude is amplified ---
        var slopeRow = r.SelfGravity.First(x => Math.Abs(x.DomainRadius - 60.0) < 1e-9);
        Assert.True(Math.Abs(slopeRow.SlopeLinear + 1.0) < 0.005, $"linear slope {slopeRow.SlopeLinear}");
        Assert.True(Math.Abs(slopeRow.SlopeNonlinear + 1.0) < 0.01, $"non-linear slope {slopeRow.SlopeNonlinear}");
        Assert.True(slopeRow.PotentialRelShift > 0.3, $"Phi(r=10) shift {slopeRow.PotentialRelShift}");
    }

    // =====================================================================================================
    // 8. G03_KineticEnergyClosure
    // =====================================================================================================
    [Fact]
    public void G03_KineticEnergyClosure()
    {
        var r = Gflux.Core.Experiments.G03_KineticEnergyClosure.Run();

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G03_KineticEnergyClosure  (W = v^2 integrated from dW/dr = 2 dPhi/dr, boundary W(inf) = 0; no sqrt(2 Phi))");
        sb.AppendLine($"   integration steps: {r.IntegrationSteps} (RK4 in t = ln r, step ds = {F(r.Graph.Ds, 3)})");
        sb.AppendLine($"   max |W/(2 Phi) - 1| over r in [1.5, 300] : {E(r.MaxRatioDeviation)}");
        sb.AppendLine($"   ratio at r = 10  : {F(r.RatioAt10, 12)}");
        sb.AppendLine($"   ratio at r = 100 : {F(r.RatioAt100, 12)}");
        sb.AppendLine($"   m exponent (slope of v^2 = W)      : {F(r.MExponentDynamic, 6)}");
        sb.AppendLine($"   m exponent (slope of 2 Phi)        : {F(r.MExponentPotential, 6)}");
        sb.AppendLine($"   photon sphere                      : {F(r.PhotonSphere, 6)}  (GR 1.5)");
        sb.AppendLine($"   critical impact parameter          : {F(r.CriticalB, 6)}  (GR {F(r.GrCriticalB, 6)})");
        sb.AppendLine($"   deflection at b = 100              : {F(r.DeflectionAt100, 8)}  GR {F(r.DeflectionGrAt100, 8)}  rel.err {E(r.DeflectionRelError)}");
        sb.AppendLine($"   leading deflection coefficient     : {F(r.LeadingCoefficient, 6)}  (GR 2)");
        sb.AppendLine("   boundary-condition dependence  W(r_max) = v_inf^2 = c0:");
        sb.AppendLine("     c0      horizon    r_ph      b_c      deflection(100)  background sweep  deflection relative to background");
        foreach (var row in r.Boundary)
            sb.AppendLine($"     {F(row.VInfSquared, 3),5}  {(row.HasHorizon ? F(row.HorizonRadius, 6) : "   none"),8}  {F(row.PhotonSphere, 6),7}  {F(row.CriticalB, 6),7}  {F(row.DeflectionAt100, 8),12}  {F(row.BackgroundSweep, 6),16}  {F(row.DeflectionRelative, 8),20}");
        _output.WriteLine(sb.ToString());

        // 1. the dynamical integration reproduces the kinetic-energy closure
        Assert.True(r.MaxRatioDeviation < 1e-5, $"max ratio deviation {r.MaxRatioDeviation}");
        Assert.True(Math.Abs(r.RatioAt10 - 1.0) < 1e-5, $"ratio(10) {r.RatioAt10}");
        Assert.True(Math.Abs(r.RatioAt100 - 1.0) < 1e-5, $"ratio(100) {r.RatioAt100}");

        // 2. m exponent and optics from the dynamically obtained flow match G01 / GR
        Assert.InRange(r.MExponentDynamic, 0.998, 1.002);
        Assert.True(Math.Abs(r.MExponentDynamic - r.MExponentPotential) < 1e-5);
        Assert.True(Math.Abs(r.PhotonSphere - 1.5) / 1.5 < 1e-3, $"r_ph {r.PhotonSphere}");
        Assert.True(Math.Abs(r.CriticalB - r.GrCriticalB) / r.GrCriticalB < 1e-3, $"b_c {r.CriticalB}");
        Assert.True(r.DeflectionRelError < 5e-4, $"deflection rel err {r.DeflectionRelError}");
        Assert.InRange(r.LeadingCoefficient, 1.999, 2.002);

        // 3. the closure 1/2 v^2 = Phi is equivalent to the boundary condition c0 = 0
        var b0 = r.Boundary[0];
        Assert.Equal(0.0, b0.VInfSquared);
        Assert.True(Math.Abs(b0.CriticalB - r.GrCriticalB) / r.GrCriticalB < 1e-3);
        Assert.False(b0.HasHorizon);                    // at c0 = 0 the crossing v^2 = 1 lies inside r < r0
        var b1 = r.Boundary[1];
        Assert.Equal(0.01, b1.VInfSquared);
        Assert.True(b1.HasHorizon);
        Assert.True(Math.Abs(b1.HorizonRadius - 1.0 / 0.99) / (1.0 / 0.99) < 1e-3, $"horizon {b1.HorizonRadius}");
        Assert.True(b1.CriticalB / b0.CriticalB > 1.005, $"b_c shift {b1.CriticalB / b0.CriticalB}");
        Assert.True(Math.Abs(b1.CriticalB / b0.CriticalB - Math.Pow(0.99, -1.5)) < 0.01);
        Assert.True(Math.Abs(b1.DeflectionRelative - b0.DeflectionRelative) / b0.DeflectionRelative > 5e-3,
            $"relative deflection shift {b1.DeflectionRelative} vs {b0.DeflectionRelative}");
    }

    // =====================================================================================================
    // 9. G04_RiverMetricAndShapiroDelay  (acoustic / Unruh metric from the solved flow)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G04Result> G04Shared =
        new(() => Gflux.Core.Experiments.G04_RiverMetricAndCutoff.Run());

    [Fact]
    public void G04_RiverMetricAndShapiroDelay()
    {
        var r = G04Shared.Value;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G04_RiverMetricAndShapiroDelay  (Unruh acoustic metric from the G03 flow v = sqrt(W), c = 1)");
        sb.AppendLine("     r/r_s      v        g_tt        g_tr   dtau/dt   coord_in  coord_out  local_in  local_out  round_trip   |rt-c|    null_res");
        foreach (var m in r.Metric)
            sb.AppendLine($"   {F(m.R, 3),7}  {F(m.V, 6)}  {F(m.Gtt, 6),9}  {F(m.Gtr, 6)}  {F(m.DtauDt, 7),8}  {F(m.CoordInward, 6),8}  {F(m.CoordOutward, 6),9}  {F(m.LocalInward, 7),8}  {F(m.LocalOutward, 7),9}  {F(m.RoundTripLocal, 9),10}  {E(m.RoundTripResidual),8}  {E(m.NullResidual),8}");
        sb.AppendLine($"   horizon (v = c): r_h = {F(r.HorizonRadius, 8)}   |v^2(r_h) - 1| = {E(r.HorizonV2Residual)}");
        sb.AppendLine($"   Shapiro delay (r from rRef to rRef, rRef = {F(r.Shapiro[0].RRef, 0)} r_s):");
        sb.AppendLine("        b      delay_flow     delay_GR    delay_weak   flow-vs-GR   weak-vs-GR");
        foreach (var s in r.Shapiro)
            sb.AppendLine($"   {F(s.B, 1),5}   {F(s.DelayFlow, 8),12}  {F(s.DelayGr, 9),10}  {F(s.DelayWeak, 9),11}   {E(s.RelErrFlowVsGr),9}   {E(s.RelErrWeakVsGr),9}");
        _output.WriteLine(sb.ToString());

        // 1. the update rule xdot = v_fluid + c n_hat and the null cone of the Unruh metric agree
        Assert.All(r.Metric, m =>
        {
            Assert.True(m.NullResidual < 1e-12, $"r={m.R}: null residual {m.NullResidual}");
            Assert.True(m.RoundTripResidual < 1e-12, $"r={m.R}: round-trip residual {m.RoundTripResidual}");
            Assert.Equal(-(1.0 - m.V * m.V), m.Gtt);          // g_00 = -(c^2 - v^2)
            Assert.Equal(m.V, m.Gtr);                          // g_0r = +v for the inward fluid
            Assert.Equal(Math.Sqrt(1.0 - m.V * m.V), m.DtauDt, 12);
            Assert.True(Math.Abs(m.CoordInward - (1.0 + m.V)) < 1e-12);
            Assert.True(Math.Abs(m.CoordOutward - (1.0 - m.V)) < 1e-12);
            // local static-frame speeds c/(1 - u) inward, c/(1 + u) outward
            double u = m.V;
            Assert.True(Math.Abs(m.LocalInward - 1.0 / (1.0 - u)) / (1.0 / (1.0 - u)) < 1e-5,
                $"r={m.R}: local inward {m.LocalInward} vs {1.0 / (1.0 - u)}");
            Assert.True(Math.Abs(m.LocalOutward - 1.0 / (1.0 + u)) / (1.0 / (1.0 + u)) < 1e-5,
                $"r={m.R}: local outward {m.LocalOutward} vs {1.0 / (1.0 + u)}");
        });

        // 2. the horizon where v = c sits just inside the grid's inner radius (r_h = 0.9999 r_s)
        Assert.InRange(r.HorizonRadius, 0.999, 1.0);
        Assert.True(r.HorizonV2Residual < 1e-9, $"v^2(r_h) - 1 = {r.HorizonV2Residual}");

        // 3. Shapiro delay from the solved flow matches exact Schwarzschild, far better than the weak field
        Assert.Equal(2, r.Shapiro.Length);
        Assert.All(r.Shapiro, s =>
        {
            Assert.True(s.RelErrFlowVsGr < 2e-3, $"b={s.B}: flow vs GR {s.RelErrFlowVsGr}");
            Assert.True(s.RelErrWeakVsGr > 5e-2, $"b={s.B}: weak vs GR {s.RelErrWeakVsGr}");
            Assert.True(s.DelayFlow > s.DelayWeak);
        });
        Assert.True(r.Shapiro[0].DelayGr > 11.5 && r.Shapiro[0].DelayGr < 13.0, $"GR delay b=10: {r.Shapiro[0].DelayGr}");
        Assert.True(r.Shapiro[1].DelayGr > 6.5 && r.Shapiro[1].DelayGr < 7.5, $"GR delay b=100: {r.Shapiro[1].DelayGr}");
    }

    // =====================================================================================================
    // 10. G04_RegularizedCore  (finite-radius source r0, grid convergence, interior and optics)
    // =====================================================================================================
    [Fact]
    public void G04_RegularizedCore()
    {
        var r = G04Shared.Value;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G04_RegularizedCore  (uniform-density sphere of radius r0, mass M = 0.5, lambda = 1)");
        sb.AppendLine(" non-linear self-gravity on the axisymmetric mesh (M_eff/M vs grid spacing):");
        sb.AppendLine("   r0      h    converged iters   residual   source M   field M   M_eff/M   1/(1-lM/2r0)   1/(1-0.6lM/r0)   c_eff");
        foreach (var x in r.CoreSelfGravity)
            sb.AppendLine($"  {F(x.CoreRadius, 2),4}  {F(x.H, 2),4}   {x.Converged,-5}  {x.Iterations,4}  {E(x.Residual),9}   {F(x.SourceMass, 6)}   {F(x.FieldMass, 6)}   {F(x.MassAmplification, 5),7}   {F(x.AnalyticHardCore, 5),9}   {F(x.AnalyticUniformSphere, 5),10}      {F(x.EffectiveCoefficient, 4)}");
        sb.AppendLine(" coupling sweep at r0 = 2 r_s, h = 0.5 r_s:");
        sb.AppendLine("   lambda  converged iters   residual   M_eff/M");
        foreach (var x in r.Coupling)
            sb.AppendLine($"  {F(x.Lambda, 2),5}   {x.Converged,-5}  {x.Iterations,4}  {E(x.Residual),9}   {F(x.MassAmplification, 4)}");
        sb.AppendLine(" linear regularized core on the shell graph (r = 0.01 .. 4.85e6):");
        sb.AppendLine("    r0   horizon     r_h        v^2(0.01)   r_ph      b_c        defl(2.5)    defl(3)      defl(10)     defl(100)");
        foreach (var x in r.CoreStructure)
            sb.AppendLine($"  {F(x.CoreRadius, 2),4}  {x.HasHorizon,-5}  {(x.HasHorizon ? F(x.HorizonRadius, 6) : "  none  "),9}   {F(x.V2Inner, 5),7}   {F(x.PhotonSphere, 5),7}  {F(x.CriticalB, 6),8}   {F(x.DeflectionAt2p5, 6),9}  {F(x.DeflectionAt3, 6),9}  {F(x.DeflectionAt10, 7),10}  {F(x.DeflectionAt100, 7),10}");
        sb.AppendLine("   GR reference deflections: b=2.5 captured, b=3: 1.719388, b=10: 0.236136, b=100: 0.020300");
        _output.WriteLine(sb.ToString());

        // --- grid convergence for a resolved core ---
        Gflux.Core.Experiments.G04CoreSelfGravityRow Core(double r0, double h) =>
            r.CoreSelfGravity.First(x => Math.Abs(x.CoreRadius - r0) < 1e-12 && Math.Abs(x.H - h) < 1e-12);

        Assert.All(r.CoreSelfGravity, x => Assert.True(Math.Abs(x.SourceMass - 0.5) < 1e-3, $"source mass {x.SourceMass}"));
        Assert.All(r.CoreSelfGravity, x => Assert.True(x.Converged, $"r0={x.CoreRadius} h={x.H} did not converge"));

        var c20 = Core(2.0, 1.0); var c21 = Core(2.0, 0.5);
        Assert.True(Math.Abs(c20.MassAmplification - c21.MassAmplification) / c21.MassAmplification < 0.02,
            $"r0=2 grid convergence: {c20.MassAmplification} vs {c21.MassAmplification}");
        Assert.True(Math.Abs(c21.MassAmplification - c21.AnalyticHardCore) / c21.AnalyticHardCore < 0.02,
            $"r0=2 vs analytic 1/(1-lM/2r0): {c21.MassAmplification} vs {c21.AnalyticHardCore}");
        var c11 = Core(1.0, 0.5);
        Assert.True(Math.Abs(c11.MassAmplification - c11.AnalyticHardCore) / c11.AnalyticHardCore < 0.02,
            $"r0=1 vs analytic: {c11.MassAmplification} vs {c11.AnalyticHardCore}");

        // amplification decreases with core radius
        var c05 = Core(0.5, 0.5); var c025 = Core(0.25, 0.5);
        Assert.True(c21.MassAmplification < c11.MassAmplification);
        Assert.True(c11.MassAmplification < c05.MassAmplification);
        Assert.True(c05.MassAmplification < c025.MassAmplification);

        // an unresolved core (r0 = 0.25 r_s with h = 1 and 0.5) still depends on the grid
        var u1 = Core(0.25, 1.0); var u2 = Core(0.25, 0.5);
        Assert.True(Math.Abs(u1.MassAmplification - u2.MassAmplification) / u2.MassAmplification > 0.3,
            $"unresolved core: h=1 -> {u1.MassAmplification}, h=0.5 -> {u2.MassAmplification}");

        // --- coupling sweep: runaway threshold below the analytic 2 r0 / M = 8 ---
        Gflux.Core.Experiments.G04CouplingRow Coup(double lam) =>
            r.Coupling.First(x => Math.Abs(x.Lambda - lam) < 1e-12);
        Assert.True(Coup(6.0).Converged && Coup(6.2).Converged, "lambda = 6.0 / 6.2 should have a fixed point");
        Assert.False(Coup(6.4).Converged, "lambda = 6.4 should be past the threshold");
        Assert.False(Coup(7.0).Converged, "lambda = 7.0 should be past the threshold");
        Assert.True(Coup(1.0).MassAmplification < Coup(4.0).MassAmplification);
        Assert.True(Coup(4.0).MassAmplification < Coup(6.0).MassAmplification);

        // --- interior structure and optics of the regularized core ---
        Gflux.Core.Experiments.G04CoreStructureRow Struct(double r0) =>
            r.CoreStructure.First(x => Math.Abs(x.CoreRadius - r0) < 1e-12);

        foreach (double rc in new[] { 0.25, 0.5, 1.0 })
        {
            var s = Struct(rc);
            Assert.True(s.HasHorizon, $"r0={rc}: horizon expected");
            Assert.True(Math.Abs(s.HorizonRadius - 1.0) < 1e-3, $"r0={rc}: horizon {s.HorizonRadius}");
            Assert.True(Math.Abs(s.PhotonSphere - 1.5) / 1.5 < 1e-3, $"r0={rc}: photon sphere {s.PhotonSphere}");
            Assert.True(Math.Abs(s.CriticalB - 1.5 * Math.Sqrt(3.0)) / (1.5 * Math.Sqrt(3.0)) < 1e-3, $"r0={rc}: b_c {s.CriticalB}");
            Assert.True(Math.Abs(s.DeflectionAt3 - s.GrDeflectionAt3) / s.GrDeflectionAt3 < 1e-3);
            Assert.True(Math.Abs(s.DeflectionAt10 - s.GrDeflectionAt10) / s.GrDeflectionAt10 < 1e-3);
            Assert.True(Math.Abs(s.DeflectionAt100 - s.GrDeflectionAt100) / s.GrDeflectionAt100 < 1e-3);
            Assert.True(double.IsNaN(s.DeflectionAt2p5));          // b < b_c: captured, as in GR
        }

        // r0 = 2 r_s > 1.5 r_s: the horizon vanishes, there is no photon sphere, and b = 2.5 escapes
        var big = Struct(2.0);
        Assert.False(big.HasHorizon, "r0 = 2 r_s should have no horizon (v < c everywhere)");
        Assert.True(big.V2Inner < 0.8, $"r0=2: v^2(0.01) = {big.V2Inner}");
        Assert.True(big.CriticalB < 0.05, $"r0=2: no photon sphere, b_c = {big.CriticalB}");
        Assert.True(double.IsNaN(big.GrDeflectionAt2p5));
        Assert.True(big.DeflectionAt2p5 > 2.0 && big.DeflectionAt2p5 < 3.5, $"r0=2: defl(2.5) = {big.DeflectionAt2p5}");
        Assert.True(Math.Abs(big.DeflectionAt3 - big.GrDeflectionAt3) / big.GrDeflectionAt3 < 1e-3);
        Assert.True(Math.Abs(big.DeflectionAt10 - big.GrDeflectionAt10) / big.GrDeflectionAt10 < 1e-3);
        Assert.True(Math.Abs(big.DeflectionAt100 - big.GrDeflectionAt100) / big.GrDeflectionAt100 < 1e-3);
    }

    // =====================================================================================================
    // 11. G05_HorizonEchoes  (time-domain scalar waves: ringdown vs echoes)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G05Result> G05Shared =
        new(() => Gflux.Core.Experiments.G05_HorizonEchoes.Run());

    [Fact]
    public void G05_HorizonEchoes()
    {
        var r = G05Shared.Value;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"G05_HorizonEchoes  (leapfrog scalar wave, h = {F(r.H, 3)}, dt = {F(r.Dt, 3)}, sigma = {F(r.Sigma, 2)}, r_init = {F(r.RInit, 1)}, r_obs = {F(r.RObs, 1)}, x_init = {F(r.XInit, 4)}, x_obs = {F(r.XObs, 4)})");
        sb.AppendLine($"   GR (ell = 2) main ringdown peak: t = {F(r.MainPeakTimeGrL2, 3)}, envelope = {F(r.MainPeakAmpGrL2, 4)}");
        sb.AppendLine("   case                 r0      l  boundary                       echo?  t_main   t_echo   delay   2 int dr/f  rel.err   A_echo/A_main  pre-echo |D|   env(D)@80  env(GR)@80");
        foreach (var x in r.Rows)
            sb.AppendLine($"   {x.Case,-19} {F(x.CoreRadius, 3),5}  {x.Ell}  {x.InnerBoundary,-27} {x.EchoDetected,-6} {F(x.MainPeakTime, 2),6}  {F(x.EchoPeakTime, 2),6}  {F(x.EchoDelay, 3),6}  {F(x.AnalyticRoundTrip, 3),6}   {E(x.DelayRelError),8}   {F(x.EchoAmplitudeRatio, 4),8}    {E(x.PreEchoDeviation),9}   {F(x.TailEnvelopeAt80, 5),8}  {F(x.GrTailEnvelopeAt80, 5),8}");
        sb.AppendLine("   horizonless regular core r0 = 2 r_s:");
        sb.AppendLine("     ell   GR peak t/amp        core peak t/amp       A_core/A_GR   core env@120  GR env@120   x(2)-x(0)");
        foreach (var h in r.Horizonless)
            sb.AppendLine($"      {h.Ell}    {F(h.GrMainTime, 2),5} / {F(h.GrMainAmp, 4),6}     {F(h.CoreMainTime, 2),5} / {F(h.CoreMainAmp, 4),6}      {F(h.AmplitudeRatio, 4),8}     {F(h.CoreTailAt120, 5),9}     {F(h.GrTailAt120, 5),8}     {F(h.TortoiseToCentre, 4)}");
        sb.AppendLine($"   tortoise delay difference t_echo(1.001) - t_echo(1.05) = {F(r.TortoiseDiffMeasured, 3)}  vs analytic {F(r.TortoiseDiffAnalytic, 3)}");
        sb.AppendLine($"   log-divergence fit: slope of t_echo vs x(r0) = {F(r.LogSlopeMeasured, 4)}  (tortoise -2.0000)");
        sb.AppendLine($"   closed-cavity energy drift over {r.StabilitySteps} steps: {E(r.StabilityDrift)}");
        _output.WriteLine(sb.ToString());

        Gflux.Core.Experiments.G05EchoRow Row(string c, double r0, int ell) =>
            r.Rows.First(x => x.Case == c && Math.Abs(x.CoreRadius - r0) < 1e-9 && x.Ell == ell);

        // 1. GR baseline ringdown
        Assert.InRange(r.MainPeakTimeGrL2, 42.5, 45.0);
        Assert.InRange(r.MainPeakAmpGrL2, 0.35, 0.55);

        // 2. reflecting core: echoes appear; pre-echo signal equals GR; delay tracks the tortoise round trip
        var e1 = Row("reflecting_core", 1.001, 2);
        Assert.True(e1.EchoDetected, "r0 = 1.001 mirror: echo expected");
        Assert.True(e1.PreEchoDeviation < 1e-4, $"r0=1.001 pre-echo |D| = {e1.PreEchoDeviation}");
        Assert.True(e1.DelayRelError < 0.30, $"r0=1.001 echo delay rel err {e1.DelayRelError}");
        Assert.True(e1.EchoAmplitudeRatio > 0.3, $"echo amplitude ratio {e1.EchoAmplitudeRatio}");
        Assert.True(e1.TailEnvelopeAt80 > 20.0 * e1.GrTailEnvelopeAt80,
            $"tail re-brightening: {e1.TailEnvelopeAt80} vs GR {e1.GrTailEnvelopeAt80}");

        var e2 = Row("reflecting_core", 1.05, 2);
        Assert.True(e2.EchoDetected);
        Assert.True(e2.DelayRelError < 0.45, $"r0=1.05 echo delay rel err {e2.DelayRelError}");
        Assert.True(e2.EchoAmplitudeRatio > 0.3);
        Assert.True(e2.TailEnvelopeAt80 > 5.0 * e2.GrTailEnvelopeAt80);

        // delay shrinks monotonically as the mirror moves out to the photon sphere
        var e3 = Row("reflecting_core", 1.2, 2);
        var e4 = Row("reflecting_core", 1.5, 2);
        Assert.True(e1.EchoDelay > e2.EchoDelay && e2.EchoDelay > e3.EchoDelay && e3.EchoDelay > e4.EchoDelay);
        Assert.True(e4.EchoDelay < 2.0, $"r0=1.5 (mirror at photon sphere) echo delay {e4.EchoDelay}");

        // 3. tortoise differences match; log divergence slope close to -2
        Assert.True(Math.Abs(r.TortoiseDiffMeasured - r.TortoiseDiffAnalytic) / r.TortoiseDiffAnalytic < 0.10,
            $"tortoise difference {r.TortoiseDiffMeasured} vs {r.TortoiseDiffAnalytic}");
        Assert.True(Math.Abs(r.LogSlopeMeasured + 2.0) < 0.35, $"log slope {r.LogSlopeMeasured}");

        // 4. the G04 core as it is (horizon inside the core for r0 < 1.5): no echo train
        foreach (double r0 in new[] { 1.001, 1.05, 1.2, 1.5 })
        {
            var a = Row("G04_core_as_is", r0, 2);
            Assert.False(a.EchoDetected, $"r0={r0}: the as-is G04 core should not show echoes (ratio {a.EchoAmplitudeRatio})");
            Assert.True(a.EchoAmplitudeRatio < 0.12, $"r0={r0}: as-is ratio {a.EchoAmplitudeRatio}");
        }

        // 5. horizonless regular core r0 = 2 r_s: prompt reflected pulse, no horizon, no echo train
        var h2 = r.Horizonless.First(x => x.Ell == 2);
        var h0 = r.Horizonless.First(x => x.Ell == 0);
        Assert.True(h0.AmplitudeRatio > 2.0, $"ell=0 horizonless amplitude ratio {h0.AmplitudeRatio}");
        Assert.True(h2.AmplitudeRatio > 1.0, $"ell=2 horizonless amplitude ratio {h2.AmplitudeRatio}");
        Assert.True(Math.Abs(h0.CoreMainTime - h0.GrMainTime) < 4.0, $"ell=0 prompt reflection time {h0.CoreMainTime}");
        Assert.True(h0.CoreTailAt120 < 3.0 * h0.GrTailAt120 + 1e-3, $"ell=0 tail {h0.CoreTailAt120} vs GR {h0.GrTailAt120}");
        Assert.True(h2.CoreTailAt120 < 3.0 * h2.GrTailAt120 + 1e-3, $"ell=2 tail {h2.CoreTailAt120} vs GR {h2.GrTailAt120}");

        // 6. numerical stability: closed cavity conserves the discrete energy
        Assert.True(r.StabilityDrift < 1e-6, $"closed-cavity energy drift {r.StabilityDrift}");
    }

    // =====================================================================================================
    // 12. G06_SpinAndVortexFlow  (rotating acoustic draining-bathtub flow vs Kerr)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G06Result> G06Shared =
        new(() => Gflux.Core.Experiments.G06_SpinAndVortexFlow.Run());

    [Fact]
    public void G06_SpinAndVortexFlow()
    {
        var r = G06Shared.Value;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G06_SpinAndVortexFlow  (equatorial flow v = -v_r r-hat + v_phi phi-hat, r_s = 2M = 1, M = 0.5; c = 1)");
        sb.AppendLine("   profile / frame dragging (chi = 0.5):");
        sb.AppendLine("     profile        r      v_r      v_phi     Omega_flow   omega_Kerr   Omega/omega_K   vorticity    dtau/dt");
        foreach (var x in r.Profiles.Where(x => Math.Abs(x.Chi - 0.5) < 1e-12))
            sb.AppendLine($"     {x.Profile,-12} {F(x.R, 4),5}  {F(x.Vr, 6)}  {F(x.Vphi, 7)}  {F(x.OmegaFlow, 8)}  {F(x.OmegaKerr, 8)}  {F(x.RatioOmega, 9),9}   {E(x.Vorticity, 3),10}  {F(x.DtauDt, 6)}");
        sb.AppendLine("   horizon (v_r = c) and ergosphere (|v| = c) vs Kerr:");
        sb.AppendLine("     profile      chi    r_h        r_erg      Kerr r_+    Kerr r_erg(eq)");
        foreach (var x in r.Ergosphere)
            sb.AppendLine($"     {x.Profile,-12} {F(x.Chi, 2),4}   {F(x.HorizonRadius, 6)}   {F(x.ErgosphereRadius, 6)}   {F(x.KerrHorizon, 6)}    {F(x.KerrErgosphereEquatorial, 6)}");
        sb.AppendLine("   Sagnac loop  Delta t = t_retro - t_pro  (Kerr exact 8 pi M a / [r (1 - 2M/r)]):");
        sb.AppendLine("     profile      chi    r/r_s   t_pro     t_retro    Delta t    Kerr      rel.err");
        foreach (var x in r.Sagnac)
            sb.AppendLine($"     {x.Profile,-12} {F(x.Chi, 2),4}   {F(x.R, 4),5}   {F(x.TPrograde, 6)}   {F(x.TRetrograde, 7)}   {F(x.DeltaT, 8)}  {F(x.DeltaTKerr, 8)}  {E(x.RelErr, 3)}");
        sb.AppendLine("   prograde / retrograde photon spheres and critical impact parameters (r_s units; Kerr = 0.5 x M units):");
        sb.AppendLine("     profile      chi    b_c+      r_ph+     b_c-      r_ph-     Kerr b_c+  Kerr r_ph+  Kerr b_c-  Kerr r_ph-");
        foreach (var x in r.Photons)
            sb.AppendLine($"     {x.Profile,-12} {F(x.Chi, 2),4}   {F(x.BcPrograde, 6)}   {F(x.RphPrograde, 6)}   {F(x.BcRetrograde, 7)}   {F(x.RphRetrograde, 6)}   {F(x.KerrBcPrograde, 6)}    {F(x.KerrRphPrograde, 6)}    {F(x.KerrBcRetrograde, 7)}   {F(x.KerrRphRetrograde, 6)}");
        sb.AppendLine($"   static check (v_phi = 0): b_c = {F(r.StaticBcPrograde, 6)} (exact 2.598076), r_ph = {F(r.StaticRphPrograde, 6)} (exact 1.5)");
        sb.AppendLine($"   vorticity: max |omega_z| of the vortex profile = {E(r.VortexVorticityMax)}; Kerr-matched omega_z(r=2) = {E(r.KerrProfileVorticityAt2)}");
        sb.AppendLine($"   Omega_vortex / omega_Kerr at r = 10 / 20 r_s (chi = 0.5): {F(r.OmegaRatioAt10, 4)} / {F(r.OmegaRatioAt20, 4)}");
        _output.WriteLine(sb.ToString());

        Gflux.Core.Experiments.G06ProfileRow Prof(string name, double chi, double rr) =>
            r.Profiles.First(x => x.Profile == name && Math.Abs(x.Chi - chi) < 1e-12 && Math.Abs(x.R - rr) < 1e-9);
        Gflux.Core.Experiments.G06ErgosphereRow Erg(string name, double chi) =>
            r.Ergosphere.First(x => x.Profile == name && Math.Abs(x.Chi - chi) < 1e-12);
        Gflux.Core.Experiments.G06SagnacRow Sag(string name, double chi, double rr) =>
            r.Sagnac.First(x => x.Profile == name && Math.Abs(x.Chi - chi) < 1e-12 && Math.Abs(x.R - rr) < 1e-9);
        Gflux.Core.Experiments.G06PhotonRow Pho(string name, double chi) =>
            r.Photons.First(x => x.Profile == name && Math.Abs(x.Chi - chi) < 1e-12);

        // 1. static check (chi = 0 reproduces the known Schwarzschild / G01 values)
        Assert.True(Math.Abs(r.StaticBcPrograde - 2.598076) < 1e-3, $"static b_c {r.StaticBcPrograde}");
        Assert.True(Math.Abs(r.StaticRphPrograde - 1.5) < 0.02, $"static r_ph {r.StaticRphPrograde}");

        // 2. Kerr-matched profile reproduces omega_Kerr by construction; the vortex does not
        foreach (double rr in new[] { 2.0, 5.0, 10.0, 20.0 })
        {
            var k = Prof("kerr_matched", 0.5, rr);
            Assert.True(Math.Abs(k.RatioOmega - 1.0) < 1e-12, $"kerr-matched Omega/omega_Kerr at r={rr}: {k.RatioOmega}");
        }
        // vortex: Omega ~ 1/r^2 vs omega_Kerr ~ 1/r^3 -> the ratio grows proportional to r
        Assert.InRange(r.OmegaRatioAt10, 9.0, 11.0);
        Assert.True(Math.Abs(r.OmegaRatioAt10 / r.OmegaRatioAt20 - 0.5) < 0.02,
            $"vortex ratio scaling: {r.OmegaRatioAt10} / {r.OmegaRatioAt20}");

        // 3. vorticity: the 1/r vortex is irrotational; the Kerr-matched flow necessarily has vorticity
        Assert.True(r.VortexVorticityMax < 1e-12, $"vortex vorticity {r.VortexVorticityMax}");
        Assert.True(Math.Abs(r.KerrProfileVorticityAt2) > 1e-3, $"Kerr-matched vorticity {r.KerrProfileVorticityAt2}");

        // 4. horizon (v_r = c) is spin-independent at r_s; the acoustic ergosphere lies outside it
        foreach (double chi in new[] { 0.0, 0.25, 0.5, 0.9 })
        {
            foreach (double rr in new[] { 1.01, 1.5, 2.0, 5.0, 10.0 })
            {
                var p = Prof("vortex", chi, rr);
                Assert.True(Math.Abs(p.Vr - Math.Sqrt(1.0 / rr)) < 1e-12);
            }
            var ev = Erg("vortex", chi); var ek = Erg("kerr_matched", chi);
            Assert.True(Math.Abs(ev.HorizonRadius - 1.0) < 1e-6, $"horizon {ev.HorizonRadius}");
            Assert.True(Math.Abs(ek.HorizonRadius - 1.0) < 1e-6);
            if (chi == 0.0)
            {
                Assert.True(Math.Abs(ev.ErgosphereRadius - 1.0) < 1e-6);
                Assert.True(Math.Abs(ek.ErgosphereRadius - 1.0) < 1e-6);
            }
            else
            {
                Assert.True(ev.ErgosphereRadius > 1.001, $"chi={chi}: vortex ergosphere {ev.ErgosphereRadius}");
                Assert.True(ek.ErgosphereRadius > 1.001, $"chi={chi}: kerr-matched ergosphere {ek.ErgosphereRadius}");
                Assert.True(ev.KerrHorizon < ev.HorizonRadius, $"chi={chi}: Kerr horizon {ev.KerrHorizon} vs acoustic {ev.HorizonRadius}");
                Assert.True(ev.KerrErgosphereEquatorial < ev.ErgosphereRadius - 1e-3,
                    $"chi={chi}: Kerr equatorial ergosphere {ev.KerrErgosphereEquatorial} vs acoustic {ev.ErgosphereRadius}");
            }
        }

        // 5. Sagnac: chi = 0 -> zero; Kerr-matched matches Kerr to < 1 %; the vortex is off by ~ r/(2M)
        Assert.True(Math.Abs(Sag("vortex", 0.0, 10.0).DeltaT) < 1e-12);
        Assert.True(Math.Abs(Sag("kerr_matched", 0.0, 10.0).DeltaT) < 1e-12);
        var sk10 = Sag("kerr_matched", 0.5, 10.0);
        var sk5 = Sag("kerr_matched", 0.5, 5.0);
        Assert.True(Math.Abs(sk10.RelErr) < 0.01, $"kerr-matched Sagnac r=10: {sk10.RelErr}");
        Assert.True(Math.Abs(sk5.RelErr) < 0.01, $"kerr-matched Sagnac r=5: {sk5.RelErr}");
        var sv10 = Sag("vortex", 0.5, 10.0);
        var sv5 = Sag("vortex", 0.5, 5.0);
        Assert.True(sv10.RelErr > 5.0, $"vortex Sagnac r=10 rel err {sv10.RelErr}");
        Assert.True(sv5.RelErr > 3.0, $"vortex Sagnac r=5 rel err {sv5.RelErr}");
        // the vortex overestimate scales with r: Delta t_vortex / Delta t_Kerr ~ r / (2M) = r / r_s
        double ratio10 = sv10.DeltaT / sv10.DeltaTKerr;
        double ratio5 = sv5.DeltaT / sv5.DeltaTKerr;
        Assert.InRange(ratio10, 9.0, 11.0);
        Assert.InRange(ratio5, 4.5, 5.5);
        Assert.True(Math.Abs(ratio10 / ratio5 - 2.0) < 0.05,
            $"vortex Sagnac scaling: {ratio10} vs {ratio5}");

        // 6. photon spheres / critical impact parameters (chi = 0.5)
        var pv = Pho("vortex", 0.5); var pk = Pho("kerr_matched", 0.5);
        Assert.True(Math.Abs(pk.BcPrograde - pk.KerrBcPrograde) / pk.KerrBcPrograde < 0.05,
            $"kerr-matched b_c+ {pk.BcPrograde} vs Kerr {pk.KerrBcPrograde}");
        Assert.True(Math.Abs(pk.BcRetrograde - pk.KerrBcRetrograde) / Math.Abs(pk.KerrBcRetrograde) < 0.03,
            $"kerr-matched b_c- {pk.BcRetrograde} vs Kerr {pk.KerrBcRetrograde}");
        Assert.True(Math.Abs(pk.RphPrograde - pk.KerrRphPrograde) / pk.KerrRphPrograde < 0.10,
            $"kerr-matched r_ph+ {pk.RphPrograde} vs Kerr {pk.KerrRphPrograde}");
        Assert.True(Math.Abs(pk.RphRetrograde - pk.KerrRphRetrograde) / pk.KerrRphRetrograde < 0.03,
            $"kerr-matched r_ph- {pk.RphRetrograde} vs Kerr {pk.KerrRphRetrograde}");
        Assert.True(Math.Abs(pv.BcPrograde - pv.KerrBcPrograde) / pv.KerrBcPrograde < 0.10,
            $"vortex b_c+ {pv.BcPrograde} vs Kerr {pv.KerrBcPrograde}");
        Assert.True(Math.Abs(pv.BcRetrograde - pv.KerrBcRetrograde) / Math.Abs(pv.KerrBcRetrograde) < 0.15,
            $"vortex b_c- {pv.BcRetrograde} vs Kerr {pv.KerrBcRetrograde}");
        // rotating: the prograde critical b is always smaller than the retrograde one
        Assert.True(pk.BcPrograde < -pk.BcRetrograde);
        Assert.True(pv.BcPrograde < -pv.BcRetrograde);

        // 7. chi = 0: prograde = retrograde = static values (b_c- is stored signed negative)
        var z = Pho("vortex", 0.0);
        Assert.True(Math.Abs(z.BcPrograde + z.BcRetrograde) < 1e-6);
        Assert.True(Math.Abs(z.BcPrograde - 2.598076) < 1e-3);
    }

    // =====================================================================================================
    // 13. G07_TwoBodyDynamics  (perihelion precession, two-body orbits, naive retardation)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G07Result> G07Shared =
        new(() => Gflux.Core.Experiments.G07_TwoBodyDynamics.Run());

    [Fact]
    public void G07_TwoBodyDynamics()
    {
        var r = G07Shared.Value;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G07_TwoBodyDynamics — Task 1: perihelion precession per orbit (r_s = 2GM/c^2 = 1, 10 orbits)");
        sb.AppendLine("      a    e     p       model                 L          E          dphi/orbit   3pi rs/[a(1-e^2)]  ratio   vs exact GR   |dE|/E");
        foreach (var x in r.Precession)
            sb.AppendLine($"   {F(x.A, 1),5}  {F(x.Ecc, 1)}  {F(x.P, 6),6}  {x.Model,-19}  {F(x.SpecificL, 5),7}  {F(x.Energy, 8),9}  {F(x.PrecessionPerOrbit, 7),10}   {F(x.WeakEinstein, 7),12}        {F(x.RatioToWeak, 5)}   {E(x.RelativeToExactGr),9}   {E(x.EnergyDrift)}");
        sb.AppendLine("Task 2: two-body orbits, d = 20 r_s, 10 orbits (G = 1, r_s = 1)");
        sb.AppendLine("     case         mode           T_meas      T_Kepler    COM drift   E0            dE          dL          a0       a_end     da/a/orbit  Ft/Fr");
        foreach (var x in r.TwoBody)
            sb.AppendLine($"   {x.Case,-11}  {x.Mode,-13}  {F(x.PeriodMeasured, 4),9}  {F(x.PeriodKepler, 4),9}  {E(x.ComDrift),9}  {F(x.Energy0, 7),11}  {E(x.EnergyChange),9}  {E(x.AngularMomentumChange),9}  {F(x.SemiMajorStart, 5),7}  {F(x.SemiMajorEnd, 6),8}  {F(x.SemiMajorRelDriftPerOrbit, 6),9}  {F(x.TangentialOverRadial, 5)}");
        _output.WriteLine(sb.ToString());

        Gflux.Core.Experiments.G07PrecessionRow Pre(double a, double e, string model) =>
            r.Precession.First(x => Math.Abs(x.A - a) < 1e-9 && Math.Abs(x.Ecc - e) < 1e-12 && x.Model == model);
        Gflux.Core.Experiments.G07TwoBodyRow Two(string cs, string mode) =>
            r.TwoBody.First(x => x.Case == cs && x.Mode == mode);

        // ---- Task 1 ----
        foreach (double e in new[] { 0.2, 0.5 })
        {
            foreach (double a in new[] { 20.0, 50.0, 100.0 })
            {
                var nw = Pre(a, e, "newtonian");
                var fl = Pre(a, e, "acoustic_flow");
                var gr = Pre(a, e, "schwarzschild_exact");
                Assert.True(Math.Abs(nw.PrecessionPerOrbit) < 1e-4, $"newtonian precession {nw.PrecessionPerOrbit}");
                Assert.True(fl.PrecessionPerOrbit > 0.0);
                Assert.True(Math.Abs(fl.PrecessionPerOrbit - gr.PrecessionPerOrbit) / gr.PrecessionPerOrbit < 1e-3,
                    $"flow vs exact GR at a={a}, e={e}: {fl.PrecessionPerOrbit} vs {gr.PrecessionPerOrbit}");
                Assert.True(fl.EnergyDrift < 1e-7, $"energy drift {fl.EnergyDrift}");
                Assert.True(fl.Perilhelia >= 11, $"perilhelia {fl.Perilhelia}");
            }
        }
        // precession grows with 1/[a(1-e^2)]: ratio to the weak Einstein formula approaches 1 from above
        Assert.InRange(Pre(100.0, 0.2, "acoustic_flow").RatioToWeak, 1.02, 1.03);
        Assert.InRange(Pre(20.0, 0.2, "acoustic_flow").RatioToWeak, 1.13, 1.14);
        Assert.InRange(Pre(20.0, 0.5, "acoustic_flow").RatioToWeak, 1.18, 1.19);
        Assert.InRange(r.WeakFieldCheck, 1.02, 1.03);
        // monotonic decrease with a and growth with e
        Assert.True(Pre(20.0, 0.2, "acoustic_flow").PrecessionPerOrbit > Pre(50.0, 0.2, "acoustic_flow").PrecessionPerOrbit);
        Assert.True(Pre(50.0, 0.2, "acoustic_flow").PrecessionPerOrbit > Pre(100.0, 0.2, "acoustic_flow").PrecessionPerOrbit);
        Assert.True(Pre(20.0, 0.5, "acoustic_flow").PrecessionPerOrbit > Pre(20.0, 0.2, "acoustic_flow").PrecessionPerOrbit);

        // ---- Task 2 ----
        foreach (string cs in new[] { "equal", "asymmetric" })
        {
            var inst = Two(cs, "instantaneous");
            Assert.True(Math.Abs(inst.PeriodMeasured - inst.PeriodKepler) / inst.PeriodKepler < 1e-5,
                $"{cs}: Kepler III mismatch {inst.PeriodMeasured} vs {inst.PeriodKepler}");
            Assert.True(inst.ComDrift < 1e-9, $"{cs}: COM drift {inst.ComDrift}");
            Assert.True(Math.Abs(inst.EnergyChange) < 1e-9, $"{cs}: energy change {inst.EnergyChange}");
            Assert.True(Math.Abs(inst.AngularMomentumChange) < 1e-8, $"{cs}: dL {inst.AngularMomentumChange}");
            Assert.True(Math.Abs(inst.SemiMajorRelDriftPerOrbit) < 1e-7, $"{cs}: da/a {inst.SemiMajorRelDriftPerOrbit}");
            Assert.True(Math.Abs(inst.TangentialOverRadial) < 1e-12);

            var ret = Two(cs, "retarded");
            Assert.True(ret.SemiMajorRelDriftPerOrbit > 0.05,
                $"{cs}: retarded orbit should expand (da/a/orbit = {ret.SemiMajorRelDriftPerOrbit})");
            Assert.True(ret.EnergyChange > 0.0, $"{cs}: retarded energy change {ret.EnergyChange}");
            Assert.True(ret.AngularMomentumChange > 0.0, $"{cs}: retarded dL {ret.AngularMomentumChange}");
            Assert.True(ret.TangentialOverRadial > 0.05 && ret.TangentialOverRadial < 0.4,
                $"{cs}: Ft/Fr = {ret.TangentialOverRadial}");
            Assert.True(ret.EnergyChange > 100.0 * Math.Abs(inst.EnergyChange),
                $"{cs}: retarded energy drift {ret.EnergyChange} vs instantaneous {inst.EnergyChange}");
        }
    }

    // =====================================================================================================
    // 14. G08_AberrationCancellation  (velocity-dependent coupling that cancels the O(v/c) aberration)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G08Result> G08Shared =
        new(() => Gflux.Core.Experiments.G08_AberrationCancellation.Run());

    [Fact]
    public void G08_AberrationCancellation()
    {
        var r = G08Shared.Value;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G08_AberrationCancellation — Task 1: four force-evaluation modes, d = 20 r_s, 10 orbits (G = c = 1)");
        sb.AppendLine("   case        mode                     T_meas     T_Kepler   a0     a(1 orb)  a_end      da/a@1orb  da/a@10orb   COM drift   dE          dL          Ft/Fr");
        foreach (var x in r.Modes)
            sb.AppendLine($"   {x.Case,-11} {x.Mode,-23} {F(x.PeriodMeasured, 3),9} {F(x.PeriodKepler, 3),9}  {F(x.SemiMajorStart, 4),5}  {F(x.SemiMajorAfter1, 5),7}  {F(x.SemiMajorEnd, 6),8}  {E(x.DriftPerOrbit1),9}  {E(x.DriftPerOrbitFinal),9}   {E(x.ComDrift),9}   {E(x.EnergyChange),9}  {E(x.AngularMomentumChange),9}  {E(x.TangentialOverRadial)}");
        sb.AppendLine("Task 2: v/c scaling sweep (equal masses, 1 orbit; eps = v_rel/c = sqrt(M_tot/d))");
        sb.AppendLine("      d/r_s    eps        mode                     Ft/Fr          da/a@1orb");
        foreach (var x in r.Scaling)
            sb.AppendLine($"   {F(x.Separation, 0),7}   {F(x.Epsilon, 5)}    {x.Mode,-23}  {E(x.TangentialOverRadial),10}   {E(x.DriftPerOrbit1),10}");
        sb.AppendLine($"   log-log slopes:  naive  Ft/Fr {F(r.SlopeFtNaive, 3)}  da/a {F(r.SlopeDrNaive, 3)}   |   linear Ft/Fr {F(r.SlopeFtLinear, 3)}  da/a {F(r.SlopeDrLinear, 3)}   |   accel Ft/Fr {F(r.SlopeFtAccel, 3)}  da/a {F(r.SlopeDrAccel, 3)}");
        _output.WriteLine(sb.ToString());

        Gflux.Core.Experiments.G08ModeRow M(string cs, string mode) =>
            r.Modes.First(x => x.Case == cs && x.Mode == mode);

        // 1. instantaneous baseline
        foreach (string cs in new[] { "equal", "asymmetric" })
        {
            var inst = M(cs, "Instantaneous");
            Assert.True(Math.Abs(inst.PeriodMeasured - inst.PeriodKepler) / inst.PeriodKepler < 1e-5);
            Assert.True(Math.Abs(inst.DriftPerOrbit1) < 1e-7);
            Assert.True(Math.Abs(inst.TangentialOverRadial) < 1e-12);
            Assert.True(inst.ComDrift < 1e-9);
            Assert.True(Math.Abs(inst.EnergyChange) < 1e-9);
            Assert.True(Math.Abs(inst.AngularMomentumChange) < 1e-8);
        }

        // 2. naive retardation: strong O(v/c) aberration (outspiral)
        var nEq = M("equal", "RetardedNaive");
        var nAs = M("asymmetric", "RetardedNaive");
        Assert.True(nEq.TangentialOverRadial > 0.03, $"naive equal Ft/Fr {nEq.TangentialOverRadial}");
        Assert.True(nAs.TangentialOverRadial > 0.08, $"naive asymmetric Ft/Fr {nAs.TangentialOverRadial}");
        Assert.True(nEq.DriftPerOrbit1 > 0.2, $"naive drift {nEq.DriftPerOrbit1}");
        Assert.True(nAs.DriftPerOrbit1 > 0.1, $"naive asymmetric drift {nAs.DriftPerOrbit1}");
        Assert.True(nAs.ComDrift > 1.0, $"naive asymmetric COM drift {nAs.ComDrift}");

        // 3. linear extrapolation cancels the O(v/c) term: the drift drops by > 50x, residual still > 0
        var lEq = M("equal", "RetardedLinear");
        var lAs = M("asymmetric", "RetardedLinear");
        Assert.True(Math.Abs(lEq.TangentialOverRadial) < 2e-3, $"linear equal Ft/Fr {lEq.TangentialOverRadial}");
        Assert.True(lEq.TangentialOverRadial > 0.0, "linear equal residual should still be positive");
        Assert.True(lEq.DriftPerOrbit1 > 0.0 && lEq.DriftPerOrbit1 < 0.02, $"linear drift {lEq.DriftPerOrbit1}");
        Assert.True(nEq.DriftPerOrbit1 / lEq.DriftPerOrbit1 > 50.0,
            $"drift reduction naive/linear: {nEq.DriftPerOrbit1 / lEq.DriftPerOrbit1}");
        Assert.True(lAs.DriftPerOrbit1 > 0.0 && lAs.DriftPerOrbit1 < 0.02);

        // 4. acceleration extrapolation reverses the sign (inspiral) but stays O(eps^3)
        var aEq = M("equal", "RetardedAccel");
        var aAs = M("asymmetric", "RetardedAccel");
        Assert.True(aEq.TangentialOverRadial < 0.0, $"accel equal Ft/Fr {aEq.TangentialOverRadial}");
        Assert.True(aEq.DriftPerOrbit1 < 0.0, $"accel drift {aEq.DriftPerOrbit1}");
        Assert.True(Math.Abs(aEq.DriftPerOrbit1) < 0.02);
        Assert.True(Math.Abs(aAs.DriftPerOrbit1) < 0.02);
        Assert.True(aAs.ComDrift < 0.1, $"accel asymmetric COM drift = {aAs.ComDrift}");

        // 5. scaling laws: naive O(eps), linear and accel O(eps^3)
        Assert.True(Math.Abs(r.SlopeFtNaive - 1.0) < 0.15, $"naive Ft/Fr slope {r.SlopeFtNaive}");
        Assert.True(Math.Abs(r.SlopeDrNaive - 1.0) < 0.15, $"naive drift slope {r.SlopeDrNaive}");
        Assert.True(Math.Abs(r.SlopeFtLinear - 3.0) < 0.2, $"linear Ft/Fr slope {r.SlopeFtLinear}");
        Assert.True(Math.Abs(r.SlopeDrLinear - 3.0) < 0.2, $"linear drift slope {r.SlopeDrLinear}");
        Assert.True(Math.Abs(r.SlopeFtAccel - 3.0) < 0.2, $"accel Ft/Fr slope {r.SlopeFtAccel}");
        Assert.True(Math.Abs(r.SlopeDrAccel - 3.0) < 0.2, $"accel drift slope {r.SlopeDrAccel}");
    }

    // =====================================================================================================
    // 15. G08b_AsymmetricRetardation  (one-way delay dt = int ds/(c + v_flow.s_hat) vs the flat r/c delay)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G08bResult> G08bShared =
        new(() => Gflux.Core.Experiments.G08b_AsymmetricRetardation.Run());

    [Fact]
    public void G08b_AsymmetricRetardation()
    {
        var r = G08bShared.Value;
        var g08 = G08Shared.Value;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G08b_AsymmetricRetardation — one-way delay dt = int ds/(c + v_flow(r).s_hat), G04 core r0 = 4M = 2 r_s");
        sb.AppendLine("Task 1: static one-way delay along the separation (flat r/c vs the asymmetric c + v(r) flow)");
        sb.AppendLine("   case        d/r_s   flat      d(2->1)   d(1->2)   delta(2->1)  delta(1->2)  frac(2->1)  frac(1->2)");
        foreach (var x in r.Delays)
            sb.AppendLine($"   {x.Case,-11} {F(x.Separation, 0),5}  {F(x.FlatDelay, 3),7}  {F(x.Asym2To1, 8)}  {F(x.Asym1To2, 8)}  {E(x.Delta2To1, 4),11}  {E(x.Delta1To2, 4),11}  {E(x.Fraction2To1, 4),10}  {E(x.Fraction1To2, 4),10}");
        sb.AppendLine("   core-radius sensitivity at d = 20 r_s (r0 = 1.6 / 2.0 / 3.0 r_s):");
        foreach (var x in r.CoreSensitivity)
            sb.AppendLine($"   {x.Case,-11} r0/r_s = {F(x.CoreFactor / 2.0, 1)}  d(2->1) = {F(x.Asym2To1, 5)}  d(1->2) = {F(x.Asym1To2, 5)}  frac(2->1) = {E(x.Fraction2To1, 4)}  frac(1->2) = {E(x.Fraction1To2, 4)}");
        sb.AppendLine("Task 2: two-body orbit, d = 20 r_s, 10 orbits (G = c = 1), flat vs asymmetric delay");
        sb.AppendLine("   case        mode              delay       dt(1)    dt(2)    frac(1)  frac(2)   a_end      da/a@1orb    da/a@10orb   COM drift    dE           dL           Ft/Fr");
        foreach (var x in r.Modes)
            sb.AppendLine($"   {x.Case,-11} {x.Mode,-16} {x.DelayModel,-11} {F(x.MeanDelay, 5),7}  {F(x.MeanDelayPartner, 5),7}  {F(x.MeanDelayFraction, 6)}  {F(x.MeanDelayPartnerFraction, 6)}  {F(x.SemiMajorEnd, 6),8}  {E(x.DriftPerOrbit1),10}  {E(x.DriftPerOrbitFinal),10}  {E(x.ComDrift),10}  {E(x.EnergyChange),10}  {E(x.AngularMomentumChange),10}  {E(x.TangentialOverRadial)}");
        sb.AppendLine("Task 2b: v/c scaling sweep (equal masses, 1 orbit) — flat vs asymmetric delay");
        sb.AppendLine("      d/r_s    eps        mode              delay       delay frac   Ft/Fr         da/a@1orb");
        foreach (var x in r.Scaling)
            sb.AppendLine($"   {F(x.Separation, 0),6}   {F(x.Epsilon, 5)}   {x.Mode,-16}  {x.DelayModel,-11} {F(x.MeanDelayFraction, 6)}     {E(x.TangentialOverRadial),10}  {E(x.DriftPerOrbit1),10}");
        sb.AppendLine($"   slopes Ft/Fr: flat naive {F(r.SlopeFtNaiveFlat, 3)} linear {F(r.SlopeFtLinearFlat, 3)} accel {F(r.SlopeFtAccelFlat, 3)} | asym naive {F(r.SlopeFtNaiveAsym, 3)} linear {F(r.SlopeFtLinearAsym, 3)} accel {F(r.SlopeFtAccelAsym, 3)}");
        sb.AppendLine($"   slopes da/a : flat naive {F(r.SlopeDrNaiveFlat, 3)} linear {F(r.SlopeDrLinearFlat, 3)} accel {F(r.SlopeDrAccelFlat, 3)} | asym naive {F(r.SlopeDrNaiveAsym, 3)} linear {F(r.SlopeDrLinearAsym, 3)} accel {F(r.SlopeDrAccelAsym, 3)}");
        sb.AppendLine($"   delay-fraction slope d ln(frac)/d ln(eps) = {F(r.SlopeDelayFractionAsym, 4)}  => slope shift factor (1 + slope) = {F(1.0 + r.SlopeDelayFractionAsym, 5)}");
        _output.WriteLine(sb.ToString());

        Gflux.Core.Experiments.G08bModeRow M(string cs, string mode, string dm) =>
            r.Modes.First(x => x.Case == cs && x.Mode == mode && x.DelayModel == dm);
        Gflux.Core.Experiments.G08ModeRow G(string cs, string mode) =>
            g08.Modes.First(x => x.Case == cs && x.Mode == mode);
        Gflux.Core.Experiments.G08bDelayRow D(string cs, double d) =>
            r.Delays.First(x => x.Case == cs && Math.Abs(x.Separation - d) < 1e-9);

        // ---- Task 1: static one-way delay ----
        foreach (double d in new[] { 20.0, 40.0, 80.0, 160.0 })
        {
            var eq = D("equal", d);
            Assert.True(Math.Abs(eq.Asym2To1 - eq.Asym1To2) < 1e-9, $"equal-mass delay must be direction-symmetric at d={d}");
            Assert.True(eq.Delta2To1 > 0.0, $"equal-mass delay must exceed d (symmetric O(v^2) slow-down) at d={d}: {eq.Delta2To1}");
            var asy = D("asymmetric", d);
            Assert.True(asy.Asym2To1 < d, $"light->heavy delay must be shorter than d at d={d}: {asy.Asym2To1}");
            Assert.True(asy.Asym1To2 > d, $"heavy->light delay must be longer than d at d={d}: {asy.Asym1To2}");
        }
        Assert.InRange(D("equal", 20.0).Fraction2To1, 0.115, 0.122);
        Assert.InRange(D("asymmetric", 20.0).Fraction2To1, -0.155, -0.147);
        Assert.InRange(D("asymmetric", 20.0).Fraction1To2, 0.535, 0.548);
        // equal-mass delta grows logarithmically: d(delta)/d ln d ~ 1.5 over d = 80 -> 160 r_s
        double logSlope = (D("equal", 160.0).Delta2To1 - D("equal", 80.0).Delta2To1) / Math.Log(2.0);
        Assert.InRange(logSlope, 1.45, 1.56);
        // both asymmetric deltas grow in magnitude with d (sqrt(d) leading order from the O(v) term)
        Assert.True(Math.Abs(D("asymmetric", 160.0).Delta2To1) > Math.Abs(D("asymmetric", 40.0).Delta2To1));
        Assert.True(D("asymmetric", 160.0).Delta1To2 > D("asymmetric", 40.0).Delta1To2);
        // core sensitivity: larger core -> shorter delay, sign of delta preserved at every core radius
        foreach (string cs in new[] { "equal", "asymmetric" })
        {
            var rows = r.CoreSensitivity.Where(x => x.Case == cs).ToArray();
            Assert.True(rows[0].Asym2To1 > rows[1].Asym2To1 && rows[1].Asym2To1 > rows[2].Asym2To1,
                $"{cs}: delay must decrease with the core radius");
            Assert.True((rows[0].Fraction2To1 > 0.0) == (cs == "equal"), $"{cs}: sign of delta changed at r0 = 1.6 r_s");
            Assert.True(cs == "equal" || rows[2].Fraction1To2 > 0.0, "heavy->light delay must stay longer for every core radius");
        }

        // ---- Task 2: flat-delay rows reproduce G08 (delay evaluated once per step instead of once per stage) ----
        foreach (string cs in new[] { "equal", "asymmetric" })
            foreach (string mode in new[] { "RetardedNaive", "RetardedLinear", "RetardedAccel" })
            {
                var f = M(cs, mode, "Flat");
                var g = G(cs, mode);
                Assert.True(Math.Abs(f.SemiMajorEnd / g.SemiMajorEnd - 1.0) < 5e-3,
                    $"{cs}/{mode}: flat a_end {f.SemiMajorEnd} vs G08 {g.SemiMajorEnd}");
                Assert.True(Math.Abs(f.TangentialOverRadial / g.TangentialOverRadial - 1.0) < 5e-3,
                    $"{cs}/{mode}: flat Ft/Fr {f.TangentialOverRadial} vs G08 {g.TangentialOverRadial}");
                Assert.InRange(f.MeanDelayFraction, 0.99, 1.01);
            }

        // ---- Task 2: the asymmetric delay in the orbit is the static one (equal +11 %, asymmetric -15 % / +54 %) ----
        foreach (string mode in new[] { "RetardedNaive", "RetardedLinear", "RetardedAccel" })
        {
            Assert.InRange(M("equal", mode, "Asymmetric").MeanDelayFraction, 1.09, 1.12);
            Assert.InRange(M("asymmetric", mode, "Asymmetric").MeanDelayFraction, 0.83, 0.86);          // body 1 receives from the light mass
            Assert.InRange(M("asymmetric", mode, "Asymmetric").MeanDelayPartnerFraction, 1.52, 1.58);    // body 2 receives from the heavy mass
        }

        // ---- Task 2: each body's residual is rescaled by (dt_asym/dt_flat)^p, p = 1 (naive) or 3 (linear, accel) ----
        foreach (string cs in new[] { "equal", "asymmetric" })
            foreach (var (mode, p) in new[] { ("RetardedNaive", 1.0), ("RetardedLinear", 3.0), ("RetardedAccel", 3.0) })
            {
                var f = M(cs, mode, "Flat");
                var a = M(cs, mode, "Asymmetric");
                double ratio = a.TangentialOverRadial / f.TangentialOverRadial;
                double predicted = Math.Pow(a.MeanDelayFraction / f.MeanDelayFraction, p);
                Assert.True(Math.Abs(ratio / predicted - 1.0) < 0.03,
                    $"{cs}/{mode}: residual ratio {ratio:F4} vs (dt/d)^ {p} = {predicted:F4}");
                // the sign / qualitative behaviour is unchanged by the asymmetric delay
                if (mode == "RetardedAccel") Assert.True(a.TangentialOverRadial < 0.0 && a.DriftPerOrbit1 < 0.0);
                else Assert.True(a.TangentialOverRadial > 0.0 && a.DriftPerOrbit1 > 0.0);
                // equal masses stay symmetric: COM drift is zero for both delay models
                if (cs == "equal") Assert.True(a.ComDrift < 1e-9, $"equal COM drift {a.ComDrift}");
            }

        // ---- Task 2: the asymmetric pair responds to the average of the two directional delays ----
        var nAsF = M("asymmetric", "RetardedNaive", "Flat");
        var nAsA = M("asymmetric", "RetardedNaive", "Asymmetric");
        Assert.True(nAsA.DriftPerOrbit1 > nAsF.DriftPerOrbit1, $"naive asymmetric drift must grow: {nAsA.DriftPerOrbit1} vs {nAsF.DriftPerOrbit1}");
        Assert.True(nAsA.ComDrift < nAsF.ComDrift, $"asymmetric COM drift should shrink: {nAsA.ComDrift} vs {nAsF.ComDrift}");
        foreach (var (mode, factor) in new[] { ("RetardedLinear", 1.5), ("RetardedAccel", 1.5) })
        {
            var f = M("asymmetric", mode, "Flat");
            var a = M("asymmetric", mode, "Asymmetric");
            Assert.True(Math.Abs(a.DriftPerOrbit1 / f.DriftPerOrbit1) > factor,
                $"{mode}: asymmetric drift must grow by > {factor}x: {a.DriftPerOrbit1} vs {f.DriftPerOrbit1}");
            Assert.True(a.ComDrift < f.ComDrift, $"{mode}: COM drift {a.ComDrift} vs {f.ComDrift}");
        }
        // equal masses: the longer delay worsens every residual
        foreach (var (mode, factor) in new[] { ("RetardedNaive", 1.05), ("RetardedLinear", 1.25), ("RetardedAccel", 1.25) })
        {
            var f = M("equal", mode, "Flat");
            var a = M("equal", mode, "Asymmetric");
            Assert.True(Math.Abs(a.DriftPerOrbit1) > factor * Math.Abs(f.DriftPerOrbit1),
                $"{mode}: equal-mass drift must grow by > {factor}x: {a.DriftPerOrbit1} vs {f.DriftPerOrbit1}");
        }

        // ---- Task 2b: slopes ----
        // flat-delay slopes reproduce G08
        Assert.True(Math.Abs(r.SlopeFtNaiveFlat - g08.SlopeFtNaive) < 0.03, $"flat naive Ft slope {r.SlopeFtNaiveFlat} vs G08 {g08.SlopeFtNaive}");
        Assert.True(Math.Abs(r.SlopeFtLinearFlat - g08.SlopeFtLinear) < 0.03, $"flat linear Ft slope {r.SlopeFtLinearFlat} vs G08 {g08.SlopeFtLinear}");
        Assert.True(Math.Abs(r.SlopeFtAccelFlat - g08.SlopeFtAccel) < 0.03, $"flat accel Ft slope {r.SlopeFtAccelFlat} vs G08 {g08.SlopeFtAccel}");
        Assert.True(Math.Abs(r.SlopeDrNaiveFlat - g08.SlopeDrNaive) < 0.03);
        Assert.True(Math.Abs(r.SlopeDrLinearFlat - g08.SlopeDrLinear) < 0.03);
        Assert.True(Math.Abs(r.SlopeDrAccelFlat - g08.SlopeDrAccel) < 0.03);
        // the fractional delay dt/d shrinks with d: d ln(frac)/d ln(eps) > 0
        Assert.InRange(r.SlopeDelayFractionAsym, 0.04, 0.09);
        // so the asymmetric slopes sharpen by exactly p * dln(frac)/dln(eps): no new power law
        double dl = 1.0 + r.SlopeDelayFractionAsym;
        foreach (var (measured, flat) in new[]
        {
            (r.SlopeFtNaiveAsym, r.SlopeFtNaiveFlat), (r.SlopeFtLinearAsym, r.SlopeFtLinearFlat),
            (r.SlopeFtAccelAsym, r.SlopeFtAccelFlat),
            (r.SlopeDrNaiveAsym, r.SlopeDrNaiveFlat), (r.SlopeDrLinearAsym, r.SlopeDrLinearFlat),
            (r.SlopeDrAccelAsym, r.SlopeDrAccelFlat),
        })
            Assert.True(Math.Abs(measured / (flat * dl) - 1.0) < 0.03,
                $"asymmetric slope {measured:F3} vs flat*dl = {flat * dl:F3}");
        // power-law orders unchanged: naive O(eps), linear and accel O(eps^3)
        Assert.True(Math.Abs(r.SlopeFtNaiveAsym - 1.0) < 0.15, $"asym naive Ft slope {r.SlopeFtNaiveAsym}");
        Assert.True(Math.Abs(r.SlopeDrNaiveAsym - 1.0) < 0.2, $"asym naive drift slope {r.SlopeDrNaiveAsym}");
        Assert.True(Math.Abs(r.SlopeFtLinearAsym - 3.0) < 0.3, $"asym linear Ft slope {r.SlopeFtLinearAsym}");
        Assert.True(Math.Abs(r.SlopeDrLinearAsym - 3.0) < 0.3, $"asym linear drift slope {r.SlopeDrLinearAsym}");
        Assert.True(Math.Abs(r.SlopeFtAccelAsym - 3.0) < 0.3, $"asym accel Ft slope {r.SlopeFtAccelAsym}");
        Assert.True(Math.Abs(r.SlopeDrAccelAsym - 3.0) < 0.3, $"asym accel drift slope {r.SlopeDrAccelAsym}");
        // energy and angular momentum signs follow the orbital drift in every case
        foreach (var x in r.Modes)
        {
            Assert.True(Math.Sign(x.EnergyChange) == Math.Sign(x.DriftPerOrbit1),
                $"{x.Case}/{x.Mode}/{x.DelayModel}: dE {x.EnergyChange} vs drift {x.DriftPerOrbit1}");
            Assert.True(Math.Sign(x.AngularMomentumChange) == Math.Sign(x.DriftPerOrbit1),
                $"{x.Case}/{x.Mode}/{x.DelayModel}: dL {x.AngularMomentumChange} vs drift {x.DriftPerOrbit1}");
        }
    }

    // =====================================================================================================
    // 16. G09_TensorFieldAnd1PN  (EIH 1PN two-body dynamics: Noether charges, precession, term ablation)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G09Result> G09Shared =
        new(() => Gflux.Core.Experiments.G09_TensorFieldAnd1PN.Run());

    [Fact]
    public void G09_TensorFieldAnd1PN()
    {
        var r = G09Shared.Value;
        var g08 = G08Shared.Value;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G09_TensorFieldAnd1PN — Einstein–Infeld–Hoffmann 1PN equations of motion (G = c = 1, r_s = 2 G M_tot = 1)");
        sb.AppendLine("Task 1: two-body orbits, d = 20 r_s, 10 orbits — Newtonian IC (as G08) and 1PN-circular IC");
        sb.AppendLine("   case        IC                 T_meas     T_Kep    a0       a(1 orb)   a_end      da/a@1orb    da/a@10orb   COM drift   dP         dE/E        dJ/J        Ft/Fr");
        foreach (var x in r.Orbits)
            sb.AppendLine($"   {x.Case,-11} {x.InitialCondition,-17} {F(x.PeriodMeasured, 3),9} {F(x.PeriodKepler, 3),8}  {F(x.SemiMajorStart, 6)} {F(x.SemiMajorAfter1, 9)}  {F(x.SemiMajorEnd, 7)}  {E(x.DriftPerOrbit1),10}  {E(x.DriftPerOrbitFinal),10}  {E(x.ComDrift),10}  {E(x.MomentumDrift),10}  {E(x.EnergyRelative),10}  {E(x.AngularMomentumRelative),10}  {E(x.TangentialOverRadial)}");
        sb.AppendLine("Task 1b: two-body perihelion precession, equal masses (0.25/0.25), e = 0.2, 1PN-consistent initial condition");
        sb.AppendLine("   a/r_s   e     a_meas      e_meas      dphi/orbit    1PN 3pi r_s/[a(1-e^2)]   ratio     exact GR      orbits");
        foreach (var x in r.Precession)
            sb.AppendLine($"   {F(x.A, 1),5}  {F(x.Ecc, 2)}  {F(x.MeasuredA, 5)}   {F(x.MeasuredE, 5)}   {F(x.PrecessionMeasured, 7)}      {F(x.Precession1Pn, 7)}             {F(x.RatioTo1Pn, 6)}   {F(x.ExactGr, 7)}      {x.Perilhelia}");
        sb.AppendLine("Task 2: term ablation (eccentric equal-mass a = 20 r_s, e = 0.2; charge violation on the asymmetric 0.45/0.05 pair)");
        sb.AppendLine("   variant                                        dphi/orbit   ratio to 1PN   max|dP/dt|   max|dE/dt|");
        foreach (var x in r.Ablation)
            sb.AppendLine($"   {x.Variant,-44} {F(x.PrecessionPerOrbit, 6),10}   {F(x.RatioTo1Pn, 6),9}     {E(x.MomentumViolation),10}   {E(x.EnergyViolation),10}");
        sb.AppendLine("Task 2b: v/c scaling sweep (equal masses, 1 orbit) — 1PN EIH vs the G08 retarded-force models");
        sb.AppendLine("      d/r_s    eps        model                     Ft/Fr          da/a@1orb     dE/E");
        foreach (var x in r.Scaling)
            sb.AppendLine($"   {F(x.Separation, 0),6}   {F(x.Epsilon, 5)}   {x.Model,-25} {E(x.TangentialOverRadial),10}  {E(x.DriftPerOrbit1),10}   {(double.IsNaN(x.EnergyRelative) ? "        -" : E(x.EnergyRelative))}");
        _output.WriteLine(sb.ToString());

        Gflux.Core.Experiments.G09OrbitRow O(string cs, string ic) =>
            r.Orbits.First(x => x.Case == cs && x.InitialCondition == ic);
        Gflux.Core.Experiments.G09ScalingRow S(double d, string model) =>
            r.Scaling.First(x => Math.Abs(x.Separation - d) < 1e-9 && x.Model == model);
        Gflux.Core.Experiments.G09AblationRow A(string variant) =>
            r.Ablation.First(x => x.Variant == variant);

        // ---- Task 1: the 1PN-circular orbit is an exact stationary solution of the EIH equations ----
        foreach (string cs in new[] { "equal", "asymmetric" })
        {
            var c = O(cs, "1pn_circular_ic");
            Assert.True(Math.Abs(c.DriftPerOrbit1) < 1e-5, $"{cs}: circular drift {c.DriftPerOrbit1}");
            Assert.True(Math.Abs(c.DriftPerOrbitFinal) < 1e-5, $"{cs}: circular final drift {c.DriftPerOrbitFinal}");
            Assert.True(Math.Abs(c.TangentialOverRadial) < 1e-5, $"{cs}: circular Ft/Fr {c.TangentialOverRadial}");
            Assert.True(c.EnergyRelative < 1e-5, $"{cs}: circular dE/E {c.EnergyRelative}");
            Assert.True(c.AngularMomentumRelative < 1e-4, $"{cs}: circular dJ/J {c.AngularMomentumRelative}");
            Assert.True(c.MomentumDrift < 1e-4, $"{cs}: circular dP {c.MomentumDrift}");
            // the 1PN circular speed is slower than the Newtonian one: T = 2 pi d / v_c is 3.8-4.0 % longer than Kepler
            Assert.InRange(c.PeriodMeasured / c.PeriodKepler, 1.03, 1.05);
            // Newtonian osculating a of the 1PN circular orbit (radius d = 20) is (1 - (3-eta) eps / 2)^2 * ... ~ 18.6
            Assert.InRange(c.SemiMajorStart, 18.5, 18.7);
        }
        // equal masses: the Newtonian centroid is exactly fixed (P = 0 identically)
        Assert.True(O("equal", "newtonian_ic").ComDrift < 1e-12);
        Assert.True(O("equal", "1pn_circular_ic").ComDrift < 1e-12);

        // ---- Task 1: Newtonian IC (the G08 initial data): bounded 1PN eccentricity oscillation, no secular drift ----
        foreach (string cs in new[] { "equal", "asymmetric" })
        {
            var n = O(cs, "newtonian_ic");
            Assert.True(n.DriftPerOrbit1 > 0.0, $"{cs}: Newtonian-IC drift {n.DriftPerOrbit1}");
            Assert.True(Math.Abs(n.DriftPerOrbitFinal) < 0.1 * n.DriftPerOrbit1,
                $"{cs}: Newtonian-IC drift must be bounded: @1 {n.DriftPerOrbit1}, @10 {n.DriftPerOrbitFinal}");
            // 1PN energy / angular momentum are conserved up to the O((v/c)^2) truncation residual of the EIH system
            Assert.True(n.EnergyRelative < 1e-2, $"{cs}: Newtonian-IC dE/E {n.EnergyRelative}");
            Assert.True(n.AngularMomentumRelative < 1e-2, $"{cs}: Newtonian-IC dJ/J {n.AngularMomentumRelative}");
            Assert.True(n.MomentumDrift < 1e-4, $"{cs}: Newtonian-IC dP {n.MomentumDrift}");
            Assert.True(n.ComDrift < 0.25, $"{cs}: Newtonian-IC COM drift {n.ComDrift}");
            // the 1PN eccentricity is large at d = 20 r_s: the period of the angle sweep is far from Kepler
            Assert.True(n.PeriodMeasured > 1.15 * n.PeriodKepler, $"{cs}: Newtonian-IC T {n.PeriodMeasured}");
        }

        // ---- Task 1b: perihelion precession matches 3 pi r_s / [a (1 - e^2)] ----
        Assert.Equal(3, r.Precession.Length);
        foreach (var x in r.Precession)
        {
            Assert.True(Math.Abs(x.MeasuredA - x.A) < 1e-3, $"a_meas {x.MeasuredA} vs {x.A}");
            Assert.True(Math.Abs(x.MeasuredE - x.Ecc) < 1e-3, $"e_meas {x.MeasuredE} vs {x.Ecc}");
            Assert.True(Math.Abs(x.RatioTo1Pn - 1.0) < 0.015, $"a={x.A}: precession ratio {x.RatioTo1Pn}");
            // the exact GR precession exceeds the 1PN one (2PN terms are positive and decay with a)
            Assert.True(x.ExactGr > x.PrecessionMeasured * 0.99);
        }
        // 2PN correction shrinks with a: (exact - 1PN)/1PN = 13.5 % at 20 r_s, 4.9 % at 50 r_s, 2.4 % at 100 r_s
        Assert.InRange(r.Precession[0].ExactGr / r.Precession[0].Precession1Pn - 1.0, 0.10, 0.17);
        Assert.InRange(r.Precession[1].ExactGr / r.Precession[1].Precession1Pn - 1.0, 0.035, 0.065);
        Assert.InRange(r.Precession[2].ExactGr / r.Precession[2].Precession1Pn - 1.0, 0.015, 0.035);

        // ---- Task 2: term ablation — what each piece of the EIH equation does ----
        var full = A("full_eih");
        var noGm = A("drop_gravitomagnetic_velocity_difference");
        var noV1V2 = A("drop_current_current_4v1v2");
        var noNv = A("drop_convective_nv2sq");
        var noPot = A("drop_1pn_potential");
        var newt = A("newtonian_only");
        Assert.True(Math.Abs(full.RatioTo1Pn - 1.0) < 0.015, $"full ratio {full.RatioTo1Pn}");
        // the gravitomagnetic (current-current g_0i) velocity-difference term is essential: without it the
        // apsidal advance changes sign
        Assert.True(noGm.PrecessionPerOrbit < 0.0, $"drop velocity-difference: dphi {noGm.PrecessionPerOrbit}");
        Assert.True(Math.Abs(noGm.RatioTo1Pn) > 0.15 && noGm.RatioTo1Pn < 0.0);
        // the 4 v1.v2 current-current part carries ~40 % of the 1PN precession
        Assert.True(noV1V2.RatioTo1Pn > 0.5 && noV1V2.RatioTo1Pn < 0.7, $"drop 4v1v2 ratio {noV1V2.RatioTo1Pn}");
        // the (n.v)^2 convective term is negligible for this orbit
        Assert.True(Math.Abs(noNv.PrecessionPerOrbit - full.PrecessionPerOrbit) < 1e-3);
        // the 1PN potential terms more than double the precession when removed
        Assert.True(noPot.RatioTo1Pn > 2.0, $"drop 1PN potential ratio {noPot.RatioTo1Pn}");
        // Newtonian only: no precession at all
        Assert.True(Math.Abs(newt.PrecessionPerOrbit) < 1e-6, $"Newtonian precession {newt.PrecessionPerOrbit}");
        // charge violation: the full EIH conserves the 1PN charges to the 2PN truncation residual; removing
        // the velocity-difference or the potential terms breaks it
        Assert.True(full.MomentumViolation < 2e-7, $"full |dP/dt| {full.MomentumViolation}");
        Assert.True(noGm.MomentumViolation > 2.0 * full.MomentumViolation, $"drop velocity-diff |dP/dt| {noGm.MomentumViolation}");
        Assert.True(noPot.MomentumViolation > 10.0 * full.MomentumViolation, $"drop potential |dP/dt| {noPot.MomentumViolation}");
        Assert.True(noPot.EnergyViolation > 2.0 * full.EnergyViolation, $"drop potential |dE/dt| {noPot.EnergyViolation}");

        // ---- Task 2: the 1PN EIH has no aberration drift at all: orders eps^1 and eps^3 are gone ----
        foreach (double d in new[] { 20.0, 40.0, 80.0, 160.0 })
        {
            var e1 = S(d, "eih_1pn_circular_ic");
            var e2 = S(d, "eih_newtonian_ic");
            var naive = S(d, "g08_RetardedNaive");
            var lin = S(d, "g08_RetardedLinear");
            var acc = S(d, "g08_RetardedAccel");
            // 1PN circular: drift at integrator tolerance (vs G08 O(eps) 0.31..0.91 and O(eps^3) 4e-4..8e-3)
            Assert.True(Math.Abs(e1.DriftPerOrbit1) < 1e-9, $"d={d}: EIH circular drift {e1.DriftPerOrbit1}");
            Assert.True(Math.Abs(e1.TangentialOverRadial) < 1e-9, $"d={d}: EIH circular Ft/Fr {e1.TangentialOverRadial}");
            Assert.True(e1.EnergyRelative < 1e-9, $"d={d}: EIH circular dE/E {e1.EnergyRelative}");
            Assert.True(Math.Abs(naive.DriftPerOrbit1) > 1e5 * Math.Abs(e1.DriftPerOrbit1),
                $"d={d}: G08 naive drift {naive.DriftPerOrbit1} vs EIH {e1.DriftPerOrbit1}");
            Assert.True(Math.Abs(lin.DriftPerOrbit1) > 1e3 * Math.Abs(e1.DriftPerOrbit1));
            Assert.True(Math.Abs(acc.DriftPerOrbit1) > 1e3 * Math.Abs(e1.DriftPerOrbit1));
            // with the Newtonian initial data the orbit is 1PN-eccentric: the drift is a bounded O(eps^4) oscillation
            Assert.True(Math.Abs(e2.DriftPerOrbit1) < 0.1 * naive.DriftPerOrbit1, $"d={d}: EIH newtonian-IC drift {e2.DriftPerOrbit1}");
        }
    }

    // =====================================================================================================
    // 17. G10_QuantumGraphFlow  (discrete Schrödinger evolution, Ehrenfest, COW phase, UV/core spectrum)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G10Result> G10Shared =
        new(() => Gflux.Core.Experiments.G10_QuantumGraphFlow.Run());

    [Fact]
    public void G10_QuantumGraphFlow()
    {
        var r = G10Shared.Value;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G10_QuantumGraphFlow — i hbar dpsi/dt = [-(hbar^2/2m) Laplacian + V_eff] psi, V_eff = -(1/2) m v^2(r) from the G03 flow");
        sb.AppendLine("Task 1a: Ehrenfest — Gaussian packet (m = 500, sigma = 0.25, r0 = 20) on r in [10,30], a = 0.005, dt = 0.01, T = 20");
        sb.AppendLine("   t        <r>          r_classical    <r>-rcl       norm          <p>         m v_cl         <p>-m v_cl     dE");
        foreach (var x in r.Ehrenfest)
            sb.AppendLine($"   {F(x.Time, 1),5}  {F(x.MeanR, 6),11}  {F(x.ClassicalR, 6),11}  {E(x.PositionResidual),11}  {F(x.Norm, 12)}  {F(x.MeanP, 6),10}  {F(x.ClassicalP, 6),10}  {E(x.MomentumResidual),11}  {E(x.EnergyDrift)}");
        sb.AppendLine($"   max: |<r>-rcl| = {E(r.EhrenfestPositionResidualMax)}, |<p>-m v_cl| = {E(r.EhrenfestMomentumResidualMax)}, |norm-1| = {E(r.NormDriftMax)}, |dE| = {E(r.EnergyDriftMax)}, d<p>/dt / (-<V'>) = {F(r.EhrenfestForceIdentityRatio, 6)}");
        sb.AppendLine("Task 2: COW interferometer — fringe phase arg<psi_1(T)|shift_dh psi_2(T)> vs dphi_COW = -m g dh T/hbar");
        sb.AppendLine("   r1    dh     T      dphi_meas      dphi_COW       ratio      |overlap|   g T^2 / r");
        foreach (var x in r.Cow)
            sb.AppendLine($"   {F(x.R1, 0),4}  {F(x.DeltaH, 2),4}  {F(x.Time, 0),4}  {F(x.PhaseMeasured, 6),11}  {F(x.PhaseCow, 6),11}  {F(x.Ratio, 5),8}   {F(x.OverlapModulus, 5),8}   {E(x.Gt2OverR, 2)}");
        sb.AppendLine($"   max |ratio-1| (r1=20, T=8) = {E(r.CowMaxRelativeError)}, dh linearity = {E(r.CowDhLinearity)}, T linearity = {E(r.CowTLinearity)}, far-field (r1=60) |ratio-1| = {E(r.CowFarFieldRelativeError)}");
        sb.AppendLine("Task 1b: ground-state spectrum (E_H = -m (GM m)^2/(2 hbar^2))");
        sb.AppendLine("   model                                   r_core    r_inner   dx       E0            E_H           ratio      V(r_inner)");
        foreach (var x in r.Spectrum)
            sb.AppendLine($"   {x.Model,-38}  {F(x.CoreRadius, 3),7}  {F(x.InnerRadius, 4),7}  {F(x.Resolution, 4),6}  {E(x.GroundEnergy),11}  {E(x.HydrogenEnergy),11}  {F(x.RatioToHydrogen, 4),9}  {F(x.PotentialAtInner, 4),10}");
        _output.WriteLine(sb.ToString());

        Gflux.Core.Experiments.G10SpectrumRow S(string model, double rc = double.NaN, double r0 = double.NaN, double res = double.NaN) =>
            r.Spectrum.First(x => x.Model == model
                && (double.IsNaN(rc) || Math.Abs(x.CoreRadius - rc) < 1e-9)
                && (double.IsNaN(r0) || Math.Abs(x.InnerRadius - r0) < 1e-9)
                && (double.IsNaN(res) || Math.Abs(x.Resolution - res) < 1e-9));

        // ---- Task 1a: exact norm conservation, Ehrenfest theorem ----
        Assert.True(r.NormDriftMax < 1e-12, $"norm drift {r.NormDriftMax}");
        Assert.True(r.EnergyDriftMax < 1e-12, $"energy drift {r.EnergyDriftMax}");
        Assert.True(r.EhrenfestPositionResidualMax < 1e-3, $"position residual {r.EhrenfestPositionResidualMax}");
        Assert.True(r.EhrenfestMomentumResidualMax < 5e-2, $"momentum residual {r.EhrenfestMomentumResidualMax}");
        Assert.True(Math.Abs(r.EhrenfestForceIdentityRatio - 1.0) < 0.01, $"d<p>/dt / -<V'> = {r.EhrenfestForceIdentityRatio}");
        // the packet falls (classical drop ~ 0.25 r_s): <r> decreases monotonically and tracks the classical orbit
        var first = r.Ehrenfest[0];
        var last = r.Ehrenfest[^1];
        Assert.True(last.MeanR < first.MeanR - 0.2, $"packet did not fall: {first.MeanR} -> {last.MeanR}");
        Assert.True(Math.Abs(last.MeanR - last.ClassicalR) < 1e-3 * (first.MeanR - last.ClassicalR),
            $"centroid deviation {last.MeanR - last.ClassicalR} vs displacement {first.MeanR - last.ClassicalR}");

        // ---- Task 2: COW phase shift vs the analytic benchmark ----
        Assert.True(r.CowMaxRelativeError < 5e-3, $"COW max relative error {r.CowMaxRelativeError}");
        Assert.True(Math.Abs(r.CowDhLinearity) < 1e-3, $"COW dh linearity {r.CowDhLinearity}");
        Assert.True(Math.Abs(r.CowTLinearity) < 5e-3, $"COW T linearity {r.CowTLinearity}");
        Assert.True(r.CowFarFieldRelativeError < 5e-4, $"COW far-field error {r.CowFarFieldRelativeError}");
        foreach (var x in r.Cow)
        {
            Assert.True(x.PhaseMeasured < 0.0, $"COW phase sign: {x.PhaseMeasured}");
            Assert.True(Math.Abs(x.Ratio - 1.0) < 1e-2, $"COW ratio at r1={x.R1}, dh={x.DeltaH}, T={x.Time}: {x.Ratio}");
            Assert.True(x.OverlapModulus > 0.99, $"recombined overlap {x.OverlapModulus}");
        }
        // the relative deviation from the COW formula shrinks with the field (r1=60 is 9x weaker than r1=20)
        Assert.True(r.CowFarFieldRelativeError < r.CowMaxRelativeError / 10.0,
            $"far field {r.CowFarFieldRelativeError} vs near {r.CowMaxRelativeError}");

        // ---- Task 1b: the Coulomb ground state is finite (hydrogen) — no UV divergence in 3D or 1D ----
        foreach (double r0 in new[] { 1.0, 0.3, 0.1, 0.03, 0.01 })
        {
            var x = S("3d_shell_finite_volume_singular", r0: r0);
            Assert.True(Math.Abs(x.RatioToHydrogen - 1.0) < 0.01, $"3D finite-volume E0/E_H at r0={r0}: {x.RatioToHydrogen}");
        }
        // r0 -> 0: E0 converges (not diverges) — stable between r0 = 0.03 and 0.01 while V(r0) drops by 3x
        var a1 = S("3d_shell_finite_volume_singular", r0: 0.03);
        var a2 = S("3d_shell_finite_volume_singular", r0: 0.01);
        Assert.True(Math.Abs(a2.GroundEnergy - a1.GroundEnergy) / Math.Abs(a1.GroundEnergy) < 1e-3,
            $"E0(r0) not converged: {a1.GroundEnergy} vs {a2.GroundEnergy}");
        Assert.True(Math.Abs(a2.PotentialAtInner) > 2.5 * Math.Abs(a1.PotentialAtInner), "V(r0) should drop with r0");
        // ds refinement: the error is first order in ds (ratio-1 halves with ds)
        double d1 = S("3d_shell_finite_volume_ds_refinement", res: 0.01).RatioToHydrogen - 1.0;
        double d2 = S("3d_shell_finite_volume_ds_refinement", res: 0.005).RatioToHydrogen - 1.0;
        double d3 = S("3d_shell_finite_volume_ds_refinement", res: 0.0025).RatioToHydrogen - 1.0;
        Assert.True(Math.Abs(d2 / d1 - 0.5) < 0.05, $"ds convergence: {d1} -> {d2}");
        Assert.True(Math.Abs(d3 / d1 - 0.25) < 0.05, $"ds convergence: {d1} -> {d3}");
        // the G04 core shifts E0 by O(r_c/a_B): finite for every r_c, approaching E_H as r_c -> 0
        double prevRatio = 0.0;
        foreach (double rc in new[] { 40.0, 20.0, 10.0, 5.0, 2.5 })
        {
            var x = S("3d_shell_finite_volume_g04_core", rc: rc);
            Assert.True(x.RatioToHydrogen > prevRatio, $"core E0/E_H must increase as r_c shrinks: {rc} {x.RatioToHydrogen}");
            Assert.True(x.RatioToHydrogen > 0.5 && x.RatioToHydrogen < 1.0, $"core E0/E_H out of range at rc={rc}: {x.RatioToHydrogen}");
            prevRatio = x.RatioToHydrogen;
        }
        // 1D chain, singular potential: E0 -> E_H (the 1D half-line Coulomb problem is the s-wave hydrogen problem)
        double prev1 = 0.0;
        foreach (double rMin in new[] { 1.0, 0.5, 0.25, 0.1, 0.05, 0.025 })
        {
            var x = S("1d_chain_singular", r0: rMin);
            Assert.True(x.RatioToHydrogen > prev1, $"1D E0/E_H must increase as r_min shrinks: {rMin} {x.RatioToHydrogen}");
            Assert.True(x.RatioToHydrogen < 1.0, $"1D E0/E_H must stay below 1: {x.RatioToHydrogen}");
            prev1 = x.RatioToHydrogen;
        }
        var last1d = S("1d_chain_singular", r0: 0.025);
        Assert.True(last1d.RatioToHydrogen > 0.9, $"1D E0/E_H {last1d.RatioToHydrogen}");
        // ... and it does NOT follow the potential depth: |E0| << |V(r_min)|
        Assert.True(Math.Abs(last1d.GroundEnergy) < 0.1 * Math.Abs(last1d.PotentialAtInner),
            $"1D E0 = {last1d.GroundEnergy} vs V(r_min) = {last1d.PotentialAtInner}");
        // 1D core: finite, increasing toward E_H as r_c shrinks
        prev1 = 0.0;
        foreach (double rc in new[] { 4.0, 2.0, 1.0, 0.5, 0.25 })
        {
            var x = S("1d_chain_g04_core", rc: rc);
            Assert.True(x.RatioToHydrogen > prev1 && x.RatioToHydrogen < 1.0, $"1D core rc={rc}: {x.RatioToHydrogen}");
            prev1 = x.RatioToHydrogen;
        }
        // the NAIVE unweighted Laplacian on the graded shell graph DOES diverge: E0 -> V(r0) = -GM m / r0
        var n01 = S("3d_shell_naive_laplacian_singular", r0: 0.01);
        var n03 = S("3d_shell_naive_laplacian_singular", r0: 0.03);
        Assert.True(Math.Abs(n01.GroundEnergy) > 3.0 * Math.Abs(n03.GroundEnergy),
            $"naive-L must diverge with r0: {n01.GroundEnergy} vs {n03.GroundEnergy}");
        Assert.True(Math.Abs(n01.GroundEnergy - n01.PotentialAtInner) < 0.1 * Math.Abs(n01.PotentialAtInner),
            $"naive-L E0 = {n01.GroundEnergy} vs V(r0) = {n01.PotentialAtInner}");
        Assert.True(n01.RatioToHydrogen > 1000.0, $"naive-L E0/E_H = {n01.RatioToHydrogen}");
        // a fixed G04 core radius bounds the depth and makes the naive-L ground state finite (-> -3GMm/(2 r_c))
        var c003 = S("3d_shell_naive_laplacian_g04_core_r1", r0: 0.003);
        Assert.True(Math.Abs(c003.GroundEnergy - c003.PotentialAtInner) < 0.01 * Math.Abs(c003.PotentialAtInner),
            $"naive-L with fixed core: E0 = {c003.GroundEnergy} vs V(0) = {c003.PotentialAtInner}");
        Assert.True(Math.Abs(c003.GroundEnergy) < 0.25, $"naive-L with fixed core: E0 = {c003.GroundEnergy}");
    }

    // =====================================================================================================
    // 18. G11_HorizonEntropyAndBackreaction  (area-law cut capacity, entropy, Schrödinger–Newton soliton)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G11Result> G11Shared =
        new(() => Gflux.Core.Experiments.G11_HorizonEntropyAndBackreaction.Run());

    [Fact]
    public void G11_HorizonEntropyAndBackreaction()
    {
        var r = G11Shared.Value;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G11_HorizonEntropyAndBackreaction — area-law cut capacity and Schrödinger–Newton backreaction");
        sb.AppendLine("Task 1a: horizon cut capacity (r_h = 1, 2, 4, 8 r_s)");
        sb.AppendLine("   lattice               r_h    N_cut        sum G          N_inside     shells");
        foreach (var x in r.Cuts)
            sb.AppendLine($"   {x.Lattice,-22} {F(x.Rh, 1),4}  {F(x.EdgeCount, 1),11}  {F(x.ConductanceSum, 2),13}  {F(x.NodesInside, 1),13}  {F(x.ShellsInside, 0),6}");
        sb.AppendLine($"   log-log slopes: G01 graded (h_k ~ r_k): N_cut {F(r.GradedEdgeSlope, 4)}, sum G {F(r.GradedConductanceSlope, 4)}, N_inside {F(r.GradedVolumeSlope, 4)}");
        sb.AppendLine($"                    uniform h = 0.05      : N_cut {F(r.UniformEdgeSlope, 4)}, sum G {F(r.UniformConductanceSlope, 4)}, N_inside {F(r.UniformVolumeSlope, 4)}");
        sb.AppendLine("Task 1b: Gaussian (vacuum) entanglement entropy across the cut (correlation matrix, radial s-wave channel)");
        sb.AppendLine("   lattice               r_h    cut channels   S_radial     S_capacity = N_cut * S_radial");
        foreach (var x in r.Entropy)
            sb.AppendLine($"   {x.Lattice,-22} {F(x.Rh, 1),4}  {F(x.CutChannels, 1),13}  {F(x.RadialEntropy, 6),10}  {F(x.CapacityEntropy, 1),14}");
        sb.AppendLine($"   entropy slopes: graded {F(r.EntropyGradedSlope, 4)}  uniform {F(r.EntropyUniformSlope, 4)}");
        sb.AppendLine("Task 2: Schrödinger–Newton ground state (3D radial, hbar = G = 1; L = hbar^2/(G m^3))");
        sb.AppendLine("   m     a       E             mu            T           V            virial       R90      L        R90/L   E/(G^2 m^5)  Phi(0)     psi(0)    iters");
        foreach (var x in r.Solitons)
            sb.AppendLine($"   {F(x.Mass, 1),3}  {F(x.GridA, 3),5}  {F(x.Energy, 8),11}  {F(x.ChemicalPotential, 6),11}  {F(x.Kinetic, 6),9}  {F(x.Potential, 6),10}  {E(x.Virial),8}  {F(x.R90, 4),7}  {F(x.ScaleLength, 4),6}  {F(x.R90OverL, 4),6}  {F(x.EnergyOverScale, 5),10}  {F(x.PhiAtCenter, 5),9}  {F(x.PsiAtCenter, 5),8}  {x.Iterations}");
        sb.AppendLine($"   scaling slopes: R90 vs L {F(r.R90ScalingSlope, 4)}, |E| vs m {F(r.EnergyScalingSlope, 4)}, -mu vs m {F(r.ChemicalPotentialScalingSlope, 4)}; |2T + V/2| = {E(r.VirialResidual)}");
        sb.AppendLine("Task 2b: time evolution of a 5% breathing perturbation (Strang + Crank–Nicolson, dt = 0.01, T = 40)");
        sb.AppendLine("   t        norm          E             T           V            R90      mu");
        foreach (var x in r.Evolution)
            sb.AppendLine($"   {F(x.Time, 1),4}  {F(x.Norm, 12)}  {F(x.Energy, 9),12}  {F(x.Kinetic, 6),9}  {F(x.Potential, 6),10}  {F(x.R90, 4),7}  {F(x.ChemicalPotential, 6),10}");
        sb.AppendLine($"   max |norm-1| = {E(r.NormDriftMax)}, max |E-E0| = {E(r.EnergyDriftMax)} (relative {E(r.EnergyDriftRelative)}); half dt: {E(r.EnergyDriftRelativeHalfDt)}; R90 in [{F(r.R90Min, 3)}, {F(r.R90Max, 3)}], ground {F(r.R90Ground, 3)}");
        _output.WriteLine(sb.ToString());

        // ---- Task 1: cut capacity scalings ----
        Assert.True(Math.Abs(r.GradedEdgeSlope) < 1e-9, $"graded N_cut slope {r.GradedEdgeSlope}");
        Assert.InRange(r.GradedConductanceSlope, 0.99, 1.01);
        Assert.InRange(r.UniformEdgeSlope, 1.99, 2.01);
        Assert.InRange(r.UniformConductanceSlope, 1.99, 2.01);
        Assert.InRange(r.UniformVolumeSlope, 2.99, 3.01);
        var gEdges = r.Cuts.Where(x => x.Lattice.StartsWith("g01")).Select(x => x.EdgeCount).ToArray();
        Assert.True(gEdges.Max() / gEdges.Min() < 1.01, "G01 graded N_cut should be constant (scale-invariant grading)");
        var uN = r.Cuts.Where(x => x.Lattice.StartsWith("uniform")).Select(x => x.EdgeCount).ToArray();
        Assert.True(Math.Abs(uN[3] / uN[0] - 64.0) / 64.0 < 0.01, $"uniform N_cut(8)/N_cut(1) = {uN[3] / uN[0]} (expect 64 = 8^2)");
        var uV = r.Cuts.Where(x => x.Lattice.StartsWith("uniform")).Select(x => x.NodesInside).ToArray();
        Assert.True(Math.Abs(uV[3] / uV[0] - 512.0) / 512.0 < 0.02, $"uniform N_inside(8)/N_inside(1) = {uV[3] / uV[0]} (expect 512 = 8^3)");
        // graded conductance ∝ r_h: sumG(8)/sumG(1) = 8
        var gC = r.Cuts.Where(x => x.Lattice.StartsWith("g01")).Select(x => x.ConductanceSum).ToArray();
        Assert.True(Math.Abs(gC[3] / gC[0] - 8.0) / 8.0 < 0.02, $"graded conductance(8)/conductance(1) = {gC[3] / gC[0]}");

        // ---- Task 1: entanglement entropy ----
        Assert.InRange(r.EntropyUniformSlope, 1.98, 2.02);
        var uEnt = r.Entropy.Where(x => x.Lattice == "uniform_h0.1").ToArray();
        Assert.True(Math.Abs(uEnt[3].RadialEntropy / uEnt[1].RadialEntropy - 1.0) < 0.01,
            $"uniform S_radial should be translation-invariant: {uEnt[1].RadialEntropy} vs {uEnt[3].RadialEntropy}");
        Assert.True(uEnt[0].RadialEntropy > 0.2 && uEnt[0].RadialEntropy < 0.6, $"S_radial = {uEnt[0].RadialEntropy}");
        var gEnt = r.Entropy.Where(x => x.Lattice.StartsWith("g01")).ToArray();
        for (int i = 1; i < gEnt.Length; i++)
            Assert.True(gEnt[i].RadialEntropy < gEnt[i - 1].RadialEntropy,
                $"graded S_radial must decrease with r_h (coarser lattice): {gEnt[i - 1].RadialEntropy} -> {gEnt[i].RadialEntropy}");
        Assert.True(Math.Abs(gEnt[0].CutChannels - gEnt[3].CutChannels) / gEnt[0].CutChannels < 1e-9, "graded cut channels constant");

        // ---- Task 2: soliton scaling and regularity ----
        foreach (var s in r.Solitons)
        {
            Assert.True(s.Energy < 0.0, $"soliton m={s.Mass}: E = {s.Energy}");
            Assert.True(Math.Abs(s.R90OverL - 6.77) < 0.1, $"m={s.Mass}: R90/L = {s.R90OverL}");
            Assert.True(Math.Abs(s.EnergyOverScale + 0.0547) < 0.0015, $"m={s.Mass}: E/(G^2 m^5) = {s.EnergyOverScale}");
            Assert.True(Math.Abs(s.ChemicalPotential - (s.Kinetic + s.Potential)) < 1e-6,
                $"m={s.Mass}: mu {s.ChemicalPotential} vs T+V {s.Kinetic + s.Potential}");
            Assert.True(Math.Abs(s.Virial) < 0.03 * Math.Abs(s.Kinetic), $"m={s.Mass}: virial {s.Virial} vs T {s.Kinetic}");
            // regular at r = 0 with no hard core: finite Phi(0) and non-zero finite psi(0)
            Assert.True(double.IsFinite(s.PhiAtCenter) && Math.Abs(s.PhiAtCenter) < 6.0, $"m={s.Mass}: Phi(0) {s.PhiAtCenter}");
            Assert.True(double.IsFinite(s.PsiAtCenter) && s.PsiAtCenter > 0.0, $"m={s.Mass}: psi(0) {s.PsiAtCenter}");
        }
        Assert.InRange(r.R90ScalingSlope, 0.98, 1.02);
        Assert.InRange(r.EnergyScalingSlope, 4.9, 5.1);
        Assert.InRange(r.ChemicalPotentialScalingSlope, 4.9, 5.1);
        var sol1 = r.Solitons.First(x => Math.Abs(x.Mass - 1.0) < 1e-12);
        Assert.True(Math.Abs(sol1.ChemicalPotential + 0.163) < 0.005, $"SN ground state mu = {sol1.ChemicalPotential} (literature ~ -0.163)");
        Assert.True(r.VirialResidual < 1e-3, $"virial residual {r.VirialResidual}");
        // Phi(0) scaling: Phi(0) ∝ -G m / L = -G^2 m^4 / hbar^2 -> m^4: check the m = 1 -> 2 ratio ~ 16
        var sol2 = r.Solitons.First(x => Math.Abs(x.Mass - 2.0) < 1e-12);
        var solHalf = r.Solitons.First(x => Math.Abs(x.Mass - 0.5) < 1e-12);
        Assert.True(Math.Abs(sol2.PhiAtCenter / sol1.PhiAtCenter - 16.0) / 16.0 < 0.03,
            $"Phi(0)(m=2)/Phi(0)(m=1) = {sol2.PhiAtCenter / sol1.PhiAtCenter} (expect 16 = m^4)");
        Assert.True(Math.Abs(solHalf.PhiAtCenter / sol1.PhiAtCenter - 0.0625) / 0.0625 < 0.03,
            $"Phi(0)(m=0.5)/Phi(0)(m=1) = {solHalf.PhiAtCenter / sol1.PhiAtCenter} (expect 1/16)");

        // ---- Task 2: time evolution ----
        Assert.True(r.NormDriftMax < 1e-12, $"norm drift {r.NormDriftMax}");
        Assert.True(r.EnergyDriftRelative < 1e-4, $"energy drift (relative) {r.EnergyDriftRelative}");
        Assert.True(r.EnergyDriftRelativeHalfDt < 0.75 * r.EnergyDriftRelative,
            $"dt scaling: {r.EnergyDriftRelative} -> {r.EnergyDriftRelativeHalfDt}");
        Assert.True(r.NormDriftMax < 1e-12);
        // the breathing perturbation stays bounded around the ground-state radius and oscillates through it
        Assert.True(r.R90Max > r.R90Ground && r.R90Min < r.R90Ground,
            $"R90 range [{r.R90Min}, {r.R90Max}] vs ground {r.R90Ground}");
        Assert.True((r.R90Max - r.R90Min) / r.R90Ground < 0.15,
            $"breathing amplitude {(r.R90Max - r.R90Min) / r.R90Ground}");
        var e0 = r.Evolution[0];
        Assert.True(Math.Abs(e0.Energy - (e0.Kinetic + 0.5 * e0.Potential)) < 1e-12, "E = T + V/2 at t=0");
    }

    // =====================================================================================================
    // 19. G12_TimeDeficitGeometry  (pure time deficit alpha(r) vs full Schwarzschild; time-budget quantum phase)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G12Result> G12Shared =
        new(() => Gflux.Core.Experiments.G12_TimeDeficitGeometry.Run());

    [Fact]
    public void G12_TimeDeficitGeometry()
    {
        var r = G12Shared.Value;
        const double Rs = Gflux.Core.Experiments.G12_TimeDeficitGeometry.Rs;
        double Alpha(double x) => Math.Sqrt(1.0 - Rs / x);

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G12_TimeDeficitGeometry — pure time deficit alpha(r) = sqrt(1 - r_s/r) vs full Schwarzschild");
        sb.AppendLine("Task 1a: radial free fall — EL of max proper time integral alpha(r) sqrt(1-v^2) dt: a = -(1-v^2) alpha'/alpha");
        sb.AppendLine("   r0        alpha      a_metric       a_newton      a/a_N     |a/a_N-1|   1/alpha^2");
        foreach (var x in r.FreeFall)
            sb.AppendLine($"   {F(x.R0, 1),7}  {F(x.Alpha, 8)}  {E(x.AccelMetric, 8)}  {E(x.AccelNewtonian, 8)}  {F(x.RatioToNewtonian, 7)}  {E(x.RelError, 3)}  {F(1.0 / (x.Alpha * x.Alpha), 7)}");
        sb.AppendLine("   variational proper-time maximum over r(t)=r0+0.5 c (t^2-delta^2), fixed endpoints, delta=1:");
        sb.AppendLine("   r0        alpha      c_var        a_EL          c_var/a_EL   c_var/a_N");
        foreach (var x in r.Variational)
            sb.AppendLine($"   {F(x.R0, 1),7}  {F(x.Alpha, 8)}  {E(x.AccelVariational, 8)}  {E(x.AccelEulerLagrange, 8)}  {F(x.RatioToEulerLagrange, 8)}  {F(x.RatioVariationalToNewtonian, 7)}");
        sb.AppendLine("Task 1b: light bending — pure time deficit (Fermat n = 1/alpha) vs full Schwarzschild");
        sb.AppendLine("   b         alpha_time     alpha_GR      alpha_Soldner  time/Soldner  GR/Soldner  time/GR");
        foreach (var x in r.Deflection)
            sb.AppendLine($"   {F(x.B, 1),7}  {F(x.AlphaTimeDeficit, 9)}  {F(x.AlphaSchwarzschild, 9)}  {F(x.AlphaSoldner, 9)}  {F(x.RatioTimeToSoldner, 7),10}  {F(x.RatioGrToSoldner, 7),9}  {F(x.RatioTimeToGr, 7)}");
        sb.AppendLine("Task 1c: perihelion precession (e = 0.2, 6 pi GM/[a(1-e^2)] = 3 pi r_s/[a(1-e^2)])");
        sb.AppendLine("   model               a      dphi         weak_einstein  ratio_to_weak  energy_drift   peris");
        foreach (var x in r.Precession)
            sb.AppendLine($"   {x.Model,-18} {F(x.A, 0),4}  {F(x.PrecessionPerOrbit, 8)}  {F(x.WeakEinstein, 8)}  {F(x.RatioToWeak, 7),12}  {E(x.EnergyDrift, 3),11}  {x.Perilhelia}");
        sb.AppendLine($"   precession fraction time-deficit/full (a=50, e=0.2) = {F(r.PrecessionFraction, 6)} (analytic PPN (2+2gamma-beta)/3 = 2/3 = {F(r.PrecessionFractionAnalytic, 6)})");
        sb.AppendLine("Task 2: time-budget quantum phase — H = -(hbar^2/2m)d^2/dr^2 + m(alpha-1) [exact] or m Phi [weak]");
        sb.AppendLine("   model               r1    dh     T      dphi_meas     dphi_COW      ratio    alpha_mid  ratio*alpha  |overlap|");
        foreach (var x in r.Cow)
            sb.AppendLine($"   {x.Model,-18} {F(x.R1, 0),4}  {F(x.DeltaH, 2),4}  {F(x.Time, 0),4}  {F(x.PhaseMeasured, 6),11}  {F(x.PhaseCow, 6),11}  {F(x.Ratio, 6),8}  {F(x.AlphaMid, 7),8}  {F(x.RatioAlphaCorrected, 6),10}  {F(x.OverlapModulus, 6)}");
        sb.AppendLine($"   weak: max |ratio-1| = {E(r.CowWeakMaxRelativeError)}, far field = {E(r.CowWeakFarFieldError)}, dh lin = {E(r.CowWeakDhLinearity)}, T lin = {E(r.CowWeakTLinearity)}");
        sb.AppendLine($"   exact alpha: max |ratio-1| = {E(r.CowExactMaxRelativeError)}, far = {E(r.CowExactFarFieldError)}, alpha-corrected max = {E(r.CowExactAlphaCorrectedMaxError)}, far = {E(r.CowExactAlphaCorrectedFarFieldError)}");
        sb.AppendLine("   Ehrenfest (m = 500, sigma = 0.25, r0 = 20, r in [10,30], a = 0.005, dt = 0.01, T = 20):");
        foreach (var x in r.Ehrenfest)
            sb.AppendLine($"   {x.Model,-18}: |<r>-rcl| = {E(x.MaxPositionResidual)}, |<p>-mv| = {E(x.MaxMomentumResidual)}, norm = {E(x.NormDriftMax)}, dE = {E(x.EnergyDriftMax)}, d<p>/dt/(-<V'>) = {F(x.ForceIdentityRatio, 6)}, accel/newtonian = {F(x.AccelRatioToNewtonian, 6)}");
        _output.WriteLine(sb.ToString());

        // ---- Task 1a: Newtonian limit and direct proper-time variation ----
        foreach (var x in r.FreeFall)
        {
            Assert.True(x.AccelMetric < 0.0, $"free fall acceleration must be inward: {x.R0} {x.AccelMetric}");
            Assert.True(Math.Abs(x.RatioToNewtonian - 1.0 / (x.Alpha * x.Alpha)) < 1e-12,
                $"free fall ratio at r={x.R0}: {x.RatioToNewtonian} vs 1/alpha^2 = {1.0 / (x.Alpha * x.Alpha)}");
        }
        // the ratio approaches 1 as 1/r: weak-field Newtonian limit
        for (int i = 1; i < r.FreeFall.Length; i++)
            Assert.True(r.FreeFall[i].RelError < r.FreeFall[i - 1].RelError, "free-fall Newtonian error must decrease with r");
        Assert.True(r.FreeFall[^1].RelError < 2e-4, $"weak-field free-fall error at r={r.FreeFall[^1].R0}: {r.FreeFall[^1].RelError}");
        foreach (var x in r.Variational)
        {
            Assert.True(Math.Abs(x.RatioToEulerLagrange - 1.0) < 5e-5,
                $"variational acceleration at r={x.R0}: c/a_EL = {x.RatioToEulerLagrange}");
        }
        Assert.True(Math.Abs(r.Variational[^1].RatioVariationalToNewtonian - 1.0) < 1.1e-3,
            $"variational acceleration at r={r.Variational[^1].R0} vs Newtonian: {r.Variational[^1].RatioVariationalToNewtonian}");

        // ---- Task 1b: pure time deficit = 1x Newtonian, full Schwarzschild = 2x ----
        var farDef = r.Deflection[^1];
        Assert.True(Math.Abs(farDef.RatioTimeToSoldner - 1.0) < 2e-3,
            $"time-deficit deflection / Soldner at b={farDef.B}: {farDef.RatioTimeToSoldner}");
        Assert.True(Math.Abs(farDef.RatioGrToSoldner - 2.0) < 3e-3,
            $"Schwarzschild deflection / Soldner at b={farDef.B}: {farDef.RatioGrToSoldner}");
        Assert.True(Math.Abs(farDef.RatioTimeToGr - 0.5) < 1e-3,
            $"time-deficit / Schwarzschild deflection: {farDef.RatioTimeToGr}");
        Assert.True(r.DeflectionRatioFar < 0.52 && r.DeflectionRatioFar > 0.5,
            $"far deflection ratio {r.DeflectionRatioFar} (missing factor 2 = spatial curvature)");
        foreach (var x in r.Deflection)
        {
            Assert.True(x.AlphaTimeDeficit > 0.0 && x.AlphaSchwarzschild > 0.0, $"deflection sign at b={x.B}");
            Assert.True(x.RatioTimeToGr > 0.5 && x.RatioTimeToGr < 0.52,
                $"time/GR deflection at b={x.B}: {x.RatioTimeToGr}");
        }
        // the ratio time/GR approaches 0.5 from above as the field weakens
        for (int i = 1; i < r.Deflection.Length; i++)
            Assert.True(r.Deflection[i].RatioTimeToGr < r.Deflection[i - 1].RatioTimeToGr,
                "time/GR deflection ratio must approach 0.5 as b grows");

        // ---- Task 1c: precession fraction = 2/3 (time deficit) + 1/3 (spatial curvature) ----
        var td50 = r.Precession.First(x => x.Model == "time_deficit_flat" && Math.Abs(x.A - 50.0) < 1e-9);
        var gr50 = r.Precession.First(x => x.Model == "schwarzschild_full" && Math.Abs(x.A - 50.0) < 1e-9);
        Assert.True(td50.PrecessionPerOrbit > 0.0, $"time-deficit precession must be prograde: {td50.PrecessionPerOrbit}");
        Assert.True(Math.Abs(gr50.PrecessionPerOrbit - 0.20608458) < 1e-4,
            $"Schwarzschild precession (a=50, e=0.2): {gr50.PrecessionPerOrbit}");
        Assert.True(Math.Abs(gr50.RatioToWeak - 1.04958) < 0.05,
            $"Schwarzschild / 3pi r_s/[a(1-e^2)] at a=50: {gr50.RatioToWeak}");
        Assert.True(Math.Abs(r.PrecessionFraction - 2.0 / 3.0) < 0.02,
            $"precession fraction time-deficit/full = {r.PrecessionFraction} (expect 2/3)");
        foreach (var x in r.Precession)
            Assert.True(x.EnergyDrift < 1e-9, $"{x.Model} a={x.A}: energy drift {x.EnergyDrift}");
        var td100 = r.Precession.First(x => x.Model == "time_deficit_flat" && Math.Abs(x.A - 100.0) < 1e-9);
        var gr100 = r.Precession.First(x => x.Model == "schwarzschild_full" && Math.Abs(x.A - 100.0) < 1e-9);
        double frac100 = td100.PrecessionPerOrbit / gr100.PrecessionPerOrbit;
        Assert.True(Math.Abs(frac100 - 2.0 / 3.0) < 0.005,
            $"weak-field precession fraction at a=100: {frac100}");

        // ---- Task 2: COW time-budget phase ----
        Assert.True(r.CowWeakMaxRelativeError < 5e-3, $"weak COW max relative error: {r.CowWeakMaxRelativeError}");
        Assert.True(r.CowWeakFarFieldError < 5e-4, $"weak COW far-field error: {r.CowWeakFarFieldError}");
        Assert.True(r.CowWeakFarFieldError < r.CowWeakMaxRelativeError / 10.0,
            $"weak COW far field {r.CowWeakFarFieldError} vs near {r.CowWeakMaxRelativeError}");
        Assert.True(Math.Abs(r.CowWeakDhLinearity) < 1e-3, $"weak COW dh linearity: {r.CowWeakDhLinearity}");
        Assert.True(Math.Abs(r.CowWeakTLinearity) < 5e-3, $"weak COW T linearity: {r.CowWeakTLinearity}");
        Assert.True(r.CowExactAlphaCorrectedMaxError < 5e-3,
            $"exact-alpha COW alpha-corrected error: {r.CowExactAlphaCorrectedMaxError}");
        Assert.True(r.CowExactAlphaCorrectedFarFieldError < 5e-4,
            $"exact-alpha COW alpha-corrected far-field error: {r.CowExactAlphaCorrectedFarFieldError}");
        // exact alpha carries the O(GM/r) clock correction ratio = 1/alpha(mid)
        foreach (var x in r.Cow.Where(x => x.Model == "time_budget_exact"))
        {
            Assert.True(x.PhaseMeasured < 0.0, $"COW exact phase sign: {x.PhaseMeasured}");
            Assert.True(x.OverlapModulus > 0.99, $"COW exact overlap: {x.OverlapModulus}");
            Assert.True(Math.Abs(x.Ratio - 1.0 / x.AlphaMid) < 1e-2,
                $"exact-alpha COW ratio at r1={x.R1}: {x.Ratio} vs 1/alpha = {1.0 / x.AlphaMid}");
            Assert.True(Math.Abs(x.RatioAlphaCorrected - 1.0) < 1e-2,
                $"exact-alpha corrected ratio: {x.RatioAlphaCorrected}");
        }
        foreach (var x in r.Cow.Where(x => x.Model == "time_budget_weak"))
        {
            Assert.True(x.PhaseMeasured < 0.0, $"COW weak phase sign: {x.PhaseMeasured}");
            Assert.True(x.OverlapModulus > 0.99, $"COW weak overlap: {x.OverlapModulus}");
            Assert.True(Math.Abs(x.Ratio - 1.0) < 1e-2, $"weak COW ratio: {x.Ratio}");
        }
        Assert.True(r.CowExactFarFieldError < r.CowExactMaxRelativeError / 3.0,
            $"exact-alpha COW far field {r.CowExactFarFieldError} vs near {r.CowExactMaxRelativeError}");

        // ---- Task 2: Ehrenfest theorem under the time-budget Hamiltonian ----
        foreach (var x in r.Ehrenfest)
        {
            Assert.True(x.NormDriftMax < 1e-12, $"{x.Model}: norm drift {x.NormDriftMax}");
            Assert.True(x.EnergyDriftMax < 1e-12, $"{x.Model}: energy drift {x.EnergyDriftMax}");
            Assert.True(x.MaxPositionResidual < 1e-3, $"{x.Model}: position residual {x.MaxPositionResidual}");
            Assert.True(x.MaxMomentumResidual < 5e-2, $"{x.Model}: momentum residual {x.MaxMomentumResidual}");
            Assert.True(Math.Abs(x.ForceIdentityRatio - 1.0) < 0.01, $"{x.Model}: d<p>/dt / (-<V'>) = {x.ForceIdentityRatio}");
        }
        var ehWeak = r.Ehrenfest.First(x => x.Model == "time_budget_weak");
        var ehExact = r.Ehrenfest.First(x => x.Model == "time_budget_exact");
        Assert.True(Math.Abs(ehWeak.AccelRatioToNewtonian - 1.0) < 1e-6,
            $"weak Ehrenfest acceleration / Newtonian: {ehWeak.AccelRatioToNewtonian}");
        Assert.True(Math.Abs(ehExact.AccelRatioToNewtonian - 1.0 / Alpha(20.0)) < 1e-3,
            $"exact-alpha Ehrenfest acceleration / Newtonian: {ehExact.AccelRatioToNewtonian} (expect 1/alpha(20) = {1.0 / Alpha(20.0)})");
    }

    // =====================================================================================================
    // 20. G13_GalaxyRotationAndClusters  (real SPARC rotation curves, BTFR, Coma Cluster, solar-system safety)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G13Result> G13Shared =
        new(() => Gflux.Core.Experiments.G13_GalaxyRotationAndClusters.Run());

    [Fact]
    public void G13_GalaxyRotationAndClusters()
    {
        var r = G13Shared.Value;
        const double Kpc = Gflux.Core.Experiments.G13_GalaxyRotationAndClusters.Kpc;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G13_GalaxyRotationAndClusters — SPARC rotation curves, BTFR, Verlinde-style profile, Coma Cluster");
        sb.AppendLine($"Data: {r.DataDirectory}; external={r.HasExternalData}");
        sb.AppendLine($"Parsed: {r.SparcGalaxies} SPARC galaxies, {r.SparcCurveRows} rotation points, {r.ComaMembers} Coma members, " +
            $"Chandra {r.ChandraClusters} clusters / {r.ChandraProfileClusters} profile clusters ({r.ChandraProfileRows} rows), ComaInChandra={r.ComaPresentInChandra}");
        sb.AppendLine("SPARC batch chi2/dof (Upsilon_disk=0.5, Upsilon_bulge=0.7, zero free parameters):");
        sb.AppendLine($"   Newtonian/G12: median {F(r.MedianChi2Newton, 3)}  mean {F(r.MeanChi2Newton, 3)}");
        sb.AppendLine($"   MOND a0=1.2e-10: median {F(r.MedianChi2Mond, 3)}  mean {F(r.MeanChi2Mond, 3)}");
        sb.AppendLine($"   Verlinde-style: median {F(r.MedianChi2Verlinde, 3)}  mean {F(r.MeanChi2Verlinde, 3)}");
        sb.AppendLine($"   outer Vobs/Vbar: median {F(r.OuterVelocityRatioMedian, 4)}  mean {F(r.OuterVelocityRatioMean, 4)}  n = {r.OuterVelocityRatioN}");
        sb.AppendLine("   representative galaxies:");
        sb.AppendLine("   galaxy            N    chi2/dof Newton   chi2/dof MOND   chi2/dof Verlinde  outer Vobs/Vbar   SBeff");
        foreach (var x in r.GalaxyRows.Where(x => x.Galaxy is "NGC3198" or "NGC2403" or "DDO154" or "UGC01281"
                     or "Synthetic_Spiral" or "Synthetic_LSB"))
            sb.AppendLine($"   {x.Galaxy,-15} {x.NPoints,3}  {F(x.Chi2NewtonRed, 3),14}  {F(x.Chi2MondRed, 3),15}  {F(x.Chi2VerlindeRed, 3),18}  {F(x.OuterVobsOverVbar, 3),16}  {F(x.SBeff, 1)}");
        sb.AppendLine($"BTFR: SPARC Q<=1 slope {F(r.BtfrSlope, 4)} (intercept {F(r.BtfrIntercept, 4)}, scatter {F(r.BtfrScatter, 4)} dex, n={r.BtfrN}); synthetic MOND sweep slope {F(r.SyntheticBtfrSlope, 6)}");
        sb.AppendLine("Solar-system safety:");
        sb.AppendLine($"   Earth 1 AU: a_N={E(r.SolarEarthAN, 4)}; MOND abs {E(r.MondEarthAbs, 3)} rel {E(r.MondEarthRel, 3)}; Verlinde abs {E(r.VerlindeEarthAbs, 3)} rel {E(r.VerlindeEarthRel, 3)}; G12 rel {E(r.G12EarthRel, 3)}");
        sb.AppendLine($"   Neptune 30 AU: a_N={E(r.SolarNeptuneAN, 4)}; MOND abs {E(r.MondNeptuneAbs, 3)} rel {E(r.MondNeptuneRel, 3)}; Verlinde abs {E(r.VerlindeNeptuneAbs, 3)} rel {E(r.VerlindeNeptuneRel, 3)}; G12 rel {E(r.G12NeptuneRel, 3)}");
        sb.AppendLine($"Coma: members {r.ComaMemberCountValue}, mean z {F(r.ComaMeanZ, 5)}, sigma_los {F(r.ComaSigmaKmS, 2)} km/s, R90 {F(r.ComaR90Mpc, 3)} Mpc");
        sb.AppendLine($"   benchmark: M_bar=1.5e14 Msun, R=1 Mpc -> a_N={E(r.ComaAN, 4)}, a_MOND={E(r.ComaAMond, 4)} ({F(r.ComaAMond / r.ComaAN, 4)} x a_N)");
        sb.AppendLine($"   R=1 Mpc: M_dyn={F(r.ComaMobsBenchmark / (1e14 * Gflux.Core.Experiments.G13_GalaxyRotationAndClusters.Msun), 3)}e14 Msun; M_pred/M_obs Newtonian {F(r.ComaRatioNewton, 4)} (missing x{F(r.ComaMissingNewton, 3)}), MOND {F(r.ComaRatioMond, 4)} (missing x{F(r.ComaMissingMond, 3)})");
        sb.AppendLine($"   R=R90:   M_dyn={F(r.ComaOuterMobs / (1e14 * Gflux.Core.Experiments.G13_GalaxyRotationAndClusters.Msun), 3)}e14 Msun; M_pred/M_obs Newtonian {F(r.ComaOuterRatioNewton, 4)} (missing x{F(r.ComaOuterMissingNewton, 3)}), MOND {F(r.ComaOuterRatioMond, 4)} (missing x{F(r.ComaOuterMissingMond, 3)})");
        _output.WriteLine(sb.ToString());

        // ---- Task 1: built-in fallback galaxies are deterministic and MOND beats Newtonian on both ----
        var (synGal, synCurves) = Gflux.Core.Experiments.G13_GalaxyRotationAndClusters.BuildSyntheticSample();
        Assert.Equal(2, synGal.Count);
        var synMond = Gflux.Core.Experiments.G13_GalaxyRotationAndClusters.PredictedMondVelocity;
        var synNewt = Gflux.Core.Experiments.G13_GalaxyRotationAndClusters.PredictedNewtonVelocity;
        foreach (var kv in synCurves)
        {
            double cN = 0.0, cM = 0.0;
            foreach (var p in kv.Value)
            {
                double vb2 = Gflux.Core.Experiments.G13_GalaxyRotationAndClusters.BaryonicV2(p.Vgas, p.Vdisk, p.Vbul);
                double rM = p.Rkpc * Kpc;
                cN += Math.Pow((p.Vobs - synNewt(vb2, rM)) / p.eVobs, 2);
                cM += Math.Pow((p.Vobs - synMond(vb2, rM)) / p.eVobs, 2);
            }
            Assert.True(cM < cN / 10.0, $"synthetic {kv.Key}: chi2 MOND {cM} vs Newton {cN}");
        }
        Assert.InRange(r.SyntheticBtfrSlope, 3.999, 4.001);

        // ---- Task 1/2: real SPARC parsing and batch evaluation ----
        if (r.HasExternalData)
        {
            Assert.Equal(175, r.SparcGalaxies);
            Assert.Equal(3391, r.SparcCurveRows);
            Assert.Equal(689, r.ComaMembers);
            Assert.True(r.ChandraClusters >= 240, $"Chandra clusters {r.ChandraClusters}");
            Assert.True(r.ChandraProfileClusters >= 240, $"Chandra profile clusters {r.ChandraProfileClusters}");
            Assert.True(r.ChandraProfileRows > 10000, $"Chandra profile rows {r.ChandraProfileRows}");
            Assert.False(r.ComaPresentInChandra, "Coma is not in the ACCEPT Chandra cluster sample -> fallback used");

            // zero-parameter batch statistics
            Assert.InRange(r.MedianChi2Newton, 50.0, 150.0);
            Assert.InRange(r.MeanChi2Newton, 200.0, 600.0);
            Assert.InRange(r.MedianChi2Mond, 5.0, 20.0);
            Assert.InRange(r.MeanChi2Mond, 20.0, 80.0);
            Assert.InRange(r.MedianChi2Verlinde, 8.0, 25.0);
            Assert.True(r.MedianChi2Mond < r.MedianChi2Newton / 3.0,
                $"MOND median {r.MedianChi2Mond} vs Newtonian {r.MedianChi2Newton}");
            Assert.True(r.MeanChi2Mond < r.MeanChi2Newton / 3.0,
                $"MOND mean {r.MeanChi2Mond} vs Newtonian {r.MeanChi2Newton}");
            Assert.True(r.MedianChi2Mond < r.MedianChi2Verlinde, "MOND median should beat simple Verlinde profile");
            Assert.InRange(r.OuterVelocityRatioMedian, 1.8, 2.2);
            Assert.InRange(r.OuterVelocityRatioMean, 1.8, 2.3);

            var ngc3198 = r.GalaxyRows.First(x => x.Galaxy == "NGC3198");
            var ddo154 = r.GalaxyRows.First(x => x.Galaxy == "DDO154");
            Assert.Equal(43, ngc3198.NPoints);
            Assert.InRange(ngc3198.Chi2NewtonRed, 500.0, 1200.0);
            Assert.InRange(ngc3198.Chi2MondRed, 5.0, 40.0);
            Assert.Equal(12, ddo154.NPoints);
            Assert.InRange(ddo154.Chi2NewtonRed, 4000.0, 8000.0);
            Assert.InRange(ddo154.Chi2MondRed, 50.0, 150.0);
            Assert.True(ddo154.OuterVobsOverVbar > 2.5, $"DDO154 outer Vobs/Vbar {ddo154.OuterVobsOverVbar}");
            Assert.InRange(r.BtfrN, 80, 95);
            Assert.InRange(r.BtfrSlope, 3.3, 3.8);
            Assert.InRange(r.BtfrScatter, 0.15, 0.30);
        }
        else
        {
            Assert.Equal(2, r.SparcGalaxies);
            Assert.Equal(17, r.SparcCurveRows);
            Assert.True(r.MedianChi2Mond < r.MedianChi2Newton);
            Assert.InRange(r.BtfrSlope, 3.99, 4.01);
            Assert.Equal(12, r.BtfrN);
        }

        // ---- Task 2: solar-system safety ----
        // MOND absolute deviation is a0 ~ 1.2e-10 m/s^2 (< 1e-8) at both orbits; the *relative* deviation
        // is 2.02e-8 at 1 AU and 1.82e-5 at 30 AU -> the literal <1e-8 relative criterion is NOT met.
        Assert.InRange(r.MondEarthAbs, 1.15e-10, 1.25e-10);
        Assert.InRange(r.MondNeptuneAbs, 1.15e-10, 1.25e-10);
        Assert.True(r.MondEarthAbs < 1e-8 && r.MondNeptuneAbs < 1e-8, "MOND absolute deviation should be <1e-8 m/s^2");
        Assert.InRange(r.MondEarthRel, 1.9e-8, 2.2e-8);
        Assert.InRange(r.MondNeptuneRel, 1.5e-5, 2.2e-5);
        Assert.True(r.MondNeptuneRel > 1e-8, "MOND relative deviation at Neptune is ~1.8e-5, not <1e-8");
        // Verlinde-style profile: sqrt(a0V/aN) relative deviation, not solar-system safe
        Assert.InRange(r.VerlindeEarthAbs, 7.5e-7, 9.0e-7);
        Assert.InRange(r.VerlindeEarthRel, 1.2e-4, 1.6e-4);
        Assert.InRange(r.VerlindeNeptuneRel, 3.5e-3, 4.8e-3);
        Assert.True(r.VerlindeEarthRel > 1e-8, "Verlinde-style profile is not solar-system safe at 1 AU");
        // G12 time-deficit relative correction = r_s/r: 1.97e-8 at 1 AU, 6.58e-10 at 30 AU
        Assert.InRange(r.G12EarthRel, 1.8e-8, 2.1e-8);
        Assert.InRange(r.G12NeptuneRel, 5.5e-10, 7.5e-10);

        // ---- Task 3: Coma cluster mass discrepancy ----
        Assert.InRange(r.ComaAN, 2.0e-11, 2.2e-11);
        Assert.InRange(r.ComaAMond / r.ComaAN, 2.90, 3.00);
        Assert.InRange(r.ComaRatioNewton, 0.20, 0.30);
        Assert.InRange(r.ComaMissingNewton, 3.5, 4.5);
        Assert.InRange(r.ComaRatioMond, 0.65, 0.75);
        Assert.InRange(r.ComaMissingMond, 1.35, 1.50);
        Assert.True(r.ComaMissingMond > 1.0, "single a0 does not close the Coma gap");
        if (r.HasExternalData)
        {
            Assert.InRange(r.ComaSigmaKmS, 900.0, 1000.0);
            Assert.InRange(r.ComaR90Mpc, 1.8, 2.3);
            Assert.InRange(r.ComaOuterMissingMond, 2.5, 3.2);
            Assert.InRange(r.ComaOuterMissingNewton, 7.0, 10.0);
        }
        else
        {
            Assert.InRange(r.ComaOuterMissingMond, 1.35, 1.50);
        }
    }

    // =====================================================================================================
    // 21. G14_CosmologyNoExpansion  (Pantheon+SH0ES SNe Ia vs LCDM, tired light, clock drift, IR optical field)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G14Result> G14Shared =
        new(() => Gflux.Core.Experiments.G14_CosmologyNoExpansion.Run());

    [Fact]
    public void G14_CosmologyNoExpansion()
    {
        var r = G14Shared.Value;
        Gflux.Core.Experiments.G14ModelFit Fit(string model) => r.Fits.First(x => x.Model == model);
        var lcdm = Fit("lcdm"); var tired = Fit("tired_light"); var clock = Fit("clock_drift"); var field = Fit("ir_field");

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G14_CosmologyNoExpansion — Pantheon+SH0ES SNe Ia vs four cosmologies (diagonal uncertainties)");
        sb.AppendLine($"Data: {r.DataDirectory}; external={r.HasExternalData}");
        sb.AppendLine($"Parsed: {r.N} SNe ({r.NUniqueCid} unique CIDs), z in [{F(r.ZMin, 5)}, {F(r.ZMax, 5)}], high-z (z>0.5) = {r.NHighZ}, median sigma_mu = {F(r.MedianSigmaMu, 4)} mag");
        sb.AppendLine("   model          k  H0[km/s/Mpc]  Omega_m   beta      chi2      dof   chi2/dof   RMS      RMS_hi   mean_hi   max|res|_hi   AIC      BIC");
        foreach (var x in r.Fits)
            sb.AppendLine($"   {x.Model,-13} {x.K,2}  {F(x.H0, 3),12}  {F(x.OmegaM, 4),7}  {F(x.Beta, 4),6}  {F(x.Chi2, 3),10}  {x.Dof,5}  {F(x.Chi2Red, 4),8}  {F(x.Rms, 4),7}  {F(x.RmsHighZ, 4),7}  {F(x.MeanHighZResidual, 4),8}  {F(x.MaxAbsHighZResidual, 3),12}  {F(x.Aic, 2),8}  {F(x.Bic, 2),8}");
        sb.AppendLine("Verdict table — three classic tests of cosmic expansion:");
        sb.AppendLine("   model          mu(z) [this fit]                       time dilation dt_obs=(1+z)dt_emit         Tolman surface brightness I(z)");
        foreach (var x in r.Fits)
            sb.AppendLine($"   {x.Model,-13} chi2/dof={F(x.Chi2Red, 4)} RMS_hi={F(x.RmsHighZ, 4)}   {x.TimeDilation,-42} {x.Tolman}");
        _output.WriteLine(sb.ToString());

        // ---- Task 1: parser and fallback ----
        var syn = Gflux.Core.Experiments.G14_CosmologyNoExpansion.BuildSyntheticSample();
        Assert.Equal(50, syn.Count);
        Assert.True(syn.All(x => x.Zhd > 0 && x.SigmaMu > 0), "synthetic SNe must be valid");
        if (r.HasExternalData)
        {
            Assert.Equal(1701, r.N);
            Assert.Equal(1543, r.NUniqueCid);
            Assert.Equal(210, r.NHighZ);
            Assert.InRange(r.ZMin, 0.001, 0.002);
            Assert.InRange(r.ZMax, 2.2, 2.3);
            Assert.InRange(r.MedianSigmaMu, 0.20, 0.24);
        }
        else
        {
            Assert.Equal(50, r.N);
            Assert.True(r.NHighZ >= 10 && r.NHighZ <= 15, $"synthetic high-z count {r.NHighZ}");
        }

        // ---- Task 2: fits ----
        foreach (var x in r.Fits)
        {
            Assert.True(double.IsFinite(x.Chi2) && x.Chi2 > 0, $"{x.Model}: chi2 {x.Chi2}");
            Assert.True(x.H0 > 40 && x.H0 < 100, $"{x.Model}: H0 {x.H0}");
            Assert.Equal(r.N - x.K, x.Dof);
            Assert.True(x.Aic > x.Chi2 && x.Bic > x.Chi2, $"{x.Model}: information criteria");
        }
        if (r.HasExternalData)
        {
            // Flat LCDM baseline
            Assert.InRange(lcdm.H0, 72.0, 74.0);
            Assert.InRange(lcdm.OmegaM, 0.30, 0.40);
            Assert.InRange(lcdm.Chi2Red, 0.43, 0.45);
            Assert.InRange(lcdm.RmsHighZ, 0.14, 0.17);
            // Simple tired light fails badly
            Assert.InRange(tired.H0, 63.0, 66.0);
            Assert.InRange(tired.Chi2Red, 1.4, 1.7);
            Assert.InRange(tired.RmsHighZ, 0.45, 0.58);
            Assert.InRange(tired.MeanHighZResidual, 0.40, 0.52);
            Assert.True(tired.Chi2 > lcdm.Chi2 + 1000.0, "tired light chi2 must be far worse than LCDM");
            // Static clock drift intermediate, still substantially worse
            Assert.InRange(clock.H0, 69.0, 72.0);
            Assert.InRange(clock.Chi2Red, 0.47, 0.52);
            Assert.InRange(clock.RmsHighZ, 0.165, 0.185);
            Assert.True(clock.Chi2 > lcdm.Chi2 + 50.0, "clock drift should be worse than LCDM");
            Assert.True(clock.Chi2 > field.Chi2 + 50.0, "IR field beats clock drift");
            // Gflux IR optical-field response tracks LCDM closely with the same number of parameters
            Assert.InRange(field.H0, 71.0, 74.0);
            Assert.InRange(field.Beta, 0.15, 0.25);
            Assert.InRange(field.Chi2Red, 0.43, 0.45);
            Assert.InRange(field.RmsHighZ, 0.14, 0.17);
            Assert.True(Math.Abs(field.Chi2 - lcdm.Chi2) < 2.0,
                $"IR field chi2 {field.Chi2} vs LCDM {lcdm.Chi2}");
            Assert.True(Math.Abs(field.Aic - lcdm.Aic) < 2.0, "IR field AIC should track LCDM");
            Assert.True(field.RmsHighZ < clock.RmsHighZ && field.RmsHighZ < tired.RmsHighZ);
            Assert.True(tired.Aic > lcdm.Aic + 1000.0);
        }
        else
        {
            Assert.InRange(lcdm.H0, 68.0, 72.0);
            Assert.InRange(lcdm.OmegaM, 0.25, 0.35);
            Assert.True(lcdm.Chi2Red < 1.0, $"synthetic LCDM chi2/dof {lcdm.Chi2Red}");
            Assert.True(tired.Chi2 > clock.Chi2, "synthetic tired light worse than clock drift");
            Assert.True(clock.Chi2 > lcdm.Chi2, "synthetic clock drift worse than LCDM");
            Assert.True(Math.Abs(field.Chi2 - lcdm.Chi2) < 2.0, "synthetic IR field tracks LCDM");
        }

        // ---- Task 3: theoretical verdict strings for the three tests ----
        Assert.Contains("yes", lcdm.TimeDilation);
        Assert.Contains("NO", tired.TimeDilation);
        Assert.Contains("NO", tired.Tolman);
        Assert.Contains("1+z", clock.TimeDilation);
        Assert.Contains("NO", clock.Tolman);      // static d_A=d_c gives (1+z)^-2, not Tolman -4
        Assert.Contains("NO", field.Tolman);      // static angular geometry, not -4
        Assert.Contains("yes", field.TimeDilation);
    }

    // =====================================================================================================
    // 22. G15_ExpandingTimeDeficit  (expanding geometry + Gflux time-deficit on Pantheon+SH0ES)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G15Result> G15Shared =
        new(() => Gflux.Core.Experiments.G15_ExpandingTimeDeficit.Run());

    [Fact]
    public void G15_ExpandingTimeDeficit()
    {
        var r = G15Shared.Value;
        Gflux.Core.Experiments.G15ModelFit Fit(string model) => r.Fits.First(x => x.Model == model);
        var lcdm = Fit("lcdm"); var eds = Fit("eds"); var edsG = Fit("eds_gflux"); var lcdmG = Fit("lcdm_gflux");

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G15_ExpandingTimeDeficit — expanding geometry + Gflux time-deficit vs Pantheon+SH0ES");
        sb.AppendLine($"Data: {r.DataDirectory}; external={r.HasExternalData}");
        sb.AppendLine($"Parsed: {r.N} SNe ({r.NUniqueCid} unique CIDs), z in [{F(r.ZMin, 5)}, {F(r.ZMax, 5)}], high-z (z>0.5) = {r.NHighZ}, median sigma_mu = {F(r.MedianSigmaMu, 4)} mag");
        sb.AppendLine("   model          k  H0[km/s/Mpc]  Omega_m   gamma      chi2      dof   chi2/dof   RMS      RMS_hi   mean_hi   max|res|_hi   AIC      BIC      age[Gyr]  Tolman(z1)  Tolman(z2)");
        foreach (var x in r.Fits)
            sb.AppendLine($"   {x.Model,-13} {x.K,2}  {F(x.H0, 3),12}  {F(x.OmegaM, 4),7}  {F(x.Gamma, 4),6}  {F(x.Chi2, 3),10}  {x.Dof,5}  {F(x.Chi2Red, 4),8}  {F(x.Rms, 4),7}  {F(x.RmsHighZ, 4),7}  {F(x.MeanHighZResidual, 4),8}  {F(x.MaxAbsHighZResidual, 3),12}  {F(x.Aic, 2),8}  {F(x.Bic, 2),8}  {F(x.AgeGyr, 3),8}  {F(x.TolmanFactorZ1, 4),10}  {F(x.TolmanFactorZ2, 4),10}");
        sb.AppendLine($"   EdS -> hybrid EdS+Gflux: gamma={F(edsG.Gamma, 4)} (positive extra dimming F=1+gamma z/(1+z)); Delta chi2 = {F(edsG.Chi2 - eds.Chi2, 2)}");
        sb.AppendLine($"   LCDM -> LCDM+Gflux: gamma={F(lcdmG.Gamma, 4)}; Delta chi2 = {F(lcdmG.Chi2 - lcdm.Chi2, 3)}, Delta AIC = {F(lcdmG.Aic - lcdm.Aic, 3)}, Delta BIC = {F(lcdmG.Bic - lcdm.Bic, 3)}");
        sb.AppendLine("Verdict matrix:");
        sb.AppendLine("   model          mu(z)                          time dilation (1+z)   Tolman I/(1+z)^-4   age[Gyr]");
        foreach (var x in r.Fits)
            sb.AppendLine($"   {x.Model,-13} chi2/dof={F(x.Chi2Red, 4)} RMS_hi={F(x.RmsHighZ, 4)}   yes                   {F(x.TolmanFactorZ1, 4)} at z=1       {F(x.AgeGyr, 3)}");
        _output.WriteLine(sb.ToString());

        if (r.HasExternalData)
        {
            Assert.Equal(1701, r.N);
            Assert.Equal(1543, r.NUniqueCid);
            Assert.Equal(210, r.NHighZ);
            Assert.InRange(r.MedianSigmaMu, 0.20, 0.24);
        }
        else
        {
            Assert.Equal(50, r.N);
            Assert.True(r.NHighZ >= 10 && r.NHighZ <= 15);
        }
        foreach (var x in r.Fits)
        {
            Assert.True(double.IsFinite(x.Chi2) && x.Chi2 > 0, $"{x.Model}: chi2");
            Assert.True(x.H0 > 40 && x.H0 < 100, $"{x.Model}: H0");
            Assert.Equal(r.N - x.K, x.Dof);
            Assert.True(x.AgeGyr > 5 && x.AgeGyr < 20, $"{x.Model}: age {x.AgeGyr}");
            Assert.True(x.Aic > x.Chi2 && x.Bic > x.Chi2, $"{x.Model}: IC");
        }
        if (r.HasExternalData)
        {
            // 1. baseline LCDM
            Assert.InRange(lcdm.H0, 72.0, 74.0);
            Assert.InRange(lcdm.OmegaM, 0.30, 0.40);
            Assert.InRange(lcdm.Chi2Red, 0.43, 0.45);
            Assert.InRange(lcdm.AgeGyr, 12.0, 12.8);
            Assert.Equal(1.0, lcdm.TolmanFactorZ1, 12);
            // 2. matter-only EdS: severe missing-acceleration deficit
            Assert.InRange(eds.H0, 66.0, 69.0);
            Assert.InRange(eds.Chi2Red, 0.80, 0.86);
            Assert.True(eds.Chi2 > lcdm.Chi2 + 600.0, $"EdS chi2 {eds.Chi2} vs LCDM {lcdm.Chi2}");
            Assert.InRange(eds.RmsHighZ, 0.29, 0.34);
            Assert.InRange(eds.MeanHighZResidual, 0.22, 0.30);
            Assert.InRange(eds.AgeGyr, 9.0, 10.5);
            Assert.InRange(lcdm.AgeGyr - eds.AgeGyr, 2.0, 3.5);
            // 3. hybrid EdS + Gflux time-deficit: recovers LCDM quality with same k=2, positive gamma
            Assert.InRange(edsG.H0, 72.0, 74.5);
            Assert.InRange(edsG.Gamma, 0.50, 0.60);
            Assert.InRange(edsG.Chi2Red, 0.43, 0.45);
            Assert.InRange(edsG.RmsHighZ, 0.14, 0.17);
            Assert.True(edsG.Gamma > 0.0, "hybrid EdS requires positive gamma (extra dimming)");
            Assert.True(Math.Abs(edsG.Chi2 - lcdm.Chi2) < 2.0,
                $"hybrid EdS chi2 {edsG.Chi2} vs LCDM {lcdm.Chi2}");
            Assert.True(edsG.Chi2 < eds.Chi2 - 500.0, "Gflux term must remove the EdS deficit");
            Assert.True(edsG.Aic < eds.Aic - 500.0);
            Assert.InRange(edsG.AgeGyr, 8.5, 9.3);
            Assert.InRange(edsG.TolmanFactorZ1, 0.58, 0.65);
            Assert.InRange(edsG.TolmanFactorZ2, 0.51, 0.57);
            // 4. LCDM + residual gamma: no significant improvement, penalized by AIC/BIC
            Assert.InRange(lcdmG.H0, 72.0, 73.5);
            Assert.InRange(lcdmG.OmegaM, 0.20, 0.30);
            Assert.InRange(lcdmG.Gamma, -0.15, -0.06);
            Assert.True(Math.Abs(lcdmG.Chi2 - lcdm.Chi2) < 1.0,
                $"residual gamma chi2 change {lcdmG.Chi2 - lcdm.Chi2}");
            Assert.True(lcdmG.Aic > lcdm.Aic, "extra gamma penalized by AIC");
            Assert.True(lcdmG.Bic > lcdm.Bic + 5.0, "extra gamma penalized by BIC");
            Assert.InRange(lcdmG.TolmanFactorZ1, 1.08, 1.15);
            Assert.InRange(lcdmG.TolmanFactorZ2, 1.12, 1.20);
            Assert.InRange(lcdmG.AgeGyr, 13.2, 13.9);
        }
        else
        {
            Assert.InRange(lcdm.H0, 68.0, 72.0);
            Assert.InRange(lcdm.OmegaM, 0.25, 0.35);
            Assert.True(lcdm.Chi2Red < 1.0);
            Assert.True(eds.Chi2 > lcdm.Chi2 + 50.0, "synthetic EdS worse than LCDM");
            Assert.True(Math.Abs(edsG.Chi2 - lcdm.Chi2) < 2.0, "synthetic hybrid EdS tracks LCDM");
            Assert.True(edsG.Gamma > 0.0, "synthetic hybrid EdS gamma positive");
            Assert.True(lcdmG.Aic > lcdm.Aic, "synthetic residual gamma penalized by AIC");
        }
        // expanding geometry keeps Tolman (1+z)^-4 exactly for gamma=0; gamma adds F(z)^-2
        Assert.Equal(1.0, lcdm.TolmanFactorZ1, 12);
        Assert.Equal(1.0, eds.TolmanFactorZ1, 12);
        Assert.NotEqual(1.0, edsG.TolmanFactorZ1);
        Assert.NotEqual(1.0, lcdmG.TolmanFactorZ1);
    }

    // =====================================================================================================
    // 23. G17_OpticalMediumMetric  (one scalar field as effective optical medium n(r))
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G17Result> G17Shared =
        new(() => Gflux.Core.Experiments.G17_OpticalMediumMetric.Run());

    [Fact]
    public void G17_OpticalMediumMetric()
    {
        var r = G17Shared.Value;
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G17_OpticalMediumMetric — n_iso(r) = (1+r_s/4r)^3/(1-r_s/4r) vs time-deficit and saturated optical media");
        sb.AppendLine($"   weak-field slope (n-1)/(r_s/r) at r=1000: iso {F(r.WeakFieldSlopeIso, 6)} (expect 1), time-deficit {F(r.WeakFieldSlopeTime, 6)} (expect 0.5)");
        sb.AppendLine("Light deflection (Fermat geodesics of h=n^2 delta), r_s=1:");
        sb.AppendLine("   b/r_s  time_def      iso           sat0.01       sat0.1        sat0.5        GR            Soldner     iso/Soldner  time/Soldner  time/iso");
        foreach (var x in r.Deflection)
            sb.AppendLine($"   {F(x.B, 0),5}  {F(x.AlphaTimeDeficit, 9)}  {F(x.AlphaIso, 9)}  {F(x.AlphaSat001, 9)}  {F(x.AlphaSat01, 9)}  {F(x.AlphaSat05, 9)}  {F(x.AlphaGr, 9)}  {F(x.AlphaSoldner, 9)}  {F(x.RatioIsoToSoldner, 8)}  {F(x.RatioTimeToSoldner, 8)}  {F(x.RatioTimeToIso, 8)}");
        sb.AppendLine("Shapiro delay (R1=R2=1e5 r_s; GR one-way formula r_s ln(4R1R2/b^2), round-trip 2x):");
        sb.AppendLine("   b/r_s  field          one_way     round_trip  gr_one_way  gr_round    round/GR   residual");
        foreach (var x in r.Shapiro)
            sb.AppendLine($"   {F(x.B, 0),5}  {x.Field,-13}  {F(x.OneWayExcess, 7)}  {F(x.RoundTripExcess, 7)}  {F(x.GrOneWayFormula, 7)}  {F(x.GrRoundTripFormula, 7)}  {F(x.RoundTripRatio, 7)}  {E(x.RelativeResidual, 3)}");
        sb.AppendLine("Photon sphere (min of r*n(r)) and critical impact parameter b_crit:");
        sb.AppendLine("   field               r0/rs   r_ph       b_crit      shift_from_GR  rel_shift   n(0)");
        foreach (var x in r.PhotonSphere)
            sb.AppendLine($"   {x.Field,-18}  {F(x.R0, 3),5}  {F(x.PhotonSphereRadius, 7)}  {F(x.BCrit, 7)}  {F(x.ShiftFromGr, 7),12}  {E(x.RelativeShift, 3)}   {E(x.NAtCenter, 3)}");
        _output.WriteLine(sb.ToString());

        // ---- Task 1a: light deflection ----
        foreach (var x in r.Deflection)
        {
            Assert.True(double.IsFinite(x.AlphaIso) && x.AlphaIso > 0, $"iso deflection b={x.B}");
            Assert.True(Math.Abs(x.AlphaIso - x.AlphaGr) < 1e-6,
                $"iso vs exact GR deflection at b={x.B}: {x.AlphaIso} vs {x.AlphaGr}");
            Assert.True(Math.Abs(x.RatioIsoToGr - 1.0) < 1e-4, $"iso/GR at b={x.B}: {x.RatioIsoToGr}");
            Assert.True(x.RatioTimeToIso > 0.48 && x.RatioTimeToIso < 0.52,
                $"time/iso at b={x.B}: {x.RatioTimeToIso}");
        }
        var def1000 = r.Deflection.First(x => Math.Abs(x.B - 1000.0) < 1e-9);
        Assert.InRange(def1000.RatioIsoToSoldner, 1.99, 2.01);
        Assert.InRange(def1000.RatioTimeToSoldner, 0.99, 1.01);
        Assert.True(Math.Abs(def1000.RatioTimeToIso - 0.5) < 0.001, "time-deficit deflection is half isotropic/GR");
        // saturated medium: exterior deflection nearly unchanged; largest core shifts ~0.5% at b=10
        foreach (var x in r.Deflection)
        {
            Assert.True(Math.Abs(x.AlphaSat001 / x.AlphaIso - 1.0) < 1e-5, $"sat0.01 deflection b={x.B}");
            Assert.True(Math.Abs(x.AlphaSat01 / x.AlphaIso - 1.0) < 5e-4, $"sat0.1 deflection b={x.B}");
            Assert.True(Math.Abs(x.AlphaSat05 / x.AlphaIso - 1.0) < 0.01, $"sat0.5 deflection b={x.B}");
        }

        // ---- Task 1b: Shapiro delay ----
        foreach (var x in r.Shapiro)
        {
            if (x.Field == "time_deficit")
            {
                Assert.True(x.RoundTripRatio > 0.49 && x.RoundTripRatio < 0.51,
                    $"time-deficit Shapiro ratio {x.RoundTripRatio}");
            }
            else
            {
                Assert.True(Math.Abs(x.RoundTripRatio - 1.0) < 2e-3,
                    $"{x.Field} Shapiro ratio b={x.B}: {x.RoundTripRatio}");
                var isoRow = r.Shapiro.First(y => Math.Abs(y.B - x.B) < 1e-9 && y.Field == "iso");
                Assert.True(Math.Abs(x.RoundTripRatio - isoRow.RoundTripRatio) < 1e-4,
                    $"{x.Field} Shapiro should track iso at b={x.B}");
            }
        }
        var sh1000Iso = r.Shapiro.First(x => Math.Abs(x.B - 1000.0) < 1e-9 && x.Field == "iso");
        Assert.InRange(sh1000Iso.RoundTripRatio, 0.999, 1.001);
        Assert.InRange(sh1000Iso.OneWayExcess, 10.5, 10.7);
        Assert.InRange(sh1000Iso.GrRoundTripFormula, 21.1, 21.3);
        var sh100Iso = r.Shapiro.First(x => Math.Abs(x.B - 100.0) < 1e-9 && x.Field == "iso");
        Assert.InRange(sh100Iso.RoundTripRatio, 0.998, 1.002);

        // ---- Task 1c: photon sphere and critical impact parameter ----
        var psIso = r.PhotonSphere.First(x => x.Field == "isotropic_exact");
        var psTime = r.PhotonSphere.First(x => x.Field == "time_deficit_g12");
        var ps1 = r.PhotonSphere.First(x => x.Field == "iso_sat_r0_0.01");
        var ps2 = r.PhotonSphere.First(x => x.Field == "iso_sat_r0_0.1");
        var ps3 = r.PhotonSphere.First(x => x.Field == "iso_sat_r0_0.5");
        Assert.InRange(psIso.PhotonSphereRadius, 0.9325, 0.9335);
        Assert.InRange(psIso.BCrit, 2.5980, 2.5982);
        Assert.True(Math.Abs(psIso.BCrit - 1.5 * Math.Sqrt(3.0)) < 1e-4, "iso b_crit must equal 3 sqrt3/2");
        Assert.InRange(psTime.PhotonSphereRadius, 1.499, 1.501);
        Assert.True(Math.Abs(psTime.BCrit - psIso.BCrit) < 1e-4, "time-deficit b_crit equals GR value");
        // saturated regulator shifts b_crit downward monotonically with r0
        Assert.True(ps1.BCrit < psIso.BCrit && ps2.BCrit < ps1.BCrit && ps3.BCrit < ps2.BCrit,
            $"b_crit not monotonic in r0: {ps1.BCrit}, {ps2.BCrit}, {ps3.BCrit}");
        Assert.InRange(ps1.RelativeShift, -1e-4, 0.0);
        Assert.InRange(ps2.RelativeShift, -3e-3, -5e-4);
        Assert.InRange(ps3.RelativeShift, -0.06, -0.02);
        Assert.InRange(ps1.PhotonSphereRadius, 0.932, 0.934);
        Assert.InRange(ps2.PhotonSphereRadius, 0.928, 0.932);
        Assert.InRange(ps3.PhotonSphereRadius, 0.84, 0.86);
        // finite node capacity: n(0) = 1/(r0^2 sqrt(1+r0^2)) finite
        foreach (var (row, r0) in new[] { (ps1, 0.01), (ps2, 0.1), (ps3, 0.5) })
        {
            double expected = 1.0 / (r0 * r0 * Math.Sqrt(1.0 + r0 * r0));
            Assert.True(double.IsFinite(row.NAtCenter) && row.NAtCenter > 1.0, $"{row.Field}: n(0) {row.NAtCenter}");
            Assert.True(Math.Abs(row.NAtCenter / expected - 1.0) < 1e-3,
                $"{row.Field}: n(0) {row.NAtCenter} vs {expected}");
        }
        // weak-field slope checks
        Assert.InRange(r.WeakFieldSlopeIso, 1.0, 1.001);
        Assert.InRange(r.WeakFieldSlopeTime, 0.5, 0.501);
    }

    // =====================================================================================================
    // 24. G18_BulletClusterLensing  (2D Bullet Cluster toy model: baryonic vs IR boost vs CDM)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G18Result> G18Shared =
        new(() => Gflux.Core.Experiments.G18_BulletClusterLensing.Run());

    [Fact]
    public void G18_BulletClusterLensing()
    {
        var r = G18Shared.Value;
        Gflux.Core.Experiments.G18ModelRow Fit(string model) => r.Models.First(x => x.Model == model);
        var bar = Fit("baryonic_newtonian"); var mond = Fit("gflux_ir_mond"); var cdm = Fit("cdm_reference");

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G18_BulletClusterLensing — 2D projected Plummer Bullet Cluster (1E 0657-558) toy model");
        sb.AppendLine($"Sigma_crit={E(r.SigmaCrit, 3)} Msun/kpc^2, a0={E(r.A0, 3)} m/s^2, aperture R={F(r.ApertureRadius, 0)} kpc");
        sb.AppendLine($"gas peaks x = {F(r.GasLeftX, 0)}, {F(r.GasRightX, 0)} kpc; galaxy peaks x = {F(r.GalaxyLeftX, 0)}, {F(r.GalaxyRightX, 0)} kpc");
        sb.AppendLine("   model                 peakL     peakR    off_gas_L off_gas_R off_gal_L off_gal_R  kappaL   kappaR   kappaL/bar kappaR/bar  Mlens/Mbar_L Mlens/Mbar_R");
        foreach (var x in r.Models)
            sb.AppendLine($"   {x.Model,-21} {F(x.PeakLeftX, 2),8}  {F(x.PeakRightX, 2),8}  {F(x.PeakLeftOffsetFromGas, 3),9}  {F(x.PeakRightOffsetFromGas, 3),9}  {F(x.PeakLeftOffsetFromGalaxy, 3),8}  {F(x.PeakRightOffsetFromGalaxy, 3),8}  {F(x.PeakLeftKappa, 4),7}  {F(x.PeakRightKappa, 4),7}  {F(x.PeakLeftOverBar, 4),10}  {F(x.PeakRightOverBar, 4),10}  {F(x.MLensOverMBarLeft, 4),11}  {F(x.MLensOverMBarRight, 4),11}");
        _output.WriteLine(sb.ToString());

        // ---- Task 1/2: baryonic Newtonian model peaks on gas ----
        Assert.InRange(bar.PeakLeftX, -203.0, -199.0);
        Assert.InRange(bar.PeakRightX, 148.0, 152.0);
        Assert.True(Math.Abs(bar.PeakLeftOffsetFromGalaxy) > 190.0, $"bar left offset from galaxy {bar.PeakLeftOffsetFromGalaxy}");
        Assert.True(Math.Abs(bar.PeakRightOffsetFromGalaxy) > 190.0, $"bar right offset from galaxy {bar.PeakRightOffsetFromGalaxy}");
        Assert.InRange(bar.PeakLeftKappa, 0.65, 0.75);
        Assert.InRange(bar.PeakRightKappa, 0.74, 0.84);
        Assert.Equal(1.0, bar.MLensOverMBarLeft, 8);
        Assert.Equal(1.0, bar.MLensOverMBarRight, 8);

        // ---- IR / MOND-like boost: peaks stay trapped on the X-ray gas ----
        Assert.InRange(mond.PeakLeftX, -202.0, -194.0);
        Assert.InRange(mond.PeakRightX, 144.0, 152.0);
        Assert.True(Math.Abs(mond.PeakLeftOffsetFromGalaxy) > 190.0,
            $"MOND left peak off galaxy: {mond.PeakLeftOffsetFromGalaxy}");
        Assert.True(Math.Abs(mond.PeakRightOffsetFromGalaxy) > 190.0,
            $"MOND right peak off galaxy: {mond.PeakRightOffsetFromGalaxy}");
        Assert.True(Math.Abs(mond.PeakLeftOffsetFromGas) < 5.0 && Math.Abs(mond.PeakRightOffsetFromGas) < 5.0,
            "IR boost leaves peaks on the gas (shift ~2 kpc, not ~200 kpc)");
        Assert.True(mond.PeakLeftKappa > bar.PeakLeftKappa && mond.PeakRightKappa > bar.PeakRightKappa,
            "IR boost increases peak convergence");
        Assert.InRange(mond.MLensOverMBarLeft, 1.5, 2.2);
        Assert.InRange(mond.MLensOverMBarRight, 1.7, 2.3);
        Assert.InRange(mond.PeakLeftOverBar, 1.5, 2.1);
        Assert.InRange(mond.PeakRightOverBar, 1.7, 2.2);

        // ---- CDM reference: peaks align with the collisionless galaxies ----
        Assert.InRange(cdm.PeakLeftX, -403.0, -397.0);
        Assert.InRange(cdm.PeakRightX, 347.0, 353.0);
        Assert.True(Math.Abs(cdm.PeakLeftOffsetFromGalaxy) < 3.0, $"CDM left off galaxy {cdm.PeakLeftOffsetFromGalaxy}");
        Assert.True(Math.Abs(cdm.PeakRightOffsetFromGalaxy) < 3.0, $"CDM right off galaxy {cdm.PeakRightOffsetFromGalaxy}");
        Assert.True(Math.Abs(cdm.PeakLeftOffsetFromGas) > 190.0 && Math.Abs(cdm.PeakRightOffsetFromGas) > 190.0,
            "CDM peaks are ~200 kpc from the gas");
        Assert.True(cdm.PeakLeftKappa > 5.0 && cdm.PeakRightKappa > 5.0, "CDM peak convergence amplitude");
        Assert.InRange(cdm.MLensOverMBarLeft, 5.0, 6.5);
        Assert.InRange(cdm.MLensOverMBarRight, 4.0, 5.5);
        Assert.True(cdm.MLensOverMBarLeft > mond.MLensOverMBarLeft * 2.0, "CDM mass ratio exceeds MOND boost");

        // ---- direct map checks at the gas vs galaxy positions ----
        double kBarGas = Gflux.Core.Experiments.G18_BulletClusterLensing.KappaBar(-200, 0);
        double kBarGal = Gflux.Core.Experiments.G18_BulletClusterLensing.KappaBar(-400, 0);
        double kMondGas = Gflux.Core.Experiments.G18_BulletClusterLensing.KappaEffective(-200, 0);
        double kMondGal = Gflux.Core.Experiments.G18_BulletClusterLensing.KappaEffective(-400, 0);
        double kCdmGas = Gflux.Core.Experiments.G18_BulletClusterLensing.KappaCdm(-200, 0);
        double kCdmGal = Gflux.Core.Experiments.G18_BulletClusterLensing.KappaCdm(-400, 0);
        Assert.True(kBarGas > kBarGal, "baryonic convergence peaks on gas");
        Assert.True(kMondGas > kMondGal, "MOND-like convergence still peaks on gas");
        Assert.True(kCdmGal > kCdmGas, "CDM convergence peaks on galaxies");
        Assert.True(r.Profile.Length > 250, "profile x map should cover the model axis");
        Assert.InRange(r.Profile.First().X, -801.0, -799.0);
        Assert.InRange(r.Profile.Last().X, 699.0, 701.0);
    }

    // =====================================================================================================
    // 25. G19_BAOSoundHorizon  (BAO cosmic ruler: LCDM, EdS, hybrid EdS+Gflux, static IR field)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G19Result> G19Shared =
        new(() => Gflux.Core.Experiments.G19_BAOSoundHorizon.Run());

    [Fact]
    public void G19_BAOSoundHorizon()
    {
        var r = G19Shared.Value;
        Gflux.Core.Experiments.G19ModelFit Fit(string model) => r.Models.First(x => x.Model == model);
        var lcdm = Fit("lcdm"); var eds = Fit("eds"); var hyb = Fit("hybrid_eds_gflux");
        var hybF = Fit("hybrid_eds_gflux_dhF"); var stat = Fit("static_ir_field");

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G19_BAOSoundHorizon — BAO cosmic ruler test of the G14/G15 models");
        sb.AppendLine($"Representative BAO table: {r.Data.Length} measurements over z=0.15..2.33; standard r_d={F(r.StandardRd, 2)} Mpc");
        sb.AppendLine("   model                     H0      Om      gamma   chi2_fix(dof) chi2/dof  free_rd   chi2_free(dof) chi2/dof   F_AP(0.5)  F_AP(1.5)  F_AP(2.3)   rel(0.5/1.5/2.3)");
        foreach (var x in r.Models)
            sb.AppendLine($"   {x.Model,-24} {F(x.H0, 3),7}  {F(x.OmegaM, 4),6}  {F(x.Gamma, 4),6}  {F(x.Chi2Fixed, 2),11} ({x.DofFixed,2})  {F(x.Chi2FixedRed, 2),7}  {F(x.FreeRd, 3),8}  {F(x.Chi2Free, 2),13} ({x.DofFree,2})  {F(x.Chi2FreeRed, 3),7}  {F(x.Fap05, 4),9}  {F(x.Fap15, 4),9}  {F(x.Fap23, 4),9}   {E(x.FapRel05, 2)}/{E(x.FapRel15, 2)}/{E(x.FapRel23, 2)}");
        sb.AppendLine($"   BAO-fitted gamma (D_H*(1+gamma z/(1+z))): {F(r.BestBaoGammaDhF, 4)}, chi2_free={F(r.BestBaoChi2DhF, 3)}; (D_H/(1+gamma z/(1+z))): {F(r.BestBaoGammaDhDivF, 4)}, chi2_free={F(r.BestBaoChi2DhDivF, 3)}");
        _output.WriteLine(sb.ToString());

        // ---- Task 1: self-contained table ----
        Assert.Equal(15, r.Data.Length);
        Assert.True(r.Data.All(d => d.Z > 0.14 && d.Z < 2.4 && d.Sigma > 0));
        Assert.True(r.Data.Any(d => d.Observable == "DV"));
        Assert.Contains(r.Data, d => d.Z == 0.38 && d.Observable == "DM");
        Assert.Contains(r.Data, d => d.Z == 2.33 && d.Observable == "DH");
        Assert.Equal(147.09, r.StandardRd, 6);
        Assert.Equal(75, r.Residuals.Length);

        // ---- Task 2: fixed vs free r_d, shape mismatch ----
        // LCDM: fixed r_d has an H0/r_d calibration offset; free r_d removes it and fits the shape
        Assert.InRange(lcdm.Chi2Fixed, 250.0, 300.0);
        Assert.InRange(lcdm.Chi2FixedRed, 16.0, 20.0);
        Assert.InRange(lcdm.FreeRd, 132.0, 137.0);
        Assert.InRange(lcdm.Chi2Free, 16.0, 21.0);
        Assert.InRange(lcdm.Chi2FreeRed, 1.1, 1.5);
        Assert.True(lcdm.Chi2Free < lcdm.Chi2Fixed / 10.0, "free ruler removes the LCDM calibration offset");
        // EdS shape fails badly even with a free ruler
        Assert.True(eds.Chi2Fixed > lcdm.Chi2Fixed + 1000.0, "EdS fixed-r_d chi2");
        Assert.InRange(eds.FreeRd, 114.0, 118.5);
        Assert.InRange(eds.Chi2Free, 280.0, 370.0);
        Assert.InRange(eds.Chi2FreeRed, 20.0, 27.0);
        Assert.True(eds.Chi2Free > lcdm.Chi2Free * 10.0, "EdS shape mismatch remains with free r_d");
        // hybrid EdS+Gflux (plain EdS spatial ruler): same shape as EdS, worse fixed-r_d due to higher H0
        Assert.True(Math.Abs(hyb.Chi2Free - eds.Chi2Free) < 1e-6, "hybrid plain ruler has the EdS shape");
        Assert.True(hyb.Chi2Fixed > eds.Chi2Fixed, "hybrid fixed r_d worse due to H0=73.16");
        Assert.InRange(hyb.FreeRd, 105.0, 109.5);
        Assert.InRange(hyb.FapRel05, 0.13, 0.17);
        Assert.InRange(hyb.FapRel15, 0.17, 0.22);
        Assert.InRange(hyb.FapRel23, 0.16, 0.21);
        // radial D_H rescaling by F(z)=1+gamma z/(1+z): improves over EdS but still fails, and distorts AP
        Assert.InRange(hybF.Chi2Free, 90.0, 115.0);
        Assert.True(hybF.Chi2Free < hyb.Chi2Free / 2.0, "D_H rescaling improves EdS");
        Assert.True(hybF.Chi2Free > lcdm.Chi2Free * 4.0, "D_H rescaling does not rescue EdS shape");
        Assert.InRange(hybF.Chi2FreeRed, 6.0, 9.0);
        Assert.InRange(hybF.FapRel05, -0.04, -0.02);
        Assert.InRange(hybF.FapRel15, -0.12, -0.08);
        Assert.InRange(hybF.FapRel23, -0.16, -0.12);
        Assert.True(hybF.FapRel05 < hyb.FapRel05 && hybF.FapRel15 < hyb.FapRel15 && hybF.FapRel23 < hyb.FapRel23,
            "D_H rescaling changes the sign of the AP distortion");
        // static Gflux IR field: free-r_d shape is better than EdS but still worse than LCDM
        Assert.InRange(stat.FreeRd, 123.0, 129.0);
        Assert.InRange(stat.Chi2Free, 25.0, 40.0);
        Assert.InRange(stat.Chi2FreeRed, 1.8, 2.8);
        Assert.True(stat.Chi2Free > lcdm.Chi2Free && stat.Chi2Free < eds.Chi2Free,
            "static shape lies between LCDM and EdS");
        Assert.InRange(stat.FapRel05, 0.02, 0.05);
        Assert.InRange(stat.FapRel15, -0.08, -0.04);
        Assert.InRange(stat.FapRel23, -0.15, -0.11);
        // AP baseline values
        Assert.InRange(lcdm.Fap05, 0.58, 0.60);
        Assert.InRange(lcdm.Fap15, 2.40, 2.46);
        Assert.InRange(lcdm.Fap23, 4.50, 4.60);
        // BAO-fitted gamma for the rescaled hybrids cannot beat LCDM shape
        Assert.InRange(r.BestBaoGammaDhF, 0.40, 0.55);
        Assert.InRange(r.BestBaoGammaDhDivF, -0.48, -0.34);
        Assert.True(r.BestBaoChi2DhF > lcdm.Chi2Free * 4.0);
        Assert.True(r.BestBaoChi2DhDivF > lcdm.Chi2Free * 4.0);
        // all free-r_d residuals finite
        Assert.All(r.Residuals, x => Assert.True(double.IsFinite(x.FracResidualFree) && double.IsFinite(x.FracResidualFixed)));
    }

    // =====================================================================================================
    // 26. G20_EmergentEquivalence  (WEP on a discrete time-budget lattice; Eötvös h-convergence)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G20Result> G20Shared =
        new(() => Gflux.Core.Experiments.G20_EmergentEquivalence.Run());

    [Fact]
    public void G20_EmergentEquivalence()
    {
        var r = G20Shared.Value;
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G20_EmergentEquivalence — WEP on a discrete time-budget lattice (no force law inserted)");
        sb.AppendLine($"r_s=1, r0={F(r.R0, 0)}, x0={F(r.X0, 0)}, sigma={F(r.Sigma, 0)}, T={F(r.T, 0)}; alpha0={F(r.Alpha0, 7)}, alpha'={E(r.AlphaPrime0, 4)}");
        sb.AppendLine($"a_pred = -alpha alpha' = {E(r.APred, 5)}, -dln(alpha)/dx = {E(r.APredLog, 5)}, -grad Phi = {E(r.APredNewton, 5)} m/s^2");
        sb.AppendLine("   h      mu*h_max  a(mu=1)       a(mu=2)       a(mu=4)       a/pred(1/2/4)             eta12       eta14       eta24       max|dE/E|   max|dQ/Q|");
        foreach (var x in r.Refinement)
            sb.AppendLine($"   {F(x.H, 3),-6} {F(x.MuHMax, 2),6}  {E(x.AccelMu1, 5)}  {E(x.AccelMu2, 5)}  {E(x.AccelMu4, 5)}  {F(x.RatioMu1, 5)}/{F(x.RatioMu2, 5)}/{F(x.RatioMu4, 5)}   {E(x.Eta12, 3)}  {E(x.Eta14, 3)}  {E(x.Eta24, 3)}  {E(x.MaxEnergyDrift, 2)}  {E(x.MaxChargeDrift, 2)}");
        sb.AppendLine($"   finest h={F(r.Refinement[^1].H, 3)}: eta12={E(r.FinestEta12, 3)}, eta14={E(r.FinestEta14, 3)}, eta24={E(r.FinestEta24, 3)}; eta14 scaling exponent (0.5->0.25)={F(r.Eta14ScalingExponent, 3)}");
        sb.AppendLine($"   massless (mu=0, k0={F(r.MasslessK0, 2)}, h=0.5, T=30): speed={F(r.MasslessSpeed, 5)} vs alpha0={F(r.MasslessAlpha, 5)} (lattice group speed {F(r.MasslessPredSpeed, 5)}), displacement={F(r.MasslessDisplacement, 3)}, max|dE/E|={E(r.MasslessEnergyDrift, 2)}");
        _output.WriteLine(sb.ToString());

        // ---- predictions ----
        Assert.InRange(r.Alpha0, 0.9994, 0.9996);
        Assert.InRange(r.APred, -5.01e-7, -4.99e-7);
        Assert.InRange(r.APredLog, -5.01e-7, -4.99e-7);
        Assert.InRange(r.APredNewton, -5.01e-7, -4.99e-7);
        Assert.Equal(4, r.Refinement.Length);
        Assert.Equal(new[] { 1.0, 0.5, 0.25, 0.125 }, r.Refinement.Select(x => x.H).ToArray());

        // ---- massive packets fall inward with ~common acceleration; Eötvös shrinks with h ----
        foreach (var x in r.Refinement)
        {
            Assert.True(x.AccelMu1 < 0 && x.AccelMu2 < 0 && x.AccelMu4 < 0, $"h={x.H}: massive packets must fall inward");
            Assert.True(x.MaxChargeDrift < 1e-12, $"h={x.H}: charge drift {x.MaxChargeDrift}");
            Assert.True(x.MaxEnergyDrift < 1e-3, $"h={x.H}: energy drift {x.MaxEnergyDrift}");
        }
        var finest = r.Refinement[^1];
        var coarsest = r.Refinement[0];
        foreach (double ratio in new[] { finest.RatioMu1, finest.RatioMu2, finest.RatioMu4 })
            Assert.True(Math.Abs(ratio - 1.0) < 0.01, $"finest a/a_pred = {ratio}");
        Assert.InRange(finest.AccelMu1, -5.1e-7, -4.9e-7);
        Assert.InRange(finest.AccelMu4, -5.1e-7, -4.9e-7);
        // eta decreases monotonically with refinement and reaches <1e-3 at h=0.125
        for (int i = 1; i < r.Refinement.Length; i++)
        {
            Assert.True(r.Refinement[i].Eta12 < r.Refinement[i - 1].Eta12, $"eta12 not decreasing at h={r.Refinement[i].H}");
            Assert.True(r.Refinement[i].Eta14 < r.Refinement[i - 1].Eta14, $"eta14 not decreasing at h={r.Refinement[i].H}");
            Assert.True(r.Refinement[i].Eta24 < r.Refinement[i - 1].Eta24, $"eta24 not decreasing at h={r.Refinement[i].H}");
            Assert.True(r.Refinement[i].MaxEnergyDrift < r.Refinement[i - 1].MaxEnergyDrift,
                $"energy drift not shrinking at h={r.Refinement[i].H}");
        }
        Assert.InRange(coarsest.Eta14, 0.03, 0.05);
        Assert.InRange(finest.Eta12, 3e-4, 6e-4);
        Assert.InRange(finest.Eta14, 7e-4, 1.2e-3);
        Assert.InRange(finest.Eta24, 4e-4, 7e-4);
        Assert.True(finest.Eta14 < coarsest.Eta14 / 20.0, "Eötvös violation must shrink strongly with refinement");
        Assert.InRange(r.Eta14ScalingExponent, 1.5, 2.2);
        Assert.True(finest.MaxEnergyDrift < 1e-5, $"finest energy drift {finest.MaxEnergyDrift}");
        Assert.True(r.FinestChargeDrift < 1e-12, $"finest charge drift {r.FinestChargeDrift}");

        // ---- massless traveling pulse does not fall; it propagates at ~alpha ----
        Assert.InRange(r.MasslessSpeed, 0.95, 1.05);
        Assert.True(Math.Abs(r.MasslessSpeed - r.MasslessAlpha) < 0.01,
            $"massless speed {r.MasslessSpeed} vs alpha0 {r.MasslessAlpha}");
        Assert.True(r.MasslessDisplacement > 20.0, $"massless displacement {r.MasslessDisplacement}");
        Assert.True(r.MasslessEnergyDrift < 1e-4, $"massless energy drift {r.MasslessEnergyDrift}");
        Assert.True(r.Trajectories.Length > 3 * 4 * 20, "trajectory CSV rows");
    }

    // =====================================================================================================
    // 27. G21_InformationFieldDynamics  (dynamical information field: Bullet regimes + two-branch causality)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G21Result> G21Shared =
        new(() => Gflux.Core.Experiments.G21_InformationFieldDynamics.Run());

    [Fact]
    public void G21_InformationFieldDynamics()
    {
        var r = G21Shared.Value;
        Gflux.Core.Experiments.G21BulletRow Row(string regime) => r.BulletRows.First(x => x.Regime == regime);
        var causal = Row("causal_c_tau_0.65");
        var slow10 = Row("slow_tau_10");
        var slow100 = Row("slow_tau_100");
        var slow300 = Row("slow_tau_300");
        var col = Row("collisionless_comoving");

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G21_InformationFieldDynamics — Bullet cluster dynamical I(x,t) + two-branch causal sharing");
        sb.AppendLine($"Bullet: t_coll={F(r.CollisionTimeMyr, 0)} Myr, v={F(r.CrossingSpeedKpcPerMyr, 1)} kpc/Myr, tau_causal=L/c={F(r.TauCausalMyr, 3)} Myr");
        sb.AppendLine("   regime                 tau     peakL     peakR    off_gas_L off_gas_R off_gal_L off_gal_R  I/bar_L  I/bar_R  Mlens/Mbar_L Mlens/Mbar_R");
        foreach (var x in r.BulletRows)
            sb.AppendLine($"   {x.Regime,-21} {F(x.TauMyr, 2),6}  {F(x.PeakLeftX, 2),7}  {F(x.PeakRightX, 2),7}  {F(x.OffsetGasLeft, 2),8}  {F(x.OffsetGasRight, 2),8}  {F(x.OffsetGalaxyLeft, 2),8}  {F(x.OffsetGalaxyRight, 2),8}  {F(x.InfoOverBarLeft, 4),7}  {F(x.InfoOverBarRight, 4),7}  {F(x.MLensOverBarLeft, 4),10}  {F(x.MLensOverBarRight, 4),10}");
        sb.AppendLine($"Microscopic: L={F(r.L, 1)}, c={F(r.C, 1)}, sigma={F(r.MicroSigma, 2)}, t_arrival=L/c={F(r.TArrival, 3)}, t_share=2L/c={F(r.TShare, 3)}");
        sb.AppendLine($"   probe x=0: rho_inst={E(r.ProbeRhoInstant, 4)}, cross={E(r.ProbeCrossTerm, 4)} (fraction {F(r.ProbeCrossFraction, 3)}), Phi_inst={F(r.PhiInstantProbe, 5)}");
        sb.AppendLine($"   causal I_probe: t=2 {E(r.ProbeCausalI_Before, 4)}, t=7 {F(r.ProbeCausalI_BeforeTShare, 5)}, t=12 {F(r.ProbeCausalI_AfterTShare, 5)}");
        sb.AppendLine($"   probe phase causal: t=2 {E(r.PhaseCausalBefore, 4)}, t=7 {F(r.PhaseCausalBeforeTShare, 5)}, t=12 {F(r.PhaseCausalAfterTShare, 5)}; instant: t=2 {E(r.PhaseInstantBefore, 4)}, t=7 {F(r.PhaseInstantBeforeTShare, 5)}, t=12 {F(r.PhaseInstantAfterTShare, 5)}");
        sb.AppendLine($"   linearity max|I(A+B)-I(A)-I(B)|={E(r.LinearityResidualCausal, 3)}; instantaneous cross integral={E(r.InstantCrossIntegral, 3)}; probe cross fraction={F(r.ProbeCrossFraction, 3)}");
        _output.WriteLine(sb.ToString());

        // ---- Task 1: Bullet cluster regimes ----
        Assert.Equal(5, r.BulletRows.Length);
        Assert.InRange(r.TauCausalMyr, 0.64, 0.66);
        // regime 1: causal tau=L/c tracks the slowed gas (lag < ~1 kpc), peaks ~200 kpc from galaxies
        Assert.True(Math.Abs(causal.OffsetGasLeft) < 1.0 && Math.Abs(causal.OffsetGasRight) < 1.0,
            $"causal offsets from gas {causal.OffsetGasLeft}, {causal.OffsetGasRight}");
        Assert.True(Math.Abs(causal.OffsetGalaxyLeft) > 190 && Math.Abs(causal.OffsetGalaxyRight) > 190,
            "causal information peaks remain ~200 kpc from galaxies");
        Assert.InRange(causal.InfoOverBarLeft, 0.95, 1.05);
        Assert.InRange(causal.InfoOverBarRight, 0.95, 1.05);
        // regime 2: slow relaxation lag grows monotonically with tau (relative to gas)
        Assert.True(slow10.OffsetGasLeft > 2 && slow10.OffsetGasRight < -2, "tau=10 lag");
        Assert.True(slow100.OffsetGasLeft > 40 && slow100.OffsetGasRight < -40, "tau=100 lag");
        Assert.True(slow300.OffsetGasLeft > 80 && slow300.OffsetGasRight < -80, "tau=300 lag");
        Assert.True(slow10.OffsetGasLeft < slow100.OffsetGasLeft && slow100.OffsetGasLeft < slow300.OffsetGasLeft,
            "lag should grow with tau");
        Assert.True(Math.Abs(slow10.OffsetGalaxyLeft) > 190 && Math.Abs(slow100.OffsetGalaxyLeft) > 190
            && Math.Abs(slow300.OffsetGalaxyLeft) > 190, "slow relaxation peaks far from galaxies");
        // regime 3: collisionless comoving information component aligns with galaxies and gives ~5-6x mass
        Assert.True(Math.Abs(col.OffsetGalaxyLeft) < 3.0 && Math.Abs(col.OffsetGalaxyRight) < 3.0,
            $"collisionless peak offsets from galaxies {col.OffsetGalaxyLeft}, {col.OffsetGalaxyRight}");
        Assert.True(Math.Abs(col.OffsetGasLeft) > 190 && Math.Abs(col.OffsetGasRight) > 190,
            "collisionless lens peak is ~200 kpc from the gas");
        Assert.InRange(col.InfoOverBarLeft, 4.0, 4.8);
        Assert.InRange(col.InfoOverBarRight, 3.5, 4.3);
        Assert.InRange(col.MLensOverBarLeft, 5.0, 5.8);
        Assert.InRange(col.MLensOverBarRight, 4.4, 5.3);

        // ---- Task 2: microscopic two-branch superposition ----
        Assert.Equal(8.0, r.TShare, 9);
        Assert.Equal(4.0, r.TArrival, 9);
        Assert.InRange(r.ProbeCrossFraction, 0.49, 0.51);
        Assert.InRange(r.ProbeRhoInstant, 1.0e-5, 2.0e-5);
        Assert.InRange(r.PhiInstantProbe, 1.9, 2.1);
        // causal wave probe starts tiny before first arrival and grows strongly after t_share
        Assert.True(r.ProbeCausalI_Before < 0.01, $"causal I before arrival {r.ProbeCausalI_Before}");
        Assert.True(r.ProbeCausalI_BeforeTShare > 1.0 && r.ProbeCausalI_AfterTShare > 3.0);
        Assert.True(r.PhaseCausalBefore < 0.01, $"causal phase before arrival {r.PhaseCausalBefore}");
        Assert.True(r.PhaseCausalAfterTShare > r.PhaseCausalBeforeTShare && r.PhaseCausalBeforeTShare > r.PhaseCausalBefore);
        // instantaneous mean-field already gives a nonzero phase at t=2 (no causal delay)
        Assert.InRange(r.PhaseInstantBefore, 3.5, 4.5);
        Assert.True(r.PhaseInstantBefore > 1000.0 * r.PhaseCausalBefore,
            "instantaneous mean-field acts long before causal waves arrive");
        Assert.True(r.PhaseInstantAfterTShare > r.PhaseInstantBefore);
        // causal wave equation is linear in its source; instantaneous mean-field carries a 50% interference cross term
        Assert.True(r.LinearityResidualCausal < 1e-12, $"causal linearity residual {r.LinearityResidualCausal}");
        Assert.True(r.InstantCrossIntegral > 1e-6, $"instantaneous cross integral {r.InstantCrossIntegral}");
        Assert.True(r.Superposition.Length > 20, "superposition time series");
    }

    // =====================================================================================================
    // 28. G22_PhaseTransitionInfoField  (two-phase information field: shock melting + Solar System + galaxy core)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G22Result> G22Shared =
        new(() => Gflux.Core.Experiments.G22_PhaseTransitionInfoField.Run());

    [Fact]
    public void G22_PhaseTransitionInfoField()
    {
        var r = G22Shared.Value;
        Gflux.Core.Experiments.G22BulletRow Row(string transition, double tShock) =>
            r.BulletRows.First(x => x.Transition == transition && Math.Abs(x.TShockOverTc - tShock) < 1e-9);
        var smooth05 = Row("smooth", 0.5);
        var smooth50 = Row("smooth", 5.0);
        var sharp05 = Row("sharp", 0.5);
        var sharp50 = Row("sharp", 5.0);

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G22_PhaseTransitionInfoField — order parameter phi(a,T)=1/(1+(a/a0)^p)*1/(1+(T/Tc)^q)");
        sb.AppendLine($"Bullet: t_coll={F(r.CollisionTimeMyr, 0)} Myr, tau_causal=L/c={F(r.TauCausalMyr, 3)} Myr, R_c={F(r.ClusterScaleKpc, 0)} kpc, shock half-width={F(r.ShockHalfWidthKpc, 0)} kpc");
        sb.AppendLine("   transition T_shock/Tc   peakL     peakR     phi_gas_L/R        phi_gal_L/R        off_gal_L/R      off_gas_L/R     Mlens/Mbar_L/R");
        foreach (var x in r.BulletRows)
            sb.AppendLine($"   {x.Transition,-10} {F(x.TShockOverTc, 2),8}  {F(x.PeakLeftX, 2),7}  {F(x.PeakRightX, 2),7}  {F(x.PhiGasLeft, 4)}/{F(x.PhiGasRight, 4)}  {F(x.PhiGalaxyLeft, 4)}/{F(x.PhiGalaxyRight, 4)}  {F(x.OffsetGalaxyLeft, 2)}/{F(x.OffsetGalaxyRight, 2)}  {F(x.OffsetGasLeft, 2)}/{F(x.OffsetGasRight, 2)}   {F(x.MLensOverBarLeft, 3)}/{F(x.MLensOverBarRight, 3)}");
        sb.AppendLine("Solar System around 1 Msun (ambient T=2.725 K, T_c=1e7 K):");
        foreach (var x in r.SolarRows)
            sb.AppendLine($"   {x.Location,-20} a={E(x.Accel, 4)} m/s^2 (a/a0={E(x.AccelOverA0, 4)}), phi_smooth={E(x.PhiSmooth, 4)}, phi_sharp={E(x.PhiSharp, 4)} — {x.Note}");
        sb.AppendLine($"Galaxy radial toy: M_star={F(r.StarMassMsun / 1e10, 1)}e10 Msun (rc={F(r.StarCoreKpc, 1)} kpc) + M_diff={F(r.DiffuseMassMsun / 1e10, 1)}e10 Msun (rc={F(r.DiffuseCoreKpc, 1)} kpc): r50={F(r.RadialR50Kpc, 2)} kpc");
        sb.AppendLine($"   transition width (phi 0.1-0.9): p=1 {F(r.RadialWidthP1Kpc, 2)} kpc, p=4 {F(r.RadialWidthP4Kpc, 2)} kpc; max|d2v/dr2| [4,10] kpc: p=1 {F(r.RadialMaxCurvatureP1, 3)}, p=4 {F(r.RadialMaxCurvatureP4, 3)} km/s/kpc^2");
        sb.AppendLine($"   flat rotation [8,80] kpc: p=1 {F(r.RadialFlatVMinP1, 2)}-{F(r.RadialFlatVMaxP1, 2)} km/s; p=4 {F(r.RadialFlatVMinP4, 2)}-{F(r.RadialFlatVMaxP4, 2)} km/s");
        _output.WriteLine(sb.ToString());

        // ---- Task 1: Bullet Cluster automatic phase switch ----
        Assert.Equal(8, r.BulletRows.Length);
        Assert.Equal(2, r.BulletRows.Select(x => x.Transition).Distinct().Count());
        Assert.All(r.BulletRows, x =>
        {
            // without manual decoupling the coherent phase pins the lensing peaks to the galaxies
            Assert.True(Math.Abs(x.OffsetGalaxyLeft) < 2.0 && Math.Abs(x.OffsetGalaxyRight) < 2.5,
                $"{x.Transition} T={x.TShockOverTc}: galaxy offsets {x.OffsetGalaxyLeft}, {x.OffsetGalaxyRight}");
            Assert.True(Math.Abs(x.OffsetGasLeft) > 190 && Math.Abs(x.OffsetGasRight) > 190,
                $"{x.Transition} T={x.TShockOverTc}: peaks should detach from gas");
            Assert.True(x.PhiGalaxyLeft > 0.6 && x.PhiGalaxyRight > 0.6,
                $"{x.Transition} T={x.TShockOverTc}: outer cool galaxies should be coherent");
            Assert.True(x.MLensOverBarLeft > 3.5 && x.MLensOverBarRight > 3.2,
                $"{x.Transition} T={x.TShockOverTc}: M_lens/M_bar too low");
        });
        // shock melting: gas condensate falls sharply with T_shock, galaxy condensate is unaffected
        Assert.True(smooth05.PhiGasLeft > smooth50.PhiGasLeft * 10.0, "smooth gas must melt as T_shock rises");
        Assert.True(sharp05.PhiGasLeft > sharp50.PhiGasLeft * 100.0, "sharp gas must melt sharply");
        Assert.InRange(smooth05.PhiGasLeft, 0.50, 0.58);
        Assert.InRange(smooth50.PhiGasLeft, 0.02, 0.045);
        Assert.InRange(sharp05.PhiGasLeft, 0.88, 0.95);
        Assert.True(sharp50.PhiGasLeft < 1e-3, $"sharp hot gas residual {sharp50.PhiGasLeft}");
        Assert.InRange(smooth05.PhiGalaxyLeft, 0.62, 0.68);
        Assert.InRange(sharp05.PhiGalaxyLeft, 0.90, 0.94);
        Assert.True(sharp05.PhiGalaxyLeft > sharp05.PhiGasLeft * 1.005 || sharp05.PhiGalaxyRight > sharp05.PhiGasRight,
            "cool galaxies retain a larger condensate than shocked gas in the sharp model");
        // effective lensing-to-baryonic mass ratio (includes baryons + information)
        Assert.InRange(smooth05.MLensOverBarLeft, 4.2, 4.4);
        Assert.InRange(smooth05.MLensOverBarRight, 3.8, 4.0);
        Assert.InRange(sharp50.MLensOverBarLeft, 5.2, 5.5);
        Assert.InRange(sharp50.MLensOverBarRight, 4.6, 4.9);
        Assert.True(sharp50.MLensOverBarLeft > smooth50.MLensOverBarLeft,
            "sharper transition keeps the cold galaxies fully coherent");

        // ---- Task 2a: Solar System suppression ----
        Assert.Equal(2, r.SolarRows.Length);
        var solar1 = r.SolarRows[0];
        var solar30 = r.SolarRows[1];
        Assert.Equal(1.0, solar1.R_Au, 12);
        Assert.Equal(30.0, solar30.R_Au, 12);
        Assert.InRange(solar1.Accel, 5.8e-3, 6.0e-3);
        Assert.InRange(solar30.Accel, 6.5e-6, 6.7e-6);
        // sharp p=4 phase is suppressed to ~1e-31 (1 AU) and ~1e-19 (30 AU)
        Assert.True(solar1.PhiSharp < 1e-25, $"sharp phi(1 AU)={solar1.PhiSharp}");
        Assert.True(solar30.PhiSharp < 1e-15, $"sharp phi(30 AU)={solar30.PhiSharp}");
        // smooth p=1: 2.0e-8 at 1 AU is <1e-6, but 1.8e-5 at 30 AU is NOT <1e-6
        Assert.True(solar1.PhiSmooth < 1e-6, $"smooth phi(1 AU)={solar1.PhiSmooth}");
        Assert.InRange(solar30.PhiSmooth, 1.0e-5, 3.0e-5);

        // ---- Task 2b: radial galaxy toy, smooth vs sharp ----
        Assert.True(r.RadialRows.Length > 300, "radial profile rows");
        Assert.InRange(r.RadialR50Kpc, 4.5, 5.5);
        // sharp transition is much narrower than smooth
        Assert.True(r.RadialWidthP4Kpc < r.RadialWidthP1Kpc / 3.0,
            $"widths p1={r.RadialWidthP1Kpc}, p4={r.RadialWidthP4Kpc}");
        // sharp p=4 produces a ~6x larger velocity-curvature kink in the transition region
        Assert.True(r.RadialMaxCurvatureP4 > 3.0 * r.RadialMaxCurvatureP1,
            $"curvatures p1={r.RadialMaxCurvatureP1}, p4={r.RadialMaxCurvatureP4}");
        // both give flat outer rotation curves (~160-180 km/s)
        Assert.InRange(r.RadialFlatVMinP1, 155.0, 165.0);
        Assert.InRange(r.RadialFlatVMaxP1, 168.0, 176.0);
        Assert.InRange(r.RadialFlatVMinP4, 168.0, 175.0);
        Assert.InRange(r.RadialFlatVMaxP4, 174.0, 182.0);
        Assert.True(r.RadialFlatVMaxP1 - r.RadialFlatVMinP1 < 15.0, "p=1 rotation curve should be flat");
        Assert.True(r.RadialFlatVMaxP4 - r.RadialFlatVMinP4 < 15.0, "p=4 rotation curve should be flat");
    }

    // =====================================================================================================
    // 29. G23_DynamicExponentScreening  (smooth p(rho), q(R) law across Solar System, galaxy, Bullet)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G23Result> G23Shared =
        new(() => Gflux.Core.Experiments.G23_DynamicExponentScreening.Run());

    [Fact]
    public void G23_DynamicExponentScreening()
    {
        var r = G23Shared.Value;
        Gflux.Core.Experiments.G23SensitivityRow Sens(double rhoS) =>
            r.SensitivityRows.First(x => Math.Abs(x.RhoS - rhoS) < 1e-30);
        Gflux.Core.Experiments.G23BulletRow Bullet(double rhoS, double tShock) =>
            r.BulletRows.First(x => Math.Abs(x.RhoS - rhoS) < 1e-30 && Math.Abs(x.TShockOverTc - tShock) < 1e-9);

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G23_DynamicExponentScreening — p(rho)=1+3x/(1+x), x=(rho/rho_s)^" + F(r.Gamma, 1) + "; q(R)=2+4y/(1+y), y=R/" + F(r.R0Kpc, 0) + " kpc");
        sb.AppendLine($"Monotonic: p strictly increasing = {r.PStrictlyMonotonic}; q strictly increasing = {r.QStrictlyMonotonic}");
        sb.AppendLine("Sensitivity summary:");
        sb.AppendLine("   rho_s      p(1AU)  p(30AU) phi(30AU)  gal p-range     width   max|d2v|  flat v range       bullet p_gas q_gas p_gal q_gal  phi_gas(T5) maxOffGal M/Mbar L/R       pass S/G/B");
        foreach (var x in r.SensitivityRows)
            sb.AppendLine($"   {x.RhoSName,-9} {F(x.SolarP1AU, 4)}  {F(x.SolarP30AU, 4)}  {E(x.SolarPhi30AU, 3)}   {F(x.GalaxyPMin, 3)}-{F(x.GalaxyPMax, 3)}   {F(x.GalaxyWidthKpc, 2),5}   {F(x.GalaxyMaxCurvature, 3),7}   {F(x.GalaxyFlatVMin, 2)}-{F(x.GalaxyFlatVMax, 2)} km/s   {F(x.BulletPGasLeft, 3)} {F(x.BulletQGasLeft, 2)} {F(x.BulletPGalaxyLeft, 3)} {F(x.BulletQGalaxyLeft, 2)}   {E(x.BulletPhiGasT5, 3)}     {F(x.BulletMaxGalaxyOffset, 2)}   {F(x.BulletMLensOverBarLeft, 3)}/{F(x.BulletMLensOverBarRight, 3)}   {x.SolarPass}/{x.GalaxyPass}/{x.BulletPass}");
        sb.AppendLine("Solar System detail (all rho_s give p~4):");
        foreach (var x in r.SolarRows)
            sb.AppendLine($"   {x.RhoSName,-9} {x.Location,-20} rho={E(x.Density, 3)} kg/m^3  a={E(x.Accel, 3)} m/s^2 (a/a0={E(x.AccelOverA0, 3)})  p={F(x.P, 4)}  q={F(x.Q, 4)}  phi={E(x.Phi, 3)}");
        sb.AppendLine($"Galaxy radial sweet spot rho_s={E(r.SweetRhoS, 1)}: r50={F(r.RadialR50Kpc, 2)} kpc, p range {F(r.RadialPMin, 3)}-{F(r.RadialPMax, 3)}, width={F(r.RadialWidthKpc, 2)} kpc, max|d2v/dr2|={F(r.RadialMaxCurvature, 3)}, flat v {F(r.RadialFlatVMin, 2)}-{F(r.RadialFlatVMax, 2)} km/s");
        sb.AppendLine("Bullet detail:");
        sb.AppendLine("   rho_s      Tsh   peakL     peakR    off_gal_L/R    phi_gas_L/R       phi_gal_L/R      p_gas_L p_gal_L q_gas_L q_gal_L  Mlens/Mbar_L/R");
        foreach (var x in r.BulletRows)
            sb.AppendLine($"   {x.RhoSName,-9} {F(x.TShockOverTc, 2)}  {F(x.PeakLeftX, 2),7}  {F(x.PeakRightX, 2),7}  {F(x.OffsetGalaxyLeft, 2)}/{F(x.OffsetGalaxyRight, 2)}   {F(x.PhiGasLeft, 4)}/{F(x.PhiGasRight, 4)}  {F(x.PhiGalaxyLeft, 4)}/{F(x.PhiGalaxyRight, 4)}   {F(x.PGasLeft, 3)}   {F(x.PGalaxyLeft, 3)}   {F(x.QGasLeft, 2)}    {F(x.QGalaxyLeft, 2)}    {F(x.MLensOverBarLeft, 3)}/{F(x.MLensOverBarRight, 3)}");
        _output.WriteLine(sb.ToString());

        // ---- the law is strictly monotonic in rho and R, no piecewise switches ----
        Assert.True(r.PStrictlyMonotonic, "p(rho) must be strictly increasing");
        Assert.True(r.QStrictlyMonotonic, "q(R) must be strictly increasing");
        Assert.Equal(3, r.RhoSValues.Length);
        Assert.Equal(3, r.SensitivityRows.Length);

        // ---- all three rho_s choices pass all three targets with the stated density proxies ----
        Assert.All(r.SensitivityRows, x =>
        {
            Assert.True(x.SolarPass, $"{x.RhoSName}: solar phi(30 AU)={x.SolarPhi30AU}");
            Assert.True(x.GalaxyPass, $"{x.RhoSName}: galaxy curvature={x.GalaxyMaxCurvature}");
            Assert.True(x.BulletPass, $"{x.RhoSName}: bullet offset={x.BulletMaxGalaxyOffset}, phi_gas(T5)={x.BulletPhiGasT5}");
            Assert.True(x.AllPass, $"{x.RhoSName}: all targets should pass");
        });
        var sweet = Sens(r.SweetRhoS);
        Assert.True(sweet.SolarPhi30AU < 1e-15, $"sweet phi(30 AU)={sweet.SolarPhi30AU}");
        Assert.InRange(sweet.SolarP30AU, 3.999, 4.001);
        Assert.InRange(sweet.GalaxyMaxCurvature, 1.0, 1.5);
        Assert.InRange(sweet.GalaxyWidthKpc, 19.0, 22.0);
        Assert.InRange(sweet.BulletPGasLeft, 1.0, 1.01);
        Assert.InRange(sweet.BulletQGasLeft, 5.0, 5.3);
        Assert.InRange(sweet.BulletPhiGasT5, 0.0, 1e-3);
        Assert.True(sweet.BulletMaxGalaxyOffset < 1.0, $"sweet max galaxy offset {sweet.BulletMaxGalaxyOffset}");
        Assert.InRange(sweet.BulletMLensOverBarLeft, 4.2, 4.5);
        Assert.InRange(sweet.BulletMLensOverBarRight, 3.8, 4.1);

        // ---- Solar System: p(30 AU) driven to the p_max=4 branch for every rho_s ----
        Assert.Equal(6, r.SolarRows.Length);
        foreach (var x in r.SolarRows)
        {
            Assert.InRange(x.P, 3.999, 4.001);
            Assert.InRange(x.Q, 1.999, 2.001);
            Assert.True(x.Phi < 1e-15, $"{x.RhoSName} {x.Location}: phi={x.Phi}");
            if (x.R_Au > 20.0) Assert.True(x.Phi < 1e-6, "30 AU target phi<1e-6");
        }

        // ---- Galaxy radial sweet spot: smooth curve comparable to G22 p=1 ----
        Assert.True(r.RadialRows.Length > 300, "radial profile rows");
        Assert.InRange(r.RadialR50Kpc, 4.5, 5.5);
        Assert.InRange(r.RadialPMin, 0.999, 1.001);
        Assert.InRange(r.RadialPMax, 1.15, 1.30);
        Assert.True(r.RadialMaxCurvature <= 2.0, $"dynamic curvature {r.RadialMaxCurvature} exceeds 2.0");
        Assert.InRange(r.RadialMaxCurvature, 1.0, 1.5);
        Assert.InRange(r.RadialFlatVMin, 158.0, 163.0);
        Assert.InRange(r.RadialFlatVMax, 170.0, 174.0);
        Assert.True(r.RadialFlatVMax - r.RadialFlatVMin < 15.0, "dynamic rotation curve should be flat");

        // ---- Bullet Cluster: galaxies locked <=2 kpc, gas melted cleanly at T_shock/Tc=5 ----
        Assert.Equal(12, r.BulletRows.Length);
        Assert.All(r.BulletRows, x =>
        {
            Assert.True(Math.Abs(x.OffsetGalaxyLeft) <= 2.0 && Math.Abs(x.OffsetGalaxyRight) <= 2.0,
                $"{x.RhoSName} T={x.TShockOverTc}: galaxy offsets {x.OffsetGalaxyLeft}, {x.OffsetGalaxyRight}");
            Assert.True(Math.Abs(x.OffsetGasLeft) > 190 && Math.Abs(x.OffsetGasRight) > 190,
                "Bullet peaks should detach from gas");
            Assert.InRange(x.QGasLeft, 4.9, 5.3);
            Assert.InRange(x.QGalaxyLeft, 5.4, 5.7);
            Assert.True(x.QGalaxyLeft > x.QGasLeft, "outer galaxy scale gives larger q than gas");
            Assert.True(x.PhiGalaxyLeft > 0.6 && x.PhiGalaxyRight > 0.6, "cool galaxies stay coherent");
            Assert.True(x.MLensOverBarLeft > 4.0 && x.MLensOverBarRight > 3.7, "Bullet lensing mass ratio");
        });
        foreach (double rhoS in r.RhoSValues)
        {
            var hot = Bullet(rhoS, 5.0);
            Assert.True(hot.PhiGasLeft < 1e-3 && hot.PhiGasRight < 1e-3,
                $"{rhoS:E1}: gas not melted cleanly at T5 ({hot.PhiGasLeft}, {hot.PhiGasRight})");
            var cool = Bullet(rhoS, 0.5);
            Assert.True(cool.PhiGasLeft > hot.PhiGasLeft * 100.0, "shock melting must reduce gas condensate");
            Assert.True(hot.MLensOverBarLeft > 4.2 && hot.MLensOverBarRight > 3.8);
        }
        var bSweet = Bullet(r.SweetRhoS, 5.0);
        Assert.InRange(bSweet.PGasLeft, 1.0, 1.01);
        Assert.InRange(bSweet.PGalaxyLeft, 1.0, 1.01);
    }

    // =====================================================================================================
    // 30. G24_SparcDynamicScreening  (G23 dynamic law on the real SPARC rotation-curve sample)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G24Result> G24Shared =
        new(() => Gflux.Core.Experiments.G24_SparcDynamicScreening.Run());

    [Fact]
    public void G24_SparcDynamicScreening()
    {
        var r = G24Shared.Value;
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G24_SparcDynamicScreening — G23 p(rho),q(R) law on real SPARC rotation curves");
        sb.AppendLine($"Data: {r.DataDirectory}; external={r.HasExternalData}; SPARC galaxies={r.SparcGalaxies}, curve rows={r.SparcCurveRows}, evaluated={r.NGalaxies}");
        sb.AppendLine("   model            median chi2/dof   mean chi2/dof   median fRMS   mean fRMS   median max|d2v/dr2|   max max|d2v/dr2|");
        sb.AppendLine($"   G13 baseline      {F(r.G13MedianChi2, 4),14}   {F(r.G13MeanChi2, 4),13}   {F(r.G13MedianFracRms, 4),10}   {F(r.G13MeanFracRms, 4),8}   {F(r.G13MedianMaxCurv, 3),18}   {F(r.G13MaxMaxCurv, 3),16}");
        sb.AppendLine($"   G22 sharp p=4     {F(r.P4MedianChi2, 4),14}   {F(r.P4MeanChi2, 4),13}   {F(r.P4MedianFracRms, 4),10}   {F(r.P4MeanFracRms, 4),8}   {F(r.P4MedianMaxCurv, 3),18}   {F(r.P4MaxMaxCurv, 3),16}");
        sb.AppendLine($"   G23 dynamic       {F(r.G23MedianChi2, 4),14}   {F(r.G23MeanChi2, 4),13}   {F(r.G23MedianFracRms, 4),10}   {F(r.G23MeanFracRms, 4),8}   {F(r.G23MedianMaxCurv, 3),18}   {F(r.G23MaxMaxCurv, 3),16}");
        sb.AppendLine($"G23 dynamic (rho_s={E(r.SweetRhoS, 1)}): p range {F(r.G23PMin, 6)}-{F(r.G23PMax, 4)}, p_inner median {F(r.G23PInnerMedian, 4)}, p_outer median {F(r.G23POuterMedian, 4)}, q_system {F(r.G23QSystemMin, 3)}-{F(r.G23QSystemMax, 3)}");
        sb.AppendLine($"   G23 beats G22 sharp p=4: {r.BeatsP4Count}/{r.NGalaxies} ({F(r.BeatsP4Fraction, 4)}); matches/beats G13: {r.MatchesBeatsG13Count}/{r.NGalaxies} ({F(r.MatchesBeatsG13Fraction, 4)})");
        sb.AppendLine("rho_s sweep on real SPARC:");
        sb.AppendLine("   rho_s      median chi2  mean chi2   med fRMS  mean fRMS  med curv  max curv  p range         p_in med  p_out med  beat p4  match G13");
        foreach (var x in r.SweepRows)
            sb.AppendLine($"   {x.RhoSName,-9} {F(x.MedianChi2, 4),11}  {F(x.MeanChi2, 4),9}  {F(x.MedianFracRms, 4),8}  {F(x.MeanFracRms, 4),9}  {F(x.MedianMaxCurv, 3),8}  {F(x.MaxMaxCurv, 3),8}  {F(x.PMin, 5)}-{F(x.PMax, 4)}  {F(x.PInnerMedian, 4),8}  {F(x.POuterMedian, 4),9}  {x.BeatsP4Count,3}/{x.NGalaxies}    {x.MatchesBeatsG13Count,3}/{x.NGalaxies}");
        _output.WriteLine(sb.ToString());

        Assert.Equal(3, r.SweepRows.Length);
        Assert.True(r.NGalaxies > 0, "evaluated galaxy count");
        if (r.HasExternalData)
        {
            Assert.Equal(175, r.SparcGalaxies);
            Assert.Equal(3391, r.SparcCurveRows);
            Assert.Equal(171, r.NGalaxies);

            // ---- G13 baseline matches the G13 SPARC statistics ----
            Assert.InRange(r.G13MedianChi2, 11.2, 11.5);
            Assert.InRange(r.G13MeanChi2, 35.0, 40.0);
            Assert.InRange(r.G13MedianFracRms, 0.17, 0.20);
            Assert.InRange(r.G13MeanFracRms, 0.26, 0.30);

            // ---- G23 dynamic beats both baseline and sharp in median chi2/dof ----
            Assert.InRange(r.G23MedianChi2, 9.0, 9.8);
            Assert.InRange(r.G23MeanChi2, 37.5, 40.0);
            Assert.True(r.G23MedianChi2 < r.G13MedianChi2, "dynamic median should beat G13 baseline");
            Assert.True(r.G23MedianChi2 < r.P4MedianChi2, "dynamic median should beat G22 sharp");
            Assert.True(r.G23MedianFracRms < r.G13MedianFracRms, "dynamic fractional RMS should improve");
            Assert.InRange(r.G23MedianFracRms, 0.155, 0.175);
            Assert.InRange(r.G23MeanFracRms, 0.25, 0.285);

            // ---- curvature / kink diagnostic in the transition window ----
            Assert.InRange(r.G13MedianMaxCurv, 12.5, 14.5);
            Assert.InRange(r.P4MedianMaxCurv, 13.5, 15.0);
            Assert.InRange(r.G23MedianMaxCurv, 12.5, 14.0);
            Assert.True(r.P4MedianMaxCurv > r.G13MedianMaxCurv && r.G23MedianMaxCurv < r.P4MedianMaxCurv,
                "sharp p=4 should show the largest kink; dynamic should be smoother");
            Assert.InRange(r.P4MaxMaxCurv, 900.0, 980.0);
            Assert.InRange(r.G23MaxMaxCurv, 900.0, 950.0);

            // ---- p(rho) range and inner/outer density trend ----
            Assert.InRange(r.G23PMin, 0.999, 1.001);
            Assert.InRange(r.G23PMax, 3.4, 3.7);
            Assert.InRange(r.G23PInnerMedian, 1.0, 1.03);
            Assert.InRange(r.G23POuterMedian, 1.0, 1.001);
            Assert.True(r.G23QSystemMin >= 2.0 && r.G23QSystemMax < 5.0, "q(R) galaxy-scale range");
            Assert.True(r.G23PInnerMedian > r.G23POuterMedian, "dense inner cores have larger p than outer disks");

            // ---- beat/match counts ----
            Assert.InRange(r.BeatsP4Count, 90, 105);
            Assert.InRange(r.MatchesBeatsG13Count, 90, 105);
            Assert.InRange(r.BeatsP4Fraction, 0.50, 0.65);
            Assert.InRange(r.MatchesBeatsG13Fraction, 0.50, 0.65);

            // ---- rho_s sweep ----
            var s20 = r.SweepRows.First(x => Math.Abs(x.RhoS - 1e-20) < 1e-30);
            var s18 = r.SweepRows.First(x => Math.Abs(x.RhoS - 1e-18) < 1e-30);
            var s16 = r.SweepRows.First(x => Math.Abs(x.RhoS - 1e-16) < 1e-30);
            Assert.InRange(s20.MedianChi2, 9.5, 10.0);
            Assert.InRange(s18.MedianChi2, 9.1, 9.6);
            Assert.InRange(s16.MedianChi2, 9.1, 9.6);
            Assert.True(s20.PMax > 3.9, $"rho_s=1e-20 dense cores should saturate near p=4, got {s20.PMax}");
            Assert.InRange(s18.PMax, 3.4, 3.7);
            Assert.InRange(s16.PMax, 1.1, 1.25);
            Assert.True(Math.Abs(s18.MedianChi2 - s16.MedianChi2) < 0.02,
                "rho_s=1e-18 and 1e-16 median chi2/dof are statistically tied");
            Assert.True(s18.MedianChi2 < s20.MedianChi2, "rho_s=1e-18 beats the saturated 1e-20 on median chi2/dof");
            Assert.True(s18.BeatsP4Count >= 95 && s18.MatchesBeatsG13Count >= 95);
            Assert.True(s18.MedianFracRms < s20.MedianFracRms, "rho_s=1e-18 improves median fractional RMS");
        }
        else
        {
            // synthetic fallback still exercises all three models deterministically
            Assert.True(r.GalaxyRows.Length > 0, "synthetic comparison rows");
            Assert.InRange(r.G13MedianChi2, 0.0, 100.0);
            Assert.InRange(r.G23MedianChi2, 0.0, 100.0);
            Assert.True(r.P4MedianChi2 >= 0.0 && r.G23MeanFracRms >= 0.0);
        }
    }

    // =====================================================================================================
    // 31. G25_SparcOutlierForensics  (why G23 worsened the SPARC mean while improving the median)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G25Result> G25Shared =
        new(() => Gflux.Core.Experiments.G25_SparcOutlierForensics.Run());

    [Fact]
    public void G25_SparcOutlierForensics()
    {
        var r = G25Shared.Value;
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G25_SparcOutlierForensics — worst SPARC regressions and mean-increase drivers");
        sb.AppendLine($"Data: {r.DataDirectory}; external={r.HasExternalData}; N galaxies={r.NGalaxies}");
        sb.AppendLine($"   mean chi2/dof: G13={F(r.MeanChi2G13, 4)}, G22 sharp={F(r.MeanChi2P4, 4)}, G23 dynamic={F(r.MeanChi2G23, 4)}; G23-G13 mean increase={F(r.G23MeanIncrease, 4)}");
        sb.AppendLine($"   median chi2/dof: G13={F(r.MedianChi2G13, 4)}, G22 sharp={F(r.MedianChi2P4, 4)}, G23 dynamic={F(r.MedianChi2G23, 4)}");
        sb.AppendLine($"   delta chi2 sum={F(r.TotalDeltaSum, 3)} (positive {F(r.PositiveDeltaSum, 3)} in {r.PositiveDeltaCount} galaxies, negative {F(r.NegativeDeltaSum, 3)} in {r.NegativeDeltaCount}); top15 sum={F(r.Top15DeltaSum, 3)} ({F(r.Top15ShareOfPositiveDelta, 4)} of positive delta)");
        sb.AppendLine($"   top15 flags: inner-core screening={r.Top15InnerScreeningCount}, inner residual (r<0.5 R_out)={r.Top15InnerResidualCount}, outer residual (r>=0.7 R_out)={r.Top15OuterResidualCount}, tiny error bars={r.Top15TinyErrorCount}");
        sb.AppendLine("Top 15 worst regressions (delta chi2 = G23 - G13):");
        sb.AppendLine("   #   galaxy        N   Vflat  bulge  chi13     chi4      chi23     delta     fRMS13  fRMS23  p_in    p_out   q      r_worst/Rout  worstPull  share  medErr  hint");
        foreach (var x in r.TopRegressions)
            sb.AppendLine($"   {x.RegressionRank,2}  {x.Galaxy,-12} {x.NPoints,3}  {F(x.VFlatKmS, 1),5}  {(x.HasBulge ? "Y" : "N"),-5}  {F(x.Chi2G13, 2),8}  {F(x.Chi2P4, 2),8}  {F(x.Chi2G23, 2),8}  {F(x.DeltaChi2, 2),8}  {F(x.FracRmsG13, 3)}   {F(x.FracRmsG23, 3)}   {F(x.PInner, 3)}   {F(x.POuter, 3)}   {F(x.QSystem, 2)}   {F(x.RWorstKpc, 1)}/{F(x.ROuterKpc, 1)}   {F(x.WorstPull, 1),7}   {F(x.WorstPointChi2Share, 2)}   {F(x.MedianSigmaV, 1),4}   {x.CauseHint}");
        sb.AppendLine("Top 10 by absolute chi2/dof (G23):");
        foreach (var x in r.TopAbsolute.Take(10))
            sb.AppendLine($"   abs#{x.AbsoluteRank,2} {x.Galaxy,-12} chi23={F(x.Chi2G23, 2),8} chi13={F(x.Chi2G13, 2),8} delta={F(x.DeltaChi2, 2),8} p_in={F(x.PInner, 3)} q={F(x.QSystem, 2)} fRMS23={F(x.FracRmsG23, 3)} medErr={F(x.MedianSigmaV, 1)}");
        sb.AppendLine("Trimmed means (remove top k worst galaxies):");
        sb.AppendLine("   trim kind        frac  k   Nkeep  mean13    mean4     mean23    delta     med23");
        foreach (var x in r.TrimmedRows)
            sb.AppendLine($"   {x.TrimKind,-15} {F(x.TrimFraction * 100, 0),4}% {x.NRemoved,2}  {x.NRemaining,3}   {F(x.MeanChi2G13, 3),8}  {F(x.MeanChi2P4, 3),8}  {F(x.MeanChi2G23, 3),8}  {F(x.MeanDelta, 3),8}  {F(x.MedianChi2G23, 3),8}");
        sb.AppendLine("Bucket summaries (count, median/mean chi2/dof):");
        sb.AppendLine("   type      bucket              N   G13 med/mean      G22p4 med/mean     G23 med/mean      delta med/mean");
        foreach (var x in r.BucketRows)
            sb.AppendLine($"   {x.BucketType,-9} {x.Bucket,-19} {x.N,3}   {F(x.MedianChi2G13, 2)}/{F(x.MeanChi2G13, 2),7}   {F(x.MedianChi2P4, 2)}/{F(x.MeanChi2P4, 2),7}   {F(x.MedianChi2G23, 2)}/{F(x.MeanChi2G23, 2),7}   {F(x.MedianDelta, 2)}/{F(x.MeanDelta, 2),7}");
        _output.WriteLine(sb.ToString());

        Assert.Equal(16, r.TrimmedRows.Length);
        Assert.Equal(10, r.BucketRows.Length);
        Assert.Equal(15, r.TopRegressions.Length);
        Assert.Equal(15, r.TopAbsolute.Length);
        if (r.HasExternalData)
        {
            Assert.Equal(171, r.NGalaxies);
            Assert.InRange(r.MeanChi2G13, 36.0, 39.0);
            Assert.InRange(r.MeanChi2P4, 35.0, 39.0);
            Assert.InRange(r.MeanChi2G23, 37.0, 40.5);
            Assert.InRange(r.G23MeanIncrease, 1.0, 1.6);
            Assert.InRange(r.MedianChi2G13, 11.2, 11.5);
            Assert.InRange(r.MedianChi2P4, 11.2, 11.5);
            Assert.InRange(r.MedianChi2G23, 9.0, 9.8);

            // ---- top outliers: UGC02953 / UGC06787 / UGC02487 lead the regression ----
            var top = r.TopRegressions;
            Assert.Equal("UGC02953", top[0].Galaxy);
            Assert.Equal("UGC06787", top[1].Galaxy);
            Assert.Equal("UGC02487", top[2].Galaxy);
            Assert.All(top, x => Assert.True(x.DeltaChi2 > 0, $"{x.Galaxy} should be a positive regression"));
            Assert.InRange(top[0].DeltaChi2, 340.0, 400.0);
            Assert.InRange(top[0].Chi2G23, 500.0, 570.0);
            Assert.InRange(top[1].DeltaChi2, 200.0, 230.0);
            Assert.InRange(top[2].DeltaChi2, 145.0, 175.0);
            Assert.True(top[0].HasBulge && top[1].HasBulge && top[2].HasBulge, "top regressions are bulge galaxies");
            Assert.InRange(top[0].PInner, 2.8, 3.3);
            Assert.InRange(top[1].PInner, 3.4, 3.7);
            Assert.True(top[0].PhiInner < 0.01 && top[1].PhiInner < 0.01, "inner boost strongly suppressed");
            Assert.True(top[0].WorstPull > 80.0, $"UGC02953 worst pull {top[0].WorstPull}");
            // worst regressions are dominated by inner/mid-disk residuals, not outer disk
            Assert.True(r.Top15InnerResidualCount >= 10, $"inner residual count {r.Top15InnerResidualCount}");
            Assert.True(r.Top15OuterResidualCount <= 3, $"outer residual count {r.Top15OuterResidualCount}");
            Assert.True(r.Top15InnerScreeningCount >= 5, $"inner screening count {r.Top15InnerScreeningCount}");
            Assert.InRange(r.Top15TinyErrorCount, 1, 6);
            Assert.True(r.Top15ShareOfPositiveDelta > 0.70, "top 15 dominate the positive delta");

            // ---- trimmed means: removing a few galaxies flips the mean ordering ----
            var tDchi10 = r.TrimmedRows.First(x => x.TrimKind == "by_delta_chi2" && Math.Abs(x.TrimFraction - 0.10) < 1e-12);
            Assert.True(tDchi10.MeanChi2G23 < tDchi10.MeanChi2G13,
                $"after trimming worst 10% delta, G23 mean {tDchi10.MeanChi2G23} should beat G13 {tDchi10.MeanChi2G13}");
            Assert.InRange(tDchi10.MeanChi2G23, 20.0, 25.0);
            Assert.InRange(tDchi10.MeanChi2G13, 29.0, 35.0);
            var tChi23_10 = r.TrimmedRows.First(x => x.TrimKind == "by_chi2_G23" && Math.Abs(x.TrimFraction - 0.10) < 1e-12);
            Assert.True(tChi23_10.MeanChi2G23 < tChi23_10.MeanChi2G13,
                "removing worst 10% by G23 chi2 also places G23 below G13");
            var tChi23_1 = r.TrimmedRows.First(x => x.TrimKind == "by_chi2_G23" && Math.Abs(x.TrimFraction - 0.01) < 1e-12);
            Assert.Equal(2, tChi23_1.NRemoved);
            Assert.True(tChi23_1.MeanChi2G23 < tChi23_1.MeanChi2G13,
                "removing just the two worst G23 galaxies flips the mean ordering");
            Assert.InRange(tChi23_1.MeanChi2G23, 32.0, 35.0);
            Assert.InRange(tChi23_1.MeanChi2G13, 34.0, 37.0);

            // ---- bucket patterns ----
            Gflux.Core.Experiments.G25BucketRow B(string type, string bucket) =>
                r.BucketRows.First(x => x.BucketType == type && x.Bucket == bucket);
            var bulgeYes = B("bulge", "bulge");
            var bulgeNo = B("bulge", "bulge-less");
            Assert.Equal(32, bulgeYes.N);
            Assert.Equal(139, bulgeNo.N);
            Assert.True(bulgeYes.MeanChi2G23 > bulgeYes.MeanChi2G13, "bulge galaxies drive mean increase");
            Assert.True(bulgeNo.MeanChi2G23 < bulgeNo.MeanChi2G13, "bulge-less galaxies improve on average");
            Assert.True(B("p_inner", "p_inner>=1.5").N == 18);
            Assert.True(B("p_inner", "p_inner>=1.5").MeanChi2G23 > B("p_inner", "p_inner>=1.5").MeanChi2G13,
                "p_inner>=1.5 bucket is where G23 regresses");
            Assert.Equal(32, B("p_inner", "1.05<=p_inner<1.5").N);
            Assert.Equal(121, B("p_inner", "p_inner<1.05").N);
            Assert.Equal(36, B("q_system", "q_system>=3.5").N);
            Assert.Equal(135, B("q_system", "q_system<3.5").N);
            Assert.Equal(83, B("vmax", "vmax<100").N);
            Assert.Equal(41, B("vmax", "100<=vmax<180").N);
            Assert.Equal(47, B("vmax", "vmax>=180").N);
            Assert.True(B("vmax", "vmax<100").MeanChi2G23 < B("vmax", "vmax<100").MeanChi2G13,
                "dwarfs improve");
            Assert.True(B("vmax", "vmax>=180").MeanChi2G23 > B("vmax", "vmax>=180").MeanChi2G13,
                "massive spirals drive the mean increase");
        }
        else
        {
            Assert.True(r.NGalaxies > 0, "synthetic fallback galaxies");
        }
    }

    // =====================================================================================================
    // 32. G26_ScreeningProxyComparison  (rho / potential / acceleration screening proxies across S, G, B)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G26Result> G26Shared =
        new(() => Gflux.Core.Experiments.G26_ScreeningProxyComparison.Run());

    [Fact]
    public void G26_ScreeningProxyComparison()
    {
        var r = G26Shared.Value;
        Gflux.Core.Experiments.G26ProxyRow Row(string name) => r.ProxyRows.First(x => x.Proxy == name);

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G26_ScreeningProxyComparison — p(proxy) laws with fixed q(R), phi(a,T) across Solar System, SPARC, Bullet");
        sb.AppendLine($"Solar 30 AU: a/a0={E(r.SolarAOverA0, 3)}, rho={E(r.SolarRho, 3)} kg/m^3, |Phi|/c^2={E(r.SolarPhiOverC2, 3)}");
        sb.AppendLine($"G13 baseline: med={F(r.G13MedianChi2, 4)}, mean={F(r.G13MeanChi2, 4)}, medfRMS={F(r.G13MedianFracRms, 4)}, medCurv={F(r.G13MedianCurv, 3)}; bulge(32) {F(r.G13BulgeMedianChi2, 2)}/{F(r.G13BulgeMeanChi2, 2)}, bulge-less(139) {F(r.G13BulgeLessMedianChi2, 2)}/{F(r.G13BulgeLessMeanChi2, 2)}, p_in15(18) {F(r.G13PInner15MedianChi2, 2)}/{F(r.G13PInner15MeanChi2, 2)}; UGC02953/6787/2487 {F(r.G13UGC02953Chi2, 1)}/{F(r.G13UGC06787Chi2, 1)}/{F(r.G13UGC02487Chi2, 1)}");
        sb.AppendLine("proxy          p30    phi30       med    mean    medfRMS  medCurv  bulge_med/mean    bulge-less_med/mean  p_in15_med/mean   UGC02953/67/2487(chi,pin)          Bullet off  phiGasT5    M/Mbar L/R     S  G_o G_b B  strict");
        foreach (var x in r.ProxyRows)
            sb.AppendLine($"   {x.Proxy,-12} {F(x.SolarP30, 4)}  {E(x.SolarPhi30, 3)}  {F(x.SparcMedianChi2, 3),7} {F(x.SparcMeanChi2, 3),7}  {F(x.SparcMedianFracRms, 4)}   {F(x.SparcMedianCurv, 3),6}   {F(x.BulgeMedianChi2, 2),7}/{F(x.BulgeMeanChi2, 2),6}   {F(x.BulgeLessMedianChi2, 2),6}/{F(x.BulgeLessMeanChi2, 2),6}   {F(x.PInner15MedianChi2, 2),6}/{F(x.PInner15MeanChi2, 2),6}   {F(x.UGC02953Chi2, 1),6},{F(x.UGC02953PInner, 2)}/{F(x.UGC06787Chi2, 1)},{F(x.UGC06787PInner, 2)}/{F(x.UGC02487Chi2, 1)},{F(x.UGC02487PInner, 2)}   {F(x.BulletMaxGalaxyOffset, 2)}    {E(x.BulletPhiGasT5, 3)}  {F(x.BulletMLensOverBarLeft, 2)}/{F(x.BulletMLensOverBarRight, 2)}   {x.SolarPass}/{x.SparcOverallPass}/{x.BulgeRegressionCleared}/{x.BulletPass}  {x.PassSGB}");
        sb.AppendLine();
        sb.AppendLine("Separation check (p_solar vs p at dense bulge UGC02953):");
        foreach (var x in r.ProxyRows)
            sb.AppendLine($"   {x.Proxy,-12} p30={F(x.SolarP30, 4)}  p_UGC02953={F(x.UGC02953PInner, 4)}  delta_p(p30-pbulge)={F(x.SolarP30 - x.UGC02953PInner, 4)}  note={x.Note}");
        _output.WriteLine(sb.ToString());

        Assert.Equal(9, r.ProxyRows.Length);
        Assert.Equal(9, r.AllRows.Length);

        if (r.HasExternalData)
        {
            Assert.Equal(171, r.NGalaxies);
            // baseline reference from G24/G25
            Assert.InRange(r.G13MedianChi2, 11.25, 11.45);
            Assert.InRange(r.G13MeanChi2, 36.5, 38.5);
            Assert.InRange(r.G13BulgeMeanChi2, 50.0, 65.0);
            Assert.InRange(r.G13BulgeLessMeanChi2, 28.0, 37.0);

            // ---- Proxy A reproduces the G23/G24 baseline ----
            var a = Row("A_rho_1e-18");
            Assert.InRange(a.SolarP30, 3.999, 4.001);
            Assert.True(a.SolarPhi30 < 1e-15, $"Proxy A solar phi30={a.SolarPhi30}");
            Assert.InRange(a.SparcMedianChi2, 9.2, 9.6);
            Assert.InRange(a.SparcMeanChi2, 37.5, 40.0);
            Assert.InRange(a.BulgeMeanChi2, 80.0, 95.0);
            Assert.InRange(a.BulgeMedianChi2, 32.0, 42.0);
            Assert.InRange(a.UGC02953Chi2, 500.0, 570.0);
            Assert.InRange(a.UGC02953PInner, 2.8, 3.3);
            Assert.InRange(a.BulletMaxGalaxyOffset, 0.0, 2.0);
            Assert.True(a.BulletPhiGasT5 < 0.05 && a.BulletPass);

            // ---- Proxy B: higher rho_s keeps solar screened but does NOT clear the bulge regression ----
            foreach (var name in new[] { "B_rho_1e-15", "B_rho_1e-14" })
            {
                var b = Row(name);
                Assert.True(b.SolarPhi30 < 1e-15, $"{name} solar phi30={b.SolarPhi30}");
                Assert.InRange(b.SolarP30, 3.99, 4.001);
                Assert.True(b.UGC02953PInner < 1.1, $"{name}: p_inner should collapse near 1, got {b.UGC02953PInner}");
                Assert.True(b.BulgeMeanChi2 > r.G13BulgeMeanChi2 * 1.2,
                    $"{name}: bulge regression persists ({b.BulgeMeanChi2} vs {r.G13BulgeMeanChi2})");
                Assert.False(b.BulgeRegressionCleared);
                Assert.False(b.SparcOverallPass);
            }

            // ---- Proxy C: potential/compactness confuses Solar System with bulges ----
            var c10 = Row("C_phi_1e-10");
            var c9 = Row("C_phi_1e-9");
            var c8 = Row("C_phi_1e-8");
            Assert.InRange(c10.SolarP30, 3.25, 3.35);
            Assert.True(c10.SolarPhi30 < 1e-12);
            Assert.InRange(c9.SolarP30, 1.70, 1.78);
            Assert.True(c9.SolarPhi30 < 1e-6 && c9.SolarPass);
            Assert.InRange(c8.SolarP30, 1.08, 1.11);
            Assert.True(c8.SolarPhi30 > 1e-6 && !c8.SolarPass, "C_phi_1e-8 fails the 30 AU solar target");
            Assert.True(c10.UGC02953PInner > c10.SolarP30,
                "compactness proxy gives larger p in dense bulge than in the Solar System");
            Assert.True(c9.UGC02953PInner > c9.SolarP30,
                "compactness proxy confuses bulge and Solar System");
            Assert.True(c10.BulgeMeanChi2 > r.G13BulgeMeanChi2 * 1.1,
                "potential proxy leaves bulge excess");
            Assert.InRange(c10.SparcMedianChi2, 11.2, 11.5);
            Assert.InRange(c10.SparcMeanChi2, 36.0, 38.0);
            Assert.False(c10.BulgeRegressionCleared);
            // overall pass but not bulge-cleared
            Assert.True(c9.SparcOverallPass, "C_phi_1e-9 passes overall median/mean vs G13");
            Assert.False(c9.BulgeRegressionCleared);

            // ---- Proxy D: acceleration ratio separates Solar System from bulges in p ----
            var d2 = Row("D_a_1e2");
            var d3 = Row("D_a_1e3");
            var d4 = Row("D_a_1e4");
            Assert.InRange(d2.SolarP30, 3.95, 4.001);
            Assert.InRange(d3.SolarP30, 3.9, 3.99);
            Assert.InRange(d4.SolarP30, 3.45, 3.65);
            Assert.True(d2.SolarPhi30 < 1e-15 && d3.SolarPhi30 < 1e-15 && d4.SolarPhi30 < 1e-15);
            Assert.True(d4.SolarP30 - d4.UGC02953PInner > 2.0,
                "D_a_1e4 cleanly separates p_solar from p_bulge");
            Assert.InRange(d4.UGC02953PInner, 0.99, 1.05);
            Assert.InRange(d2.UGC06787PInner, 1.8, 2.2);
            Assert.True(d2.BulgeMeanChi2 > r.G13BulgeMeanChi2 * 1.2,
                "acceleration proxy p~1 still leaves bulge mean regression");
            Assert.False(d4.BulgeRegressionCleared);

            // ---- global pass/fail pattern ----
            Assert.Equal(8, r.ProxyRows.Count(x => x.SolarPass));   // all except C_phi_1e-8
            Assert.Equal(9, r.ProxyRows.Count(x => x.BulletPass));  // all Bullet peaks locked, gas melted
            Assert.Equal(0, r.ProxyRows.Count(x => x.BulgeRegressionCleared)); // none clears bulge
            Assert.Equal(0, r.ProxyRows.Count(x => x.PassSGB));     // strict all-scale pass none
            Assert.Equal(2, r.ProxyRows.Count(x => x.SparcOverallPass)); // C_phi_1e-9 and C_phi_1e-8
            Assert.All(r.ProxyRows, x =>
            {
                Assert.True(x.BulletMaxGalaxyOffset <= 2.0, $"{x.Proxy}: Bullet offset {x.BulletMaxGalaxyOffset}");
                Assert.True(x.BulletPhiGasT5 < 1e-3, $"{x.Proxy}: phi_gas(T5) {x.BulletPhiGasT5}");
                Assert.True(x.SparcMedianCurv > 0 && x.SparcMaxCurv > 0, "curvature diagnostic");
            });
        }
        else
        {
            Assert.True(r.ProxyRows.Length == 9, "proxy rows in synthetic fallback");
        }
    }

    // =====================================================================================================
    // 33. G26b_PhiInnerAsymptoteCheck  (G13 vs phi(a) formula comparison + inner-asymptote shape variants)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G26bResult> G26bShared =
        new(() => Gflux.Core.Experiments.G26b_PhiInnerAsymptoteCheck.Run());

    [Fact]
    public void G26b_PhiInnerAsymptoteCheck()
    {
        var r = G26bShared.Value;
        Gflux.Core.Experiments.G26bVariantRow V(string name) => r.VariantRows.First(x => x.Variant == name);

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G26b_PhiInnerAsymptoteCheck — G13 vs phi(a) and inner-asymptote variants (D_a1e4 proxy, fixed q(R), phi(a,T))");
        sb.AppendLine("Task 1 — direct boost comparison (G13 mu^-1 = 1/2 + sqrt(1/4 + 1/x); model boost = 1 + phi*(mu^-1-1)):");
        sb.AppendLine("   x=a/a0     regime           mu^-1    extra   G13_boost  D: p     phiD     boostD   missD   B: pB    phiB     boostB   missB");
        foreach (var c in r.CurveRows)
            sb.AppendLine($"   {E(c.AOverA0, 2),-9} {c.Regime,-15} {F(c.MuInv, 5)}  {F(c.MuExtra, 5)}  {F(c.MuInv, 5)}    {F(c.PD, 4)}  {F(c.PhiD, 5)}  {F(c.BoostD, 5)}  {F(c.MissingExtraD, 5)}  {F(c.PB, 4)}  {F(c.PhiB, 5)}  {F(c.BoostB, 5)}  {F(c.MissingExtraB, 5)}");
        sb.AppendLine($"G13 baseline: med={F(r.G13MedianChi2, 5)}, mean={F(r.G13MeanChi2, 5)}, medfRMS={F(r.G13MedianFracRms, 5)}; bulge(32) {F(r.G13BulgeMedianChi2, 3)}/{F(r.G13BulgeMeanChi2, 3)}; bulge-less(139) {F(r.G13BulgeLessMedianChi2, 3)}/{F(r.G13BulgeLessMeanChi2, 3)}; UGC02953/67/2487 {F(r.G13UGC02953Chi2, 1)}/{F(r.G13UGC06787Chi2, 1)}/{F(r.G13UGC02487Chi2, 1)}");
        sb.AppendLine("Task 2 — phi(a) shape variants:");
        sb.AppendLine("   variant              phi30       med      mean     fRMS    bulge_med/mean   bulge-less_med/mean  UGC02953/67/2487 chi2       Bullet off  phiGasT5    M/Mbar L/R   S  G_o G_b B  strict  verdict");
        foreach (var x in r.VariantRows)
            sb.AppendLine($"   {x.Variant,-20} {E(x.Phi30, 3)}  {F(x.SparcMedianChi2, 4),7}  {F(x.SparcMeanChi2, 4),7}  {F(x.SparcMedianFracRms, 4)}  {F(x.BulgeMedianChi2, 2),6}/{F(x.BulgeMeanChi2, 2),7}   {F(x.BulgeLessMedianChi2, 2),6}/{F(x.BulgeLessMeanChi2, 2),7}   {F(x.UGC02953Chi2, 1),6}/{F(x.UGC06787Chi2, 1),6}/{F(x.UGC02487Chi2, 1),6}   {F(x.BulletMaxGalaxyOffset, 2),5}       {E(x.BulletPhiGasT5, 3)}  {F(x.BulletMLensOverBarLeft, 2)}/{F(x.BulletMLensOverBarRight, 2)}   {x.SolarPass}/{x.SparcOverallPass}/{x.BulgeRegressionCleared}/{x.BulletPass}  {x.PassSGB}    {x.Verdict}");
        _output.WriteLine(sb.ToString());

        Assert.Equal(10, r.CurveRows.Length);
        Assert.Equal(6, r.VariantRows.Length);
        Assert.Equal("30AU", r.CurveRows[^1].Regime);

        // ---- Task 1: divergence in the inner bulge regime ----
        var x2 = r.CurveRows.First(x => Math.Abs(x.AOverA0 - 2.0) < 1e-12);
        var x5 = r.CurveRows.First(x => Math.Abs(x.AOverA0 - 5.0) < 1e-12);
        var x10 = r.CurveRows.First(x => Math.Abs(x.AOverA0 - 10.0) < 1e-12);
        var x30 = r.CurveRows.First(x => Math.Abs(x.AOverA0 - 30.0) < 1e-12);
        Assert.InRange(x2.MuInv, 1.36, 1.37);
        Assert.InRange(x2.PhiD, 0.32, 0.35);
        Assert.True(x2.BoostD < x2.MuInv - 0.20, "at a/a0=2 the model boost is much below G13");
        Assert.True(x2.MissingExtraD / x2.MuExtra > 0.60 && x2.MissingExtraD / x2.MuExtra < 0.75,
            "at a/a0=2 about 2/3 of the MOND excess is missing");
        Assert.InRange(x5.PhiD, 0.15, 0.18);
        Assert.InRange(x10.PhiD, 0.08, 0.10);
        Assert.InRange(x30.PhiD, 0.030, 0.033);
        Assert.True(x30.MissingExtraD / x30.MuExtra > 0.95,
            "at a/a0=30 more than 95% of the G13 excess is suppressed");
        Assert.True(x30.MissingExtraD / x30.MuExtra < 0.98);
        Assert.InRange(x30.BoostD, 1.0005, 1.0015);
        Assert.InRange(x30.MuInv, 1.032, 1.033);

        // ---- Task 2: variants ----
        var baseline = V("baseline_G26_D_a1e4");
        var rar = V("RAR_literal");
        var cutoff = V("G13_cutoff_X10_s3");
        var exact = V("G13_exact_X100_s4");
        var p05 = V("power_alpha_0.50");
        var p075 = V("power_alpha_0.75");

        // baseline reproduces G26 D_a1e4
        Assert.True(baseline.Phi30 < 1e-15, $"baseline phi30={baseline.Phi30}");
        Assert.InRange(baseline.SparcMedianChi2, 9.2, 9.6);
        Assert.InRange(baseline.SparcMeanChi2, 38.0, 39.5);
        Assert.InRange(baseline.BulgeMeanChi2, 80.0, 95.0);
        Assert.False(baseline.BulgeRegressionCleared);

        // literal RAR fails catastrophically (phi>1 at x<1 overboosts disk)
        Assert.True(rar.SparcMedianChi2 > 50.0, $"RAR med={rar.SparcMedianChi2}");
        Assert.True(rar.SparcMeanChi2 > 500.0, $"RAR mean={rar.SparcMeanChi2}");
        Assert.False(rar.SparcOverallPass);
        Assert.False(rar.BulgeRegressionCleared);
        Assert.False(rar.PassSGB);

        // G13-cutoff X=10,s=3 is the winner: clears bulge mean and overall mean, keeps Solar and Bullet
        Assert.True(cutoff.SolarPass && cutoff.SparcOverallPass && cutoff.BulgeRegressionCleared && cutoff.BulletPass);
        Assert.True(cutoff.PassSGB, "cutoff variant should pass S/G_overall/G_bulge/B");
        Assert.True(cutoff.Phi30 < 1e-6 && cutoff.Phi30 > 1e-13, $"cutoff phi30={cutoff.Phi30}");
        Assert.InRange(cutoff.SparcMedianChi2, 11.30, 11.40);
        Assert.InRange(cutoff.SparcMeanChi2, 37.0, 37.6);
        Assert.True(cutoff.BulgeMeanChi2 < r.G13BulgeMeanChi2,
            $"cutoff bulge mean {cutoff.BulgeMeanChi2} should clear G13 {r.G13BulgeMeanChi2}");
        Assert.InRange(cutoff.BulgeMeanChi2, 55.0, 57.25);
        Assert.InRange(cutoff.BulgeMedianChi2, 30.5, 32.5);
        Assert.InRange(cutoff.UGC02953Chi2, 165.0, 176.0);
        Assert.InRange(cutoff.UGC06787Chi2, 180.0, 190.0);
        Assert.InRange(cutoff.UGC02487Chi2, 245.0, 260.0);
        Assert.InRange(cutoff.BulletMaxGalaxyOffset, 0.0, 2.0);
        Assert.True(cutoff.BulletPhiGasT5 < 0.05);
        Assert.InRange(cutoff.BulletMLensOverBarLeft, 5.0, 6.0);
        Assert.InRange(cutoff.BulletMLensOverBarRight, 4.5, 5.5);

        // exact G13 matching reproduces the G13 bulge baseline (no improvement)
        Assert.InRange(exact.BulgeMeanChi2, r.G13BulgeMeanChi2 - 0.5, r.G13BulgeMeanChi2 + 0.5);
        Assert.InRange(exact.SparcMeanChi2, r.G13MeanChi2 - 0.5, r.G13MeanChi2 + 0.5);

        // power-law softened shapes: Solar/overall/Bullet pass but bulge still above G13 mean
        Assert.True(p05.SolarPass && p05.SparcOverallPass && p05.BulletPass);
        Assert.InRange(p05.Phi30, 1e-9, 1e-8);
        Assert.InRange(p05.SparcMedianChi2, 9.5, 10.5);
        Assert.InRange(p05.SparcMeanChi2, 35.0, 37.0);
        Assert.True(p05.BulgeMeanChi2 > r.G13BulgeMeanChi2 * 1.15,
            $"p05 bulge mean {p05.BulgeMeanChi2} still above G13 {r.G13BulgeMeanChi2}");
        Assert.False(p05.BulgeRegressionCleared && p05.PassSGB);
        Assert.True(p075.SolarPass && p075.SparcOverallPass && p075.BulletPass);
        Assert.InRange(p075.Phi30, 1e-14, 1e-12);
        Assert.InRange(p075.SparcMedianChi2, 9.2, 10.0);
        Assert.InRange(p075.SparcMeanChi2, 36.5, 38.0);
        Assert.True(p075.BulgeMeanChi2 > r.G13BulgeMeanChi2 * 1.25,
            $"p075 bulge mean {p075.BulgeMeanChi2} still above G13 {r.G13BulgeMeanChi2}");
        Assert.False(p075.BulgeRegressionCleared && p075.PassSGB);

        Assert.All(r.VariantRows, x =>
            Assert.True(x.BulletMaxGalaxyOffset <= 5.0, $"{x.Variant}: Bullet offset {x.BulletMaxGalaxyOffset}"));
        Assert.True(r.VariantRows.Count(x => x.PassSGB) >= 1, "at least the cutoff variant passes strict S/G/B");
    }

    // =====================================================================================================
    // 34. G27_GraphConductanceOpticalIndex  (graph conductances -> n_eff and saturation vs G26b cutoff)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G27Result> G27Shared =
        new(() => Gflux.Core.Experiments.G27_GraphConductanceOpticalIndex.Run());

    [Fact]
    public void G27_GraphConductanceOpticalIndex()
    {
        var r = G27Shared.Value;
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G27_GraphConductanceOpticalIndex — cubic conductance graph wave speed/index and saturation response");
        sb.AppendLine("Task 1 — index from discrete graph Laplacian, G_ij=G0*(alpha_i alpha_j)^2, alpha_i=sqrt(1-2U), U=|Phi|/c^2");
        sb.AppendLine("   h      r/r0      U         alpha      G/G0       n_axis      n_diag      n_fit       residual      anisotropy");
        foreach (var x in r.IndexRows)
            sb.AppendLine($"   {F(x.H, 2),-5}  {F(x.RadiusOverR0, 0),7}   {E(x.U, 2)}  {F(x.Alpha, 6)}  {F(x.GijOverG0, 6)}  {F(x.NAxis, 8)}  {F(x.NDiagonal, 8)}  {F(x.NFitAxis, 8)}  {E(x.ResidualAxis, 2)}  {E(x.AnisotropyFraction, 2)}");
        sb.AppendLine("   fit summary:");
        sb.AppendLine("   h      k_fit_axis  k_fit_diag  intercept   fit_RMS     max|res|    k-2          aniso(U=1e-3)  k/2");
        foreach (var f in r.FitRows)
            sb.AppendLine($"   {F(f.H, 2),-5}  {F(f.KFitAxis, 6)}     {F(f.KFitDiagonal, 6)}    {F(f.InterceptAxis, 7)}   {E(f.FitResidualRms, 3)}   {E(f.MaxAbsResidual, 3)}   {E(f.KMinus2, 3)}   {E(f.AnisotropyAtU1e3, 3)}       {F(f.FitRatio, 5)}");
        sb.AppendLine($"   conductance-exponent rule check at h={F(r.HValues[^1], 2)}: q=1 -> k_fit={F(r.RuleQ1KFit, 5)}, q=2 -> k_fit={F(r.RuleQ2KFit, 5)}, q=4 -> k_fit={F(r.RuleQ4KFit, 5)}");
        sb.AppendLine("Task 2 — saturating conductance S=[1+(x/g_c)^s]^-1 vs G26b target [1+(x/10)^3]^-1:");
        sb.AppendLine("   kind              s   gc/a0   X_eff    s_eff    cond_RMS    speed_RMS   note");
        foreach (var s in r.SaturationRows)
            sb.AppendLine($"   {s.Kind,-16}  {s.S,2}  {F(s.GcRatio, 1),5}   {F(s.XEff, 4),7}  {F(s.SEff, 4),7}  {E(s.CondRms, 3)}    {E(s.SpeedRms, 3)}     {s.Note}");
        sb.AppendLine($"   best speed-response fit: X_eff={F(r.BestSpeedFitX, 4)}, s_eff={F(r.BestSpeedFitS, 4)}, RMS={E(r.BestSpeedFitRms, 3)}");
        sb.AppendLine($"   best conductance fit:   X_eff={F(r.BestCondFitX, 4)}, s_eff={F(r.BestCondFitS, 4)}, RMS={E(r.BestCondFitRms, 3)}");
        _output.WriteLine(sb.ToString());

        // ---- Task 1: graph-Laplacian dispersion derivation ----
        Assert.Equal(12, r.IndexRows.Length);
        Assert.Equal(3, r.FitRows.Length);
        Assert.Equal(0.2, r.FitRows[0].H, 12);
        Assert.Equal(0.1, r.FitRows[1].H, 12);
        Assert.Equal(0.05, r.FitRows[2].H, 12);

        // fitted coefficient approaches 2 as h refines; intercept -> 1; residual small
        Assert.InRange(r.FitRows[0].KFitAxis, 2.00, 2.02);
        Assert.InRange(r.FitRows[1].KFitAxis, 2.00, 2.015);
        Assert.InRange(r.FitRows[2].KFitAxis, 2.00, 2.01);
        Assert.True(r.FitRows[2].KFitAxis < r.FitRows[0].KFitAxis, "k_fit should decrease toward 2 with refinement");
        Assert.True(r.FitRows[2].KMinus2 < r.FitRows[0].KMinus2);
        Assert.InRange(r.FinestKFit, 2.0, 2.01);
        Assert.True(Math.Abs(r.FinestKFit - 2.0) < 0.01, $"finest k={r.FinestKFit}");
        Assert.InRange(r.FitRows[2].KFitDiagonal, 2.0, 2.01);
        Assert.InRange(r.FitRows[2].InterceptAxis, 0.9999, 1.0001);
        Assert.True(r.FitRows[2].FitResidualRms < 1e-5, $"finest fit RMS {r.FitRows[2].FitResidualRms}");
        Assert.InRange(r.FitRows[2].FitResidualRms, 1e-8, 1e-5);

        // anisotropy shrinks ~4x per refinement (O((k h)^2))
        Assert.InRange(r.FitRows[0].AnisotropyAtU1e3, 2.0e-4, 4.0e-4);
        Assert.InRange(r.FitRows[1].AnisotropyAtU1e3, 5.0e-5, 1.0e-4);
        Assert.InRange(r.FitRows[2].AnisotropyAtU1e3, 1.0e-5, 3.0e-5);
        Assert.True(r.FitRows[2].AnisotropyAtU1e3 < r.FitRows[0].AnisotropyAtU1e3 / 3.5,
            "isotropy anisotropy must shrink under refinement");

        // explicit index at r=1000, finest h: n_axis vs alpha^-2 (emerges from graph dispersion)
        var idx = r.IndexRows.First(x => Math.Abs(x.H - 0.05) < 1e-12 && Math.Abs(x.RadiusOverR0 - 1000.0) < 1e-9);
        Assert.InRange(idx.U, 9.9e-4, 1.01e-3);
        Assert.InRange(idx.Alpha, 0.9989, 0.9991);
        Assert.InRange(idx.GijOverG0, 0.996, 0.997);
        Assert.InRange(idx.NAxis, 1.0019, 1.0022);
        Assert.InRange(idx.NDiagonal, 1.0018, 1.0021);
        Assert.True(Math.Abs(idx.ResidualAxis) < 1e-6, $"residual at r=1000 {idx.ResidualAxis}");

        // conductance exponent q is a free input; k_fit ~ q
        Assert.InRange(r.RuleQ1KFit, 0.95, 1.1);
        Assert.InRange(r.RuleQ2KFit, 1.95, 2.1);
        Assert.InRange(r.RuleQ4KFit, 3.8, 4.3);

        // ---- Task 2: conductance saturation vs G26b cutoff ----
        Assert.Equal(14, r.SaturationRows.Length); // 3 s * 4 gc + 2 continuous best fits
        var raw3_10 = r.SaturationRows.First(x => x.Kind == "sweep" && x.S == 3 && Math.Abs(x.GcRatio - 10.0) < 1e-12);
        Assert.True(raw3_10.CondRms < 1e-12, $"conductance S at s=3,gc=10 RMS {raw3_10.CondRms}");
        Assert.InRange(raw3_10.SpeedRms, 0.06, 0.09);

        // speed response is the genuine graph propagation response; it fits G26b only with shifted parameters
        Assert.InRange(r.BestSpeedFitX, 6.5, 8.5);
        Assert.InRange(r.BestSpeedFitS, 3.5, 5.0);
        Assert.InRange(r.BestSpeedFitRms, 0.004, 0.02);
        Assert.True(r.BestSpeedFitS > 3.0 + 0.5, "speed response needs s_eff > 3");
        Assert.True(r.BestSpeedFitRms > 1e-3, "speed response does not reproduce G26b exactly");
        Assert.InRange(r.BestCondFitX, 9.5, 10.5);
        Assert.InRange(r.BestCondFitS, 2.5, 3.5);
        Assert.True(r.BestCondFitRms < 1e-8, $"conductance fit RMS {r.BestCondFitRms}");
    }

    // =====================================================================================================
    // 35. G28_TimeDependentDiscretePoisson  (causal wave/relaxed Poisson, front speed, moving-source lag)
    // =====================================================================================================
    private static readonly Lazy<Gflux.Core.Experiments.G28Result> G28Shared =
        new(() => Gflux.Core.Experiments.G28_TimeDependentDiscretePoisson.Run());

    [Fact]
    public void G28_TimeDependentDiscretePoisson()
    {
        var r = G28Shared.Value;
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("G28_TimeDependentDiscretePoisson — U_tt + gamma U_t - lap_h U = source (c0=1, GM/c^2=1)");
        sb.AppendLine("Task 1a — static radial finite-volume relaxation (R=20, gamma=0.1, T=200):");
        sb.AppendLine("   h      N     relL2 vs 1/r   max|time-direct|  residual    U(r~1)");
        foreach (var x in r.StaticRows)
            sb.AppendLine($"   {F(x.H, 2),-5} {x.Nodes,4}   {E(x.RelL2VsAnalytic, 3)}        {E(x.MaxAbsVsDirect, 3)}           {E(x.RelaxResidual, 3)}   {F(x.UAtR1, 5)}");
        sb.AppendLine("Task 1b — 3D cubic causal front (51^3, h=0.2, dt=0.1, CFL=0.5, half-max arrival):");
        sb.AppendLine("   direction  radius    arrival   front speed   peak amp");
        foreach (var x in r.CausalRows)
            sb.AppendLine($"   {x.Direction,-9}  {F(x.Radius, 3)}   {F(x.ArrivalTime, 3)}      {F(x.FrontSpeed, 4)}        {F(x.PeakAmplitude, 4)}");
        sb.AppendLine($"   mean speed: axis={F(r.AxisMeanSpeed, 5)}, diagonal={F(r.DiagonalMeanSpeed, 5)}, anisotropy Δc/c={E(r.AnisotropyFraction, 3)}");
        sb.AppendLine("Task 2 — moving-source retarded lag on periodic 1D chain (DFT steady profile, sigma=0.8):");
        sb.AppendLine("   v/c      v[km/s]   gamma   lag[length]   lag/sigma   peak U");
        foreach (var x in r.MovingRows)
            sb.AppendLine($"   {E(x.VOverC, 2)}  {F(x.VKmS, 1),8}   {F(x.Gamma, 1)}    {F(x.LagLength, 5),9}     {F(x.LagOverSigma, 4),7}    {F(x.PeakU, 4)}");
        _output.WriteLine(sb.ToString());

        // ---- Task 1a: static relaxation convergence ----
        Assert.Equal(3, r.StaticRows.Length);
        var s04 = r.StaticRows[0];
        var s02 = r.StaticRows[1];
        var s01 = r.StaticRows[2];
        Assert.Equal(0.4, s04.H, 12);
        Assert.Equal(0.2, s02.H, 12);
        Assert.Equal(0.1, s01.H, 12);
        Assert.InRange(s04.RelL2VsAnalytic, 0.005, 0.015);
        Assert.InRange(s02.RelL2VsAnalytic, 0.0015, 0.004);
        Assert.InRange(s01.RelL2VsAnalytic, 0.0005, 0.002);
        Assert.True(s02.RelL2VsAnalytic < s04.RelL2VsAnalytic && s01.RelL2VsAnalytic < s02.RelL2VsAnalytic,
            "static relative L2 error must decrease with h refinement");
        Assert.All(r.StaticRows, x =>
        {
            Assert.True(x.MaxAbsVsDirect < 1e-3, $"h={x.H}: time vs direct max diff {x.MaxAbsVsDirect}");
            Assert.True(x.RelaxResidual < 1e-4, $"h={x.H}: normalized relaxation residual {x.RelaxResidual}");
        });
        Assert.InRange(s01.UAtR1, 0.90, 1.15);

        // ---- Task 1b: causal front speed and isotropy ----
        Assert.Equal(6, r.CausalRows.Length);
        Assert.Equal(3, r.CausalRows.Count(x => x.Direction == "axis"));
        Assert.Equal(3, r.CausalRows.Count(x => x.Direction == "diag"));
        Assert.All(r.CausalRows, x =>
        {
            Assert.InRange(x.Dt / x.H, 0.0, 1.0 / Math.Sqrt(3.0) + 1e-9); // CFL-safe
            Assert.InRange(x.FrontSpeed, 0.90, 1.06);
            Assert.True(x.ArrivalTime > 0.0);
            Assert.True(x.PeakAmplitude > 0.1);
        });
        Assert.InRange(r.AxisMeanSpeed, 0.95, 1.03);
        Assert.InRange(r.DiagonalMeanSpeed, 0.94, 1.02);
        Assert.InRange(r.AnisotropyFraction, 0.0, 0.03);
        Assert.True(r.AnisotropyFraction < 0.03, $"lattice anisotropy {r.AnisotropyFraction}");

        // ---- Task 2: moving-source retardation ----
        Assert.Equal(9, r.MovingRows.Length);
        var m = (double v, double gamma) => r.MovingRows.First(x => Math.Abs(x.VOverC - v) < 1e-12 && Math.Abs(x.Gamma - gamma) < 1e-12);
        // gamma=0: steady retarded profile is symmetric, lag ~0
        foreach (double v in r.MovingVelocities)
            Assert.True(Math.Abs(m(v, 0.0).LagLength) < 1e-8, $"gamma=0 v={v}: lag {m(v, 0.0).LagLength}");
        // damping produces a lag behind the source; grows with gamma and v
        foreach (double v in r.MovingVelocities)
        {
            Assert.True(m(v, 0.5).LagLength < 0, $"v={v}: damped lag should be negative");
            Assert.True(m(v, 1.0).LagLength < m(v, 0.5).LagLength, "lag magnitude grows with gamma");
        }
        Assert.True(m(0.1, 1.0).LagLength < m(0.01, 1.0).LagLength &&
                    m(0.01, 1.0).LagLength < m(0.001, 1.0).LagLength, "lag magnitude grows with v");
        // Bullet velocity v/c=0.01: lag much less than the source width (no O(200 kpc)-like offset/cutoff)
        var bullet05 = m(0.01, 0.5);
        var bullet10 = m(0.01, 1.0);
        Assert.True(Math.Abs(bullet05.LagLength) < 0.08, $"Bullet v/c lag gamma=.5 {bullet05.LagLength}");
        Assert.True(Math.Abs(bullet10.LagLength) < 0.12, $"Bullet v/c lag gamma=1 {bullet10.LagLength}");
        Assert.True(Math.Abs(bullet10.LagOverSigma) < 0.15, "Bullet-scale lag is small compared to source width");
        Assert.InRange(m(0.1, 1.0).LagLength, -1.0, -0.20);
        Assert.True(m(0.01, 0.5).PeakU > 1.0 && m(0.1, 1.0).PeakU > 0.5);
        // scaling: lag ~ linear in gamma*v at small v
        double ratio = m(0.01, 1.0).LagLength / m(0.01, 0.5).LagLength;
        Assert.InRange(ratio, 1.8, 2.2);
    }
}
