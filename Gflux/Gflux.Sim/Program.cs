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
Console.WriteLine();
Console.WriteLine("CSV files written to " + diag);
Console.WriteLine("Done.");
