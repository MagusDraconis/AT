using System.Globalization;
using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>One surviving input to the diffusion law, with its classification and derivability.</summary>
public sealed record DiffusionInputRow(string Input, string Classification, string Derivable, string Reading);

/// <summary>One structure in the explanatory-coverage table under the assumption that diffusion is fundamental.</summary>
public sealed record CoverageRow(string Structure, string Status, string Reading);

/// <summary>One structure the reverse test finds missing when diffusion is treated as effective.</summary>
public sealed record MissingStructureRow(string Structure, string Status, string Reading);

/// <summary>
/// ResearchY-G_112 — DIFFUSION STATUS AUDIT (group G — Gravity Source).
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field; G_105 measured no backreaction; G_106 measured
/// that every non-constant mode decays; G_107 found no stability source; G_108 found the observer impossible; G_109
/// found the primitive set consistent; G_110 found the departure to be an initial condition; G_111 found information
/// absent. The question here is whether the law itself is FUNDAMENTAL or EFFECTIVE: does surviving evidence require an
/// unresolved microscopic dynamics?
///
/// THE METHOD. Enumerate every surviving quantity the diffusion field does not explain by itself and classify it. Test
/// whether the six named inputs (eps, the lattice spacing h, N = 96, the initial state, the clock law and the spectral
/// fingerprints) can be derived from diffusion alone. Count inputs against outputs, measure whether any input is
/// dynamically unexplained, and run the two tests the question names: assume diffusion is fundamental and recompute the
/// explanatory coverage; then treat it as effective and measure the minimum missing structure needed to derive it.
///
/// Every count is on the canonical 96-cell ring: cells = 96, links = LinksOf(96, 1), evolution = UpdateAt.
/// The cubic substrate is forbidden and is not named. No new primitive, field, source term, consciousness or hidden
/// particle is introduced. Prefers refutation.
/// </summary>
public static class DiffusionStatusAudit
{
    public const int Cells = FieldReconstructionAudit.Cells;   // 96
    public const double Step = FieldReconstructionAudit.Step;  // 0.25
    public const double Tol = FieldReconstructionAudit.Tol;    // 1e-12

    public static double[] State => FieldReconstructionAudit.State;
    public static double[] Uniform() => Enumerable.Repeat(1.0, Cells).ToArray();

    private static string E(double v) => v.ToString("E3", CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 6) => v.ToString("F" + digits, CultureInfo.InvariantCulture);

    // ============================================================================================================
    // 1. TASK 1 — EVERY SURVIVING QUANTITY THE DIFFUSION FIELD DOES NOT EXPLAIN
    // ============================================================================================================

    /// <summary>
    /// THE INPUT TABLE (tasks 1 and 2). Eight inputs are not supplied by the diffusion equation: the coefficient eps
    /// (a BOUNDARY: the range is derived, the value is a convention — G_095), the lattice spacing h (BOUNDARY —
    /// G_097), the count N = 96 (BOUNDARY — G_103), the initial state (ASSUMED — G_080/G_110), the clock law
    /// (BOUNDARY/INPUT — only F(0)=1 and F'(0)=2 are forced, G_073-G_079), the spectral fingerprints (BOUNDARY — an
    /// input, QM_007-QM_011), the link set (BOUNDARY/INPUT — G_101/G_102) and the dimension d = 3 (BOUNDARY — M_013).
    /// The source and the unified action are ABSENT. The equation itself and the readouts are DERIVED once the
    /// inputs are supplied.
    /// </summary>
    public static DiffusionInputRow[] Inputs() => new[]
    {
        new DiffusionInputRow("the coefficient eps", "BOUNDARY", "NO",
            "the equation has a coefficient; its admissible range 0 <= eps <= 1/2 is derived (G_007) but its VALUE " +
            "is a convention (G_095): the law does not select 0.25"),
        new DiffusionInputRow("the lattice spacing h", "BOUNDARY", "NO",
            "the continuum equation has no h; h appears only in the discretisation, D = eps h^2 / tau, and no " +
            "surviving structure stores it (G_097/G_104)"),
        new DiffusionInputRow("the count N = 96", "BOUNDARY", "NO",
            "the equation is defined at N = 48, 96 and 192 and converges at every one (G_104/G_106): 96 is an " +
            "input, not a consequence of the law (G_103)"),
        new DiffusionInputRow("the initial state", "ASSUMED", "NO",
            "the equation is first-order in time and requires an initial condition; the theory's own derived " +
            "initial condition is the UNIFORM state (QG227), so a non-uniform state is an added datum (G_080/G_110)"),
        new DiffusionInputRow("the clock law", "BOUNDARY", "NO",
            "the clock map is not in the operator; only F(0) = 1 and F'(0) = 2 are forced and the form is an input " +
            "(G_073-G_079); varying it at fixed rho changes the evolution by 0 (G_105)"),
        new DiffusionInputRow("the spectral fingerprints", "BOUNDARY", "NO",
            "the six-shell spectrum is an INPUT to the theory (QM_007-QM_011); diffusion supplies the mode factors, " +
            "not the fingerprint"),
        new DiffusionInputRow("the link set", "BOUNDARY", "NO",
            "the update takes the link set as an ARGUMENT (G_102); diffusion does not derive the adjacency"),
        new DiffusionInputRow("the dimension d = 3", "BOUNDARY", "NO",
            "the maps use d = 3 (M_013) while the sampled coordinate is 1-D; the exponent is an input and the " +
            "mismatch is reported (G_104)"),
        new DiffusionInputRow("the periodic topology", "BOUNDARY", "NO",
            "the boundary condition is a choice; no surviving result selects S^1 over another topology"),
        new DiffusionInputRow("an internal source of rho", "ABSENT", "NO",
            "no surviving structure is the source of rho (G_011)"),
        new DiffusionInputRow("the unified action", "ABSENT", "NO",
            "absent (G_093); the diffusion equation is a gradient flow, not a supplied action"),
    };

    public static (int Inputs, int DerivationsFromDiffusion, int Boundary, int Assumed, int Absent,
        string Reading) InputCounts()
    {
        var rows = Inputs();
        int derivations = rows.Count(r => r.Derivable == "YES");
        int boundary = rows.Count(r => r.Classification == "BOUNDARY");
        int assumed = rows.Count(r => r.Classification == "ASSUMED");
        int absent = rows.Count(r => r.Classification == "ABSENT");
        return (rows.Length, derivations, boundary, assumed, absent,
            $"{rows.Length} inputs; DERIVED from diffusion: {derivations}; BOUNDARY: {boundary}; ASSUMED: {assumed}; " +
            $"ABSENT: {absent}. The law supplies none of its own inputs");
    }

    // ============================================================================================================
    // 2. TASK 3 — CAN THE SIX NAMED INPUTS BE DERIVED FROM DIFFUSION ALONE?
    // ============================================================================================================

    /// <summary>
    /// THE DERIVABILITY TEST (task 3). Six named inputs, each with a measured NO: eps's value (two valid values give
    /// two valid decay rates), h (the continuum equation has none), N (the equation works at 48 and 192), the initial
    /// state (the uniform state is the derived one; a non-uniform one is added), the clock law (it does not enter the
    /// operator) and the spectral fingerprint (an input, not a consequence).
    /// </summary>
    public static (string Input, string Derivable, string Measurement)[] Derivability()
    {
        static double Mu(double eps) => 1.0 + eps * -(2.0 - 2.0 * Math.Cos(2.0 * Math.PI / Cells));
        double a = Mu(0.20), b = Mu(0.25);
        var small = Enumerable.Range(0, 48).Select(i => 1.0 + 0.6 * Math.Cos(2.0 * Math.PI * i / 48)).ToArray();
        var large = Enumerable.Range(0, 192).Select(i => 1.0 + 0.6 * Math.Cos(2.0 * Math.PI * i / 192)).ToArray();
        double smallResidual = InformationRetentionAudit.L2(InformationRetentionAudit.Excess(
            InformationRetentionAudit.Evolve(small, 200000)));
        double largeResidual = InformationRetentionAudit.L2(InformationRetentionAudit.Excess(
            InformationRetentionAudit.Evolve(large, 200000)));
        return new[]
        {
            ("eps", "NO", $"two valid coefficients give two valid decays: mu_1(0.20) = {E(a)} and mu_1(0.25) = " +
                          $"{E(b)}; the law does not select either"),
            ("h", "NO", "the continuum equation has no h; h enters only through D = eps h^2 / tau and is unsupplied"),
            ("N = 96", "NO", $"the equation converges at N = 48 (residual {E(smallResidual)}) and N = 192 " +
                             $"(residual {E(largeResidual)}); 96 is not selected by the law"),
            ("the initial state", "NO", "the uniform state is a fixed point; a non-uniform initial state is an added " +
                                       "datum (G_080/G_110)"),
            ("the clock law", "NO", "varying the clock map at fixed rho changes the evolution by 0 (G_105): it is not " +
                                   "in the operator"),
            ("the spectral fingerprints", "NO", "the fingerprints are an input (QM_007-QM_011); the law supplies the " +
                                              "mode factors only"),
        };
    }

    // ============================================================================================================
    // 3. TASK 4 AND 5 — INPUTS AGAINST OUTPUTS AND THE UNEXPLAINED INPUTS
    // ============================================================================================================

    /// <summary>THE INPUT/OUTPUT TABLE (task 4). Nine inputs against six outputs; every output is a function of the inputs.</summary>
    public static (int Inputs, int Outputs, double Ratio, string Reading) InputOutput()
    {
        var inputs = Inputs();
        string[] outputs =
        {
            "the diffusion law (given eps and the link set)",
            "the decay spectrum (given eps)",
            "the uniform attractor",
            "the conserved mean",
            "the field maps A, K, g00 (given d)",
            "the eight readouts (given the clock and metric maps)",
        };
        return (inputs.Length, outputs.Length, (double)inputs.Length / outputs.Length,
            $"{inputs.Length} inputs against {outputs.Length} outputs (ratio {F((double)inputs.Length / outputs.Length, 2)}); " +
            "every output is a function of the inputs, and no input is a function of the outputs");
    }

    /// <summary>THE UNEXPLAINED-INPUT COUNT (task 5). Every input is dynamically unexplained; the three dynamic ones are the tick, the step and the link set (G_102).</summary>
    public static (int Unexplained, int Dynamic, string Reading) UnexplainedInputs()
    {
        var rows = Inputs();
        int unexplained = rows.Count(r => r.Classification != "DERIVED");
        return (unexplained, 3,
            $"{unexplained} of {rows.Length} inputs are dynamically unexplained; the three dynamics inputs are the " +
            "tick (an INDEX), the step (a COEFFICIENT) and the link set (an ARGUMENT) — G_102");
    }

    // ============================================================================================================
    // 4. TASK 6 — EXPLANATORY COVERAGE IF DIFFUSION IS FUNDAMENTAL
    // ============================================================================================================

    /// <summary>
    /// THE EXPLANATORY-COVERAGE TABLE (task 6). Under the assumption that diffusion is fundamental, six structures
    /// are explained by the law alone (given the initial state and the inputs) and six are not. The coverage is the
    /// explained fraction, and the unexplained rows are exactly the inputs of the input table.
    /// </summary>
    public static CoverageRow[] Coverage() => new[]
    {
        new CoverageRow("the evolution law", "EXPLAINED", "the discrete update's continuum limit (G_104)"),
        new CoverageRow("the decay spectrum", "EXPLAINED", "mu_k = cos^2(pi k / N) given eps (G_106)"),
        new CoverageRow("the uniform attractor", "EXPLAINED", "kernel 1 (G_101/G_106)"),
        new CoverageRow("the conserved mean", "EXPLAINED", "the zero mode"),
        new CoverageRow("the field maps A, K, g00", "EXPLAINED", "pointwise functions of rho (given d)"),
        new CoverageRow("the readouts", "EXPLAINED", "functions of rho and the maps"),
        new CoverageRow("eps", "UNEXPLAINED", "the value is a convention (G_095)"),
        new CoverageRow("h", "UNEXPLAINED", "unsupplied (G_097)"),
        new CoverageRow("N = 96", "UNEXPLAINED", "the equation works at any N (G_103)"),
        new CoverageRow("the initial state", "UNEXPLAINED", "assumed (G_080/G_110)"),
        new CoverageRow("the clock law", "UNEXPLAINED", "an input (G_073-G_079)"),
        new CoverageRow("the spectral fingerprints", "UNEXPLAINED", "an input (QM_007-QM_011)"),
    };

    public static (int Explained, int Unexplained, double Coverage, string Reading) CoverageCounts()
    {
        var rows = Coverage();
        int explained = rows.Count(r => r.Status == "EXPLAINED");
        int unexplained = rows.Count(r => r.Status == "UNEXPLAINED");
        return (explained, unexplained, (double)explained / rows.Length,
            $"{explained} of {rows.Length} structures explained by diffusion alone ({F((double)explained / rows.Length, 3)}); " +
            $"{unexplained} unexplained. The unexplained rows are exactly the inputs the law takes");
    }

    // ============================================================================================================
    // 5. TASK 7 — THE REVERSE TEST: MINIMUM MISSING STRUCTURE IF DIFFUSION IS EFFECTIVE
    // ============================================================================================================

    /// <summary>
    /// THE REVERSE TEST (task 7). Treating diffusion as effective, the minimum missing structure is FOUR items for the
    /// law itself — the tick, the step, the link set and the lattice spacing — and NINE for the full readout sector,
    /// adding the initial state, the clock law, the spectral fingerprints, d = 3 and the topology. The microscopic
    /// dynamics the law would come from is the actualization tick; the theory does not derive it.
    /// </summary>
    public static MissingStructureRow[] Reverse() => new[]
    {
        new MissingStructureRow("the tick (the step index)", "REQUIRED FOR THE LAW",
            "the update is applied once per tick; no surviving structure derives the tick's existence (G_091/G_104)"),
        new MissingStructureRow("the step eps", "REQUIRED FOR THE LAW",
            "the coefficient is a convention; a microscopic derivation would have to fix it (G_095)"),
        new MissingStructureRow("the link set", "REQUIRED FOR THE LAW",
            "the operator is an input (G_102); the law does not derive its adjacency"),
        new MissingStructureRow("the lattice spacing h", "REQUIRED FOR THE LAW",
            "the continuum limit needs h; no structure stores it (G_097)"),
        new MissingStructureRow("the initial state", "REQUIRED FOR THE SECTOR",
            "the readouts need an initial condition; the derived one is uniform (QG227/G_110)"),
        new MissingStructureRow("the clock law", "REQUIRED FOR THE SECTOR",
            "the readouts need the map; only two coefficients are forced (G_073-G_079)"),
        new MissingStructureRow("the spectral fingerprints", "REQUIRED FOR THE SECTOR",
            "the readouts depend on the six-shell input (QM_007-QM_011)"),
        new MissingStructureRow("the dimension d = 3", "REQUIRED FOR THE SECTOR",
            "the maps use d = 3 (M_013); the sampled coordinate is 1-D (G_104)"),
        new MissingStructureRow("the periodic topology", "REQUIRED FOR THE SECTOR",
            "the boundary condition is a choice"),
    };

    public static (int ForTheLaw, int ForTheSector, string Reading) ReverseCounts()
    {
        var rows = Reverse();
        int law = rows.Count(r => r.Status == "REQUIRED FOR THE LAW");
        return (law, rows.Length,
            $"minimum missing structure: {law} items to derive the LAW (tick, step, link set, h) and {rows.Length} to " +
            "derive the full readout sector (adding the initial state, the clock law, the fingerprints, d and the " +
            "topology). The microscopic dynamics is the actualization tick; the theory does not derive it");
    }

    // ============================================================================================================
    // 6. THE VERDICT
    // ============================================================================================================

    public static string VerdictName()
    {
        var coverage = CoverageCounts();
        var reverse = ReverseCounts();
        if (coverage.Unexplained == 0) return "FUNDAMENTAL";
        return reverse.ForTheLaw > 0 ? "EFFECTIVE" : "UNDECIDABLE";
    }

    public static string VerdictText()
    {
        var inputs = InputCounts();
        var io = InputOutput();
        var coverage = CoverageCounts();
        var reverse = ReverseCounts();
        return "DIFFUSION STATUS AUDIT. " +
            $"INPUTS: {inputs.Reading}. " +
            $"INPUT/OUTPUT: {io.Reading}. " +
            $"EXPLANATORY COVERAGE (diffusion assumed fundamental): {coverage.Reading}. " +
            $"REVERSE TEST (diffusion treated as effective): {reverse.Reading}. " +
            "THE LAW IS EFFECTIVE: it explains the dynamics and the readouts once its inputs are supplied, but it " +
            "supplies none of them. At least one surviving structure requires information the diffusion field does " +
            "not contain — in fact every input listed does. The verdict is EFFECTIVE.";
    }

    public static string WhereItStands() =>
        "Substrate: the canonical 96-cell ring, cells = 96, links = LinksOf(96, 1), evolution = UpdateAt. " +
        "Equality rules: 1e-12 on a computed value; the derivative range 0 <= eps <= 1/2 is G_007's. The update " +
        "coefficient is eps = 0.25 (the sector's convention). No spectral fingerprint is quoted beyond the " +
        "operator's own modes. The cubic substrate is forbidden and is not named in the code. No new primitive, " +
        "field, source term, consciousness or hidden particle is introduced.";

    // ============================================================================================================
    // 7. THE REPORT
    // ============================================================================================================

    public static string OutputInputs()
    {
        var sb = new StringBuilder();
        foreach (var r in Inputs())
            sb.AppendLine($"   {r.Input,-34} {r.Classification,-10} derivable from diffusion: {r.Derivable}");
        sb.AppendLine();
        sb.AppendLine("   " + InputCounts().Reading);
        return sb.ToString();
    }

    public static string OutputDerivability()
    {
        var sb = new StringBuilder();
        foreach (var r in Derivability())
            sb.AppendLine($"   {r.Input,-26} {r.Derivable,-4} {r.Measurement}");
        return sb.ToString();
    }

    public static string OutputCoverage()
    {
        var sb = new StringBuilder();
        foreach (var r in Coverage())
            sb.AppendLine($"   {r.Structure,-34} {r.Status,-12} {r.Reading}");
        sb.AppendLine();
        sb.AppendLine("   " + CoverageCounts().Reading);
        return sb.ToString();
    }

    public static string OutputReverse()
    {
        var sb = new StringBuilder();
        foreach (var r in Reverse())
            sb.AppendLine($"   {r.Structure,-34} {r.Status,-22} {r.Reading}");
        sb.AppendLine();
        sb.AppendLine("   " + ReverseCounts().Reading);
        return sb.ToString();
    }

    public static string OutputVerdict()
    {
        var sb = new StringBuilder();
        sb.AppendLine("   " + VerdictText());
        sb.AppendLine();
        sb.AppendLine("   " + WhereItStands());
        return sb.ToString();
    }
}
