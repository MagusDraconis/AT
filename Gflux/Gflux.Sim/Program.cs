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

// =====================================================================================================
// 18. G12: time-deficit geometry vs full Schwarzschild, and time-budget quantum phase (COW)
// =====================================================================================================
var g12 = Gflux.Core.Experiments.G12_TimeDeficitGeometry.Run();

WriteCsv("g12_time_deficit_comparison.csv",
    "kind,model,param,alpha_or_ecc,value,reference,ratio,ratio2,ratio3,rel_error,note",
    g12.FreeFall.Select(x =>
        $"freefall,time_deficit,{F(x.R0, 1)},{F(x.Alpha, 8)},{E(x.AccelMetric, 8)},{E(x.AccelNewtonian, 8)},{F(x.RatioToNewtonian, 8)},,,{E(x.RelError, 4)},EL dv/dt=-(1-v^2)alpha'/alpha at rest")
        .Concat(g12.Variational.Select(x =>
            $"variational,proper_time_max,{F(x.R0, 1)},{F(x.Alpha, 8)},{E(x.AccelVariational, 8)},{E(x.AccelEulerLagrange, 8)},{F(x.RatioToEulerLagrange, 8)},,{F(x.RatioVariationalToNewtonian, 8)},{E(Math.Abs(x.RatioToEulerLagrange - 1.0), 4)},delta={F(x.Delta, 2)} fixed-endpoint action"))
        .Concat(g12.Deflection.Select(x =>
            $"deflection,time_deficit_vs_schwarzschild,{F(x.B, 1)},,{F(x.AlphaTimeDeficit, 9)},{F(x.AlphaSoldner, 9)},{F(x.RatioTimeToSoldner, 8)},{F(x.RatioGrToSoldner, 8)},{F(x.RatioTimeToGr, 8)},{E(x.RatioTimeToGr - 0.5, 4)},b in r_s"))
        .Concat(g12.Precession.Select(x =>
            $"precession,{x.Model},{F(x.A, 1)},{F(x.Ecc, 2)},{F(x.PrecessionPerOrbit, 9)},{F(x.WeakEinstein, 9)},{F(x.RatioToWeak, 8)},,,{E(x.EnergyDrift, 3)},6piGM/[a(1-e^2)]=3pi r_s/[a(1-e^2)]"))
        .Concat(new[]
        {
            $"summary,precession_fraction,50.0,0.20,{F(g12.PrecessionFraction, 8)},{F(g12.PrecessionFractionAnalytic, 8)},{F(g12.PrecessionFraction / g12.PrecessionFractionAnalytic, 8)},,,{E(g12.PrecessionFraction - g12.PrecessionFractionAnalytic, 4)},time_deficit/schwarzschild_full (PPN (2+2gamma-beta)/3 = 2/3)",
            $"summary,deflection_ratio_far,1000.0,,{F(g12.DeflectionRatioFar, 8)},0.5,{F(g12.DeflectionRatioFar / 0.5, 8)},,,{E(g12.DeflectionRatioFar - 0.5, 4)},time_deficit/schwarzschild at b=1000 r_s",
        }));

WriteCsv("g12_cow_time_budget.csv",
    "kind,model,r1,delta_h,time,phase_measured,phase_cow,ratio,alpha_mid,ratio_alpha_corrected,overlap_modulus,gt2_over_r,metric,value",
    g12.Cow.Select(x =>
        $"cow,{x.Model},{F(x.R1, 1)},{F(x.DeltaH, 3)},{F(x.Time, 2)},{F(x.PhaseMeasured, 9)},{F(x.PhaseCow, 9)},{F(x.Ratio, 7)},{F(x.AlphaMid, 8)},{F(x.RatioAlphaCorrected, 7)},{F(x.OverlapModulus, 8)},{E(x.Gt2OverR, 3)},,")
        .Concat(g12.Ehrenfest.SelectMany(x => new[]
        {
            $"ehrenfest,{x.Model},20.0,,20.00,,,,,,,,\"max_position_residual\",{E(x.MaxPositionResidual, 4)}",
            $"ehrenfest,{x.Model},20.0,,20.00,,,,,,,,\"max_momentum_residual\",{E(x.MaxMomentumResidual, 4)}",
            $"ehrenfest,{x.Model},20.0,,20.00,,,,,,,,\"norm_drift_max\",{E(x.NormDriftMax, 4)}",
            $"ehrenfest,{x.Model},20.0,,20.00,,,,,,,,\"energy_drift_max\",{E(x.EnergyDriftMax, 4)}",
            $"ehrenfest,{x.Model},20.0,,20.00,,,,,,,,\"force_identity_ratio\",{F(x.ForceIdentityRatio, 6)}",
            $"ehrenfest,{x.Model},20.0,,20.00,,,,,,,,\"accel_ratio_to_newtonian\",{F(x.AccelRatioToNewtonian, 6)}",
        }))
        .Concat(new[]
        {
            $"summary,time_budget_weak,20.0,0.20,8.00,,,,,,,,\"max_relative_error\",{E(g12.CowWeakMaxRelativeError, 4)}",
            $"summary,time_budget_weak,60.0,0.20,8.00,,,,,,,,\"far_field_relative_error\",{E(g12.CowWeakFarFieldError, 4)}",
            $"summary,time_budget_weak,20.0,0.20,8.00,,,,,,,,\"dh_linearity\",{E(g12.CowWeakDhLinearity, 4)}",
            $"summary,time_budget_weak,20.0,0.20,8.00,,,,,,,,\"t_linearity\",{E(g12.CowWeakTLinearity, 4)}",
            $"summary,time_budget_exact,20.0,0.20,8.00,,,,,,,,\"max_relative_error\",{E(g12.CowExactMaxRelativeError, 4)}",
            $"summary,time_budget_exact,60.0,0.20,8.00,,,,,,,,\"far_field_relative_error\",{E(g12.CowExactFarFieldError, 4)}",
            $"summary,time_budget_exact,20.0,0.20,8.00,,,,,,,,\"alpha_corrected_max_error\",{E(g12.CowExactAlphaCorrectedMaxError, 4)}",
            $"summary,time_budget_exact,60.0,0.20,8.00,,,,,,,,\"alpha_corrected_far_field_error\",{E(g12.CowExactAlphaCorrectedFarFieldError, 4)}",
        }));

Console.WriteLine();
Console.WriteLine("G12_TimeDeficitGeometry (pure time-deficit alpha(r)=sqrt(1-r_s/r) vs full Schwarzschild; time-budget quantum phase)");
Console.WriteLine("   free fall (EL at rest, ratio to Newtonian -GM/r^2): " +
    string.Join(" / ", g12.FreeFall.Select(x => $"r={F(x.R0, 0)}: {F(x.RatioToNewtonian, 6)}")));
Console.WriteLine("   variational proper-time maximum: " +
    string.Join(" / ", g12.Variational.Select(x => $"r={F(x.R0, 0)}: c/a_EL={F(x.RatioToEulerLagrange, 8)}")));
Console.WriteLine("   light deflection:");
foreach (var x in g12.Deflection)
    Console.WriteLine($"      b = {F(x.B, 1),6}: time-deficit {F(x.AlphaTimeDeficit, 8)} (x Newtonian {F(x.RatioTimeToSoldner, 6)}), Schwarzschild {F(x.AlphaSchwarzschild, 8)} (x Newtonian {F(x.RatioGrToSoldner, 6)}), time/GR {F(x.RatioTimeToGr, 6)}");
Console.WriteLine("   perihelion precession (e = 0.2, 6 pi GM/[a(1-e^2)] = 3 pi r_s/[a(1-e^2)]):");
foreach (var x in g12.Precession)
    Console.WriteLine($"      {x.Model,-20} a = {F(x.A, 0),3}: dphi = {F(x.PrecessionPerOrbit, 8)} (ratio to weak {F(x.RatioToWeak, 6)}), L = {F(x.SpecificL, 6)}, E = {F(x.Energy, 8)}, drift = {E(x.EnergyDrift, 3)}");
Console.WriteLine($"   precession fraction time-deficit/full = {F(g12.PrecessionFraction, 6)} vs analytic 2/3 = {F(g12.PrecessionFractionAnalytic, 6)}");
Console.WriteLine("   COW time-budget (two packets on QuantumChain1D, H = -(hbar^2/2m)d^2/dr^2 + m(alpha-1) or m Phi):");
foreach (var x in g12.Cow)
    Console.WriteLine($"      {x.Model,-18} r1 = {F(x.R1, 0)} dh = {F(x.DeltaH, 2)} T = {F(x.Time, 0)}: dphi = {F(x.PhaseMeasured, 6)} vs COW {F(x.PhaseCow, 6)} (ratio {F(x.Ratio, 5)}, alpha-corrected {F(x.RatioAlphaCorrected, 5)})");
Console.WriteLine($"   COW weak summary: max |ratio-1| = {E(g12.CowWeakMaxRelativeError)}, far field = {E(g12.CowWeakFarFieldError)}, dh lin = {E(g12.CowWeakDhLinearity)}, T lin = {E(g12.CowWeakTLinearity)}");
Console.WriteLine($"   COW exact-alpha summary: max |ratio-1| = {E(g12.CowExactMaxRelativeError)}, far field = {E(g12.CowExactFarFieldError)}, alpha-corrected max = {E(g12.CowExactAlphaCorrectedMaxError)}, far = {E(g12.CowExactAlphaCorrectedFarFieldError)}");
foreach (var x in g12.Ehrenfest)
    Console.WriteLine($"   Ehrenfest {x.Model,-18}: |<r>-r_cl| = {E(x.MaxPositionResidual)}, |<p>-mv| = {E(x.MaxMomentumResidual)}, norm = {E(x.NormDriftMax)}, dE = {E(x.EnergyDriftMax)}, d<p>/dt/(-<V'>) = {F(x.ForceIdentityRatio, 6)}, accel/Newton = {F(x.AccelRatioToNewtonian, 6)}");

// =====================================================================================================
// 19. G13: galaxy rotation curves (SPARC) and Coma Cluster mass discrepancy
// =====================================================================================================
var g13 = Gflux.Core.Experiments.G13_GalaxyRotationAndClusters.Run();

WriteCsv("g13_sparc_summary.csv",
    "kind,galaxy,n_points,D_Mpc,quality,SBeff,chi2_newton,chi2_newton_red,chi2_mond,chi2_mond_red,chi2_verlinde,chi2_verlinde_red,outer_vobs_over_vbar,metric,value",
    g13.GalaxyRows.Select(x =>
        $"galaxy,{x.Galaxy},{x.NPoints},{F(x.DistanceMpc, 2)},{x.Quality},{F(x.SBeff, 2)},{E(x.Chi2Newton, 4)},{F(x.Chi2NewtonRed, 4)},{E(x.Chi2Mond, 4)},{F(x.Chi2MondRed, 4)},{E(x.Chi2Verlinde, 4)},{F(x.Chi2VerlindeRed, 4)},{F(x.OuterVobsOverVbar, 5)},,")
        .Concat(new[]
        {
            $"summary,ALL,,,,,,,,,,,,,\"median_chi2_newton_red\",{F(g13.MedianChi2Newton, 4)}",
            $"summary,ALL,,,,,,,,,,,,,\"mean_chi2_newton_red\",{F(g13.MeanChi2Newton, 4)}",
            $"summary,ALL,,,,,,,,,,,,,\"median_chi2_mond_red\",{F(g13.MedianChi2Mond, 4)}",
            $"summary,ALL,,,,,,,,,,,,,\"mean_chi2_mond_red\",{F(g13.MeanChi2Mond, 4)}",
            $"summary,ALL,,,,,,,,,,,,,\"median_chi2_verlinde_red\",{F(g13.MedianChi2Verlinde, 4)}",
            $"summary,ALL,,,,,,,,,,,,,\"mean_chi2_verlinde_red\",{F(g13.MeanChi2Verlinde, 4)}",
            $"summary,ALL,,,,,,,,,,,,,\"outer_vobs_over_vbar_median\",{F(g13.OuterVelocityRatioMedian, 5)}",
            $"summary,ALL,,,,,,,,,,,,,\"outer_vobs_over_vbar_mean\",{F(g13.OuterVelocityRatioMean, 5)}",
        }));

WriteCsv("g13_rotation_curves.csv",
    "galaxy,R_kpc,Vobs_kms,e_Vobs_kms,Vgas,Vdisk,Vbul,Vbar,V_newton,V_mond,V_verlinde",
    g13.RepresentativeCurves.Select(x =>
        $"{x.Galaxy},{F(x.Rkpc, 3)},{F(x.Vobs, 3)},{F(x.eVobs, 3)},{F(x.Vgas, 3)},{F(x.Vdisk, 3)},{F(x.Vbul, 3)},{F(x.Vbar, 3)},{F(x.VNewton, 3)},{F(x.VMond, 3)},{F(x.VVerlinde, 3)}"));

WriteCsv("g13_btfr_sweep.csv",
    "kind,galaxy,vflat_kms,mbar_1e9Msun,log_vflat,log_mbar,fit_slope,fit_intercept,fit_scatter,note",
    g13.BtfRows.Select(x =>
        $"{(x.Galaxy.StartsWith("Synthetic") ? "synthetic" : "sparc")},{x.Galaxy},{F(x.Vflat, 3)},{F(x.Mbar, 5)},{F(x.LogV, 5)},{F(x.LogM, 5)},,,,")
        .Concat(new[]
        {
            $"summary,SPARC_Qle1,,,,,,,,,{F(g13.BtfrN, 0)} | slope={F(g13.BtfrSlope, 5)} intercept={F(g13.BtfrIntercept, 5)} scatter={F(g13.BtfrScatter, 5)} dex | log10(Mbar)=a+b log10(Vflat), Mbar=0.5 L36+1.33 MHI",
            $"summary,SYNTHETIC_SWEEP,,,,,,,,,{F(g13.BtfrN, 0)} | slope={F(g13.SyntheticBtfrSlope, 6)} | theoretical Mbar=(Vflat^4)/(G a0)",
        }));

WriteCsv("g13_coma_cluster.csv",
    "kind,label,radius_Mpc,mass_1e14Msun,acceleration_m_s2,ratio_M_pred_over_M_obs,missing_factor,value,note",
    g13.ComaRows.Select(x =>
        $"{x.Kind},{x.Label},{F(x.RadiusMpc, 4)},{F(x.Mass1e14Msun, 5)},{E(x.AccelMS2, 4)},{F(x.RatioPredOverObs, 5)},{F(x.MissingFactor, 5)},{F(x.Value, 5)},{x.Note}"));

Console.WriteLine();
Console.WriteLine("G13_GalaxyRotationAndClusters (SPARC rotation curves + BTFR + Coma Cluster; Data: " + g13.DataDirectory + ")");
Console.WriteLine($"   parsed: {g13.SparcGalaxies} galaxies, {g13.SparcCurveRows} rotation points, {g13.ComaMembers} Coma members, Chandra {g13.ChandraClusters} clusters / {g13.ChandraProfileClusters} profile clusters ({g13.ChandraProfileRows} rows), Coma in Chandra: {g13.ComaPresentInChandra}");
Console.WriteLine($"   SPARC chi2/dof (no free parameters, {g13.GalaxyRows.Count(x => x.NPoints >= 5)} galaxies): Newtonian median {F(g13.MedianChi2Newton, 2)} mean {F(g13.MeanChi2Newton, 2)}; MOND median {F(g13.MedianChi2Mond, 2)} mean {F(g13.MeanChi2Mond, 2)}; Verlinde median {F(g13.MedianChi2Verlinde, 2)} mean {F(g13.MeanChi2Verlinde, 2)}");
Console.WriteLine($"   outer Vobs/Vbar: median {F(g13.OuterVelocityRatioMedian, 4)}, mean {F(g13.OuterVelocityRatioMean, 4)} (n = {g13.OuterVelocityRatioN})");
Console.WriteLine($"   BTFR SPARC Q<=1: slope {F(g13.BtfrSlope, 4)} (intercept {F(g13.BtfrIntercept, 4)}, scatter {F(g13.BtfrScatter, 4)} dex, n = {g13.BtfrN}); synthetic sweep slope {F(g13.SyntheticBtfrSlope, 6)}");
var reps = g13.GalaxyRows.Where(x => x.Galaxy is "NGC3198" or "NGC2403" or "DDO154" or "UGC01281" or "Synthetic_Spiral" or "Synthetic_LSB").ToArray();
foreach (var x in reps)
    Console.WriteLine($"   {x.Galaxy,-16} N={x.NPoints,3} chi2/dof: Newtonian {F(x.Chi2NewtonRed, 1),8} MOND {F(x.Chi2MondRed, 2),8} Verlinde {F(x.Chi2VerlindeRed, 2),8} outer Vobs/Vbar {F(x.OuterVobsOverVbar, 3)}");
Console.WriteLine($"   solar system (a0 = {E(g13.A0, 3)}, Verlinde a0V = {E(g13.A0Verlinde, 3)}):");
Console.WriteLine($"      Earth 1 AU: a_N={E(g13.SolarEarthAN, 4)}; MOND abs {E(g13.MondEarthAbs, 3)} rel {E(g13.MondEarthRel, 3)}; Verlinde abs {E(g13.VerlindeEarthAbs, 3)} rel {E(g13.VerlindeEarthRel, 3)}; G12 rel {E(g13.G12EarthRel, 3)}");
Console.WriteLine($"      Neptune 30 AU: a_N={E(g13.SolarNeptuneAN, 4)}; MOND abs {E(g13.MondNeptuneAbs, 3)} rel {E(g13.MondNeptuneRel, 3)}; Verlinde abs {E(g13.VerlindeNeptuneAbs, 3)} rel {E(g13.VerlindeNeptuneRel, 3)}; G12 rel {E(g13.G12NeptuneRel, 3)}");
Console.WriteLine($"   Coma: members {g13.ComaMemberCountValue}, mean z {F(g13.ComaMeanZ, 5)}, sigma_los {F(g13.ComaSigmaKmS, 2)} km/s, R90 {F(g13.ComaR90Mpc, 3)} Mpc; benchmark a_N={E(g13.ComaAN, 3)}, a_MOND/a_N={F(g13.ComaAMond / g13.ComaAN, 4)}");
Console.WriteLine($"      R=1 Mpc: M_pred/M_obs Newtonian {F(g13.ComaRatioNewton, 4)} (missing x{F(g13.ComaMissingNewton, 3)}), MOND {F(g13.ComaRatioMond, 4)} (missing x{F(g13.ComaMissingMond, 3)})");
Console.WriteLine($"      R=R90:   M_pred/M_obs Newtonian {F(g13.ComaOuterRatioNewton, 4)} (missing x{F(g13.ComaOuterMissingNewton, 3)}), MOND {F(g13.ComaOuterRatioMond, 4)} (missing x{F(g13.ComaOuterMissingMond, 3)})");

// =====================================================================================================
// 20. G14: Pantheon+SH0ES SNe Ia vs LambdaCDM, tired light, clock drift, Gflux IR optical field
// =====================================================================================================
var g14 = Gflux.Core.Experiments.G14_CosmologyNoExpansion.Run();

WriteCsv("g14_pantheon_fit.csv",
    "model,k,H0_km_s_Mpc,Omega_m,beta,chi2,dof,chi2_per_dof,rms_mag,rms_high_z,mean_high_z_residual,max_abs_high_z_residual,AIC,BIC,time_dilation,tolman,note",
    g14.Fits.Select(x =>
        $"{x.Model},{x.K},{F(x.H0, 4)},{F(x.OmegaM, 6)},{F(x.Beta, 6)},{F(x.Chi2, 5)},{x.Dof},{F(x.Chi2Red, 6)},{F(x.Rms, 6)},{F(x.RmsHighZ, 6)},{F(x.MeanHighZResidual, 6)},{F(x.MaxAbsHighZResidual, 4)},{F(x.Aic, 3)},{F(x.Bic, 3)},\"{x.TimeDilation}\",\"{x.Tolman}\",\"{x.Note}\""));

WriteCsv("g14_model_residuals.csv",
    "model,cid,z,mu_obs,sigma_mu,mu_pred,residual,high_z",
    g14.Residuals.Select(x =>
        $"{x.Model},{x.Cid},{F(x.Z, 6)},{F(x.MuObs, 5)},{F(x.SigmaMu, 5)},{F(x.MuPred, 5)},{F(x.Residual, 5)},{(x.HighZ ? 1 : 0)}"));

Console.WriteLine();
Console.WriteLine("G14_CosmologyNoExpansion (Pantheon+SH0ES SNe Ia; Data: " + g14.DataDirectory + ")");
Console.WriteLine($"   parsed: {g14.N} SNe ({g14.NUniqueCid} unique CIDs), z in [{F(g14.ZMin, 5)}, {F(g14.ZMax, 5)}], high-z (z>0.5) = {g14.NHighZ}, median sigma_mu = {F(g14.MedianSigmaMu, 4)} mag");
Console.WriteLine("   model          k   H0        Omega_m   beta     chi2        dof    chi2/dof  RMS      RMS_hi   mean_hi   max|res|hi  AIC       BIC");
foreach (var x in g14.Fits)
    Console.WriteLine($"   {x.Model,-13} {x.K,2}  {F(x.H0, 3),7}  {F(x.OmegaM, 4),7}  {F(x.Beta, 4),6}  {F(x.Chi2, 3),10}  {x.Dof,5}  {F(x.Chi2Red, 4),8}  {F(x.Rms, 4),7}  {F(x.RmsHighZ, 4),7}  {F(x.MeanHighZResidual, 4),8}  {F(x.MaxAbsHighZResidual, 3),9}  {F(x.Aic, 2),8}  {F(x.Bic, 2),8}");

// =====================================================================================================
// 21. G15: expanding geometry + Gflux time-deficit (hybrid EdS / LCDM)
// =====================================================================================================
var g15 = Gflux.Core.Experiments.G15_ExpandingTimeDeficit.Run();

WriteCsv("g15_hybrid_fits.csv",
    "model,k,H0_km_s_Mpc,Omega_m,gamma,chi2,dof,chi2_per_dof,rms_mag,rms_high_z,mean_high_z_residual,max_abs_high_z_residual,AIC,BIC,age_Gyr,tolman_factor_z1,tolman_factor_z2,note",
    g15.Fits.Select(x =>
        $"{x.Model},{x.K},{F(x.H0, 4)},{F(x.OmegaM, 6)},{F(x.Gamma, 6)},{F(x.Chi2, 5)},{x.Dof},{F(x.Chi2Red, 6)},{F(x.Rms, 6)},{F(x.RmsHighZ, 6)},{F(x.MeanHighZResidual, 6)},{F(x.MaxAbsHighZResidual, 4)},{F(x.Aic, 3)},{F(x.Bic, 3)},{F(x.AgeGyr, 4)},{F(x.TolmanFactorZ1, 5)},{F(x.TolmanFactorZ2, 5)},\"{x.Note}\""));

WriteCsv("g15_hybrid_residuals.csv",
    "model,cid,z,mu_obs,sigma_mu,mu_pred,residual,high_z",
    g15.Residuals.Select(x =>
        $"{x.Model},{x.Cid},{F(x.Z, 6)},{F(x.MuObs, 5)},{F(x.SigmaMu, 5)},{F(x.MuPred, 5)},{F(x.Residual, 5)},{(x.HighZ ? 1 : 0)}"));

Console.WriteLine();
Console.WriteLine("G15_ExpandingTimeDeficit (expanding geometry + Gflux time-deficit; Data: " + g15.DataDirectory + ")");
Console.WriteLine($"   parsed: {g15.N} SNe ({g15.NUniqueCid} unique CIDs), z in [{F(g15.ZMin, 5)}, {F(g15.ZMax, 5)}], high-z (z>0.5) = {g15.NHighZ}, median sigma_mu = {F(g15.MedianSigmaMu, 4)} mag");
Console.WriteLine("   model          k   H0        Omega_m   gamma    chi2        dof    chi2/dof  RMS      RMS_hi   mean_hi   max|res|hi  AIC       BIC       age[Gyr]  Tolman(z1)  Tolman(z2)");
foreach (var x in g15.Fits)
    Console.WriteLine($"   {x.Model,-13} {x.K,2}  {F(x.H0, 3),7}  {F(x.OmegaM, 4),7}  {F(x.Gamma, 4),6}  {F(x.Chi2, 3),10}  {x.Dof,5}  {F(x.Chi2Red, 4),8}  {F(x.Rms, 4),7}  {F(x.RmsHighZ, 4),7}  {F(x.MeanHighZResidual, 4),8}  {F(x.MaxAbsHighZResidual, 3),9}  {F(x.Aic, 2),8}  {F(x.Bic, 2),8}  {F(x.AgeGyr, 3),8}  {F(x.TolmanFactorZ1, 4),10}  {F(x.TolmanFactorZ2, 4),10}");

// =====================================================================================================
// 22. G17: optical medium metric from one scalar energy/information field
// =====================================================================================================
var g17 = Gflux.Core.Experiments.G17_OpticalMediumMetric.Run();

WriteCsv("g17_optical_medium.csv",
    "b_over_rs,alpha_time_deficit,alpha_iso,alpha_sat_r0_0.01,alpha_sat_r0_0.1,alpha_sat_r0_0.5,alpha_gr,alpha_soldner,ratio_iso_to_gr,ratio_iso_to_soldner,ratio_time_to_soldner,ratio_time_to_iso",
    g17.Deflection.Select(x =>
        $"{F(x.B, 1)},{F(x.AlphaTimeDeficit, 9)},{F(x.AlphaIso, 9)},{F(x.AlphaSat001, 9)},{F(x.AlphaSat01, 9)},{F(x.AlphaSat05, 9)},{F(x.AlphaGr, 9)},{F(x.AlphaSoldner, 9)},{F(x.RatioIsoToGr, 8)},{F(x.RatioIsoToSoldner, 8)},{F(x.RatioTimeToSoldner, 8)},{F(x.RatioTimeToIso, 8)}"));

WriteCsv("g17_shapiro_delay.csv",
    "b_over_rs,field,r1_over_rs,r2_over_rs,one_way_excess_rs,round_trip_excess_rs,gr_one_way_formula_rs,gr_round_trip_formula_rs,round_trip_ratio,relative_residual",
    g17.Shapiro.Select(x =>
        $"{F(x.B, 1)},{x.Field},{F(g17.ShapiroR, 1)},{F(g17.ShapiroR, 1)},{F(x.OneWayExcess, 8)},{F(x.RoundTripExcess, 8)},{F(x.GrOneWayFormula, 8)},{F(x.GrRoundTripFormula, 8)},{F(x.RoundTripRatio, 8)},{E(x.RelativeResidual, 4)}"));

WriteCsv("g17_photon_sphere.csv",
    "field,r0_over_rs,photon_sphere_radius_rs,b_crit_rs,shift_from_gr_rs,relative_shift,n_at_center",
    g17.PhotonSphere.Select(x =>
        $"{x.Field},{F(x.R0, 3)},{F(x.PhotonSphereRadius, 7)},{F(x.BCrit, 7)},{F(x.ShiftFromGr, 7)},{E(x.RelativeShift, 4)},{E(x.NAtCenter, 4)}"));

Console.WriteLine();
Console.WriteLine("G17_OpticalMediumMetric (one scalar field as effective optical medium n(r); isotropic coordinates, r_s=1)");
Console.WriteLine($"   weak-field slope: (n_iso-1)/(r_s/r) at r=1000 = {F(g17.WeakFieldSlopeIso, 6)} (expect 1); time-deficit = {F(g17.WeakFieldSlopeTime, 6)} (expect 0.5)");
Console.WriteLine("   light deflection (Fermat geodesics of h=n^2 delta):");
Console.WriteLine("      b/r_s   time_def     iso          sat0.01      sat0.1       sat0.5       GR           Soldner    iso/Soldner  time/Soldner  time/iso");
foreach (var x in g17.Deflection)
    Console.WriteLine($"      {F(x.B, 0),5}  {F(x.AlphaTimeDeficit, 9)}  {F(x.AlphaIso, 9)}  {F(x.AlphaSat001, 9)}  {F(x.AlphaSat01, 9)}  {F(x.AlphaSat05, 9)}  {F(x.AlphaGr, 9)}  {F(x.AlphaSoldner, 9)}  {F(x.RatioIsoToSoldner, 8)}  {F(x.RatioTimeToSoldner, 8)}  {F(x.RatioTimeToIso, 8)}");
Console.WriteLine("   Shapiro delay (one-way excess and round-trip 2x; R1=R2=1e5 r_s; GR formula: log one-way r_s ln(4R1R2/b^2), round-trip 2 r_s ln):");
Console.WriteLine("      b/r_s  field          one_way      round_trip   gr_one_way   gr_round_trip  round/GR    residual");
foreach (var x in g17.Shapiro)
    Console.WriteLine($"      {F(x.B, 0),5}  {x.Field,-13}  {F(x.OneWayExcess, 7)}  {F(x.RoundTripExcess, 7)}  {F(x.GrOneWayFormula, 7)}  {F(x.GrRoundTripFormula, 7)}  {F(x.RoundTripRatio, 7)}  {E(x.RelativeResidual, 3)}");
Console.WriteLine("   photon sphere (min of r*n(r)) and critical impact parameter b_crit:");
Console.WriteLine("      field               r0/rs    r_ph        b_crit        shift_from_GR   rel_shift   n(0)");
foreach (var x in g17.PhotonSphere)
    Console.WriteLine($"      {x.Field,-18}  {F(x.R0, 3),5}  {F(x.PhotonSphereRadius, 7)}  {F(x.BCrit, 7)}  {F(x.ShiftFromGr, 7),13}   {E(x.RelativeShift, 3)}   {E(x.NAtCenter, 3)}");

// =====================================================================================================
// 23. G18: Bullet Cluster 2D lensing toy model (baryonic vs IR-boosted vs CDM)
// =====================================================================================================
var g18 = Gflux.Core.Experiments.G18_BulletClusterLensing.Run();

WriteCsv("g18_bullet_profile_x.csv",
    "x_kpc,kappa_bar,kappa_mond,kappa_cdm,alpha_bar_x_kpc,alpha_eff_x_kpc",
    g18.Profile.Select(x =>
        $"{F(x.X, 1)},{F(x.KappaBar, 6)},{F(x.KappaMond, 6)},{F(x.KappaCdm, 6)},{F(x.AlphaBarX, 6)},{F(x.AlphaEffX, 6)}"));

WriteCsv("g18_bullet_summary.csv",
    "model,peak_left_x_kpc,peak_right_x_kpc,gas_left_x_kpc,gas_right_x_kpc,galaxy_left_x_kpc,galaxy_right_x_kpc,peak_left_minus_gas,peak_right_minus_gas,peak_left_minus_galaxy,peak_right_minus_galaxy,peak_left_kappa,peak_right_kappa,peak_left_over_bar,peak_right_over_bar,M_lens_over_M_bar_left,M_lens_over_M_bar_right",
    g18.Models.Select(x =>
        $"{x.Model},{F(x.PeakLeftX, 3)},{F(x.PeakRightX, 3)},{F(x.GasLeftX, 1)},{F(x.GasRightX, 1)},{F(x.GalaxyLeftX, 1)},{F(x.GalaxyRightX, 1)},{F(x.PeakLeftOffsetFromGas, 3)},{F(x.PeakRightOffsetFromGas, 3)},{F(x.PeakLeftOffsetFromGalaxy, 3)},{F(x.PeakRightOffsetFromGalaxy, 3)},{F(x.PeakLeftKappa, 5)},{F(x.PeakRightKappa, 5)},{F(x.PeakLeftOverBar, 5)},{F(x.PeakRightOverBar, 5)},{F(x.MLensOverMBarLeft, 5)},{F(x.MLensOverMBarRight, 5)}"));

Console.WriteLine();
Console.WriteLine($"G18_BulletClusterLensing (2D projected Plummer toy model; Sigma_crit={E(g18.SigmaCrit, 3)} Msun/kpc^2, a0={E(g18.A0, 3)} m/s^2, aperture R={F(g18.ApertureRadius, 0)} kpc)");
Console.WriteLine($"   gas peaks x = {F(g18.GasLeftX, 0)}, {F(g18.GasRightX, 0)} kpc; galaxy peaks x = {F(g18.GalaxyLeftX, 0)}, {F(g18.GalaxyRightX, 0)} kpc");
Console.WriteLine("   model                 peakL     peakR    off_gas_L off_gas_R off_gal_L off_gal_R  kappaL   kappaR   kappaL/bar kappaR/bar  Mlens/Mbar_L Mlens/Mbar_R");
foreach (var x in g18.Models)
    Console.WriteLine($"   {x.Model,-21} {F(x.PeakLeftX, 2),8}  {F(x.PeakRightX, 2),8}  {F(x.PeakLeftOffsetFromGas, 3),9}  {F(x.PeakRightOffsetFromGas, 3),9}  {F(x.PeakLeftOffsetFromGalaxy, 3),8}  {F(x.PeakRightOffsetFromGalaxy, 3),8}  {F(x.PeakLeftKappa, 4),7}  {F(x.PeakRightKappa, 4),7}  {F(x.PeakLeftOverBar, 4),10}  {F(x.PeakRightOverBar, 4),10}  {F(x.MLensOverMBarLeft, 4),11}  {F(x.MLensOverMBarRight, 4),11}");

// =====================================================================================================
// 24. G19: BAO cosmic ruler test of the G14/G15 models
// =====================================================================================================
var g19 = Gflux.Core.Experiments.G19_BAOSoundHorizon.Run();

WriteCsv("g19_bao_fits.csv",
    "model,H0_km_s_Mpc,Omega_m,gamma,beta,chi2_fixed_rd,dof_fixed,chi2_per_dof_fixed,free_rd_Mpc,chi2_free_rd,dof_free,chi2_per_dof_free,F_AP_z0.5,F_AP_z1.5,F_AP_z2.3,F_AP_rel_z0.5,F_AP_rel_z1.5,F_AP_rel_z2.3,note",
    g19.Models.Select(x =>
        $"{x.Model},{F(x.H0, 4)},{F(x.OmegaM, 6)},{F(x.Gamma, 6)},{F(x.Beta, 6)},{F(x.Chi2Fixed, 4)},{x.DofFixed},{F(x.Chi2FixedRed, 4)},{F(x.FreeRd, 4)},{F(x.Chi2Free, 4)},{x.DofFree},{F(x.Chi2FreeRed, 4)},{F(x.Fap05, 5)},{F(x.Fap15, 5)},{F(x.Fap23, 5)},{E(x.FapRel05, 4)},{E(x.FapRel15, 4)},{E(x.FapRel23, 4)},\"{x.Note}\""));

WriteCsv("g19_bao_residuals.csv",
    "model,z,observable,value,sigma,pred_fixed,frac_residual_fixed,pred_free,frac_residual_free,pull_free",
    g19.Residuals.Select(x =>
        $"{x.Model},{F(x.Z, 3)},{x.Observable},{F(x.Value, 4)},{F(x.Sigma, 4)},{F(x.PredFixed, 5)},{F(x.FracResidualFixed, 5)},{F(x.PredFree, 5)},{F(x.FracResidualFree, 5)},{F(x.PullFree, 4)}"));

Console.WriteLine();
Console.WriteLine($"G19_BAOSoundHorizon (self-contained representative BAO table: {g19.Data.Length} measurements, z=0.15..2.33; r_d={F(g19.StandardRd, 2)} Mpc)");
Console.WriteLine("   model                     H0      Om      gamma   chi2_fix(dof) chi2/dof  free_rd   chi2_free(dof) chi2/dof   F_AP(0.5)  F_AP(1.5)  F_AP(2.3)   rel(0.5/1.5/2.3)");
foreach (var x in g19.Models)
    Console.WriteLine($"   {x.Model,-24} {F(x.H0, 3),7}  {F(x.OmegaM, 4),6}  {F(x.Gamma, 4),6}  {F(x.Chi2Fixed, 2),11} ({x.DofFixed,2})  {F(x.Chi2FixedRed, 2),7}  {F(x.FreeRd, 3),8}  {F(x.Chi2Free, 2),13} ({x.DofFree,2})  {F(x.Chi2FreeRed, 3),7}  {F(x.Fap05, 4),9}  {F(x.Fap15, 4),9}  {F(x.Fap23, 4),9}   {E(x.FapRel05, 2)}/{E(x.FapRel15, 2)}/{E(x.FapRel23, 2)}");
Console.WriteLine($"   BAO-fitted gamma for D_H[1+gamma z/(1+z)]: gamma={F(g19.BestBaoGammaDhF, 4)}, chi2_free={F(g19.BestBaoChi2DhF, 3)} (dof 14)");
Console.WriteLine($"   BAO-fitted gamma for D_H/[1+gamma z/(1+z)]: gamma={F(g19.BestBaoGammaDhDivF, 4)}, chi2_free={F(g19.BestBaoChi2DhDivF, 3)} (dof 14)");

// =====================================================================================================
// 25. G20: Weak Equivalence Principle on a discrete time-budget lattice
// =====================================================================================================
var g20 = Gflux.Core.Experiments.G20_EmergentEquivalence.Run();

WriteCsv("g20_wep_trajectories.csv",
    "h,mu,time,centroid_x,energy_rel_drift,charge_rel_drift",
    g20.Trajectories.Select(x =>
        $"{F(x.H, 3)},{F(x.Mu, 1)},{F(x.Time, 4)},{F(x.Centroid, 10)},{E(x.EnergyRelDrift, 3)},{E(x.ChargeRelDrift, 3)}"));

WriteCsv("g20_eotvos_convergence.csv",
    "h,mu_h_max,accel_mu1,accel_mu2,accel_mu4,pred_accel,pred_log_accel,pred_newton,ratio_mu1,ratio_mu2,ratio_mu4,eta12,eta14,eta24,max_energy_drift,max_charge_drift",
    g20.Refinement.Select(x =>
        $"{F(x.H, 3)},{F(x.MuHMax, 2)},{E(x.AccelMu1, 6)},{E(x.AccelMu2, 6)},{E(x.AccelMu4, 6)},{E(x.PredAccel, 6)},{E(x.PredLogAccel, 6)},{E(x.PredNewton, 6)},{F(x.RatioMu1, 6)},{F(x.RatioMu2, 6)},{F(x.RatioMu4, 6)},{E(x.Eta12, 4)},{E(x.Eta14, 4)},{E(x.Eta24, 4)},{E(x.MaxEnergyDrift, 3)},{E(x.MaxChargeDrift, 3)}"));

Console.WriteLine();
Console.WriteLine($"G20_EmergentEquivalence (1D time-budget lattice, r_s=1, r0={F(g20.R0, 0)}, x0={F(g20.X0, 0)}, sigma={F(g20.Sigma, 0)}, T={F(g20.T, 0)})");
Console.WriteLine($"   alpha0={F(g20.Alpha0, 7)}, alpha'={E(g20.AlphaPrime0, 4)}; a_pred=-alpha alpha'={E(g20.APred, 4)}, -dln(alpha)/dx={E(g20.APredLog, 4)}, -grad Phi={E(g20.APredNewton, 4)} m/s^2");
Console.WriteLine("   h      mu*h_max  a(mu=1)       a(mu=2)       a(mu=4)       a/pred(1/2/4)             eta12       eta14       eta24       max|dE/E|   max|dQ/Q|");
foreach (var x in g20.Refinement)
    Console.WriteLine($"   {F(x.H, 3),-6} {F(x.MuHMax, 2),6}  {E(x.AccelMu1, 5)}  {E(x.AccelMu2, 5)}  {E(x.AccelMu4, 5)}  {F(x.RatioMu1, 5)}/{F(x.RatioMu2, 5)}/{F(x.RatioMu4, 5)}   {E(x.Eta12, 3)}  {E(x.Eta14, 3)}  {E(x.Eta24, 3)}  {E(x.MaxEnergyDrift, 2)}  {E(x.MaxChargeDrift, 2)}");
Console.WriteLine($"   finest h={F(g20.Refinement[^1].H, 3)}: eta12={E(g20.FinestEta12, 3)}, eta14={E(g20.FinestEta14, 3)}, eta24={E(g20.FinestEta24, 3)}; eta14 scaling exponent (0.5->0.25) = {F(g20.Eta14ScalingExponent, 3)}");
Console.WriteLine($"   massless pulse (mu=0, k0={F(g20.MasslessK0, 2)}, h=0.5, T=30): speed={F(g20.MasslessSpeed, 5)} vs alpha0={F(g20.MasslessAlpha, 5)} (lattice group speed {F(g20.MasslessPredSpeed, 5)}), displacement={F(g20.MasslessDisplacement, 4)}, max|dE/E|={E(g20.MasslessEnergyDrift, 2)}");

// =====================================================================================================
// 26. G21: dynamical information field — Bullet Cluster regimes and two-branch superposition
// =====================================================================================================
var g21 = Gflux.Core.Experiments.G21_InformationFieldDynamics.Run();

WriteCsv("g21_bullet_info_regimes.csv",
    "regime,tau_Myr,peak_left_x_kpc,peak_right_x_kpc,gas_left_x_kpc,gas_right_x_kpc,galaxy_left_x_kpc,galaxy_right_x_kpc,offset_gas_left,offset_gas_right,offset_galaxy_left,offset_galaxy_right,info_over_bar_left,info_over_bar_right,M_lens_over_M_bar_left,M_lens_over_M_bar_right,note",
    g21.BulletRows.Select(x =>
        $"{x.Regime},{F(x.TauMyr, 3)},{F(x.PeakLeftX, 3)},{F(x.PeakRightX, 3)},{F(x.GasLeftX, 1)},{F(x.GasRightX, 1)},{F(x.GalaxyLeftX, 1)},{F(x.GalaxyRightX, 1)},{F(x.OffsetGasLeft, 3)},{F(x.OffsetGasRight, 3)},{F(x.OffsetGalaxyLeft, 3)},{F(x.OffsetGalaxyRight, 3)},{F(x.InfoOverBarLeft, 5)},{F(x.InfoOverBarRight, 5)},{F(x.MLensOverBarLeft, 5)},{F(x.MLensOverBarRight, 5)},\"{x.Note}\""));

WriteCsv("g21_superposition_info.csv",
    "kind,t,probe_I,phase_causal,phase_instant,probe_rho_instant,probe_cross_term,metric,value,note",
    g21.Superposition.Select(x =>
        $"time,{F(x.Time, 4)},{F(x.ProbeI, 6)},{F(x.PhaseCausal, 6)},{F(x.PhaseInstant, 6)},{F(x.ProbeRhoInstant, 8)},{E(x.ProbeCrossTerm, 4)},,\"probe at x=0\"")
        .Concat(new[]
        {
            $"summary,,,{F(g21.PhaseCausalBefore, 6)},{F(g21.PhaseInstantBefore, 6)},,,t_share,{F(g21.TShare, 3)},\"2L/c\"",
            $"summary,,,,,,,,t_arrival,{F(g21.TArrival, 3)},\"L/c probe first signal\"",
            $"summary,{F(2.0, 4)},{E(g21.ProbeCausalI_Before, 4)},{F(g21.PhaseCausalBefore, 6)},{F(g21.PhaseInstantBefore, 6)},,,probe_I_before_arrival,{E(g21.ProbeCausalI_Before, 4)},\"t=2 < L/c\"",
            $"summary,{F(7.0, 4)},{F(g21.ProbeCausalI_BeforeTShare, 6)},{F(g21.PhaseCausalBeforeTShare, 6)},{F(g21.PhaseInstantBeforeTShare, 6)},,,phase_before_t_share,{F(g21.PhaseCausalBeforeTShare, 6)},\"t=7 < 2L/c\"",
            $"summary,{F(12.0, 4)},{F(g21.ProbeCausalI_AfterTShare, 6)},{F(g21.PhaseCausalAfterTShare, 6)},{F(g21.PhaseInstantAfterTShare, 6)},,,phase_after_t_share,{F(g21.PhaseCausalAfterTShare, 6)},\"t=12 > 2L/c\"",
            $"summary,,,,,,,linearity_residual_causal,{E(g21.LinearityResidualCausal, 4)},\"max|I(A+B)-I(A)-I(B)|\"",
            $"summary,,,,,,,probe_cross_fraction,{F(g21.ProbeCrossFraction, 4)},\"instantaneous interference fraction at probe\"",
            $"summary,,,,,,,instant_cross_integral,{E(g21.InstantCrossIntegral, 4)},\"integral of cross term\"",
            $"summary,,,,,,,phi_instant_probe,{F(g21.PhiInstantProbe, 5)},\"1D Poisson potential at x=0\"",
        }));

Console.WriteLine();
Console.WriteLine("G21_InformationFieldDynamics (Bullet cluster dynamical I(x,t) + microscopic two-branch causal sharing)");
Console.WriteLine($"   Bullet collision t_coll={F(g21.CollisionTimeMyr, 0)} Myr, v={F(g21.CrossingSpeedKpcPerMyr, 1)} kpc/Myr; causal tau=L/c={F(g21.TauCausalMyr, 3)} Myr");
Console.WriteLine("   regime                 tau     peakL     peakR    off_gas_L off_gas_R off_gal_L off_gal_R  I/bar_L  I/bar_R  Mlens/Mbar_L Mlens/Mbar_R");
foreach (var x in g21.BulletRows)
    Console.WriteLine($"   {x.Regime,-21} {F(x.TauMyr, 2),6}  {F(x.PeakLeftX, 2),7}  {F(x.PeakRightX, 2),7}  {F(x.OffsetGasLeft, 2),8}  {F(x.OffsetGasRight, 2),8}  {F(x.OffsetGalaxyLeft, 2),8}  {F(x.OffsetGalaxyRight, 2),8}  {F(x.InfoOverBarLeft, 4),7}  {F(x.InfoOverBarRight, 4),7}  {F(x.MLensOverBarLeft, 4),10}  {F(x.MLensOverBarRight, 4),10}");
Console.WriteLine($"   microscopic: L={F(g21.L, 1)}, c={F(g21.C, 1)}, sigma={F(g21.MicroSigma, 2)}; t_first_arrival=L/c={F(g21.TArrival, 3)}, t_share=2L/c={F(g21.TShare, 3)}");
Console.WriteLine($"   probe x=0: rho_instant={E(g21.ProbeRhoInstant, 4)}, cross_term={E(g21.ProbeCrossTerm, 4)} (fraction {F(g21.ProbeCrossFraction, 3)}), Phi_inst={F(g21.PhiInstantProbe, 5)}");
Console.WriteLine($"   causal I_probe: t=2 -> {E(g21.ProbeCausalI_Before, 4)}, t=7 -> {F(g21.ProbeCausalI_BeforeTShare, 5)}, t=12 -> {F(g21.ProbeCausalI_AfterTShare, 5)}");
Console.WriteLine($"   probe phase: causal t=2 {E(g21.PhaseCausalBefore, 4)}, t=7 {F(g21.PhaseCausalBeforeTShare, 5)}, t=12 {F(g21.PhaseCausalAfterTShare, 5)}; instant t=2 {E(g21.PhaseInstantBefore, 4)}, t=7 {F(g21.PhaseInstantBeforeTShare, 5)}, t=12 {F(g21.PhaseInstantAfterTShare, 5)}");
Console.WriteLine($"   linearity: max|I(A+B)-I(A)-I(B)| = {E(g21.LinearityResidualCausal, 3)}; instantaneous interference cross integral = {E(g21.InstantCrossIntegral, 3)}, probe cross fraction = {F(g21.ProbeCrossFraction, 3)}");

// =====================================================================================================
// 27. G22: two-phase information field — Bullet shock melting, Solar System suppression, radial galaxy profile
// =====================================================================================================
var g22 = Gflux.Core.Experiments.G22_PhaseTransitionInfoField.Run();

WriteCsv("g22_bullet_phase_transition.csv",
    "transition,p,q,T_shock_over_Tc,peak_left_x_kpc,peak_right_x_kpc,gas_left_x_kpc,gas_right_x_kpc,galaxy_left_x_kpc,galaxy_right_x_kpc,offset_gas_left,offset_gas_right,offset_galaxy_left,offset_galaxy_right,phi_gas_left,phi_gas_right,phi_galaxy_left,phi_galaxy_right,info_over_bar_left,info_over_bar_right,M_lens_over_M_bar_left,M_lens_over_M_bar_right,note",
    g22.BulletRows.Select(x =>
        $"{x.Transition},{x.P},{x.Q},{F(x.TShockOverTc, 2)},{F(x.PeakLeftX, 3)},{F(x.PeakRightX, 3)},{F(x.GasLeftX, 1)},{F(x.GasRightX, 1)},{F(x.GalaxyLeftX, 1)},{F(x.GalaxyRightX, 1)},{F(x.OffsetGasLeft, 3)},{F(x.OffsetGasRight, 3)},{F(x.OffsetGalaxyLeft, 3)},{F(x.OffsetGalaxyRight, 3)},{F(x.PhiGasLeft, 5)},{F(x.PhiGasRight, 5)},{F(x.PhiGalaxyLeft, 5)},{F(x.PhiGalaxyRight, 5)},{F(x.InfoOverBarLeft, 5)},{F(x.InfoOverBarRight, 5)},{F(x.MLensOverBarLeft, 5)},{F(x.MLensOverBarRight, 5)},\"{x.Note}\""));

WriteCsv("g22_radial_phase_profile.csv",
    "r_kpc,acceleration_m_s2,phi_smooth_p1,phi_sharp_p4,velocity_smooth_km_s,velocity_sharp_km_s",
    g22.RadialRows.Select(x =>
        $"{F(x.R_Kpc, 3)},{E(x.Acceleration, 5)},{F(x.PhiSmooth, 6)},{F(x.PhiSharp, 6)},{F(x.VelocitySmoothKmS, 4)},{F(x.VelocitySharpKmS, 4)}"));

Console.WriteLine();
Console.WriteLine($"G22_PhaseTransitionInfoField (order parameter phi=1/(1+(a/a0)^p)*1/(1+(T/Tc)^q), a0={E(g22.A0, 2)} m/s^2; cluster smoothing R_c={F(g22.ClusterScaleKpc, 0)} kpc)");
Console.WriteLine("   transition T_shock/Tc   peakL     peakR     phi_gas_L/R        phi_gal_L/R        off_gas_L/R      off_gal_L/R      Mlens/Mbar_L/R");
foreach (var x in g22.BulletRows)
    Console.WriteLine($"   {x.Transition,-10} {F(x.TShockOverTc, 2),8}  {F(x.PeakLeftX, 2),7}  {F(x.PeakRightX, 2),7}  {F(x.PhiGasLeft, 4)}/{F(x.PhiGasRight, 4)}  {F(x.PhiGalaxyLeft, 4)}/{F(x.PhiGalaxyRight, 4)}  {F(x.OffsetGasLeft, 2)}/{F(x.OffsetGasRight, 2)}  {F(x.OffsetGalaxyLeft, 2)}/{F(x.OffsetGalaxyRight, 2)}    {F(x.MLensOverBarLeft, 3)}/{F(x.MLensOverBarRight, 3)}");
Console.WriteLine("   Solar System around 1 Msun (ambient T=2.725 K, T_c=1e7 K):");
foreach (var x in g22.SolarRows)
    Console.WriteLine($"     {x.Location,-20} a={E(x.Accel, 4)} m/s^2 (a/a0={E(x.AccelOverA0, 4)}), phi_smooth(p=1)={E(x.PhiSmooth, 4)}, phi_sharp(p=4)={E(x.PhiSharp, 4)} — {x.Note}");
Console.WriteLine($"   Galaxy radial toy: M_star={F(g22.StarMassMsun / 1e10, 1)}e10 Msun (rc={F(g22.StarCoreKpc, 1)} kpc) + M_diff={F(g22.DiffuseMassMsun / 1e10, 1)}e10 Msun (rc={F(g22.DiffuseCoreKpc, 1)} kpc); r50={F(g22.RadialR50Kpc, 2)} kpc");
Console.WriteLine($"     transition width (phi 0.1-0.9): p=1 {F(g22.RadialWidthP1Kpc, 2)} kpc, p=4 {F(g22.RadialWidthP4Kpc, 2)} kpc; max|d2v/dr2| [4,10] kpc: p=1 {F(g22.RadialMaxCurvatureP1, 3)}, p=4 {F(g22.RadialMaxCurvatureP4, 3)} km/s/kpc^2");
Console.WriteLine($"     flat rotation [8,80] kpc: p=1 {F(g22.RadialFlatVMinP1, 2)}-{F(g22.RadialFlatVMaxP1, 2)} km/s; p=4 {F(g22.RadialFlatVMinP4, 2)}-{F(g22.RadialFlatVMaxP4, 2)} km/s");

// =====================================================================================================
// 28. G23: dynamic exponent screening p(rho), q(R) across Solar System, galaxy profile and Bullet Cluster
// =====================================================================================================
var g23 = Gflux.Core.Experiments.G23_DynamicExponentScreening.Run();

WriteCsv("g23_dynamic_screening_summary.csv",
    "rho_s_name,rho_s_kg_m3,solar_p_1AU,solar_p_30AU,solar_phi_30AU,galaxy_p_min,galaxy_p_max,galaxy_width_kpc,galaxy_max_curvature_km_s_kpc2,galaxy_flat_v_min_km_s,galaxy_flat_v_max_km_s,bullet_p_gas_left,bullet_q_gas_left,bullet_p_galaxy_left,bullet_q_galaxy_left,bullet_phi_gas_T5,bullet_max_galaxy_offset_kpc,bullet_MLens_over_Mbar_left,bullet_MLens_over_Mbar_right,solar_pass,galaxy_pass,bullet_pass,all_pass,note",
    g23.SensitivityRows.Select(x =>
        $"{x.RhoSName},{E(x.RhoS, 2)},{F(x.SolarP1AU, 5)},{F(x.SolarP30AU, 5)},{E(x.SolarPhi30AU, 4)},{F(x.GalaxyPMin, 5)},{F(x.GalaxyPMax, 5)},{F(x.GalaxyWidthKpc, 3)},{F(x.GalaxyMaxCurvature, 4)},{F(x.GalaxyFlatVMin, 3)},{F(x.GalaxyFlatVMax, 3)},{F(x.BulletPGasLeft, 5)},{F(x.BulletQGasLeft, 4)},{F(x.BulletPGalaxyLeft, 5)},{F(x.BulletQGalaxyLeft, 4)},{E(x.BulletPhiGasT5, 4)},{F(x.BulletMaxGalaxyOffset, 4)},{F(x.BulletMLensOverBarLeft, 4)},{F(x.BulletMLensOverBarRight, 4)},{x.SolarPass},{x.GalaxyPass},{x.BulletPass},{x.AllPass},\"{x.Note}\""));

WriteCsv("g23_radial_dynamic_profile.csv",
    "rho_s_kg_m3,r_kpc,acceleration_m_s2,density_kg_m3,p_dynamic,q_dynamic,phi_dynamic,velocity_km_s",
    g23.RadialRows.Select(x =>
        $"{E(g23.SweetRhoS, 2)},{F(x.R_Kpc, 3)},{E(x.Acceleration, 5)},{E(x.Density, 4)},{F(x.P, 5)},{F(x.Q, 5)},{F(x.Phi, 6)},{F(x.VelocityKmS, 4)}"));

WriteCsv("g23_bullet_dynamic.csv",
    "rho_s_name,rho_s_kg_m3,T_shock_over_Tc,peak_left_x_kpc,peak_right_x_kpc,gas_left_x_kpc,gas_right_x_kpc,galaxy_left_x_kpc,galaxy_right_x_kpc,offset_gas_left,offset_gas_right,offset_galaxy_left,offset_galaxy_right,phi_gas_left,phi_gas_right,phi_galaxy_left,phi_galaxy_right,p_gas_left,p_gas_right,p_galaxy_left,p_galaxy_right,q_gas_left,q_gas_right,q_galaxy_left,q_galaxy_right,info_over_bar_left,info_over_bar_right,M_lens_over_M_bar_left,M_lens_over_M_bar_right,note",
    g23.BulletRows.Select(x =>
        $"{x.RhoSName},{E(x.RhoS, 2)},{F(x.TShockOverTc, 2)},{F(x.PeakLeftX, 3)},{F(x.PeakRightX, 3)},{F(x.GasLeftX, 1)},{F(x.GasRightX, 1)},{F(x.GalaxyLeftX, 1)},{F(x.GalaxyRightX, 1)},{F(x.OffsetGasLeft, 3)},{F(x.OffsetGasRight, 3)},{F(x.OffsetGalaxyLeft, 3)},{F(x.OffsetGalaxyRight, 3)},{F(x.PhiGasLeft, 5)},{F(x.PhiGasRight, 5)},{F(x.PhiGalaxyLeft, 5)},{F(x.PhiGalaxyRight, 5)},{F(x.PGasLeft, 5)},{F(x.PGasRight, 5)},{F(x.PGalaxyLeft, 5)},{F(x.PGalaxyRight, 5)},{F(x.QGasLeft, 4)},{F(x.QGasRight, 4)},{F(x.QGalaxyLeft, 4)},{F(x.QGalaxyRight, 4)},{F(x.InfoOverBarLeft, 5)},{F(x.InfoOverBarRight, 5)},{F(x.MLensOverBarLeft, 5)},{F(x.MLensOverBarRight, 5)},\"{x.Note}\""));

Console.WriteLine();
Console.WriteLine($"G23_DynamicExponentScreening (p(rho)=1+3x/(1+x), x=(rho/rho_s)^{F(g23.Gamma, 1)}; q(R)=2+4y/(1+y), y=R/{F(g23.R0Kpc, 0)} kpc; a0={E(g23.A0, 2)} m/s^2)");
Console.WriteLine($"   strictly monotonic: p(rho)={g23.PStrictlyMonotonic}, q(R)={g23.QStrictlyMonotonic}");
Console.WriteLine("   rho_s      p(1AU) p(30AU) phi(30AU)   galaxy p-range   width   max|d2v|  flat v range       bullet p_gas q_gas p_gal q_gal  phi_gas(T5) maxOffGal  M/Mbar L/R       pass S/G/B");
foreach (var x in g23.SensitivityRows)
    Console.WriteLine($"   {x.RhoSName,-9} {F(x.SolarP1AU, 4)}  {F(x.SolarP30AU, 4)}  {E(x.SolarPhi30AU, 3)}   {F(x.GalaxyPMin, 3)}-{F(x.GalaxyPMax, 3)}   {F(x.GalaxyWidthKpc, 2),5}   {F(x.GalaxyMaxCurvature, 3),7}  {F(x.GalaxyFlatVMin, 2)}-{F(x.GalaxyFlatVMax, 2)} km/s    {F(x.BulletPGasLeft, 3)}   {F(x.BulletQGasLeft, 2)}    {F(x.BulletPGalaxyLeft, 3)}   {F(x.BulletQGalaxyLeft, 2)}   {E(x.BulletPhiGasT5, 3)}     {F(x.BulletMaxGalaxyOffset, 2)}     {F(x.BulletMLensOverBarLeft, 3)}/{F(x.BulletMLensOverBarRight, 3)}   {x.SolarPass}/{x.GalaxyPass}/{x.BulletPass}");
Console.WriteLine("   Solar System detail (enclosed mean-density proxy):");
foreach (var x in g23.SolarRows)
    Console.WriteLine($"     {x.RhoSName,-9} {x.Location,-20} rho={E(x.Density, 3)} kg/m^3 a={E(x.Accel, 3)} m/s^2 (a/a0={E(x.AccelOverA0, 3)}) p={F(x.P, 4)} q={F(x.Q, 4)} phi={E(x.Phi, 3)}");
Console.WriteLine($"   Galaxy radial sweet spot rho_s={E(g23.SweetRhoS, 1)}: r50={F(g23.RadialR50Kpc, 2)} kpc, p range {F(g23.RadialPMin, 3)}-{F(g23.RadialPMax, 3)}, width={F(g23.RadialWidthKpc, 2)} kpc, max|d2v/dr2|={F(g23.RadialMaxCurvature, 3)} km/s/kpc^2, flat v {F(g23.RadialFlatVMin, 2)}-{F(g23.RadialFlatVMax, 2)} km/s");
Console.WriteLine("   Bullet Cluster detail:");
Console.WriteLine("     rho_s      Tsh   peakL     peakR    off_gal_L/R     phi_gas_L/R       phi_gal_L/R      p_gas_L q_gas_L p_gal_L q_gal_L  Mlens/Mbar_L/R");
foreach (var x in g23.BulletRows)
    Console.WriteLine($"     {x.RhoSName,-9} {F(x.TShockOverTc, 2)}  {F(x.PeakLeftX, 2),7}  {F(x.PeakRightX, 2),7}  {F(x.OffsetGalaxyLeft, 2)}/{F(x.OffsetGalaxyRight, 2)}    {F(x.PhiGasLeft, 4)}/{F(x.PhiGasRight, 4)}  {F(x.PhiGalaxyLeft, 4)}/{F(x.PhiGalaxyRight, 4)}   {F(x.PGasLeft, 3)}    {F(x.QGasLeft, 2)}    {F(x.PGalaxyLeft, 3)}    {F(x.QGalaxyLeft, 2)}    {F(x.MLensOverBarLeft, 3)}/{F(x.MLensOverBarRight, 3)}");

// =====================================================================================================
// 29. G24: G23 dynamic exponent screening on the real SPARC rotation-curve sample
// =====================================================================================================
var g24 = Gflux.Core.Experiments.G24_SparcDynamicScreening.Run();

WriteCsv("g24_sparc_dynamic_comparison.csv",
    "galaxy,N_points,chi2_dof_g13,frac_rms_g13,max_curv_g13,chi2_dof_p4,frac_rms_p4,max_curv_p4,chi2_dof_g23,frac_rms_g23,max_curv_g23,p_min,p_max,p_inner,p_outer,R_outer_kpc,q_system",
    g24.GalaxyRows.Select(x =>
        $"{x.Galaxy},{x.NPoints},{F(x.Chi2G13, 5)},{F(x.FracRmsG13, 5)},{F(x.MaxCurvG13, 4)},{F(x.Chi2P4, 5)},{F(x.FracRmsP4, 5)},{F(x.MaxCurvP4, 4)},{F(x.Chi2G23, 5)},{F(x.FracRmsG23, 5)},{F(x.MaxCurvG23, 4)},{F(x.PMin, 6)},{F(x.PMax, 6)},{F(x.PInner, 6)},{F(x.POuter, 6)},{F(x.ROuterKpc, 4)},{F(x.QSystem, 5)}"));

WriteCsv("g24_sparc_rho_s_sweep.csv",
    "rho_s_name,rho_s_kg_m3,N_galaxies,median_chi2_dof,mean_chi2_dof,median_frac_rms,mean_frac_rms,median_max_curv,max_max_curv,p_min,p_max,p_inner_median,p_outer_median,q_system_min,q_system_max,beats_p4_count,beats_p4_fraction,matches_beats_g13_count,matches_beats_g13_fraction,note",
    g24.SweepRows.Select(x =>
        $"{x.RhoSName},{E(x.RhoS, 2)},{x.NGalaxies},{F(x.MedianChi2, 5)},{F(x.MeanChi2, 5)},{F(x.MedianFracRms, 5)},{F(x.MeanFracRms, 5)},{F(x.MedianMaxCurv, 4)},{F(x.MaxMaxCurv, 4)},{F(x.PMin, 6)},{F(x.PMax, 6)},{F(x.PInnerMedian, 6)},{F(x.POuterMedian, 6)},{F(x.QSystemMin, 4)},{F(x.QSystemMax, 4)},{x.BeatsP4Count},{F(x.BeatsP4Fraction, 5)},{x.MatchesBeatsG13Count},{F(x.MatchesBeatsG13Fraction, 5)},\"{x.Note}\""));

Console.WriteLine();
Console.WriteLine($"G24_SparcDynamicScreening (G23 p(rho),q(R) law on real SPARC; a0={E(g24.A0, 2)} m/s^2, rho_s sweet spot={E(g24.SweetRhoS, 1)} kg/m^3)");
Console.WriteLine($"   Data: {g24.DataDirectory}; external={g24.HasExternalData}; SPARC galaxies={g24.SparcGalaxies}, curve rows={g24.SparcCurveRows}, evaluated={g24.NGalaxies}");
Console.WriteLine("   model            median chi2/dof   mean chi2/dof   median fRMS   mean fRMS   median max|d2v/dr2|   max max|d2v/dr2|");
Console.WriteLine($"   G13 baseline      {F(g24.G13MedianChi2, 4),14}   {F(g24.G13MeanChi2, 4),13}   {F(g24.G13MedianFracRms, 4),10}   {F(g24.G13MeanFracRms, 4),8}   {F(g24.G13MedianMaxCurv, 3),18}   {F(g24.G13MaxMaxCurv, 3),16}");
Console.WriteLine($"   G22 sharp p=4     {F(g24.P4MedianChi2, 4),14}   {F(g24.P4MeanChi2, 4),13}   {F(g24.P4MedianFracRms, 4),10}   {F(g24.P4MeanFracRms, 4),8}   {F(g24.P4MedianMaxCurv, 3),18}   {F(g24.P4MaxMaxCurv, 3),16}");
Console.WriteLine($"   G23 dynamic       {F(g24.G23MedianChi2, 4),14}   {F(g24.G23MeanChi2, 4),13}   {F(g24.G23MedianFracRms, 4),10}   {F(g24.G23MeanFracRms, 4),8}   {F(g24.G23MedianMaxCurv, 3),18}   {F(g24.G23MaxMaxCurv, 3),16}");
Console.WriteLine($"   G23 p range {F(g24.G23PMin, 6)}-{F(g24.G23PMax, 4)}, p_inner median {F(g24.G23PInnerMedian, 4)}, p_outer median {F(g24.G23POuterMedian, 4)}, q_system {F(g24.G23QSystemMin, 3)}-{F(g24.G23QSystemMax, 3)}");
Console.WriteLine($"   G23 beats G22 sharp p=4: {g24.BeatsP4Count}/{g24.NGalaxies} ({F(g24.BeatsP4Fraction, 4)}); matches/beats G13: {g24.MatchesBeatsG13Count}/{g24.NGalaxies} ({F(g24.MatchesBeatsG13Fraction, 4)})");
Console.WriteLine("   rho_s sweep on real SPARC:");
Console.WriteLine("     rho_s      median chi2  mean chi2   med fRMS  mean fRMS  med curv  max curv  p range         p_in med  p_out med  beat p4  match G13");
foreach (var x in g24.SweepRows)
    Console.WriteLine($"     {x.RhoSName,-9} {F(x.MedianChi2, 4),11}  {F(x.MeanChi2, 4),9}  {F(x.MedianFracRms, 4),8}  {F(x.MeanFracRms, 4),9}  {F(x.MedianMaxCurv, 3),8}  {F(x.MaxMaxCurv, 3),8}  {F(x.PMin, 5)}-{F(x.PMax, 4)}  {F(x.PInnerMedian, 4),8}  {F(x.POuterMedian, 4),9}  {x.BeatsP4Count,3}/{x.NGalaxies}    {x.MatchesBeatsG13Count,3}/{x.NGalaxies}");

// =====================================================================================================
// 30. G25: SPARC outlier forensics — why G23 dynamic raised the mean while improving the median
// =====================================================================================================
var g25 = Gflux.Core.Experiments.G25_SparcOutlierForensics.Run();

WriteCsv("g25_sparc_outliers_top15.csv",
    "regression_rank,absolute_rank,galaxy,N_points,Vflat_km_s,Vmax_km_s,has_bulge,chi2_dof_g13,chi2_dof_p4,chi2_dof_g23,delta_chi2,fRMS_g13,fRMS_g23,p_inner,p_outer,q_system,r_worst_kpc,R_outer_kpc,worst_pull,worst_point_chi2_share,median_sigma_v,min_sigma_v,phi_inner,cause_hint",
    g25.TopRegressions.Select(x =>
        $"{x.RegressionRank},{x.AbsoluteRank},{x.Galaxy},{x.NPoints},{F(x.VFlatKmS, 3)},{F(x.VMaxKmS, 3)},{x.HasBulge},{F(x.Chi2G13, 5)},{F(x.Chi2P4, 5)},{F(x.Chi2G23, 5)},{F(x.DeltaChi2, 5)},{F(x.FracRmsG13, 5)},{F(x.FracRmsG23, 5)},{F(x.PInner, 5)},{F(x.POuter, 5)},{F(x.QSystem, 4)},{F(x.RWorstKpc, 3)},{F(x.ROuterKpc, 3)},{F(x.WorstPull, 4)},{F(x.WorstPointChi2Share, 5)},{F(x.MedianSigmaV, 3)},{F(x.MinSigmaV, 3)},{F(x.PhiInner, 5)},{x.CauseHint}"));

WriteCsv("g25_sparc_trimmed_means.csv",
    "trim_kind,trim_fraction,N_removed,N_remaining,mean_chi2_dof_g13,mean_chi2_dof_p4,mean_chi2_dof_g23,mean_delta_chi2,median_chi2_dof_g23,note",
    g25.TrimmedRows.Select(x =>
        $"{x.TrimKind},{F(x.TrimFraction, 2)},{x.NRemoved},{x.NRemaining},{F(x.MeanChi2G13, 5)},{F(x.MeanChi2P4, 5)},{F(x.MeanChi2G23, 5)},{F(x.MeanDelta, 5)},{F(x.MedianChi2G23, 5)},\"{x.Note}\""));

WriteCsv("g25_sparc_bucket_summary.csv",
    "bucket_type,bucket,N,median_chi2_g13,mean_chi2_g13,median_chi2_p4,mean_chi2_p4,median_chi2_g23,mean_chi2_g23,median_delta,mean_delta",
    g25.BucketRows.Select(x =>
        $"{x.BucketType},{x.Bucket},{x.N},{F(x.MedianChi2G13, 4)},{F(x.MeanChi2G13, 4)},{F(x.MedianChi2P4, 4)},{F(x.MeanChi2P4, 4)},{F(x.MedianChi2G23, 4)},{F(x.MeanChi2G23, 4)},{F(x.MedianDelta, 4)},{F(x.MeanDelta, 4)}"));

Console.WriteLine();
Console.WriteLine($"G25_SparcOutlierForensics (G24 SPARC sample: {g25.NGalaxies} galaxies; exact G13/G22/G23 models)");
Console.WriteLine($"   mean chi2/dof: G13={F(g25.MeanChi2G13, 4)}, G22 sharp={F(g25.MeanChi2P4, 4)}, G23 dynamic={F(g25.MeanChi2G23, 4)}; G23-G13 mean increase={F(g25.G23MeanIncrease, 4)}");
Console.WriteLine($"   median chi2/dof: G13={F(g25.MedianChi2G13, 4)}, G22 sharp={F(g25.MedianChi2P4, 4)}, G23 dynamic={F(g25.MedianChi2G23, 4)}");
Console.WriteLine($"   delta chi2 sum={F(g25.TotalDeltaSum, 3)} (positive {F(g25.PositiveDeltaSum, 3)} in {g25.PositiveDeltaCount} galaxies, negative {F(g25.NegativeDeltaSum, 3)} in {g25.NegativeDeltaCount}); top15 sum={F(g25.Top15DeltaSum, 3)} ({F(g25.Top15ShareOfPositiveDelta, 4)} of positive delta)");
Console.WriteLine($"   top15 flags: inner-core screening={g25.Top15InnerScreeningCount}, inner residual(r<0.5 R_out)={g25.Top15InnerResidualCount}, outer residual(r>=0.7 R_out)={g25.Top15OuterResidualCount}, tiny error bars={g25.Top15TinyErrorCount}");
Console.WriteLine("   Top 15 worst regressions (delta chi2 = G23 - G13):");
Console.WriteLine("   #   galaxy        N   Vflat  bulge  chi13     chi4      chi23     delta     fRMS13  fRMS23  p_in    p_out   q      r_worst/Rout  worstPull  share  medErr  hint");
foreach (var x in g25.TopRegressions)
    Console.WriteLine($"   {x.RegressionRank,2}  {x.Galaxy,-12} {x.NPoints,3}  {F(x.VFlatKmS, 1),5}  {(x.HasBulge ? "Y" : "N"),-5}  {F(x.Chi2G13, 2),8}  {F(x.Chi2P4, 2),8}  {F(x.Chi2G23, 2),8}  {F(x.DeltaChi2, 2),8}  {F(x.FracRmsG13, 3)}   {F(x.FracRmsG23, 3)}   {F(x.PInner, 3)}   {F(x.POuter, 3)}   {F(x.QSystem, 2)}   {F(x.RWorstKpc, 1)}/{F(x.ROuterKpc, 1)}   {F(x.WorstPull, 1),7}   {F(x.WorstPointChi2Share, 2)}   {F(x.MedianSigmaV, 1),4}   {x.CauseHint}");
Console.WriteLine("   Trimmed means (remove top k worst galaxies):");
Console.WriteLine("     trim kind        frac  k  Nkeep  mean13    mean4     mean23    delta     med23");
foreach (var x in g25.TrimmedRows)
    Console.WriteLine($"     {x.TrimKind,-15} {F(x.TrimFraction * 100, 0),4}% {x.NRemoved,2}  {x.NRemaining,3}   {F(x.MeanChi2G13, 3),8}  {F(x.MeanChi2P4, 3),8}  {F(x.MeanChi2G23, 3),8}  {F(x.MeanDelta, 3),8}  {F(x.MedianChi2G23, 3),8}");
Console.WriteLine("   Bucket summaries (N, median/mean chi2/dof):");
Console.WriteLine("     type      bucket              N   G13 med/mean      G22p4 med/mean     G23 med/mean      delta med/mean");
foreach (var x in g25.BucketRows)
    Console.WriteLine($"     {x.BucketType,-9} {x.Bucket,-19} {x.N,3}   {F(x.MedianChi2G13, 2)}/{F(x.MeanChi2G13, 2),7}   {F(x.MedianChi2P4, 2)}/{F(x.MeanChi2P4, 2),7}   {F(x.MedianChi2G23, 2)}/{F(x.MeanChi2G23, 2),7}   {F(x.MedianDelta, 2)}/{F(x.MeanDelta, 2),7}");

// =====================================================================================================
// 31. G26: screening proxy comparison across Solar System, real SPARC and Bullet Cluster
// =====================================================================================================
var g26 = Gflux.Core.Experiments.G26_ScreeningProxyComparison.Run();

WriteCsv("g26_proxy_comparison.csv",
    "proxy,family,param_name,param_value,solar_p30,solar_phi30,sparc_median_chi2,sparc_mean_chi2,sparc_median_frms,sparc_median_curv,sparc_max_curv,bulge_n,bulge_median_chi2,bulge_mean_chi2,bulge_less_n,bulge_less_median_chi2,bulge_less_mean_chi2,pinner15_n,pinner15_median_chi2,pinner15_mean_chi2,ugc02953_chi2,ugc06787_chi2,ugc02487_chi2,ugc02953_pinner,ugc06787_pinner,ugc02487_pinner,bullet_peak_left,bullet_peak_right,bullet_max_galaxy_offset,bullet_phi_gas_T5,bullet_MLens_over_Mbar_left,bullet_MLens_over_Mbar_right,bullet_p_min,bullet_p_max,solar_pass,sparc_overall_pass,bulge_regression_cleared,bullet_pass,pass_strict_SGB,note",
    g26.ProxyRows.Select(x =>
        $"{x.Proxy},{x.Family},{x.ParamName},{E(x.ParamValue, 2)},{F(x.SolarP30, 5)},{E(x.SolarPhi30, 4)},{F(x.SparcMedianChi2, 5)},{F(x.SparcMeanChi2, 5)},{F(x.SparcMedianFracRms, 5)},{F(x.SparcMedianCurv, 4)},{F(x.SparcMaxCurv, 4)},{x.BulgeN},{F(x.BulgeMedianChi2, 4)},{F(x.BulgeMeanChi2, 4)},{x.BulgeLessN},{F(x.BulgeLessMedianChi2, 4)},{F(x.BulgeLessMeanChi2, 4)},{x.PInner15N},{F(x.PInner15MedianChi2, 4)},{F(x.PInner15MeanChi2, 4)},{F(x.UGC02953Chi2, 4)},{F(x.UGC06787Chi2, 4)},{F(x.UGC02487Chi2, 4)},{F(x.UGC02953PInner, 5)},{F(x.UGC06787PInner, 5)},{F(x.UGC02487PInner, 5)},{F(x.BulletPeakLeftX, 3)},{F(x.BulletPeakRightX, 3)},{F(x.BulletMaxGalaxyOffset, 4)},{E(x.BulletPhiGasT5, 4)},{F(x.BulletMLensOverBarLeft, 4)},{F(x.BulletMLensOverBarRight, 4)},{F(x.BulletPMin, 5)},{F(x.BulletPMax, 5)},{x.SolarPass},{x.SparcOverallPass},{x.BulgeRegressionCleared},{x.BulletPass},{x.PassSGB},\"{x.Note}\""));

WriteCsv("g26_bulge_outliers_check.csv",
    "proxy,param_value,bulge_n,bulge_median_chi2,bulge_mean_chi2,bulge_less_n,bulge_less_median_chi2,bulge_less_mean_chi2,pinner15_n,pinner15_median_chi2,pinner15_mean_chi2,ugc02953_chi2,ugc02953_pinner,ugc06787_chi2,ugc06787_pinner,ugc02487_chi2,ugc02487_pinner,p30,p_ugc02953,delta_p_p30_minus_pugc02953,note",
    g26.ProxyRows.Select(x =>
        $"{x.Proxy},{E(x.ParamValue, 2)},{x.BulgeN},{F(x.BulgeMedianChi2, 4)},{F(x.BulgeMeanChi2, 4)},{x.BulgeLessN},{F(x.BulgeLessMedianChi2, 4)},{F(x.BulgeLessMeanChi2, 4)},{x.PInner15N},{F(x.PInner15MedianChi2, 4)},{F(x.PInner15MeanChi2, 4)},{F(x.UGC02953Chi2, 4)},{F(x.UGC02953PInner, 5)},{F(x.UGC06787Chi2, 4)},{F(x.UGC06787PInner, 5)},{F(x.UGC02487Chi2, 4)},{F(x.UGC02487PInner, 5)},{F(x.SolarP30, 5)},{F(x.UGC02953PInner, 5)},{F(x.SolarP30 - x.UGC02953PInner, 5)},\"{x.Note}\""));

Console.WriteLine();
Console.WriteLine("G26_ScreeningProxyComparison (p=1+3x/(1+x); fixed q(R), phi(a,T); Solar System, real SPARC, Bullet T_shock/Tc=5)");
Console.WriteLine($"   Solar 30 AU: a/a0={E(g26.SolarAOverA0, 3)}, rho={E(g26.SolarRho, 3)} kg/m^3, |Phi|/c^2={E(g26.SolarPhiOverC2, 3)}");
Console.WriteLine($"   G13 baseline: med={F(g26.G13MedianChi2, 4)} mean={F(g26.G13MeanChi2, 4)} medfRMS={F(g26.G13MedianFracRms, 4)} medCurv={F(g26.G13MedianCurv, 3)}; bulge(32) {F(g26.G13BulgeMedianChi2, 2)}/{F(g26.G13BulgeMeanChi2, 2)}; bulge-less(139) {F(g26.G13BulgeLessMedianChi2, 2)}/{F(g26.G13BulgeLessMeanChi2, 2)}; p_in15(18) {F(g26.G13PInner15MedianChi2, 2)}/{F(g26.G13PInner15MeanChi2, 2)}");
Console.WriteLine("   proxy          p30    phi30       med    mean    medfRMS  medCurv  bulge_med/mean    bulge-less_med/mean  p_in15_med/mean   UGC02953/67/2487(chi,pin)          Bullet off  phiGasT5    M/Mbar L/R     S  G_o G_b B  strict");
foreach (var x in g26.ProxyRows)
    Console.WriteLine($"   {x.Proxy,-12} {F(x.SolarP30, 4)}  {E(x.SolarPhi30, 3)}  {F(x.SparcMedianChi2, 3),7} {F(x.SparcMeanChi2, 3),7}  {F(x.SparcMedianFracRms, 4)}   {F(x.SparcMedianCurv, 3),6}   {F(x.BulgeMedianChi2, 2),7}/{F(x.BulgeMeanChi2, 2),6}   {F(x.BulgeLessMedianChi2, 2),6}/{F(x.BulgeLessMeanChi2, 2),6}   {F(x.PInner15MedianChi2, 2),6}/{F(x.PInner15MeanChi2, 2),6}   {F(x.UGC02953Chi2, 1),6},{F(x.UGC02953PInner, 2)}/{F(x.UGC06787Chi2, 1)},{F(x.UGC06787PInner, 2)}/{F(x.UGC02487Chi2, 1)},{F(x.UGC02487PInner, 2)}   {F(x.BulletMaxGalaxyOffset, 2)}    {E(x.BulletPhiGasT5, 3)}  {F(x.BulletMLensOverBarLeft, 2)}/{F(x.BulletMLensOverBarRight, 2)}   {x.SolarPass}/{x.SparcOverallPass}/{x.BulgeRegressionCleared}/{x.BulletPass}  {x.PassSGB}");
Console.WriteLine($"   pass counts: Solar={g26.ProxyRows.Count(x => x.SolarPass)}/{g26.ProxyRows.Length}, SPARC overall={g26.ProxyRows.Count(x => x.SparcOverallPass)}/{g26.ProxyRows.Length}, bulge cleared={g26.ProxyRows.Count(x => x.BulgeRegressionCleared)}/{g26.ProxyRows.Length}, Bullet={g26.ProxyRows.Count(x => x.BulletPass)}/{g26.ProxyRows.Length}, strict S/G/B={g26.ProxyRows.Count(x => x.PassSGB)}/{g26.ProxyRows.Length}");

// =====================================================================================================
// 32. G26b: G13 vs phi(a) formula comparison and inner-asymptote shape variants
// =====================================================================================================
var g26b = Gflux.Core.Experiments.G26b_PhiInnerAsymptoteCheck.Run();

WriteCsv("g26b_phi_asymptote_curve.csv",
    "a_over_a0,regime,mu_inv,mu_extra,G13_boost,p_D,phi_D,boost_D,missing_extra_D,p_B_representative,phi_B,boost_B,missing_extra_B",
    g26b.CurveRows.Select(x =>
        $"{E(x.AOverA0, 3)},{x.Regime},{F(x.MuInv, 6)},{F(x.MuExtra, 6)},{F(x.MuInv, 6)},{F(x.PD, 5)},{F(x.PhiD, 6)},{F(x.BoostD, 6)},{F(x.MissingExtraD, 6)},{F(x.PB, 5)},{F(x.PhiB, 6)},{F(x.BoostB, 6)},{F(x.MissingExtraB, 6)}"));

WriteCsv("g26b_asymptote_variants.csv",
    "variant,family,definition,phi30,sparc_median_chi2,sparc_mean_chi2,sparc_median_frms,bulge_n,bulge_median_chi2,bulge_mean_chi2,bulge_less_n,bulge_less_median_chi2,bulge_less_mean_chi2,ugc02953_chi2,ugc06787_chi2,ugc02487_chi2,bullet_max_galaxy_offset,bullet_phi_gas_T5,bullet_MLens_over_Mbar_left,bullet_MLens_over_Mbar_right,solar_pass,sparc_overall_pass,bulge_regression_cleared,bullet_pass,pass_strict_SGB,verdict",
    g26b.VariantRows.Select(x =>
        $"{x.Variant},{x.Family},\"{x.Definition}\",{E(x.Phi30, 4)},{F(x.SparcMedianChi2, 5)},{F(x.SparcMeanChi2, 5)},{F(x.SparcMedianFracRms, 5)},{x.BulgeN},{F(x.BulgeMedianChi2, 5)},{F(x.BulgeMeanChi2, 5)},{x.BulgeLessN},{F(x.BulgeLessMedianChi2, 5)},{F(x.BulgeLessMeanChi2, 5)},{F(x.UGC02953Chi2, 5)},{F(x.UGC06787Chi2, 5)},{F(x.UGC02487Chi2, 5)},{F(x.BulletMaxGalaxyOffset, 4)},{E(x.BulletPhiGasT5, 4)},{F(x.BulletMLensOverBarLeft, 4)},{F(x.BulletMLensOverBarRight, 4)},{x.SolarPass},{x.SparcOverallPass},{x.BulgeRegressionCleared},{x.BulletPass},{x.PassSGB},\"{x.Verdict}\""));

Console.WriteLine();
Console.WriteLine("G26b_PhiInnerAsymptoteCheck — G13 vs phi(a) and inner-asymptote variants (D_a1e4 proxy, fixed q(R), phi(a,T))");
Console.WriteLine("   Task 1 — direct boost comparison: G13 mu^-1 = 1/2 + sqrt(1/4 + 1/x); model boost = 1 + phi*(mu^-1-1)");
Console.WriteLine("   x=a/a0     regime           mu^-1    extra   G13_boost  D: p     phiD     boostD   missD   B: pB    phiB     boostB   missB");
foreach (var c in g26b.CurveRows)
    Console.WriteLine($"   {E(c.AOverA0, 2),-9} {c.Regime,-15} {F(c.MuInv, 5)}  {F(c.MuExtra, 5)}  {F(c.MuInv, 5)}    {F(c.PD, 4)}  {F(c.PhiD, 5)}  {F(c.BoostD, 5)}  {F(c.MissingExtraD, 5)}  {F(c.PB, 4)}  {F(c.PhiB, 5)}  {F(c.BoostB, 5)}  {F(c.MissingExtraB, 5)}");
Console.WriteLine($"   G13 baseline: med={F(g26b.G13MedianChi2, 5)} mean={F(g26b.G13MeanChi2, 5)} medfRMS={F(g26b.G13MedianFracRms, 5)}; bulge(32) {F(g26b.G13BulgeMedianChi2, 3)}/{F(g26b.G13BulgeMeanChi2, 3)}; bulge-less(139) {F(g26b.G13BulgeLessMedianChi2, 3)}/{F(g26b.G13BulgeLessMeanChi2, 3)}; UGC02953/67/2487 {F(g26b.G13UGC02953Chi2, 1)}/{F(g26b.G13UGC06787Chi2, 1)}/{F(g26b.G13UGC02487Chi2, 1)}");
Console.WriteLine("   Task 2 — phi(a) shape variants:");
Console.WriteLine("   variant              phi30       med      mean     fRMS    bulge_med/mean   bulge-less_med/mean  UGC02953/67/2487 chi2       Bullet off  phiGasT5    M/Mbar L/R   S  G_o G_b B  strict  verdict");
foreach (var x in g26b.VariantRows)
    Console.WriteLine($"   {x.Variant,-20} {E(x.Phi30, 3)}  {F(x.SparcMedianChi2, 4),7}  {F(x.SparcMeanChi2, 4),7}  {F(x.SparcMedianFracRms, 4)}  {F(x.BulgeMedianChi2, 2),6}/{F(x.BulgeMeanChi2, 2),7}   {F(x.BulgeLessMedianChi2, 2),6}/{F(x.BulgeLessMeanChi2, 2),7}   {F(x.UGC02953Chi2, 1),6}/{F(x.UGC06787Chi2, 1),6}/{F(x.UGC02487Chi2, 1),6}   {F(x.BulletMaxGalaxyOffset, 2),5}       {E(x.BulletPhiGasT5, 3)}  {F(x.BulletMLensOverBarLeft, 2)}/{F(x.BulletMLensOverBarRight, 2)}   {x.SolarPass}/{x.SparcOverallPass}/{x.BulgeRegressionCleared}/{x.BulletPass}  {x.PassSGB}    {x.Verdict}");

// =====================================================================================================
// 33. G27: graph conductance optical index and saturation response vs G26b cutoff
// =====================================================================================================
var g27 = Gflux.Core.Experiments.G27_GraphConductanceOpticalIndex.Run();

var g27IndexCsvRows = new List<string>();
foreach (var x in g27.IndexRows)
    g27IndexCsvRows.Add(string.Join(",", "point", F(x.H, 3), F(x.RadiusOverR0, 2), E(x.U, 4),
        F(x.Alpha, 7), F(x.GijOverG0, 7), F(x.NAxis, 9), F(x.NDiagonal, 9), F(x.NFitAxis, 9),
        E(x.ResidualAxis, 4), E(x.AnisotropyFraction, 4), "", "", "", "", "", "", "", "", "", ""));
foreach (var f in g27.FitRows)
    g27IndexCsvRows.Add(string.Join(",", "fit", F(f.H, 3), "", "", "", "", "", "", "", "", "",
        E(f.KFitAxis, 6), F(f.KFitDiagonal, 6), F(f.InterceptAxis, 7), E(f.FitResidualRms, 4),
        E(f.MaxAbsResidual, 4), E(f.AnisotropyAtU1e3, 4), E(f.KMinus2, 4),
        F(g27.RuleQ1KFit, 6), F(g27.RuleQ2KFit, 6), F(g27.RuleQ4KFit, 6)));

WriteCsv("g27_graph_optical_index.csv",
    "kind,h,radius_over_r0,U_over_c2,alpha,Gij_over_G0,n_axis,n_diagonal,n_fit_axis,residual_axis,anisotropy,k_fit_axis,k_fit_diagonal,intercept,fit_rms,max_abs_residual,anisotropy_at_U1e3,k_minus_2,rule_q1_kfit,rule_q2_kfit,rule_q4_kfit",
    g27IndexCsvRows);

WriteCsv("g27_conductance_saturation_fit.csv",
    "kind,s,gc_over_a0,X_eff,s_eff,cond_rms,speed_rms,best_X,best_S,best_rms,note",
    g27.SaturationRows.Select(x =>
        $"{x.Kind},{x.S},{F(x.GcRatio, 2)},{F(x.XEff, 5)},{F(x.SEff, 5)},{E(x.CondRms, 4)},{E(x.SpeedRms, 4)},{F(x.BestX, 5)},{F(x.BestS, 5)},{E(x.BestRms, 4)},\"{x.Note}\""));

Console.WriteLine();
Console.WriteLine("G27_GraphConductanceOpticalIndex — cubic conductance graph wave speed/index and saturation response");
Console.WriteLine("   Task 1 — index from discrete graph Laplacian, G_ij=G0*(alpha_i alpha_j)^2, alpha_i=sqrt(1-2U), U=|Phi|/c^2");
Console.WriteLine("   h      r/r0      U         alpha      G/G0       n_axis      n_diag      n_fit       residual      anisotropy");
foreach (var x in g27.IndexRows)
    Console.WriteLine($"   {F(x.H, 2),-5}  {F(x.RadiusOverR0, 0),7}   {E(x.U, 2)}  {F(x.Alpha, 6)}  {F(x.GijOverG0, 6)}  {F(x.NAxis, 8)}  {F(x.NDiagonal, 8)}  {F(x.NFitAxis, 8)}  {E(x.ResidualAxis, 2)}  {E(x.AnisotropyFraction, 2)}");
Console.WriteLine("   fit summary:");
Console.WriteLine("   h      k_fit_axis  k_fit_diag  intercept   fit_RMS     max|res|    k-2          aniso(U=1e-3)  k/2");
foreach (var f in g27.FitRows)
    Console.WriteLine($"   {F(f.H, 2),-5}  {F(f.KFitAxis, 6)}     {F(f.KFitDiagonal, 6)}    {F(f.InterceptAxis, 7)}   {E(f.FitResidualRms, 3)}   {E(f.MaxAbsResidual, 3)}   {E(f.KMinus2, 3)}   {E(f.AnisotropyAtU1e3, 3)}       {F(f.FitRatio, 5)}");
Console.WriteLine($"   conductance-exponent rule check at h={F(g27.HValues[^1], 2)}: q=1 -> k_fit={F(g27.RuleQ1KFit, 5)}, q=2 -> k_fit={F(g27.RuleQ2KFit, 5)}, q=4 -> k_fit={F(g27.RuleQ4KFit, 5)}");
Console.WriteLine("   Task 2 — saturating conductance S=[1+(x/g_c)^s]^-1 vs G26b target [1+(x/10)^3]^-1:");
Console.WriteLine("   kind              s   gc/a0   X_eff    s_eff    cond_RMS    speed_RMS");
foreach (var s in g27.SaturationRows)
    Console.WriteLine($"   {s.Kind,-16}  {s.S,2}  {F(s.GcRatio, 1),5}   {F(s.XEff, 4),7}  {F(s.SEff, 4),7}  {E(s.CondRms, 3)}    {E(s.SpeedRms, 3)}");
Console.WriteLine($"   best speed-response fit: X_eff={F(g27.BestSpeedFitX, 4)}, s_eff={F(g27.BestSpeedFitS, 4)}, RMS={E(g27.BestSpeedFitRms, 3)}");
Console.WriteLine($"   best conductance fit:   X_eff={F(g27.BestCondFitX, 4)}, s_eff={F(g27.BestCondFitS, 4)}, RMS={E(g27.BestCondFitRms, 3)}");

// =====================================================================================================
// 34. G28: time-dependent discrete Poisson / wave solver — static relaxation, causal front, moving-source lag
// =====================================================================================================
var g28 = Gflux.Core.Experiments.G28_TimeDependentDiscretePoisson.Run();

var g28CausalRows = new List<string>();
foreach (var s in g28.StaticRows)
    g28CausalRows.Add(string.Join(",", "static", F(s.H, 3), s.Nodes, F(s.DomainR, 1), F(s.Gamma, 2),
        F(s.TotalTime, 1), E(s.RelL2VsAnalytic, 4), E(s.MaxAbsVsDirect, 4), E(s.RelaxResidual, 4),
        F(s.UAtR1, 5), "", "", "", "", "", ""));
foreach (var c in g28.CausalRows)
    g28CausalRows.Add(string.Join(",", "causal_front", F(c.H, 3), "", "", "", "", "", "", "", "",
        c.Direction, F(c.Dt, 3), F(c.Radius, 4), F(c.ArrivalTime, 4), F(c.FrontSpeed, 5),
        F(c.PeakAmplitude, 5), ""));

WriteCsv("g28_causal_front_check.csv",
    "kind,h,N_nodes,domain_R,gamma,total_time,relL2_vs_1_over_r,max_abs_vs_direct,normalized_relax_residual,U_at_r1,direction,dt,radius,arrival_time,front_speed,peak_amplitude,note",
    g28CausalRows);

WriteCsv("g28_moving_source_retardation.csv",
    "v_over_c,v_km_s,gamma,lag_length,lag_over_sigma,peak_u,lag_over_source_width",
    g28.MovingRows.Select(x =>
        $"{E(x.VOverC, 3)},{F(x.VKmS, 3)},{F(x.Gamma, 2)},{F(x.LagLength, 6)},{F(x.LagOverSigma, 5)},{F(x.PeakU, 5)},{F(x.LagOverSourceWidth, 5)}"));

Console.WriteLine();
Console.WriteLine("G28_TimeDependentDiscretePoisson — U_tt + gamma U_t - lap_h U = source (c0=1, GM/c^2=1)");
Console.WriteLine("   Task 1a — static radial finite-volume relaxation (R=20, gamma=0.1, T=200):");
Console.WriteLine("   h      N     relL2 vs 1/r   max|time-direct|  norm residual  U(r~1)");
foreach (var x in g28.StaticRows)
    Console.WriteLine($"   {F(x.H, 2),-5} {x.Nodes,4}   {E(x.RelL2VsAnalytic, 3)}        {E(x.MaxAbsVsDirect, 3)}           {E(x.RelaxResidual, 3)}         {F(x.UAtR1, 5)}");
Console.WriteLine("   Task 1b — 3D cubic causal front (51^3, h=0.2, dt=0.1, CFL=0.5, half-max arrival):");
Console.WriteLine("   direction  radius    arrival   front speed   peak amp");
foreach (var x in g28.CausalRows)
    Console.WriteLine($"   {x.Direction,-9}  {F(x.Radius, 3)}   {F(x.ArrivalTime, 3)}      {F(x.FrontSpeed, 4)}        {F(x.PeakAmplitude, 4)}");
Console.WriteLine($"   mean speed: axis={F(g28.AxisMeanSpeed, 5)}, diagonal={F(g28.DiagonalMeanSpeed, 5)}, anisotropy Δc/c={E(g28.AnisotropyFraction, 3)}");
Console.WriteLine("   Task 2 — moving-source retarded lag on periodic 1D chain (DFT steady profile, sigma=0.8):");
Console.WriteLine("   v/c      v[km/s]   gamma   lag[length]   lag/sigma   peak U");
foreach (var x in g28.MovingRows)
    Console.WriteLine($"   {E(x.VOverC, 2)}  {F(x.VKmS, 1),8}   {F(x.Gamma, 1)}    {F(x.LagLength, 5),9}     {F(x.LagOverSigma, 4),7}    {F(x.PeakU, 4)}");

Console.WriteLine();
Console.WriteLine("CSV files written to " + diag);
Console.WriteLine("Done.");
