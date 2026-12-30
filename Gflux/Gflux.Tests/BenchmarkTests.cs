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
}
