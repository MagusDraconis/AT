using System.Globalization;
using System.Text;
using Gflux.Core.Benchmarks;
using Gflux.Core.Continuum;
using Gflux.Core.Experiments;

var inv = CultureInfo.InvariantCulture;
string F(double v, int d = 6) => v.ToString("F" + d, inv);
string E(double v, int d = 3) => v.ToString("E" + d, inv);

// ---------------------------------------------------------------------------------------------------
// locate Diagnostics/ next to the Gflux solution
// ---------------------------------------------------------------------------------------------------
string FindDiagnostics()
{
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir is not null)
    {
        string gflux = Path.Combine(dir.FullName, "Gflux");
        if (File.Exists(Path.Combine(gflux, "Gflux.slnx")))
        {
            string diag = Path.Combine(gflux, "Diagnostics");
            Directory.CreateDirectory(diag);
            return diag;
        }
        dir = dir.Parent;
    }
    string fallback = Path.Combine(AppContext.BaseDirectory, "Diagnostics");
    Directory.CreateDirectory(fallback);
    return fallback;
}

string diag = FindDiagnostics();
string WriteCsv(string name, string header, IEnumerable<string> rows)
{
    string path = Path.Combine(diag, name);
    var sb = new StringBuilder();
    sb.AppendLine(header);
    foreach (var r in rows) sb.AppendLine(r);
    File.WriteAllText(path, sb.ToString());
    return path;
}

Console.WriteLine("Gflux.Sim  —  experiments and CSV diagnostics");
Console.WriteLine("Diagnostics directory: " + diag);
Console.WriteLine();

// =====================================================================================================
// 1. GP one-way speeds and round trip
// =====================================================================================================
double[] radii = { 1.01, 1.1, 1.25, 1.5, 2.0, 3.0, 5.0, 10.0, 50.0, 100.0, 500.0, 1000.0 };
var oneWay = radii.Select(r => PainleveGullstrand.Speeds(r)).ToArray();
WriteCsv("benchmarks_gp_oneway.csv",
    "r_over_rs,v_flow,c_inward_coord,c_outward_coord,c_inward_local,c_outward_local,roundtrip_speed,abs_residual",
    oneWay.Select(x => $"{F(x.R, 4)},{F(x.VFlow, 8)},{F(x.CoordInward, 8)},{F(x.CoordOutward, 8)},{F(x.LocalInward, 8)},{F(x.LocalOutward, 8)},{F(x.RoundTripProperSpeed, 12)},{E(x.Residual, 3)}"));
Console.WriteLine($"[GP_OneWayRoundTrip] {oneWay.Length} radii; max |round-trip - c| = {E(oneWay.Max(x => x.Residual))}");

// =====================================================================================================
// 2. Schwarzschild deflection
// =====================================================================================================
double[] defBs = { 2.6, 2.7, 2.8, 3.0, 4.0, 5.0, 10.0, 20.0, 50.0, 100.0, 200.0, 1000.0 };
var defRows = defBs.Select(b => Deflection.Deflect(b)).ToArray();
WriteCsv("benchmarks_deflection.csv",
    "b_over_rs,alpha_numeric,alpha_weak_field,alpha_soldner,ratio_to_soldner,r_min,windings",
    defRows.Select(r => $"{F(r.B, 4)},{F(r.Alpha, 10)},{F(OpticalMetric.GRWeakFieldDeflection(r.B), 10)},{F(OpticalMetric.SoldnerDeflection(r.B), 10)},{F(r.Alpha / OpticalMetric.SoldnerDeflection(r.B), 6)},{F(r.RMin, 8)},{F(r.Windings, 5)}"));
var far = defRows.Single(r => Math.Abs(r.B - 1000.0) < 1e-9);
Console.WriteLine($"[GR_LightDeflectionFactor2] b=1000: alpha*b = {F(far.Alpha * 1000.0, 6)} (GR 2), alpha/Soldner = {F(far.Alpha / OpticalMetric.SoldnerDeflection(1000.0), 6)}");
Console.WriteLine($"   2nd-order: (alpha - 2/b) b^2 = {F((far.Alpha - 2.0 / 1000.0) * 1e6, 6)} vs 15 pi/16 = {F(15.0 * Math.PI / 16.0, 6)}");

// =====================================================================================================
// 3. photon sphere and retro-lensing
// =====================================================================================================
double bc = Deflection.CriticalB;
double bPi = Deflection.RetroLensingB();
WriteCsv("benchmarks_photon_sphere.csv", "quantity,value",
    new[]
    {
        $"b_critical,{F(bc, 9)}",
        $"r_photon_sphere,{F(Deflection.TurningRadius(bc), 9)}",
        $"r_photon_sphere_exact,{F(Deflection.PhotonSphereRadius, 9)}",
        $"b_retro_lensing,{F(bPi, 6)}",
        $"alpha_at_b_pi,{F(Deflection.Deflect(bPi).Alpha, 6)}",
        $"r_min_retro_lensing,{F(Deflection.TurningRadius(bPi), 6)}",
        $"captured_at_bc_minus_0p01,{(Deflection.Deflect(bc - 0.01).Captured ? "yes" : "no")}",
    });
Console.WriteLine($"[GR_PhotonSphereAndRetroLensing] b_c = {F(bc, 6)}, r_ph = {F(Deflection.TurningRadius(bc), 6)}, b_pi = {F(bPi, 6)}, r_min(b_pi) = {F(Deflection.TurningRadius(bPi), 6)}");

// =====================================================================================================
// 4. Kerr Sagnac and photon orbits
// =====================================================================================================
var kerrRows = new[] { 0.0, 0.3, 0.5, 0.9 }.SelectMany(chi => new[] { 6.0, 20.0 }.Select(r => Kerr.EquatorialLoop(r, chi))).ToArray();
WriteCsv("benchmarks_kerr_sagnac.csv",
    "r_over_M,a_over_M,t_prograde,t_retrograde,delta_t,weak_field,exact_formula,rel_err",
    kerrRows.Select(x => $"{F(x.R, 1)},{F(x.A, 2)},{F(x.TPrograde, 8)},{F(x.TRetrograde, 8)},{F(x.DeltaT, 8)},{F(x.WeakField, 8)},{F(x.ExactFormula, 8)},{E(x.RelErrExact, 3)}"));
var kerrPhot = new[] { 0.0, 0.3, 0.5, 0.9, 0.99 }.Select(chi => Kerr.PhotonOrbits(chi)).ToArray();
WriteCsv("benchmarks_kerr_photon_orbits.csv",
    "chi,a_over_M,r_ph_prograde,r_ph_retrograde,b_c_prograde,b_c_retrograde",
    kerrPhot.Select(p => $"{F(p.Chi, 2)},{F(p.A, 2)},{F(p.RPrograde, 8)},{F(p.RRetrograde, 8)},{F(p.BPrograde, 8)},{F(p.BRetrograde, 8)}"));
Console.WriteLine($"[Kerr_SagnacDelay] r=20M a=0.5M: Delta t = {F(Kerr.EquatorialLoop(20.0, 0.5).DeltaT, 8)}, exact formula = {F(Kerr.EquatorialLoop(20.0, 0.5).ExactFormula, 8)}");

// =====================================================================================================
// 5. flow exponent sensitivity
// =====================================================================================================
var sweep = FlowExponent.Sweep();
WriteCsv("benchmarks_flow_exponent.csv", "m,coefficient_c_m,scaling",
    sweep.Select(x => $"{F(x.M, 2)},{F(x.Coefficient, 9)},b^-{F(x.M, 2)}"));
Console.WriteLine("[FlowExponent_Sensitivity] c(m): " + string.Join(", ", sweep.Select(x => $"m={F(x.M, 1)} -> {F(x.Coefficient, 6)}")));

// =====================================================================================================
// 6. G01: discrete graph Laplacian Poisson closure on the Fibonacci-shell graph
// =====================================================================================================
var g01 = G01_DiscreteLaplacianClosure.Run();
var g = g01.Graph; var sol = g01.Solution;

WriteCsv("G01_potential.csv",
    "r_over_rs,phi_solved,phi_exact_0p5_over_r,v2_solved,v2_exact_1_over_r,rel_dev_phi_times_r",
    Enumerable.Range(0, g.Shells + 1).Where(k => g.R[k] <= 310.0).Select(k =>
    {
        double r = g.R[k];
        return $"{F(r, 7)},{E(sol.Phi[k], 8)},{E(0.5 / r, 8)},{E(sol.V2[k], 8)},{E(1.0 / r, 8)},{E(Math.Abs(sol.Phi[k] * r - 0.5) / 0.5, 3)}";
    }));

WriteCsv("G01_deflection.csv",
    "b_over_rs,alpha_solved,alpha_exact_gr,rel_err,alpha_times_b,alpha_gr_weak_field",
    g01.DeflectionRows.Select(row => $"{F(row.B, 2)},{F(row.AlphaSolved, 10)},{F(row.AlphaGr, 10)},{E(row.RelativeError, 3)},{F(row.AlphaTimesB, 8)},{F(row.GrWeakField, 10)}"));

WriteCsv("G01_summary.csv", "quantity,value,reference,rel_err",
    new[]
    {
        $"max_rel_dev_phi_times_r_1p2_300,{E(g01.MaxRelDeviationPhiTimesR, 3)},0,{E(g01.MaxRelDeviationPhiTimesR, 3)}",
        $"potential_slope_10_300,{F(g01.PotentialSlope, 8)},-1,{E(Math.Abs(g01.PotentialSlope + 1.0), 3)}",
        $"m_exponent_v2,{F(g01.MExponent, 8)},1,{E(Math.Abs(g01.MExponent - 1.0), 3)}",
        $"photon_sphere_radius,{F(g01.PhotonSphereRadius, 8)},{F(g01.PhotonSphereGr, 8)},{E(Math.Abs(g01.PhotonSphereRadius - g01.PhotonSphereGr) / g01.PhotonSphereGr, 3)}",
        $"critical_impact_parameter,{F(g01.CriticalB, 8)},{F(g01.CriticalBGr, 8)},{E(Math.Abs(g01.CriticalB - g01.CriticalBGr) / g01.CriticalBGr, 3)}",
        $"leading_deflection_coefficient_b100,{F(g01.LeadingDeflectionCoefficient, 8)},2,{E(Math.Abs(g01.LeadingDeflectionCoefficient - 2.0) / 2.0, 3)}",
        $"graph_potential_rel_err_r10,{E(g01.GraphRelErrorAt10, 3)},0,{E(g01.GraphRelErrorAt10, 3)}",
        $"hardcoded_sum_rel_err_r10,{E(g01.HardCodedSumRelErrorAt10, 3)},0,{E(g01.HardCodedSumRelErrorAt10, 3)}",
        $"graph_potential_rel_err_r100,{E(g01.GraphRelErrorAt100, 3)},0,{E(g01.GraphRelErrorAt100, 3)}",
        $"hardcoded_sum_rel_err_r100,{E(g01.HardCodedSumRelErrorAt100, 3)},0,{E(g01.HardCodedSumRelErrorAt100, 3)}",
        $"cg_iterations,{sol.Iterations},0,{E(sol.Residual, 3)}",
    });

// =====================================================================================================
// summary on the console
// =====================================================================================================
Console.WriteLine();
Console.WriteLine("G01_DiscreteLaplacianClosure (Fibonacci-shell graph, discrete graph Laplacian Poisson solve)");
Console.WriteLine($"   graph: {g.Shells} shells, ds = {F(g.Ds, 3)}, r0 = {F(g.R0, 2)}, r_max = {E(g.R[g.Shells])}");
Console.WriteLine($"   CG: {sol.Iterations} iterations, relative residual {E(sol.Residual)}");
Console.WriteLine($"   max |Phi*r - 0.5|/0.5 over [1.2, 300] : {E(g01.MaxRelDeviationPhiTimesR)}");
Console.WriteLine($"   Phi log-log slope over [10, 300]     : {F(g01.PotentialSlope, 6)}  (expect -1)");
Console.WriteLine($"   m exponent of v^2 = 2 Phi            : {F(g01.MExponent, 6)}  (expect 1)");
Console.WriteLine($"   photon sphere r_ph                   : {F(g01.PhotonSphereRadius, 6)}  (GR 1.5, rel.err {E(Math.Abs(g01.PhotonSphereRadius - 1.5) / 1.5)})");
Console.WriteLine($"   critical impact parameter b_c        : {F(g01.CriticalB, 6)}  (GR {F(g01.CriticalBGr, 6)}, rel.err {E(Math.Abs(g01.CriticalB - g01.CriticalBGr) / g01.CriticalBGr)})");
Console.WriteLine($"   leading deflection coefficient b=100 : {F(g01.LeadingDeflectionCoefficient, 6)}  (GR 2)");
foreach (var row in g01.DeflectionRows)
    Console.WriteLine($"   deflection b={F(row.B, 0),4}: alpha_solved = {F(row.AlphaSolved, 8)}  alpha_GR = {F(row.AlphaGr, 8)}  rel.err = {E(row.RelativeError)}");
Console.WriteLine($"   potential error r=10 : graph {E(g01.GraphRelErrorAt10)} vs old sum {E(g01.HardCodedSumRelErrorAt10)}");
Console.WriteLine($"   potential error r=100: graph {E(g01.GraphRelErrorAt100)} vs old sum {E(g01.HardCodedSumRelErrorAt100)}");
// =====================================================================================================
// 7. G02: two-body saddle and non-linear self-gravity
// =====================================================================================================
var g02 = Gflux.Core.Experiments.G02_TwoBodyAndSelfGravity.Run();

WriteCsv("g02_two_body.csv",
    "case,m1,m2,d,ratio,saddle_measured,saddle_analytic,saddle_rel_err,phi_measured,phi_analytic,phi_rel_err,grad_at_analytic_saddle,cg_iterations,cg_residual",
    new[] { g02.EarthMoon, g02.EqualMass }.Select(x =>
        $"{x.Case},{F(x.M1, 8)},{F(x.M2, 8)},{F(x.D, 3)},{F(x.Ratio, 3)},{F(x.SaddleMeasured, 8)},{F(x.SaddleAnalytic, 8)},{E(x.SaddleRelError, 3)},{F(x.PotentialMeasured, 10)},{F(x.PotentialAnalytic, 10)},{E(x.PotentialRelError, 3)},{E(x.GradientAtAnalyticSaddle, 3)},{x.Iterations},{E(x.Residual, 3)}"));

WriteCsv("g02_nonlinear_shift.csv",
    "kind,lambda,h,domain_radius,converged,iterations,residual,field_mass,mass_amplification,saddle_linear,saddle_nonlinear,saddle_shift,potential_linear,potential_nonlinear,potential_rel_shift,slope_linear,slope_nonlinear",
    g02.TwoBodyNonlinear.Select(x =>
        $"two_body,{F(x.Lambda, 3)},{F(x.H, 3)},{F(40.0, 1)},{x.Converged},{x.Iterations},{E(x.Residual, 3)},{E(x.FieldMass, 4)},{F(x.MassAmplification, 6)},{F(x.SaddleLinear, 6)},{F(x.SaddleNonlinear, 6)},{F(x.SaddleShift, 6)},{F(x.PotentialLinear, 8)},{F(x.PotentialNonlinear, 8)},{F(x.PotentialRelShift, 6)},nan,nan")
        .Concat(g02.SelfGravity.Select(x =>
            $"single,{F(x.Lambda, 3)},{F(x.H, 3)},{F(x.DomainRadius, 1)},{x.Converged},{x.Iterations},{E(x.Residual, 3)},{E(x.FieldMass, 4)},{F(x.MassAmplification, 6)},nan,nan,nan,{F(x.PotentialLinear, 8)},{F(x.PotentialNonlinear, 8)},{F(x.PotentialRelShift, 6)},{F(x.SlopeLinear, 6)},{F(x.SlopeNonlinear, 6)}")));

Console.WriteLine();
Console.WriteLine("G02_TwoBodyAndSelfGravity (axisymmetric finite-volume mesh, WeightedGraph Laplacian)");
foreach (var row in new[] { g02.EarthMoon, g02.EqualMass })
    Console.WriteLine($"   {row.Case,-18} z* = {F(row.SaddleMeasured, 5)} (analytic {F(row.SaddleAnalytic, 5)}, rel.err {E(row.SaddleRelError)})  Phi(z*) = {F(row.PotentialMeasured, 8)} (analytic {F(row.PotentialAnalytic, 8)})");
Console.WriteLine($"   linear superposition residual = {E(g02.SuperpositionResidual)}");
foreach (var row in g02.TwoBodyNonlinear)
    Console.WriteLine($"   non-linear lambda = {F(row.Lambda, 2)} (h = {F(row.H, 1)}): converged = {row.Converged} in {row.Iterations} iters (res {E(row.Residual)}), M_eff/M = {F(row.MassAmplification, 4)}, z* {F(row.SaddleLinear, 4)} -> {F(row.SaddleNonlinear, 4)} (shift {F(row.SaddleShift, 4)}), Phi {F(row.PotentialLinear, 6)} -> {F(row.PotentialNonlinear, 6)} ({F(row.PotentialRelShift * 100.0, 2)} %)");
foreach (var row in g02.SelfGravity)
    Console.WriteLine($"   single source {row.Case,-4} h = {F(row.H, 2)} lambda = {F(row.Lambda, 3)}: converged = {row.Converged,-5} iters = {row.Iterations,3}  M_eff/M = {F(row.MassAmplification, 4)}  slope {F(row.SlopeLinear, 5)} -> {F(row.SlopeNonlinear, 5)}");

// =====================================================================================================
// 8. G03: kinetic-energy closure integrated from the local gradient
// =====================================================================================================
var g03 = Gflux.Core.Experiments.G03_KineticEnergyClosure.Run();

WriteCsv("g03_kinetic_closure.csv", "r_over_rs,phi,two_phi,v2_dynamic_W,ratio_W_over_2phi",
    Enumerable.Range(0, g03.Graph.Shells + 1).Where(k => g03.R[k] >= 1.0 && g03.R[k] <= 310.0)
        .Select(k =>
        {
            double ratio = g03.TwoPhi[k] > 1e-12 ? g03.W[k] / g03.TwoPhi[k] : double.NaN;
            return $"{F(g03.R[k], 7)},{E(g03.Phi[k], 8)},{E(g03.TwoPhi[k], 8)},{E(g03.W[k], 8)},{F(ratio, 12)}";
        }));

WriteCsv("g03_summary.csv", "quantity,value,reference,rel_err",
    new[]
    {
        $"max_ratio_deviation_W_over_2phi,{E(g03.MaxRatioDeviation, 3)},0,{E(g03.MaxRatioDeviation, 3)}",
        $"ratio_at_r10,{F(g03.RatioAt10, 12)},1,{E(Math.Abs(g03.RatioAt10 - 1.0), 3)}",
        $"ratio_at_r100,{F(g03.RatioAt100, 12)},1,{E(Math.Abs(g03.RatioAt100 - 1.0), 3)}",
        $"m_exponent_dynamic,{F(g03.MExponentDynamic, 8)},1,{E(Math.Abs(g03.MExponentDynamic - 1.0), 3)}",
        $"m_exponent_potential,{F(g03.MExponentPotential, 8)},1,{E(Math.Abs(g03.MExponentPotential - 1.0), 3)}",
        $"photon_sphere,{F(g03.PhotonSphere, 8)},{F(g03.GrPhotonSphere, 8)},{E(Math.Abs(g03.PhotonSphere - g03.GrPhotonSphere) / g03.GrPhotonSphere, 3)}",
        $"critical_impact_parameter,{F(g03.CriticalB, 8)},{F(g03.GrCriticalB, 8)},{E(Math.Abs(g03.CriticalB - g03.GrCriticalB) / g03.GrCriticalB, 3)}",
        $"deflection_b100,{F(g03.DeflectionAt100, 10)},{F(g03.DeflectionGrAt100, 10)},{E(g03.DeflectionRelError, 3)}",
        $"leading_deflection_coefficient,{F(g03.LeadingCoefficient, 8)},2,{E(Math.Abs(g03.LeadingCoefficient - 2.0) / 2.0, 3)}",
    });

WriteCsv("g03_boundary.csv",
    "v_inf_squared,has_horizon,horizon_radius,photon_sphere,critical_b,deflection_b100,background_sweep,deflection_relative,bc_over_gr",
    g03.Boundary.Select(x =>
        $"{F(x.VInfSquared, 4)},{x.HasHorizon},{(x.HasHorizon ? F(x.HorizonRadius, 8) : "nan")},{F(x.PhotonSphere, 8)},{F(x.CriticalB, 8)},{F(x.DeflectionAt100, 10)},{F(x.BackgroundSweep, 10)},{F(x.DeflectionRelative, 10)},{F(x.CriticalB / g03.GrCriticalB, 6)}"));

Console.WriteLine();
Console.WriteLine("G03_KineticEnergyClosure (W = v^2 integrated from dW/dr = 2 dPhi/dr, W(r_max) = 0; no sqrt(2 Phi))");
Console.WriteLine($"   max |W/(2 Phi) - 1| over [1.5, 300] : {E(g03.MaxRatioDeviation)}   ratio(10) = {F(g03.RatioAt10, 12)}   ratio(100) = {F(g03.RatioAt100, 12)}");
Console.WriteLine($"   m exponent: dynamic {F(g03.MExponentDynamic, 6)}  (potential {F(g03.MExponentPotential, 6)})");
Console.WriteLine($"   photon sphere {F(g03.PhotonSphere, 6)} (GR 1.5)   b_c {F(g03.CriticalB, 6)} (GR {F(g03.GrCriticalB, 6)})");
Console.WriteLine($"   deflection b=100: {F(g03.DeflectionAt100, 8)} vs GR {F(g03.DeflectionGrAt100, 8)} (rel.err {E(g03.DeflectionRelError)})  leading coeff {F(g03.LeadingCoefficient, 6)}");
foreach (var row in g03.Boundary)
    Console.WriteLine($"   boundary c0 = {F(row.VInfSquared, 3)}: horizon {(row.HasHorizon ? F(row.HorizonRadius, 6) : "none")}, r_ph {F(row.PhotonSphere, 6)}, b_c {F(row.CriticalB, 6)}, deflection(100) {F(row.DeflectionAt100, 8)}, relative-to-background {F(row.DeflectionRelative, 8)}");

// =====================================================================================================
// 9. G04: acoustic river metric, Shapiro delay and the regularized core
// =====================================================================================================
var g04 = Gflux.Core.Experiments.G04_RiverMetricAndCutoff.Run();

WriteCsv("g04_acoustic_metric.csv",
    "r_over_rs,v_flow,g_tt,g_tr,g_rr,g_phiphi,dtau_dt,coord_inward,coord_outward,local_inward,local_outward,roundtrip_local,roundtrip_residual,metric_null_outward,metric_null_inward,null_residual",
    g04.Metric.Select(m =>
        $"{F(m.R, 4)},{F(m.V, 8)},{F(m.Gtt, 10)},{F(m.Gtr, 8)},{F(m.Grr, 4)},{F(m.Gphiphi, 6)},{F(m.DtauDt, 10)},{F(m.CoordInward, 10)},{F(m.CoordOutward, 10)},{F(m.LocalInward, 10)},{F(m.LocalOutward, 10)},{F(m.RoundTripLocal, 12)},{E(m.RoundTripResidual, 3)},{F(m.MetricNullOutward, 10)},{F(m.MetricNullInward, 10)},{E(m.NullResidual, 3)}"));

WriteCsv("g04_shapiro_delay.csv",
    "b_over_rs,r_ref,delay_flow,delay_gr,delay_weak,rel_err_flow_vs_gr,rel_err_weak_vs_gr",
    g04.Shapiro.Select(s =>
        $"{F(s.B, 2)},{F(s.RRef, 1)},{F(s.DelayFlow, 8)},{F(s.DelayGr, 8)},{F(s.DelayWeak, 8)},{E(s.RelErrFlowVsGr, 3)},{E(s.RelErrWeakVsGr, 3)}"));

WriteCsv("g04_regularized_core.csv",
    "kind,core_radius,h,lambda,converged,iterations,residual,source_mass,field_mass,mass_amplification,analytic_hard_core,analytic_uniform_sphere,effective_coefficient,has_horizon,horizon_radius,v2_inner,photon_sphere,critical_b,deflection_2p5,gr_deflection_2p5,deflection_3,gr_deflection_3,deflection_10,gr_deflection_10,deflection_100,gr_deflection_100",
    g04.CoreSelfGravity.Select(x =>
        $"self_gravity,{F(x.CoreRadius, 2)},{F(x.H, 2)},1,{x.Converged},{x.Iterations},{E(x.Residual, 3)},{F(x.SourceMass, 8)},{F(x.FieldMass, 8)},{F(x.MassAmplification, 6)},{F(x.AnalyticHardCore, 6)},{F(x.AnalyticUniformSphere, 6)},{F(x.EffectiveCoefficient, 5)},,,,,,,,,,,,,,")
        .Concat(g04.Coupling.Select(x =>
            $"coupling,{F(x.CoreRadius, 2)},{F(x.H, 2)},{F(x.Lambda, 2)},{x.Converged},{x.Iterations},{E(x.Residual, 3)},,,{F(x.MassAmplification, 6)},,,,{F(2.0 * x.CoreRadius / 0.5, 4)},,,,,,,,,,,"))
        .Concat(g04.CoreStructure.Select(x =>
            $"core_structure,{F(x.CoreRadius, 2)},,,,{0},{0},,,,{F(double.NaN, 2)},{F(double.NaN, 2)},,{x.HasHorizon},{(x.HasHorizon ? F(x.HorizonRadius, 8) : "nan")},{F(x.V2Inner, 6)},{F(x.PhotonSphere, 6)},{F(x.CriticalB, 6)},{F(x.DeflectionAt2p5, 8)},{F(x.GrDeflectionAt2p5, 8)},{F(x.DeflectionAt3, 8)},{F(x.GrDeflectionAt3, 8)},{F(x.DeflectionAt10, 8)},{F(x.GrDeflectionAt10, 8)},{F(x.DeflectionAt100, 8)},{F(x.GrDeflectionAt100, 8)}")));

Console.WriteLine();
Console.WriteLine("G04_RiverMetricAndCutoff — Part A: acoustic metric from the G03 flow (c = 1)");
foreach (var m in g04.Metric)
    Console.WriteLine($"   r = {F(m.R, 3),7}: v = {F(m.V, 6)}  g_tt = {F(m.Gtt, 6)}  g_tr = {F(m.Gtr, 6)}  dtau/dt = {F(m.DtauDt, 7)}  coord {F(m.CoordInward, 6)} / {F(m.CoordOutward, 6)}  local {F(m.LocalInward, 6)} / {F(m.LocalOutward, 6)}  round trip {F(m.RoundTripLocal, 9)} (|rt-c| = {E(m.RoundTripResidual)})");
Console.WriteLine($"   horizon r_h = {F(g04.HorizonRadius, 8)} (|v^2 - 1| = {E(g04.HorizonV2Residual)})");
foreach (var s in g04.Shapiro)
    Console.WriteLine($"   Shapiro b = {F(s.B, 1),5}: flow {F(s.DelayFlow, 8)}  GR {F(s.DelayGr, 8)}  weak {F(s.DelayWeak, 8)}  flow-vs-GR {E(s.RelErrFlowVsGr)}  weak-vs-GR {E(s.RelErrWeakVsGr)}");

Console.WriteLine();
Console.WriteLine("G04_RiverMetricAndCutoff — Part B: regularized core (uniform sphere, M = 0.5, lambda = 1)");
foreach (var x in g04.CoreSelfGravity)
    Console.WriteLine($"   r0 = {F(x.CoreRadius, 2)} h = {F(x.H, 2)}: conv = {x.Converged,-5} it = {x.Iterations,3}  source {F(x.SourceMass, 6)}  M_eff/M = {F(x.MassAmplification, 4)}  1/(1-lM/2r0) = {F(x.AnalyticHardCore, 4)}  1/(1-0.6lM/r0) = {F(x.AnalyticUniformSphere, 4)}  c_eff = {F(x.EffectiveCoefficient, 3)}");
foreach (var x in g04.Coupling)
    Console.WriteLine($"   coupling r0 = {F(x.CoreRadius, 1)} h = {F(x.H, 1)} lambda = {F(x.Lambda, 2),4}: conv = {x.Converged,-5} it = {x.Iterations,3}  M_eff/M = {F(x.MassAmplification, 4)}");
foreach (var x in g04.CoreStructure)
    Console.WriteLine($"   core r0 = {F(x.CoreRadius, 2)}: horizon {(x.HasHorizon ? F(x.HorizonRadius, 6) : "none")}  v^2(0.01) = {F(x.V2Inner, 5)}  r_ph = {F(x.PhotonSphere, 5)}  b_c = {F(x.CriticalB, 6)}  defl 2.5/3/10/100 = {F(x.DeflectionAt2p5, 5)} / {F(x.DeflectionAt3, 6)} / {F(x.DeflectionAt10, 7)} / {F(x.DeflectionAt100, 7)}");

// =====================================================================================================
// 10. G05: horizon echoes (time-domain scalar waves)
// =====================================================================================================
var g05 = Gflux.Core.Experiments.G05_HorizonEchoes.Run();

WriteCsv("g05_echo_summary.csv",
    "case,core_radius,ell,inner_boundary,echo_detected,main_peak_time,main_peak_envelope,pre_echo_deviation,echo_peak_time,echo_delay,analytic_roundtrip,delay_rel_error,echo_amplitude_ratio,tail_envelope_80,gr_tail_envelope_80,steps,energy_drift",
    g05.Rows.Select(x =>
        $"{x.Case},{F(x.CoreRadius, 4)},{x.Ell},\"{x.InnerBoundary}\",{x.EchoDetected},{F(x.MainPeakTime, 4)},{F(x.MainPeakEnvelope, 6)},{E(x.PreEchoDeviation, 3)},{F(x.EchoPeakTime, 4)},{F(x.EchoDelay, 4)},{F(x.AnalyticRoundTrip, 4)},{E(x.DelayRelError, 3)},{F(x.EchoAmplitudeRatio, 5)},{F(x.TailEnvelopeAt80, 6)},{F(x.GrTailEnvelopeAt80, 6)},{x.Steps},{E(x.EnergyDrift, 3)}")
        .Concat(g05.Horizonless.Select(h =>
            $"horizonless_core,{F(2.0, 4)},{h.Ell},Dirichlet,False,{F(h.CoreMainTime, 4)},{F(h.CoreMainAmp, 6)},,{F(h.GrMainTime, 4)},,{F(h.TortoiseToCentre, 4)},,{F(h.AmplitudeRatio, 5)},{F(h.CoreTailAt120, 6)},{F(h.GrTailAt120, 6)},,")));

int sub = g05.Subsample;
WriteCsv("g05_waveforms.csv",
    "t,psi_gr_l2,psi_mirror_1001_l2,psi_mirror_105_l2,psi_mirror_120_l2,psi_mirror_150_l2,psi_asis_1001_l2,psi_horizonless_l2,psi_gr_l0,psi_mirror_1001_l0,psi_horizonless_l0",
    Enumerable.Range(0, (g05.Time.Length + sub - 1) / sub).Select(k =>
    {
        int i = k * sub;
        return $"{F(g05.Time[i], 3)},{F(g05.PsiGrL2[i], 6)},{F(g05.PsiMirror1001[i], 6)},{F(g05.PsiMirror105[i], 6)},{F(g05.PsiMirror120[i], 6)},{F(g05.PsiMirror150[i], 6)},{F(g05.PsiAsIs1001[i], 6)},{F(g05.PsiHorizonlessL2[i], 6)},{F(g05.PsiGrL0[i], 6)},{F(g05.PsiMirror1001L0[i], 6)},{F(g05.PsiHorizonlessL0[i], 6)}";
    }));

Console.WriteLine();
Console.WriteLine("G05_HorizonEchoes (leapfrog scalar wave: ringdown vs echoes)");
Console.WriteLine($"   GR (ell=2) main peak t = {F(g05.MainPeakTimeGrL2, 3)}, envelope = {F(g05.MainPeakAmpGrL2, 4)}");
foreach (var x in g05.Rows)
    Console.WriteLine($"   {x.Case,-17} r0 = {F(x.CoreRadius, 3),5} l={x.Ell} {x.InnerBoundary,-27} echo = {x.EchoDetected,-5}  delay {F(x.EchoDelay, 3),6} vs 2int {F(x.AnalyticRoundTrip, 3),6} (rel {E(x.DelayRelError)})  A_echo/A_main = {F(x.EchoAmplitudeRatio, 4)}  pre-echo |D| = {E(x.PreEchoDeviation)}  env(D)@80 = {F(x.TailEnvelopeAt80, 5)} vs GR {F(x.GrTailEnvelopeAt80, 5)}");
foreach (var h in g05.Horizonless)
    Console.WriteLine($"   horizonless r0 = 2 r_s, l={h.Ell}: GR peak {F(h.GrMainTime, 2)} / {F(h.GrMainAmp, 4)}; core peak {F(h.CoreMainTime, 2)} / {F(h.CoreMainAmp, 4)} (ratio {F(h.AmplitudeRatio, 4)}); tail@120 core {F(h.CoreTailAt120, 5)} vs GR {F(h.GrTailAt120, 5)}");
Console.WriteLine($"   tortoise difference {F(g05.TortoiseDiffMeasured, 3)} vs analytic {F(g05.TortoiseDiffAnalytic, 3)}; log-divergence slope {F(g05.LogSlopeMeasured, 4)} (analytic -2); closed-cavity energy drift {E(g05.StabilityDrift)}");

// =====================================================================================================
// 11. G06: spin and vortex flow (rotating acoustic draining bathtub vs Kerr)
// =====================================================================================================
var g06 = Gflux.Core.Experiments.G06_SpinAndVortexFlow.Run();

WriteCsv("g06_vortex_profiles.csv",
    "profile,chi,r_over_rs,v_r,v_phi,omega_flow,omega_kerr,ratio_omega,vorticity,dtau_dt",
    g06.Profiles.Select(x =>
        $"{x.Profile},{F(x.Chi, 2)},{F(x.R, 4)},{F(x.Vr, 8)},{F(x.Vphi, 8)},{F(x.OmegaFlow, 8)},{F(x.OmegaKerr, 8)},{F(x.RatioOmega, 8)},{E(x.Vorticity, 4)},{F(x.DtauDt, 8)}"));

WriteCsv("g06_ergosphere_sagnac.csv",
    "kind,profile,chi,r_over_rs,horizon,ergosphere,kerr_horizon,kerr_ergosphere_eq,t_pro,t_retro,delta_t,delta_t_kerr,sagnac_rel_err",
    g06.Ergosphere.Select(x =>
            $"ergosphere,{x.Profile},{F(x.Chi, 2)},,,{F(x.HorizonRadius, 6)},{F(x.ErgosphereRadius, 6)},{F(x.KerrHorizon, 6)},{F(x.KerrErgosphereEquatorial, 4)},,,,,")
        .Concat(g06.Sagnac.Select(x =>
            $"sagnac,{x.Profile},{F(x.Chi, 2)},{F(x.R, 4)},,,,,,{F(x.TPrograde, 8)},{F(x.TRetrograde, 8)},{F(x.DeltaT, 8)},{F(x.DeltaTKerr, 8)},{E(x.RelErr, 3)}")));

WriteCsv("g06_kerr_orbits.csv",
    "profile,chi,b_c_prograde,r_ph_prograde,b_c_retrograde,r_ph_retrograde,kerr_b_c_prograde,kerr_r_ph_prograde,kerr_b_c_retrograde,kerr_r_ph_retrograde,rel_bc_pro,rel_rph_pro,rel_bc_retro,rel_rph_retro",
    g06.Photons.Select(x =>
        $"{x.Profile},{F(x.Chi, 2)},{F(x.BcPrograde, 6)},{F(x.RphPrograde, 6)},{F(x.BcRetrograde, 6)},{F(x.RphRetrograde, 6)},{F(x.KerrBcPrograde, 6)},{F(x.KerrRphPrograde, 6)},{F(x.KerrBcRetrograde, 6)},{F(x.KerrRphRetrograde, 6)},{E(Math.Abs(x.BcPrograde - x.KerrBcPrograde) / Math.Abs(x.KerrBcPrograde), 3)},{E(Math.Abs(x.RphPrograde - x.KerrRphPrograde) / x.KerrRphPrograde, 3)},{E(Math.Abs(x.BcRetrograde - x.KerrBcRetrograde) / Math.Abs(x.KerrBcRetrograde), 3)},{E(Math.Abs(x.RphRetrograde - x.KerrRphRetrograde) / x.KerrRphRetrograde, 3)}"));

Console.WriteLine();
Console.WriteLine("G06_SpinAndVortexFlow (equatorial acoustic flow v = -v_r r-hat + v_phi phi-hat, r_s = 2M = 1, M = 0.5, c = 1)");
foreach (var x in g06.Ergosphere)
    Console.WriteLine($"   {x.Profile,-12} chi = {F(x.Chi, 2)}: horizon r_h = {F(x.HorizonRadius, 6)} (Kerr r_+ = {F(x.KerrHorizon, 6)}); ergosphere r_erg = {F(x.ErgosphereRadius, 6)} (Kerr equatorial {F(x.KerrErgosphereEquatorial, 4)})");
foreach (var x in g06.Sagnac)
    Console.WriteLine($"   Sagnac {x.Profile,-12} chi = {F(x.Chi, 2)} r = {F(x.R, 4)} r_s: t_pro = {F(x.TPrograde, 6)}, t_retro = {F(x.TRetrograde, 6)}, Delta t = {F(x.DeltaT, 8)} vs Kerr {F(x.DeltaTKerr, 8)} (rel {E(x.RelErr)})");
foreach (var x in g06.Photons)
    Console.WriteLine($"   photons {x.Profile,-12} chi = {F(x.Chi, 2)}: b_c+ = {F(x.BcPrograde, 5)} (Kerr {F(x.KerrBcPrograde, 5)}), r_ph+ = {F(x.RphPrograde, 5)} (Kerr {F(x.KerrRphPrograde, 5)}), b_c- = {F(x.BcRetrograde, 6)} (Kerr {F(x.KerrBcRetrograde, 6)}), r_ph- = {F(x.RphRetrograde, 5)} (Kerr {F(x.KerrRphRetrograde, 5)})");
Console.WriteLine($"   vorticity: max |omega_z| vortex = {E(g06.VortexVorticityMax)}, Kerr-matched omega_z(r=2) = {E(g06.KerrProfileVorticityAt2)}; Omega_vortex/omega_Kerr at r=10/20: {F(g06.OmegaRatioAt10, 4)} / {F(g06.OmegaRatioAt20, 4)}; static b_c = {F(g06.StaticBcPrograde, 6)}, r_ph = {F(g06.StaticRphPrograde, 6)}");

// =====================================================================================================
// 12. G07: two-body dynamics (perihelion precession, Kepler orbits, naive retardation)
// =====================================================================================================
var g07 = Gflux.Core.Experiments.G07_TwoBodyDynamics.Run();

WriteCsv("g07_perihelion.csv",
    "a_over_rs,eccentricity,p_over_rs,model,specific_L,energy,precession_per_orbit,weak_einstein,ratio_to_weak,rel_to_exact_gr,energy_drift,perilhelia",
    g07.Precession.Select(x =>
        $"{F(x.A, 1)},{F(x.Ecc, 1)},{F(x.P, 4)},{x.Model},{F(x.SpecificL, 8)},{F(x.Energy, 10)},{F(x.PrecessionPerOrbit, 9)},{F(x.WeakEinstein, 9)},{F(x.RatioToWeak, 7)},{E(x.RelativeToExactGr, 3)},{E(x.EnergyDrift, 3)},{x.Perilhelia}"));

WriteCsv("g07_two_body.csv",
    "case,m1,m2,separation,period_measured,period_kepler,com_drift,energy0,energy_change,angular_momentum_change,semimajor_start,semimajor_end,semimajor_rel_drift_per_orbit,orbits,steps",
    g07.TwoBody.Where(x => x.Mode == "instantaneous").Select(x =>
        $"{x.Case},{F(x.M1, 3)},{F(x.M2, 3)},{F(x.Separation, 3)},{F(x.PeriodMeasured, 6)},{F(x.PeriodKepler, 6)},{E(x.ComDrift, 3)},{F(x.Energy0, 10)},{E(x.EnergyChange, 3)},{E(x.AngularMomentumChange, 3)},{F(x.SemiMajorStart, 6)},{F(x.SemiMajorEnd, 6)},{E(x.SemiMajorRelDriftPerOrbit, 3)},{x.Orbits},{x.Steps}"));

WriteCsv("g07_retardation.csv",
    "case,m1,m2,separation,period_measured,period_kepler,tangential_over_radial,energy_change,angular_momentum_change,semimajor_start,semimajor_end,semimajor_rel_drift_per_orbit,orbits,steps",
    g07.TwoBody.Where(x => x.Mode == "retarded").Select(x =>
        $"{x.Case},{F(x.M1, 3)},{F(x.M2, 3)},{F(x.Separation, 3)},{F(x.PeriodMeasured, 6)},{F(x.PeriodKepler, 6)},{F(x.TangentialOverRadial, 6)},{E(x.EnergyChange, 3)},{E(x.AngularMomentumChange, 3)},{F(x.SemiMajorStart, 6)},{F(x.SemiMajorEnd, 6)},{F(x.SemiMajorRelDriftPerOrbit, 6)},{x.Orbits},{x.Steps}"));

Console.WriteLine();
Console.WriteLine("G07_TwoBodyDynamics — perihelion precession (10 orbits, r_s = 2GM/c^2 = 1)");
foreach (var x in g07.Precession)
    Console.WriteLine($"   a = {F(x.A, 1),5} e = {F(x.Ecc, 1)} {x.Model,-19}: dphi/orbit = {F(x.PrecessionPerOrbit, 7)}   weak 3pi/[a(1-e^2)] = {F(x.WeakEinstein, 7)}   ratio {F(x.RatioToWeak, 5)}   vs exact GR {E(x.RelativeToExactGr)}   |dE|/E = {E(x.EnergyDrift)}");
foreach (var x in g07.TwoBody)
    Console.WriteLine($"   two-body {x.Case,-10} {x.Mode,-13}: T = {F(x.PeriodMeasured, 4)} (Kepler {F(x.PeriodKepler, 4)}), COM drift {E(x.ComDrift)}, dE = {E(x.EnergyChange)}, dL = {E(x.AngularMomentumChange)}, a {F(x.SemiMajorStart, 5)} -> {F(x.SemiMajorEnd, 6)} (da/a/orbit {F(x.SemiMajorRelDriftPerOrbit, 6)}), Ft/Fr = {F(x.TangentialOverRadial, 5)}");

// =====================================================================================================
// 13. G08: aberration cancellation (four force-evaluation modes, v/c scaling)
// =====================================================================================================
var g08 = Gflux.Core.Experiments.G08_AberrationCancellation.Run();

WriteCsv("g08_aberration_modes.csv",
    "case,mode,m1,m2,separation,period_measured,period_kepler,semimajor_start,semimajor_after_1orbit,semimajor_end,da_over_a_per_orbit1,da_over_a_per_orbit_final,com_drift,energy0,energy_change,angular_momentum_change,tangential_over_radial,orbits,steps",
    g08.Modes.Select(x =>
        $"{x.Case},{x.Mode},{F(x.M1, 3)},{F(x.M2, 3)},{F(x.Separation, 3)},{F(x.PeriodMeasured, 6)},{F(x.PeriodKepler, 6)},{F(x.SemiMajorStart, 6)},{F(x.SemiMajorAfter1, 6)},{F(x.SemiMajorEnd, 6)},{E(x.DriftPerOrbit1, 3)},{E(x.DriftPerOrbitFinal, 3)},{E(x.ComDrift, 3)},{F(x.Energy0, 10)},{E(x.EnergyChange, 3)},{E(x.AngularMomentumChange, 3)},{E(x.TangentialOverRadial, 3)},{x.Orbits},{x.Steps}"));

WriteCsv("g08_vc_scaling.csv",
    "separation,epsilon_v_over_c,mode,tangential_over_radial,da_over_a_per_orbit1",
    g08.Scaling.Select(x =>
        $"{F(x.Separation, 1)},{F(x.Epsilon, 6)},{x.Mode},{E(x.TangentialOverRadial, 4)},{E(x.DriftPerOrbit1, 4)}")
        .Concat(new[]
        {
            $"slope,,retarded_naive_ft,{F(g08.SlopeFtNaive, 5)},", $"slope,,retarded_naive_da,{F(g08.SlopeDrNaive, 5)},",
            $"slope,,retarded_linear_ft,{F(g08.SlopeFtLinear, 5)},", $"slope,,retarded_linear_da,{F(g08.SlopeDrLinear, 5)},",
            $"slope,,retarded_accel_ft,{F(g08.SlopeFtAccel, 5)},", $"slope,,retarded_accel_da,{F(g08.SlopeDrAccel, 5)},",
        }));

Console.WriteLine();
Console.WriteLine("G08_AberrationCancellation (d = 20 r_s, 10 orbits, G = c = 1)");
foreach (var x in g08.Modes)
    Console.WriteLine($"   {x.Case,-11} {x.Mode,-22} T = {F(x.PeriodMeasured, 3),8} (Kepler {F(x.PeriodKepler, 3)}), a {F(x.SemiMajorStart, 4)} -> {F(x.SemiMajorEnd, 5)} (da/a@1 = {E(x.DriftPerOrbit1)}, @10 = {E(x.DriftPerOrbitFinal)}), COM {E(x.ComDrift)}, dE {E(x.EnergyChange)}, dL {E(x.AngularMomentumChange)}, Ft/Fr {E(x.TangentialOverRadial)}");
Console.WriteLine($"   v/c scaling slopes: naive Ft/Fr {F(g08.SlopeFtNaive, 3)} da/a {F(g08.SlopeDrNaive, 3)}; linear Ft/Fr {F(g08.SlopeFtLinear, 3)} da/a {F(g08.SlopeDrLinear, 3)}; accel Ft/Fr {F(g08.SlopeFtAccel, 3)} da/a {F(g08.SlopeDrAccel, 3)}");

// =====================================================================================================
// 14. G08b: asymmetric one-way retardation (dt = int ds/(c + v_flow.s_hat) instead of r/c)
// =====================================================================================================
var g08b = Gflux.Core.Experiments.G08b_AsymmetricRetardation.Run();

WriteCsv("g08b_asymmetric_retardation.csv",
    "case,mode,delay_model,m1,m2,separation,mean_delay_1,mean_delay_frac_1,mean_delay_2,mean_delay_frac_2,period_measured,period_kepler,semimajor_after_1,semimajor_end,da_over_a_per_orbit1,da_over_a_per_orbit_final,com_drift,energy_change,angular_momentum_change,tangential_over_radial,orbits,steps",
    g08b.Modes.Select(x =>
        $"{x.Case},{x.Mode},{x.DelayModel},{F(x.M1, 3)},{F(x.M2, 3)},{F(x.Separation, 3)},{F(x.MeanDelay, 6)},{F(x.MeanDelayFraction, 6)},{F(x.MeanDelayPartner, 6)},{F(x.MeanDelayPartnerFraction, 6)},{F(x.PeriodMeasured, 6)},{F(x.PeriodKepler, 6)},{F(x.SemiMajorAfter1, 6)},{F(x.SemiMajorEnd, 6)},{E(x.DriftPerOrbit1, 3)},{E(x.DriftPerOrbitFinal, 3)},{E(x.ComDrift, 3)},{E(x.EnergyChange, 3)},{E(x.AngularMomentumChange, 3)},{E(x.TangentialOverRadial, 3)},{x.Orbits},{x.Steps}"));

WriteCsv("g08b_delay_table.csv",
    "case,m1,m2,separation,core_factor,flat_delay,delay_2to1,delay_1to2,delta_2to1,delta_1to2,frac_2to1,frac_1to2",
    g08b.Delays.Select(x =>
        $"{x.Case},{F(x.M1, 3)},{F(x.M2, 3)},{F(x.Separation, 3)},{F(x.CoreFactor, 2)},{F(x.FlatDelay, 6)},{F(x.Asym2To1, 6)},{F(x.Asym1To2, 6)},{E(x.Delta2To1, 4)},{E(x.Delta1To2, 4)},{E(x.Fraction2To1, 4)},{E(x.Fraction1To2, 4)}")
        .Concat(g08b.CoreSensitivity.Select(x =>
            $"{x.Case},{F(x.M1, 3)},{F(x.M2, 3)},{F(x.Separation, 3)},{F(x.CoreFactor, 2)},{F(x.FlatDelay, 6)},{F(x.Asym2To1, 6)},{F(x.Asym1To2, 6)},{E(x.Delta2To1, 4)},{E(x.Delta1To2, 4)},{E(x.Fraction2To1, 4)},{E(x.Fraction1To2, 4)}")));

WriteCsv("g08b_vc_scaling.csv",
    "separation,epsilon_v_over_c,mode,delay_model,mean_delay_fraction,tangential_over_radial,da_over_a_per_orbit1",
    g08b.Scaling.Select(x =>
        $"{F(x.Separation, 1)},{F(x.Epsilon, 6)},{x.Mode},{x.DelayModel},{F(x.MeanDelayFraction, 6)},{E(x.TangentialOverRadial, 4)},{E(x.DriftPerOrbit1, 4)}"));

Console.WriteLine();
Console.WriteLine("G08b_AsymmetricRetardation (one-way delay int ds/(c + v_flow.s_hat), r0 = 4M = 2 r_s, d = 20 r_s, 10 orbits)");
foreach (var x in g08b.Delays)
    Console.WriteLine($"   delay {x.Case,-11} d = {F(x.Separation, 0),4}: flat {F(x.FlatDelay, 3),6}  asym 2->1 {F(x.Asym2To1, 6)} ({E(x.Fraction2To1, 3)}), 1->2 {F(x.Asym1To2, 6)} ({E(x.Fraction1To2, 3)})");
foreach (var x in g08b.Modes)
    Console.WriteLine($"   {x.Case,-11} {x.Mode,-15} {x.DelayModel,-11} dt {F(x.MeanDelay, 4)} / {F(x.MeanDelayPartner, 4)} (frac {F(x.MeanDelayFraction, 4)} / {F(x.MeanDelayPartnerFraction, 4)}), a -> {F(x.SemiMajorEnd, 5)} (da/a@1 {E(x.DriftPerOrbit1)}, @10 {E(x.DriftPerOrbitFinal)}), COM {E(x.ComDrift)}, dE {E(x.EnergyChange)}, dL {E(x.AngularMomentumChange)}, Ft/Fr {E(x.TangentialOverRadial)}");
Console.WriteLine($"   v/c slopes Ft/Fr: flat naive {F(g08b.SlopeFtNaiveFlat, 3)} linear {F(g08b.SlopeFtLinearFlat, 3)} accel {F(g08b.SlopeFtAccelFlat, 3)} | asym naive {F(g08b.SlopeFtNaiveAsym, 3)} linear {F(g08b.SlopeFtLinearAsym, 3)} accel {F(g08b.SlopeFtAccelAsym, 3)}");
Console.WriteLine($"   v/c slopes da/a : flat naive {F(g08b.SlopeDrNaiveFlat, 3)} linear {F(g08b.SlopeDrLinearFlat, 3)} accel {F(g08b.SlopeDrAccelFlat, 3)} | asym naive {F(g08b.SlopeDrNaiveAsym, 3)} linear {F(g08b.SlopeDrLinearAsym, 3)} accel {F(g08b.SlopeDrAccelAsym, 3)}");
Console.WriteLine($"   delay fraction slope dln(frac)/dln(eps) = {F(g08b.SlopeDelayFractionAsym, 4)}");

// =====================================================================================================
// 15. G09: tensor field / 1PN EIH two-body dynamics
// =====================================================================================================
var g09 = Gflux.Core.Experiments.G09_TensorFieldAnd1PN.Run();

WriteCsv("g09_eih_orbits.csv",
    "case,initial_condition,m1,m2,separation,period_measured,period_kepler,semimajor_start,semimajor_after_1orbit,semimajor_end,da_over_a_per_orbit1,da_over_a_per_orbit_final,com_drift,com_drift_max,momentum0,momentum_drift,energy0,energy_change,energy_relative,angular_momentum0,angular_momentum_change,angular_momentum_relative,tangential_over_radial,orbits,steps",
    g09.Orbits.Select(x =>
        $"{x.Case},{x.InitialCondition},{F(x.M1, 3)},{F(x.M2, 3)},{F(x.Separation, 3)},{F(x.PeriodMeasured, 6)},{F(x.PeriodKepler, 6)},{F(x.SemiMajorStart, 6)},{F(x.SemiMajorAfter1, 6)},{F(x.SemiMajorEnd, 6)},{E(x.DriftPerOrbit1, 3)},{E(x.DriftPerOrbitFinal, 3)},{E(x.ComDrift, 3)},{E(x.ComDriftMax, 3)},{E(x.Momentum0, 3)},{E(x.MomentumDrift, 3)},{F(x.Energy0, 10)},{E(x.EnergyChange, 3)},{E(x.EnergyRelative, 3)},{F(x.AngularMomentum0, 10)},{E(x.AngularMomentumChange, 3)},{E(x.AngularMomentumRelative, 3)},{E(x.TangentialOverRadial, 3)},{x.Orbits},{x.Steps}"));

WriteCsv("g09_precession.csv",
    "a_over_rs,eccentricity,m1,m2,a_measured,e_measured,precession_per_orbit,one_pn_formula,ratio_to_1pn,exact_gr,orbits,perilhelia",
    g09.Precession.Select(x =>
        $"{F(x.A, 1)},{F(x.Ecc, 2)},{F(x.M1, 3)},{F(x.M2, 3)},{F(x.MeasuredA, 6)},{F(x.MeasuredE, 6)},{F(x.PrecessionMeasured, 9)},{F(x.Precession1Pn, 9)},{F(x.RatioTo1Pn, 6)},{F(x.ExactGr, 9)},{x.Orbits},{x.Perilhelia}"));

WriteCsv("g09_ablation.csv",
    "variant,precession_per_orbit,precession_1pn,ratio_to_1pn,momentum_violation,energy_violation",
    g09.Ablation.Select(x =>
        $"{x.Variant},{F(x.PrecessionPerOrbit, 6)},{F(x.Precession1Pn, 6)},{F(x.RatioTo1Pn, 5)},{E(x.MomentumViolation, 4)},{E(x.EnergyViolation, 4)}"));

WriteCsv("g09_vc_comparison.csv",
    "separation,epsilon_v_over_c,model,tangential_over_radial,da_over_a_per_orbit1,energy_relative",
    g09.Scaling.Select(x =>
        $"{F(x.Separation, 1)},{F(x.Epsilon, 6)},{x.Model},{E(x.TangentialOverRadial, 4)},{E(x.DriftPerOrbit1, 4)},{(double.IsNaN(x.EnergyRelative) ? "" : E(x.EnergyRelative, 4))}"));

Console.WriteLine();
Console.WriteLine("G09_TensorFieldAnd1PN (EIH 1PN equations of motion, G = c = 1, d = 20 r_s, 10 orbits)");
foreach (var x in g09.Orbits)
    Console.WriteLine($"   {x.Case,-11} {x.InitialCondition,-17} T {F(x.PeriodMeasured, 3)} (Kepler {F(x.PeriodKepler, 3)}), a {F(x.SemiMajorStart, 5)} -> {F(x.SemiMajorEnd, 6)} (da/a@1 {E(x.DriftPerOrbit1)}, @10 {E(x.DriftPerOrbitFinal)}), COM {E(x.ComDrift)}, dP {E(x.MomentumDrift)}, dE/E {E(x.EnergyRelative)}, dJ/J {E(x.AngularMomentumRelative)}, Ft/Fr {E(x.TangentialOverRadial)}");
foreach (var x in g09.Precession)
    Console.WriteLine($"   precession a = {F(x.A, 0)} e = {F(x.Ecc, 2)}: dphi/orbit {F(x.PrecessionMeasured, 6)} vs 3pi r_s/[a(1-e^2)] {F(x.Precession1Pn, 6)} (ratio {F(x.RatioTo1Pn, 5)}), exact GR {F(x.ExactGr, 6)}");
foreach (var x in g09.Ablation)
    Console.WriteLine($"   ablation {x.Variant,-44} dphi {F(x.PrecessionPerOrbit, 6),9} (ratio {F(x.RatioTo1Pn, 5),7}), max|dP/dt| {E(x.MomentumViolation)}, max|dE/dt| {E(x.EnergyViolation)}");
Console.WriteLine("   v/c scaling (d = 20/40/80/160 r_s): EIH 1pn-circular drift " + string.Join(" / ", g09.Scaling.Where(z => z.Model == "eih_1pn_circular_ic").Select(z => E(z.DriftPerOrbit1)))
    + "; EIH newtonian-IC drift " + string.Join(" / ", g09.Scaling.Where(z => z.Model == "eih_newtonian_ic").Select(z => E(z.DriftPerOrbit1))));
Console.WriteLine("   v/c scaling G08 reference: naive " + string.Join(" / ", g09.Scaling.Where(z => z.Model == "g08_RetardedNaive").Select(z => E(z.DriftPerOrbit1)))
    + "; linear " + string.Join(" / ", g09.Scaling.Where(z => z.Model == "g08_RetardedLinear").Select(z => E(z.DriftPerOrbit1)))
    + "; accel " + string.Join(" / ", g09.Scaling.Where(z => z.Model == "g08_RetardedAccel").Select(z => E(z.DriftPerOrbit1))));

// =====================================================================================================
// 16. G10: quantum graph flow (discrete Schrödinger evolution, Ehrenfest, COW phase, UV/core spectrum)
// =====================================================================================================
var g10 = Gflux.Core.Experiments.G10_QuantumGraphFlow.Run();

WriteCsv("g10_ehrenfest.csv",
    "time,mean_r,classical_r,position_residual,norm,mean_p,classical_p,momentum_residual,energy_drift",
    g10.Ehrenfest.Select(x =>
        $"{F(x.Time, 2)},{F(x.MeanR, 8)},{F(x.ClassicalR, 8)},{E(x.PositionResidual, 4)},{F(x.Norm, 12)},{F(x.MeanP, 6)},{F(x.ClassicalP, 6)},{E(x.MomentumResidual, 4)},{E(x.EnergyDrift, 3)}")
        .Concat(new[]
        {
            $"summary,max_position_residual,{E(g10.EhrenfestPositionResidualMax, 4)},,,,,,",
            $"summary,max_momentum_residual,{E(g10.EhrenfestMomentumResidualMax, 4)},,,,,,",
            $"summary,max_norm_drift,{E(g10.NormDriftMax, 4)},,,,,,",
            $"summary,max_energy_drift,{E(g10.EnergyDriftMax, 4)},,,,,,",
            $"summary,ehrenfest_force_identity_ratio,{F(g10.EhrenfestForceIdentityRatio, 6)},,,,,,",
        }));

WriteCsv("g10_cow_interferometer.csv",
    "r1,delta_h,time,phase_measured,phase_cow,ratio,overlap_modulus,gt2_over_r",
    g10.Cow.Select(x =>
        $"{F(x.R1, 2)},{F(x.DeltaH, 3)},{F(x.Time, 2)},{F(x.PhaseMeasured, 9)},{F(x.PhaseCow, 9)},{F(x.Ratio, 7)},{F(x.OverlapModulus, 8)},{E(x.Gt2OverR, 3)}")
        .Concat(new[]
        {
            $"summary,max_relative_error,{E(g10.CowMaxRelativeError, 4)},,,,,",
            $"summary,dh_linearity,{E(g10.CowDhLinearity, 4)},,,,,",
            $"summary,t_linearity,{E(g10.CowTLinearity, 4)},,,,,",
            $"summary,far_field_relative_error,{E(g10.CowFarFieldRelativeError, 4)},,,,,",
        }));

WriteCsv("g10_uv_core_spectrum.csv",
    "model,core_radius,inner_radius,resolution,ground_energy,hydrogen_energy,potential_at_inner,ratio_to_hydrogen",
    g10.Spectrum.Select(x =>
        $"{x.Model},{F(x.CoreRadius, 4)},{F(x.InnerRadius, 5)},{F(x.Resolution, 5)},{E(x.GroundEnergy, 8)},{E(x.HydrogenEnergy, 6)},{E(x.PotentialAtInner, 5)},{F(x.RatioToHydrogen, 6)}"));

Console.WriteLine();
Console.WriteLine("G10_QuantumGraphFlow (i hbar dpsi/dt = [-(hbar^2/2m) Laplacian + V_eff] psi, V_eff = -(1/2) m v^2, G03 flow / G04 core)");
Console.WriteLine($"   Ehrenfest: max |<r>-r_cl| = {E(g10.EhrenfestPositionResidualMax)}, max |<p>-m v_cl| = {E(g10.EhrenfestMomentumResidualMax)}, |norm-1| = {E(g10.NormDriftMax)}, |dE| = {E(g10.EnergyDriftMax)}, d<p>/dt / (-<V'>) = {F(g10.EhrenfestForceIdentityRatio, 6)}");
foreach (var x in g10.Cow)
    Console.WriteLine($"   COW r1 = {F(x.R1, 0)} dh = {F(x.DeltaH, 2)} T = {F(x.Time, 0)}: dphi = {F(x.PhaseMeasured, 6)} vs COW {F(x.PhaseCow, 6)} (ratio {F(x.Ratio, 5)}), |overlap| = {F(x.OverlapModulus, 5)}");
Console.WriteLine($"   COW summary: max |ratio-1| = {E(g10.CowMaxRelativeError)}, dh linearity = {E(g10.CowDhLinearity)}, T linearity = {E(g10.CowTLinearity)}, far field = {E(g10.CowFarFieldRelativeError)}");
foreach (var x in g10.Spectrum.Where(x => x.Model.StartsWith("3d_shell_finite_volume_singular") || x.Model.StartsWith("3d_shell_naive_laplacian_singular")))
    Console.WriteLine($"   spectrum {x.Model,-38} r0 = {F(x.InnerRadius, 3),6}: E0 = {E(x.GroundEnergy, 6)} (E_H = {E(x.HydrogenEnergy, 4)}, ratio {F(x.RatioToHydrogen, 5)})");
Console.WriteLine($"   spectrum 3D core: " + string.Join(", ", g10.Spectrum.Where(x => x.Model == "3d_shell_finite_volume_g04_core").Select(x => $"rc={F(x.CoreRadius, 1)}: ratio {F(x.RatioToHydrogen, 4)}")));
Console.WriteLine($"   spectrum 1D chain singular: " + string.Join(", ", g10.Spectrum.Where(x => x.Model == "1d_chain_singular").Select(x => $"r=min {F(x.InnerRadius, 3)}: ratio {F(x.RatioToHydrogen, 4)}")));

// =====================================================================================================
// 17. G11: horizon entropy (area-law cut capacity) and Schrödinger–Newton backreaction
// =====================================================================================================
var g11 = Gflux.Core.Experiments.G11_HorizonEntropyAndBackreaction.Run();

WriteCsv("g11_area_law_entropy.csv",
    "kind,lattice,r_h,edge_count,conductance_sum,nodes_inside,shells_inside,cut_channels,radial_entropy,capacity_entropy",
    g11.Cuts.Select(x =>
        $"cut,{x.Lattice},{F(x.Rh, 1)},{F(x.EdgeCount, 1)},{F(x.ConductanceSum, 2)},{F(x.NodesInside, 1)},{F(x.ShellsInside, 0)},,,")
        .Concat(g11.Entropy.Select(x =>
            $"entropy,{x.Lattice},{F(x.Rh, 1)},,,,,{F(x.CutChannels, 1)},{F(x.RadialEntropy, 6)},{F(x.CapacityEntropy, 1)}"))
        .Concat(new[]
        {
            $"slope,g01_graded_ds0.01,edge_count,{F(g11.GradedEdgeSlope, 5)},,,,,,",
            $"slope,g01_graded_ds0.01,conductance,{F(g11.GradedConductanceSlope, 5)},,,,,,",
            $"slope,g01_graded_ds0.01,nodes_inside,{F(g11.GradedVolumeSlope, 5)},,,,,,",
            $"slope,uniform_h0.05,edge_count,{F(g11.UniformEdgeSlope, 5)},,,,,,",
            $"slope,uniform_h0.05,conductance,{F(g11.UniformConductanceSlope, 5)},,,,,,",
            $"slope,uniform_h0.05,nodes_inside,{F(g11.UniformVolumeSlope, 5)},,,,,,",
            $"slope,entropy_graded,capacity,{F(g11.EntropyGradedSlope, 5)},,,,,,",
            $"slope,entropy_uniform,capacity,{F(g11.EntropyUniformSlope, 5)},,,,,,",
        }));

WriteCsv("g11_schrodinger_newton.csv",
    "kind,m,grid_a,energy,chemical_potential,kinetic,potential,virial,r90,r50,scale_length,r90_over_L,energy_over_scale,phi0,psi0,iterations,time,norm",
    g11.Solitons.Select(x =>
        $"soliton,{F(x.Mass, 2)},{F(x.GridA, 4)},{F(x.Energy, 9)},{F(x.ChemicalPotential, 7)},{F(x.Kinetic, 7)},{F(x.Potential, 7)},{E(x.Virial, 3)},{F(x.R90, 5)},{F(x.R50, 5)},{F(x.ScaleLength, 4)},{F(x.R90OverL, 5)},{F(x.EnergyOverScale, 6)},{F(x.PhiAtCenter, 6)},{F(x.PsiAtCenter, 6)},{x.Iterations},,")
        .Concat(g11.Evolution.Select(x =>
            $"evolution,1.00,0.02,{F(x.Energy, 9)},{F(x.ChemicalPotential, 7)},{F(x.Kinetic, 7)},{F(x.Potential, 7)},,{F(x.R90, 5)},,,,,,,,{F(x.Time, 3)},{F(x.Norm, 12)}"))
        .Concat(new[]
        {
            $"slope,r90_vs_scale_length,{F(g11.R90ScalingSlope, 5)},,,,,,,,,,,,,,,",
            $"slope,energy_vs_m5,{F(g11.EnergyScalingSlope, 5)},,,,,,,,,,,,,,,",
            $"slope,mu_vs_m5,{F(g11.ChemicalPotentialScalingSlope, 5)},,,,,,,,,,,,,,,",
            $"summary,virial_residual,{E(g11.VirialResidual, 3)},,,,,,,,,,,,,,,",
            $"summary,norm_drift_max,{E(g11.NormDriftMax, 3)},,,,,,,,,,,,,,,",
            $"summary,energy_drift_relative,{E(g11.EnergyDriftRelative, 3)},,,,,,,,,,,,,,,",
            $"summary,energy_drift_relative_half_dt,{E(g11.EnergyDriftRelativeHalfDt, 3)},,,,,,,,,,,,,,,",
            $"summary,r90_ground,{F(g11.R90Ground, 4)},,,,,,,,,,,,,,,",
            $"summary,r90_min,{F(g11.R90Min, 4)},,,,,,,,,,,,,,,",
            $"summary,r90_max,{F(g11.R90Max, 4)},,,,,,,,,,,,,,,",
        }));

Console.WriteLine();
Console.WriteLine("G11_HorizonEntropyAndBackreaction (area-law cut capacity / Gaussian entanglement entropy / Schrödinger–Newton)");
foreach (var x in g11.Cuts)
    Console.WriteLine($"   cut {x.Lattice,-20} r_h = {F(x.Rh, 0)}: N_cut = {F(x.EdgeCount, 1)}, sum G = {F(x.ConductanceSum, 2)}, N_inside = {F(x.NodesInside, 1)}");
Console.WriteLine($"   cut slopes: graded N {F(g11.GradedEdgeSlope, 4)} G {F(g11.GradedConductanceSlope, 4)}; uniform N {F(g11.UniformEdgeSlope, 4)} G {F(g11.UniformConductanceSlope, 4)} V {F(g11.UniformVolumeSlope, 4)}");
foreach (var x in g11.Entropy)
    Console.WriteLine($"   entropy {x.Lattice,-20} r_h = {F(x.Rh, 0)}: channels = {F(x.CutChannels, 1)}, S_radial = {F(x.RadialEntropy, 6)}, S_cap = {F(x.CapacityEntropy, 1)}");
Console.WriteLine($"   entropy slopes: graded {F(g11.EntropyGradedSlope, 4)}, uniform {F(g11.EntropyUniformSlope, 4)}");
foreach (var x in g11.Solitons)
    Console.WriteLine($"   SN soliton m = {F(x.Mass, 1)}: E = {F(x.Energy, 8)}, mu = {F(x.ChemicalPotential, 6)}, T = {F(x.Kinetic, 6)}, V = {F(x.Potential, 6)}, R90 = {F(x.R90, 4)} (L = {F(x.ScaleLength, 4)}, R90/L = {F(x.R90OverL, 4)}), Phi(0) = {F(x.PhiAtCenter, 5)}");
Console.WriteLine($"   SN scaling slopes: R90 vs L {F(g11.R90ScalingSlope, 4)}, |E| vs m {F(g11.EnergyScalingSlope, 4)}, -mu vs m {F(g11.ChemicalPotentialScalingSlope, 4)}; |2T + V/2| = {E(g11.VirialResidual)}");
Console.WriteLine($"   SN evolution: norm drift {E(g11.NormDriftMax, 3)}, energy drift (relative) {E(g11.EnergyDriftRelative, 3)} (half dt {E(g11.EnergyDriftRelativeHalfDt, 3)}), R90 in [{F(g11.R90Min, 3)}, {F(g11.R90Max, 3)}] (ground {F(g11.R90Ground, 3)})");

Console.WriteLine();
Console.WriteLine("CSV files written to " + diag);
Console.WriteLine("Done.");
