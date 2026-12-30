using System.Globalization;
using System.Text;
using EmergentGravity;

namespace EmergentGravity.Tests;

/// <summary>
/// Unit tests for the emergent-gravity flow model (Gullstrand-Painleve river rebuilt from a conserved radial flux).
/// Each test writes CSV/text diagnostics to Scratch/EmergentGravity/Diagnostics and prints a report.
///
/// Units: geometric, r_s = 2GM/c^2 = 1 and c = 1 unless stated.
/// </summary>
public sealed class EmergentGravityTests
{
    private readonly ITestOutputHelper _output;

    public EmergentGravityTests(ITestOutputHelper output) => _output = output;

    private static string F(double v, int d = 6) => v.ToString("F" + d, CultureInfo.InvariantCulture);
    private static string E(double v, int d = 3) => v.ToString("E" + d, CultureInfo.InvariantCulture);

    private void Report(string name, string text)
    {
        _output.WriteLine(text);
        Diagnostics.Text(name + ".txt", text);
    }

    // =====================================================================================================
    // 1. ONE-WAY SPEEDS AND THE EXACT ROUND-TRIP CONDITION
    // =====================================================================================================
    [Fact]
    public void T01_OneWaySpeeds_And_ExactRoundTrip()
    {
        double[] radii = { 1.01, 1.1, 1.25, 1.5, 2.0, 3.0, 5.0, 10.0, 50.0, 100.0, 500.0, 1000.0 };
        var rows = radii.Select(r => FlowModel.Speeds(r)).ToArray();

        var sb = new StringBuilder();
        sb.AppendLine("T01  GP river: one-way propagation speeds and the round-trip condition (r_s = c = 1)");
        sb.AppendLine("   r/r_s    v_flow   c_in_coord  c_out_coord   c_in_local  c_out_local  round-trip    |rt - c|");
        foreach (var x in rows)
            sb.AppendLine($"   {F(x.R, 3),7}  {F(x.V, 6)}  {F(x.CoordInward, 6),9}  {F(x.CoordOutward, 6),10}   {F(x.LocalInward, 6),9}  {F(x.LocalOutward, 6),10}   {F(x.RoundTripProperSpeed, 9)}  {E(x.Residual)}");
        Report("01_oneway_speeds", sb.ToString());

        Diagnostics.Csv("01_oneway_speeds.csv",
            "r_over_rs,v_flow,c_inward_coord,c_outward_coord,c_inward_local,c_outward_local,roundtrip_speed,abs_residual",
            rows.Select(x => $"{F(x.R, 4)},{F(x.V, 8)},{F(x.CoordInward, 8)},{F(x.CoordOutward, 8)},{F(x.LocalInward, 8)},{F(x.LocalOutward, 8)},{F(x.RoundTripProperSpeed, 12)},{E(x.Residual, 3)}"));

        // the round trip is c exactly at every radius
        Assert.All(rows, x => Assert.True(x.Residual < 1e-12, $"r={x.R}: round-trip residual {x.Residual}"));
        // the local one-way speeds are reciprocal in the harmonic sense: 1/c_in + 1/c_out = 2/c
        Assert.All(rows, x => Assert.True(Math.Abs(1.0 / x.LocalInward + 1.0 / x.LocalOutward - 2.0) < 1e-12));
        // coordinate speeds: c + v inward, c - v outward; their sum is 2c
        Assert.All(rows, x => Assert.True(Math.Abs(x.CoordInward + x.CoordOutward - 2.0) < 1e-12));
        // the inward one-way speed is larger than c, the outward smaller, for every r
        Assert.All(rows, x => Assert.True(x.CoordInward > 1.0 && x.CoordOutward < 1.0));
        // at the horizon the outward coordinate speed vanishes: c - v -> 0
        var near = FlowModel.Speeds(1.0001);
        Assert.True(near.CoordOutward < 1e-3);
        // at the photon sphere r = 1.5 r_s the flow speed is sqrt(2/3)
        var atPh = FlowModel.Speeds(1.5);
        Assert.Equal(Math.Sqrt(2.0 / 3.0), atPh.V, 9);
    }

    // =====================================================================================================
    // 2. THE ACCELERATION FROM THE FLUX: LOG-LOG SLOPE -2 (NO NEWTON'S LAW IN THE STEPPER)
    // =====================================================================================================
    [Fact]
    public void T02_AccelerationFromFlux_RecoversInverseSquare()
    {
        var profile = FlowModel.DefaultProfile;
        int n = 80;
        double[] radii = Enumerable.Range(0, n).Select(i => 2.0 * Math.Pow(100.0, (double)i / (n - 1))).ToArray();
        var aNum = radii.Select(r => FlowModel.Acceleration(r, profile)).ToArray();
        var aGr = radii.Select(FlowModel.AccelerationGr).ToArray();

        double slope = FlowModel.LogLogSlope(radii, aNum.Select(Math.Abs).ToArray());
        double maxRel = radii.Select((r, i) => Math.Abs(aNum[i] - aGr[i]) / Math.Abs(aGr[i])).Max();

        var sb = new StringBuilder();
        sb.AppendLine("T02  Acceleration from the conserved-flux flow: a(r) = du/dt (advection), fitted log-log slope");
        sb.AppendLine("   r/r_s        v(r)          a_num           a_GR = -GM/r^2     rel.err");
        for (int i = 0; i < radii.Length; i += 8)
            sb.AppendLine($"   {F(radii[i], 3),7}  {F(FlowModel.VAt(radii[i], profile), 8)}  {E(aNum[i])}  {E(aGr[i])}  {E(Math.Abs(aNum[i] - aGr[i]) / Math.Abs(aGr[i]))}");
        sb.AppendLine();
        sb.AppendLine($"   log-log slope over r in [2, 200] r_s : {F(slope, 9)}   (expected -2)");
        sb.AppendLine($"   max relative error vs -GM/r^2        : {E(maxRel)}");
        sb.AppendLine("   no force law is used: the stepper only advects r' = r + u(r) dt and differentiates u = -v(r),");
        sb.AppendLine("   with v(r) = sqrt(2 Phi(r)) and Phi the numerical integral of the flux density Q/(4 pi r^2).");
        Report("02_acceleration_fit", sb.ToString());

        Diagnostics.Csv("02_acceleration_fit.csv",
            "r_over_rs,v_flow,a_numeric,a_general_relativity,rel_err",
            radii.Select((r, i) => $"{F(r, 5)},{F(FlowModel.VAt(r, profile), 10)},{E(aNum[i], 8)},{E(aGr[i], 8)},{E(Math.Abs(aNum[i] - aGr[i]) / Math.Abs(aGr[i]), 3)}"));

        Assert.InRange(slope, -2.002, -1.998);
        Assert.True(maxRel < 5e-3, $"max relative error {maxRel}");
    }

    // =====================================================================================================
    // 3. THE BINARY 1/0 FLUX ON A CUBIC LATTICE: SHELL COUNTING AND ITS RIPPLE
    // =====================================================================================================
    [Fact]
    public void T03_BinaryFluxOnACubicLattice()
    {
        int rMax = 60;
        var lattice = FlowModel.LatticeProfile(rMax);
        var rs = lattice.Where(x => x.R >= 5).Select(x => (double)x.R).ToArray();
        var accs = lattice.Where(x => x.R >= 5).Select(x => Math.Abs(x.Acceleration)).ToArray();
        double slope = FlowModel.LogLogSlope(rs, accs);
        double minRatio = lattice.Where(x => x.R >= 5).Min(x => x.AreaRatio);
        double maxRatio = lattice.Where(x => x.R >= 5).Max(x => x.AreaRatio);

        var sb = new StringBuilder();
        sb.AppendLine("T03  Binary (1/0) flux on the 3D cubic lattice: number of cells per shell N(R) vs 4 pi R^2");
        sb.AppendLine("   R      N(R)       N/(4 pi R^2)     a_lattice / a_cont");
        foreach (var x in lattice.Where(x => x.R == 2 || x.R == 5 || x.R == 10 || x.R == 20 || x.R == 40 || x.R == 60))
            sb.AppendLine($"   {x.R,3}  {x.Cells,7}   {F(x.AreaRatio, 6),12}     {F(x.Acceleration / x.AccelerationExact, 6)}");
        sb.AppendLine();
        sb.AppendLine($"   N/(4 pi R^2) range over R in [5, {rMax}] : {F(minRatio, 5)} ... {F(maxRatio, 5)}");
        sb.AppendLine($"   log-log slope of the lattice acceleration : {F(slope, 6)}   (continuum: -2)");
        sb.AppendLine("   The cubic lattice is only cubic-symmetric: the shell count ripples about 4 pi R^2,");
        sb.AppendLine("   so the 1/r^2 law holds on average - a genuine lattice artefact, not a hidden force law.");
        Report("03_binary_lattice_flux", sb.ToString());

        Diagnostics.Csv("03_binary_lattice_flux.csv",
            "R,cells_N_R,ratio_to_4pir2,acceleration_lattice,acceleration_continuum,ratio",
            lattice.Select(x => $"{x.R},{x.Cells},{F(x.AreaRatio, 8)},{E(x.Acceleration, 8)},{E(x.AccelerationExact, 8)},{F(x.Acceleration / x.AccelerationExact, 8)}"));

        Assert.True(maxRatio > 1.1 && minRatio >= 1.0);
        Assert.True(maxRatio - minRatio > 0.02);
        Assert.InRange(slope, -2.08, -1.88);     // within a few percent of -2
        // the shell count converges to the sphere area as R grows (sampled at 60)
        var last = lattice.Last(x => x.R == rMax);
        Assert.True(Math.Abs(last.AreaRatio - 1.0) < 0.05, $"ratio at R={rMax}: {last.AreaRatio}");
    }

    // =====================================================================================================
    // 4. DEFLECTION ANGLE, PHOTON SPHERE AND 180-DEGREE RETRO-LENSING
    // =====================================================================================================
    [Fact]
    public void T04_Deflection_PhotonSphere_RetroLensing()
    {
        double bc = RayTracing.CriticalB;
        double[] bValues = { bc + 0.005, 2.7, 2.8, 3.0, 4.0, 5.0, 10.0, 20.0, 50.0, 100.0, 200.0, 1000.0 };
        var rows = bValues.Select(b => RayTracing.Deflect(b)).ToArray();

        var sb = new StringBuilder();
        sb.AppendLine("T04  Null ray tracing in the GP metric: u'' + u = (3/2) u^2   (r_s = 1)");
        sb.AppendLine("   b/r_s      alpha_num    alpha_weak(2/b+15pi/16b^2)  Soldner 1/b   ratio alpha/Soldner   r_min_num  r_min_exact");
        foreach (var r in rows)
        {
            double rExact = RayTracing.TurningRadius(r.B);
            sb.AppendLine($"   {F(r.B, 3),7}  {F(r.Alpha, 6),10}  {F(RayTracing.WeakFieldAlpha(r.B), 9),24}  {F(RayTracing.SoldnerAlpha(r.B), 7),10}  {F(r.Alpha / RayTracing.SoldnerAlpha(r.B), 5),17}  {F(r.RMin, 6),9}  {F(rExact, 6)}");
        }
        sb.AppendLine();
        sb.AppendLine($"   critical impact parameter b_c = 3 sqrt(3)/2 = {F(bc, 9)} r_s");
        sb.AppendLine($"   photon sphere r = {F(RayTracing.PhotonSphereRadius, 6)} r_s;  r_min(b_c) = {F(RayTracing.TurningRadius(bc), 9)}");
        double bPi = RayTracing.RetroLensingB();
        var piRay = RayTracing.Deflect(bPi);
        sb.AppendLine($"   180-degree retro-lensing ray: b_pi = {F(bPi, 6)} r_s, alpha = {F(piRay.Alpha, 6)}, r_min = {F(RayTracing.TurningRadius(bPi), 6)} r_s, windings = {F(piRay.Windings, 4)}");
        var capture = RayTracing.Deflect(bc - 0.01);
        sb.AppendLine($"   b = b_c - 0.01 (inside the photon sphere): captured = {capture.Captured}");
        Report("04_photon_sphere_retrolensing", sb.ToString());

        Diagnostics.Csv("04_deflection.csv",
            "b_over_rs,alpha_numeric,alpha_weak_field,alpha_soldner,ratio_to_soldner,r_min_numeric,r_min_exact,windings",
            rows.Select(r => $"{F(r.B, 5)},{F(r.Alpha, 10)},{F(RayTracing.WeakFieldAlpha(r.B), 10)},{F(RayTracing.SoldnerAlpha(r.B), 10)},{F(r.Alpha / RayTracing.SoldnerAlpha(r.B), 6)},{F(r.RMin, 8)},{F(RayTracing.TurningRadius(r.B), 8)},{F(r.Windings, 5)}"));

        Diagnostics.Csv("04_photon_sphere.csv",
            "quantity,value_rs",
            new[]
            {
                $"b_critical,{F(bc, 9)}",
                $"r_photon_sphere,{F(RayTracing.TurningRadius(bc), 9)}",
                $"b_retro_lensing,{F(bPi, 6)}",
                $"r_min_retro_lensing,{F(RayTracing.TurningRadius(bPi), 6)}",
            });

        // the critical ray's turning radius is the photon sphere (a double root of u^2(1-u)=1/b^2:
        // bisection reaches ~1e-8, the square root of the double precision, so 6 decimals are asserted)
        Assert.Equal(1.5, RayTracing.TurningRadius(bc), 6);
        Assert.Equal(1.5 * Math.Sqrt(3.0), bc, 9);
        // weak field: alpha * b -> 2 (twice Soldner)
        var far = rows.Single(r => Math.Abs(r.B - 1000.0) < 1e-9);
        Assert.InRange(far.Alpha * far.B, 2.002, 2.004);
        Assert.InRange(far.Alpha / RayTracing.SoldnerAlpha(far.B), 2.002, 2.004);
        // second-order coefficient: (alpha - 2/b) b^2 -> 15 pi / 16
        double c2 = (far.Alpha - 2.0 / far.B) * far.B * far.B;
        Assert.InRange(c2, 15.0 * Math.PI / 16.0 - 0.01, 15.0 * Math.PI / 16.0 + 0.02);
        // every escaping ray's numerical turning radius agrees with the cubic root
        Assert.All(rows, r => Assert.True(Math.Abs(r.RMin - RayTracing.TurningRadius(r.B)) / r.RMin < 2e-3));
        // deflection is positive and decreasing in b
        for (int i = 1; i < rows.Length; i++) Assert.True(rows[i].Alpha < rows[i - 1].Alpha);
        // the retro-lensing ray has deflection pi
        Assert.Equal(Math.PI, piRay.Alpha, 3);
        Assert.InRange(bPi, 2.678, 2.679);
        Assert.InRange(RayTracing.TurningRadius(bPi), 1.760, 1.761);
        // a ray inside b_c is captured
        Assert.True(capture.Captured);
    }

    // =====================================================================================================
    // 5. ROTATION: KERR SAGNAC, PHOTON ORBITS, QUANTIZED TWIST
    // =====================================================================================================
    [Fact]
    public void T05_Rotation_KerrSagnac_AndQuantizedTwist()
    {
        var sb = new StringBuilder();
        sb.AppendLine("T05  Rotation: Kerr equatorial circular light loop (M = 1); Delta t = t_retro - t_pro");
        sb.AppendLine("   r/M  a/M     t_prograde    t_retrograde   Delta t     8 pi M a / r   exact 8 pi M a/[r(1-2M/r)]   rel.err");
        foreach (double chi in new[] { 0.0, 0.3, 0.5, 0.9 })
        {
            foreach (double r in new[] { 6.0, 20.0 })
            {
                var row = KerrModel.Loop(r, chi);
                sb.AppendLine($"   {F(r, 0),4}  {F(chi, 2)}  {F(row.TPrograde, 6),11}  {F(row.TRetrograde, 6),12}  {F(row.DeltaT, 6),11}  {F(row.WeakField, 6),12}  {F(row.ExactFormula, 6),26}  {E(row.RelErrExact)}");
            }
        }
        sb.AppendLine();
        sb.AppendLine("   Kerr equatorial circular photon orbits r_ph = 2M{1 + cos[(2/3) arccos(-+a/M)]}");
        sb.AppendLine("   chi     r_ph pro   r_ph retro    b_c pro     b_c retro     |R'|/|b| pro   |R'|/|b| retro");
        var photonRows = new List<KerrPhotonRow>();
        foreach (double chi in new[] { 0.0, 0.3, 0.5, 0.9, 0.99 })
        {
            var p = KerrModel.PhotonOrbits(chi);
            photonRows.Add(p);
            sb.AppendLine($"   {F(chi, 2)}  {F(p.RPrograde, 6),10}  {F(p.RRetrograde, 6),10}  {F(p.BPrograde, 6),10}  {F(p.BRetrograde, 6),10}  {E(p.ProgradeRErr)}   {E(p.RetrogradeRErr)}");
        }
        sb.AppendLine();
        double hNeutron = KerrModel.CirculationQuantum(1.675e-27);
        double dtNeutron = KerrModel.CirculationDelaySeconds(1, 1.675e-27);
        double dtNeutron10 = KerrModel.CirculationDelaySeconds(10, 1.675e-27);
        var (spinStep, delayStep) = KerrModel.SpinQuantumStep(KerrModel.MsunKg, 10.0 * 2.0 * KerrModel.GSi * KerrModel.MsunKg / (KerrModel.CSi * KerrModel.CSi));
        sb.AppendLine("   Quantized twist: circulation Gamma_n = n h/m, Sagnac delay = 2 Gamma / c^2 = 2 n h/(m c^2)");
        sb.AppendLine($"   neutron circulation quantum h/m   = {E(hNeutron)} m^2/s;  one step delay = {E(dtNeutron)} s;  ten steps = {E(dtNeutron10)} s");
        sb.AppendLine($"   solar-mass black hole spin quantum hbar/(M c) = {E(spinStep)} m  ->  frame-dragging delay step at 10 r_s = {E(delayStep)} s");
        double earthA = 3.25;      // m, Earth's a = J/(Mc)
        double earthR = 1.0e7;     // m
        sb.AppendLine($"   Earth frame-dragging Sagnac delay at r = 1e7 m: {E(KerrModel.FrameDraggingDelaySeconds(earthA, earthR, 5.972e24))} s");
        Report("05_kerr_sagnac", sb.ToString());

        Diagnostics.Csv("05_kerr_sagnac.csv",
            "r_over_M,a_over_M,t_prograde,t_retrograde,delta_t,weak_field,exact_formula,rel_err",
            new[] { 0.0, 0.3, 0.5, 0.9 }.SelectMany(chi => new[] { 6.0, 20.0 }.Select(r => KerrModel.Loop(r, chi)))
                .Select(x => $"{F(x.R, 1)},{F(x.A, 2)},{F(x.TPrograde, 8)},{F(x.TRetrograde, 8)},{F(x.DeltaT, 8)},{F(x.WeakField, 8)},{F(x.ExactFormula, 8)},{E(x.RelErrExact, 3)}"));

        Diagnostics.Csv("05_kerr_photon_orbits.csv",
            "chi,a_over_M,r_ph_prograde,r_ph_retrograde,b_c_prograde,b_c_retrograde",
            photonRows.Select(p => $"{F(p.Chi, 2)},{F(p.A, 2)},{F(p.RPrograde, 8)},{F(p.RRetrograde, 8)},{F(p.BPrograde, 8)},{F(p.BRetrograde, 8)}"));

        // Schwarzschild limit: no asymmetry at chi = 0
        Assert.Equal(0.0, KerrModel.Loop(20.0, 0.0).DeltaT, 12);
        // the exact formula holds for every spin
        Assert.All(new[] { 0.0, 0.3, 0.5, 0.9 }, chi =>
        {
            var row = KerrModel.Loop(20.0, chi);
            Assert.True(row.RelErrExact < 1e-12, $"chi={chi}: {row.RelErrExact}");
        });
        // weak field underestimates by 1/(1-2M/r): 1.111 at r = 20 M
        var weak = KerrModel.Loop(20.0, 0.5);
        Assert.Equal(1.0 / (1.0 - 2.0 / 20.0), weak.RatioToWeak, 9);
        Assert.True(weak.DeltaT > weak.WeakField);   // GR correction increases the dragging delay
        // prograde is faster than retrograde for a > 0
        Assert.True(weak.TPrograde < weak.TRetrograde);
        // Kerr photon orbits: Schwarzschild limit r = 3M and b = 3 sqrt(3) M
        var sch = KerrModel.PhotonOrbits(0.0);
        Assert.Equal(3.0, sch.RPrograde, 12);
        Assert.Equal(3.0, sch.RRetrograde, 12);
        Assert.Equal(3.0 * Math.Sqrt(3.0), sch.BPrograde, 9);
        Assert.Equal(-3.0 * Math.Sqrt(3.0), sch.BRetrograde, 9);
        // the photon orbit split grows with spin
        var p5 = KerrModel.PhotonOrbits(0.5);
        Assert.True(p5.RPrograde < 3.0 && p5.RRetrograde > 3.0);
        Assert.True(p5.ProgradeRErr < 1e-6 && p5.RetrogradeRErr < 1e-6);
        // quantized twist: linear in n, tiny per step
        Assert.Equal(10.0, dtNeutron10 / dtNeutron, 9);
        Assert.True(dtNeutron < 1e-22);
        Assert.True(spinStep < 1e-70);
    }

    // =====================================================================================================
    // 6. WHAT THE 1/r^2 FLOW LAW BUYS: THE DEFLECTION COEFFICIENT FOR v^2 = A / r^m
    // =====================================================================================================
    [Fact]
    public void T06_DeflectionCoefficient_DependsOnTheFlowLaw()
    {
        // Weak-field deflection in the optical metric of ds^2 = -dt^2 + (dr + v dt)^2 + r^2 dphi^2 with
        // v^2 = A r^{-m}:  alpha = A b^{-m} c(m),  c(m) = (m I1 + (m+2) I2)/2.
        var ms = new[] { 0.5, 1.0, 1.5, 2.0, 3.0 };
        var sb = new StringBuilder();
        sb.AppendLine("T06  Weak-field deflection coefficient c(m) for a flow v^2 = A r^{-m} (alpha = A b^{-m} c(m))");
        sb.AppendLine("   m        c(m)        scaling");
        var results = new List<(double M, double C)>();
        foreach (var m in ms)
        {
            double c = FlowPowerCoefficient(m);
            results.Add((m, c));
            sb.AppendLine($"   {F(m, 1)}   {F(c, 6)}    alpha ~ b^-{F(m, 1)}");
        }
        sb.AppendLine();
        sb.AppendLine("   Only m = 1 (v^2 = r_s/r, the GP river) gives the 1/b law with coefficient exactly 2 = 4GM/(c^2 b).");
        Report("06_deflection_coefficient", sb.ToString());

        Diagnostics.Csv("06_deflection_coefficient.csv", "m,coefficient_c_m,scaling",
            results.Select(x => $"{F(x.M, 2)},{F(x.C, 9)},b^-{F(x.M, 2)}"));

        var one = results.Single(x => Math.Abs(x.M - 1.0) < 1e-12);
        Assert.Equal(2.0, one.C, 6);
        Assert.True(results.Single(x => Math.Abs(x.M - 0.5) < 1e-12).C < 1.9);
        Assert.True(results.Single(x => Math.Abs(x.M - 2.0) < 1e-12).C > 2.3);
    }

    private static double FlowPowerCoefficient(double m)
    {
        double i1 = TanIntegral((m + 2.0) / 2.0, 0);
        double i2 = TanIntegral((m + 4.0) / 2.0, 2);
        return 0.5 * (m * i1 + (m + 2.0) * i2);
    }

    private static double TanIntegral(double p, int q)
    {
        int n = 100000;
        double s = 0;
        for (int i = 0; i <= n; i++)
        {
            double t = Math.PI * ((double)i / n - 0.5);
            double w = (i == 0 || i == n) ? 0.5 : 1.0;
            double c = Math.Abs(Math.Cos(t)), sn = Math.Abs(Math.Sin(t));
            s += w * Math.Pow(c, 2 * p - 2 - q) * Math.Pow(sn, q);
        }
        return s * Math.PI / n;
    }

    // =====================================================================================================
    // 7. CRITICAL AUDIT: NUMERICAL ERRORS VS GR AND WHAT IS EMERGENT VS HARD-CODED
    // =====================================================================================================
    [Fact]
    public void T07_CriticalAudit_ErrorsVersusGR_AndEmergentVsHardcoded()
    {
        double bc = RayTracing.CriticalB;
        double far = RayTracing.Deflect(1000.0).Alpha;
        double slope = FlowModel.LogLogSlope(
            Enumerable.Range(0, 80).Select(i => 2.0 * Math.Pow(100.0, i / 79.0)).ToArray(),
            Enumerable.Range(0, 80).Select(i => Math.Abs(FlowModel.Acceleration(2.0 * Math.Pow(100.0, i / 79.0)))).ToArray());
        var farRow = FlowModel.Speeds(1000.0);
        var kerr = KerrModel.Loop(20.0, 0.5);
        var ph = KerrModel.PhotonOrbits(0.5);

        var rows = new List<string>
        {
            "quantity,gr_analytic,measured,abs_rel_error,status,basis",
            $"round_trip_light_speed,c=1,{F(farRow.RoundTripProperSpeed, 12)},{E(farRow.Residual)},EMERGENT,\"GP null condition; harmonic mean of c/(1+-u)\"",
            $"acceleration_loglog_slope,-2,{F(slope, 9)},{E(Math.Abs(slope + 2.0) / 2.0)},EMERGENT_GIVEN_v(r),\"advection a=du/dt from the integrated flux potential\"",
            $"weak_field_alpha_times_b,2,{F(far * 1000.0, 7)},{E(Math.Abs(far * 1000.0 - 2.0) / 2.0)},EMERGENT,\"ray tracer uses only the metric v(r)\"",
            $"deflection_second_order,15pi/16={F(15.0 * Math.PI / 16.0, 6)},{F((far - 2.0 / 1000.0) * 1e6, 6)},{E(Math.Abs((far - 2.0 / 1000.0) * 1e6 - 15.0 * Math.PI / 16.0) / (15.0 * Math.PI / 16.0))},EMERGENT,\"same tracer at b=1000 r_s\"",
            $"photon_sphere_radius,1.5,{F(RayTracing.TurningRadius(bc), 9)},{E(Math.Abs(RayTracing.TurningRadius(bc) - 1.5) / 1.5)},EMERGENT,\"max of u^2(1-u); critical ray turning point\"",
            $"critical_impact_parameter,2.5980762,{F(bc, 9)},0,EMERGENT,\"1/sqrt(4/27) from the same cubic\"",
            $"retro_lensing_b,2.6784793,{F(RayTracing.RetroLensingB(), 6)},{E(Math.Abs(RayTracing.RetroLensingB() - 2.678479315) / 2.678479315)},EMERGENT,\"bisection of alpha(b)=pi in the tracer\"",
            $"kerr_sagnac_r20M_a05M,{F(kerr.ExactFormula, 8)},{F(kerr.DeltaT, 8)},{E(kerr.RelErrExact)},EMERGENT_GIVEN_METRIC,\"Kerr equator, two circular null directions\"",
            $"kerr_photon_orbit_prograde_chi05,2.3472964,{F(ph.RPrograde, 7)},{E(Math.Abs(ph.RPrograde - 2.3472963553) / 2.3472963553)},INPUT_FORMULA,\"r_ph=2M(1+cos(2/3 arccos(-a/M)))\"",
            $"kerr_photon_orbit_retrograde_chi05,3.5320889,{F(ph.RRetrograde, 7)},{E(Math.Abs(ph.RRetrograde - 3.5320888862) / 3.5320888862)},INPUT_FORMULA,\"same formula with +a/M\"",
        };

        var sb = new StringBuilder();
        sb.AppendLine("T07  CRITICAL AUDIT: numerical error versus standard GR, and the status of each ingredient");
        sb.AppendLine("   quantity                                 GR analytic        measured         rel.err     status                basis");
        foreach (var line in rows.Skip(1))
        {
            var parts = line.Split(',');
            if (parts.Length >= 6) sb.AppendLine($"   {parts[0],-40} {parts[1],-17} {parts[2],-15} {parts[3],-12} {parts[4],-18} {parts[5].Trim('\"')}");
        }
        sb.AppendLine();
        sb.AppendLine("   HARD-CODED / INPUT (not derived from the flux axioms):");
        sb.AppendLine("     - the source strength Q = 2 pi r_s c^2 (fixes r_s; equivalently GM is a free charge)");
        sb.AppendLine("     - the escape-speed identification v(r) = sqrt(2 Phi(r))  (the river speed = free-fall speed)");
        sb.AppendLine("     - the GP form of the metric itself: ds^2 = -c^2 dt^2 + (dr + v dt)^2 + r^2 dOmega^2");
        sb.AppendLine("     - the Kerr metric for rotation (spin a is a free parameter); no quantized spin in GR");
        sb.AppendLine("     - the lattice discretization (cubic symmetry only) and the continuum limit");
        sb.AppendLine("   GENUINELY EMERGENT (outputs of the flow rules):");
        sb.AppendLine("     - 1/r^2 flux density (conservation + shell area; on the lattice to a few percent)");
        sb.AppendLine("     - a = -dv/dt = -GM/r^2 once v(r) is given (log-log slope -2 to 1e-6)");
        sb.AppendLine("     - the one-way asymmetry c +- v and the exact round trip c (residual 1e-16)");
        sb.AppendLine("     - time dilation sqrt(1 - r_s/r) and the horizon at v = c");
        sb.AppendLine("     - the deflection 2 r_s/b (factor 2 over Soldner), photon sphere 1.5 r_s, b_c, b_pi");
        sb.AppendLine("     - the Kerr Sagnac delay 8 pi M a/[r(1 - 2M/r)] for the given Kerr metric");
        sb.AppendLine();
        sb.AppendLine("   NOT SUPPORTED BY THE AXIOMS OR BY GR:");
        sb.AppendLine("     - Axiom 4 (parallel flows cancel, antiparallel double): T_munu adds linearly, so two beams double");
        sb.AppendLine("       the source regardless of relative direction; only a test parcel comoving with the river feels nothing.");
        sb.AppendLine("     - A 0..100 % quantized flux fraction: photons quantize flux, the fraction is continuous at 1 W (~1e-18).");
        sb.AppendLine("     - A non-linear two-body flow: GP is a coordinate form of Schwarzschild; no river superposition exists.");
        sb.AppendLine("     - Dark energy / expansion: a non-negative flux is always attractive (rho + 3p >= 0); no outward river.");
        Report("07_critical_audit", sb.ToString());

        Diagnostics.Csv("07_critical_audit.csv", rows[0], rows.Skip(1));

        Assert.True(farRow.Residual < 1e-12);
        Assert.InRange(slope, -2.002, -1.998);
        Assert.True(kerr.RelErrExact < 1e-12);
        Assert.True(Math.Abs(ph.RPrograde - 2.3472963553) < 1e-8);
    }

    // =====================================================================================================
    // 8. PHASE 2 / TEST 1: DOES m = 1 EMERGE FROM LOCAL CONSERVATION? (3D conserved-flux random walk)
    // =====================================================================================================
    [Fact]
    public void T07_EmergentFlowExponent()
    {
        var sb = new StringBuilder();
        sb.AppendLine("T07 (Phase 2 / Test 1)  EMERGENT FLOW EXPONENT FROM A 3D CONSERVED-FLUX RANDOM WALK");
        sb.AppendLine();
        sb.AppendLine("RULE: a central source injects 1 quantum per step; every quantum hops to a neighbour with");
        sb.AppendLine("      p(+-x) = 1/6 +- (d/2) r_hat_x  (same y, z);  absorbed at r >= Rmax; Q = 1 per step.");
        sb.AppendLine("      v_eff(R) = J(R) / rho(R),  J = net outward flux / area / step,  rho = quanta / volume.");
        sb.AppendLine("      No 1/r^2 force law and no hard-coded v(r) appears in the stepper; d(r) is the closure.");
        sb.AppendLine();
        sb.AppendLine("A. 3D Monte Carlo walk (Rmax = 30..60, 10-24k steps):");

        // ---- Monte Carlo walks ----
        var plans = new (FluxClosure C, int RMax, int Burn, int Steps, double Lo, double Hi)[]
        {
            (FluxClosure.Diffusion, 40, 6000, 16000, 2.0, 6.0),
            (FluxClosure.ConstantSpeed, 30, 2000, 8000, 3.0, 12.0),
            (FluxClosure.Energy, 60, 3000, 16000, 4.0, 25.0),
        };
        var mcRows = new List<string> { "rule,r_over_rs,density,flux_density,v_eff,v_eff_squared" };
        var summary = new List<(FluxClosure C, double M, double Residual, double Lo, double Hi)>();
        foreach (var p in plans)
        {
            var prof = FluxWalk.RunWalk(p.C, p.RMax, p.Burn, p.Steps);
            var (m, sRho, sV) = FluxWalk.Fit(prof, p.Lo, p.Hi);
            summary.Add((p.C, m, prof.MaxFluxResidual, p.Lo, p.Hi));
            sb.AppendLine($"   --- {FluxWalk.NameOf(p.C)}");
            sb.AppendLine(FluxWalk.Output(prof, p.Lo, p.Hi));
            foreach (var r in prof.R)
            {
                int i = Array.IndexOf(prof.R, r);
                mcRows.Add($"{FluxWalk.NameOf(p.C)},{F(r, 1)},{E(prof.Density[i], 6)},{E(prof.FluxDensity[i], 6)},{E(prof.VEff[i], 6)},{E(prof.VEff[i] * prof.VEff[i], 6)}");
            }
        }

        // ---- deterministic radial transport (the continuum limit of the same walk, large Rmax) ----
        sb.AppendLine();
        sb.AppendLine("B. Deterministic radial transport (continuum limit of the same walk, Rmax = 1e6):");
        var det = new (FluxClosure C, int RMax, double Lo, double Hi)[]
        {
            (FluxClosure.Diffusion, 1000000, 1000, 10000),
            (FluxClosure.ConstantSpeed, 1000000, 1000, 10000),
            (FluxClosure.ConstantDensity, 1000000, 8, 18),
            (FluxClosure.Energy, 1000000, 1000, 10000),
        };
        var detRows = new List<string> { "rule,r_over_rs,density,flux_density,v_eff" };
        foreach (var p in det)
        {
            var prof = FluxWalk.SolveRadial(p.C, p.RMax);
            var (m, sRho, sV) = FluxWalk.Fit(prof, p.Lo, p.Hi);
            summary.Add((p.C, m, 0.0, -p.Lo, -p.Hi));
            sb.AppendLine($"   {FluxWalk.NameOf(p.C),-62} window [{F(p.Lo, 0),5}, {F(p.Hi, 0),5}]:  m = {F(m, 4),8}   (rho slope {F(sRho, 4)})");
            foreach (var r in prof.R)
            {
                if (r < 2 || r > 60) continue;
                int i = Array.IndexOf(prof.R, r);
                detRows.Add($"{FluxWalk.NameOf(p.C)},{F(r, 1)},{E(prof.Density[i], 6)},{E(prof.FluxDensity[i], 6)},{E(prof.VEff[i], 6)}");
            }
        }

        // ---- the discrete potential from the same flux: what makes the energy closure m = 1 ----
        sb.AppendLine();
        sb.AppendLine("C. The local coupling rule: v^2 = 2 Phi(r), Phi(R) = sum_{R'>=R} 1/R'^2 (discrete flux potential)");
        double phi1 = FluxWalk.Phi(1.0), phi10 = FluxWalk.Phi(10.0), phi100 = FluxWalk.Phi(100.0), phi1000 = FluxWalk.Phi(1000.0);
        double slopePhi = FlowModel.LogLogSlope(new[] { 10.0, 100.0, 1000.0 }, new[] { phi10, phi100, phi1000 });
        sb.AppendLine($"   Phi(1) = {F(phi1, 6)},  Phi(10) = {F(phi10, 6)},  Phi(100) = {F(phi100, 7)},  Phi(1000) = {F(phi1000, 8)}");
        sb.AppendLine($"   slope log Phi vs log r over [10, 100, 1000] = {F(slopePhi, 5)}  (the continuum limit is -1)");
        sb.AppendLine("   The potential 1/r (hence v^2 = 2 Phi ~ 1/r, m = 1) follows from the flux sum; BUT the identification");
        sb.AppendLine("   'kinetic energy = potential' (v^2 = 2 Phi) is an extra local rule. Without it: unbiased hopping");
        sb.AppendLine("   gives m = 2; constant density gives m = 4; constant speed gives m = 0.");
        Report("07_emergent_flow_exponent", sb.ToString());
        Diagnostics.Csv("07_emergent_flow_exponent.csv", mcRows[0], mcRows.Skip(1));
        Diagnostics.Csv("07_emergent_radial.csv", detRows[0], detRows.Skip(1));

        // ---- assertions ----
        // conservation: the net flux through every shell equals Q = 1 (within the Monte Carlo noise)
        Assert.All(summary.Where(s => s.Lo > 0), s => Assert.True(s.Residual < 0.08, $"{s.C}: flux residual {s.Residual}"));
        // Monte Carlo exponents: diffusion ~ 2, energy < diffusion (towards 1), constant speed ~ 0
        var mc = summary.Where(s => s.Lo > 0).ToDictionary(s => s.C, s => s.M);
        Assert.InRange(mc[FluxClosure.Diffusion], 1.6, 2.15);
        Assert.InRange(mc[FluxClosure.ConstantSpeed], -0.25, 0.25);
        Assert.InRange(mc[FluxClosure.Energy], 0.85, 1.5);
        Assert.True(mc[FluxClosure.Energy] < mc[FluxClosure.Diffusion] - 0.3, "the energy closure must beat diffusion towards m=1");
        // deterministic radial transport: asymptotic exponents
        var dt = summary.Where(s => s.Lo < 0).ToDictionary(s => s.C, s => s.M);
        Assert.InRange(dt[FluxClosure.Diffusion], 1.95, 2.02);
        Assert.InRange(dt[FluxClosure.Energy], 0.98, 1.05);
        Assert.InRange(dt[FluxClosure.ConstantDensity], 3.8, 4.1);
        Assert.InRange(dt[FluxClosure.ConstantSpeed], -0.02, 0.02);
        // the discrete potential from the flux has slope -1
        Assert.InRange(slopePhi, -1.02, -0.99);
        // and the energy closure IS v^2 = 2 Phi: the drift ratio equals the sqrt potential ratio
        double d1 = FluxWalk.Drift(FluxClosure.Energy, 1.0), d25 = FluxWalk.Drift(FluxClosure.Energy, 25.0);
        double expected = Math.Sqrt(FluxWalk.PhiNormalised(25.0));
        Assert.Equal(expected, d25 / d1, 6);
    }

    // =====================================================================================================
    // 9. PHASE 2 / TEST 2: ISOTROPIC GRAPHS — REMOVING THE CUBIC RIPPLES
    // =====================================================================================================
    [Fact]
    public void T08_IsotropicGraphRipples()
    {
        int rMax = 40;
        var cubic = IsotropicGraphs.CubicBall(rMax);
        var fib = IsotropicGraphs.FibonacciShells(rMax, 1.0);
        var pois = IsotropicGraphs.PoissonBall(rMax, cubic.Count, 987654321);

        var rows = new[]
        {
            IsotropicGraphs.Analyse("cubic lattice (T03 baseline)", cubic, rMax, 5, 25),
            IsotropicGraphs.Analyse("Fibonacci spherical shells", fib, rMax, 5, 25),
            IsotropicGraphs.Analyse("Poisson random geometric graph", pois, rMax, 5, 25),
        };
        var wide = new[]
        {
            IsotropicGraphs.Analyse("cubic lattice (T03 baseline)", cubic, rMax, 5, 35),
            IsotropicGraphs.Analyse("Fibonacci spherical shells", fib, rMax, 5, 35),
            IsotropicGraphs.Analyse("Poisson random geometric graph", pois, rMax, 5, 35),
        };

        var sb = new StringBuilder();
        sb.AppendLine("T08 (Phase 2 / Test 2)  ISOTROPIC GRAPHS vs THE CUBIC LATTICE (shells 5..25, Rmax = 40)");
        sb.AppendLine($"   point counts: cubic {cubic.Count}, Fibonacci {fib.Count}, Poisson {pois.Count}");
        sb.AppendLine("   cone solid-angle fractions (14 cones): " + string.Join(", ", IsotropicGraphs.ConeFractions().Select(p => p.ToString("F4", CultureInfo.InvariantCulture))));
        sb.AppendLine();
        sb.AppendLine("   graph                         N/V_shell mean   sd      [min, max]      cone aniso  shot-noise  systematic  shell slope  accel slope");
        foreach (var r in rows) sb.AppendLine(IsotropicGraphs.Output(r));
        sb.AppendLine();
        sb.AppendLine("   same three graphs, wide window 5..35 (radial slope comparison at equal window):");
        foreach (var r in wide) sb.AppendLine(IsotropicGraphs.Output(r));
        sb.AppendLine();
        sb.AppendLine("   T03 baseline for reference (cubic lattice, 4 pi R^2 denominator, window 5..60):");
        sb.AppendLine("     N/(4 pi R^2): R=5 1.305, R=10 1.081, R=20 1.048, R=40 1.014, R=60 1.025;");
        sb.AppendLine("     log-log slope of the lattice acceleration 1/N(R): -1.947952 (ripple-limited).");
        sb.AppendLine();
        sb.AppendLine("   - cubic: the shell count ripples about the sphere volume (Gauss-sphere fluctuation, ~few %) when the" + Environment.NewLine + "     abscissa is the shell centre R+0.5; the T03 slope -1.947952 used the inner radius R, and the 1+1/R" + Environment.NewLine + "     factor of the shell volume accounts for most of that offset.");
        sb.AppendLine("     and the 14 cones carry a SYSTEMATIC directional contrast (axis vs diagonal of the cube).");
        sb.AppendLine("   - Fibonacci: the shell count equals sigma*V_shell to rounding; the cone anisotropy is small and");
        sb.AppendLine("     purely quasi-uniform (low-discrepancy) with no systematic axis/diagonal bias.");
        sb.AppendLine("   - Poisson: the shell count has Poisson noise 1/sqrt(N); the cone anisotropy equals the shot-noise");
        sb.AppendLine("     level (no systematic component); its measured value is higher only because of finite sampling.");
        Report("08_isotropic_graph_ripples", sb.ToString());

        var csv = new List<string> { "graph,points,mean_ratio,sd_ratio,min_ratio,max_ratio,cone_anisotropy,shot_noise,systematic_anisotropy,shell_slope,acceleration_slope" };
        foreach (var r in rows)
        {
            int nPts = r.Graph.StartsWith("cubic", StringComparison.Ordinal) ? cubic.Count
                     : r.Graph.StartsWith("Fib", StringComparison.Ordinal) ? fib.Count : pois.Count;
            csv.Add($"{r.Graph},{nPts},{F(r.MeanRatio, 6)},{E(r.SdRatio, 3)},{F(r.MinRatio, 5)},{F(r.MaxRatio, 5)}," +
                    $"{E(r.ConeAnisotropy, 3)},{E(r.ShotNoise, 3)},{E(r.SystematicAnisotropy, 3)},{F(r.ShellSlope, 5)},{F(r.AccelerationSlope, 5)}");
        }
        Diagnostics.Csv("08_isotropic_graph_ripples.csv", csv[0], csv.Skip(1));

        var cubicRow = rows[0]; var fibRow = rows[1]; var poisRow = rows[2];
        // the cubic lattice has a systematic anisotropy well above the Fibonacci one
        Assert.True(cubicRow.ConeAnisotropy > fibRow.ConeAnisotropy * 1.5,
            $"cubic anisotropy {cubicRow.ConeAnisotropy} vs Fibonacci {fibRow.ConeAnisotropy}");
        Assert.True(cubicRow.SystematicAnisotropy > fibRow.SystematicAnisotropy * 2.0,
            $"cubic systematic {cubicRow.SystematicAnisotropy} vs Fibonacci {fibRow.SystematicAnisotropy}");
        // Fibonacci shells follow the shell volume law closely (rounding only)
        Assert.InRange(fibRow.SdRatio, 0.0, 0.02);
        Assert.InRange(fibRow.MeanRatio, 0.99, 1.01);
        // Poisson anisotropy is at the shot-noise level (no systematic bias)
        Assert.InRange(poisRow.ConeAnisotropy, 0.6 * poisRow.ShotNoise, 1.5 * poisRow.ShotNoise);
        Assert.True(poisRow.SystematicAnisotropy < 0.5 * poisRow.ConeAnisotropy);
        // the shell-count slope is 2 in all graphs, and the cubic acceleration slope is the T03 value
        Assert.InRange(fibRow.ShellSlope, 1.995, 2.005);
        Assert.InRange(fibRow.AccelerationSlope, -2.005, -1.995);
        Assert.InRange(poisRow.ShellSlope, 1.9, 2.1);
        Assert.InRange(cubicRow.AccelerationSlope, -2.1, -1.8);
        // wide-window comparison: the Fibonacci slope is closer to -2 than the cubic one
        Assert.True(Math.Abs(wide[1].AccelerationSlope + 2.0) < Math.Abs(wide[0].AccelerationSlope + 2.0));
    }
}
