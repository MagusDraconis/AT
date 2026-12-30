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
}
