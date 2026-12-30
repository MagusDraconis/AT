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
}
