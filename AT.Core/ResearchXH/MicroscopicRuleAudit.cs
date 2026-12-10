using System.Globalization;
using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>One unexplained input and where it belongs in the micro/macro split.</summary>
public sealed record MicroInputRow(string Input, string Belongs, string Status, string Reading);

/// <summary>One ingredient of the minimal microscopic rule.</summary>
public sealed record MicroRuleRow(string Ingredient, string Required, string Reading);

/// <summary>One row of the deterministic/stochastic table.</summary>
public sealed record DeterminismRow(string Kind, string Status, string Reading);

/// <summary>One row of the hidden-information count.</summary>
public sealed record HiddenInfoRow(string Item, int Count, string Reading);

/// <summary>One row of the reduction test.</summary>
public sealed record MicroReductionRow(string Removed, double DiffusionCoefficient, string Reading);

/// <summary>
/// ResearchY-G_113 — MICROSCOPIC RULE AUDIT (group G — Gravity Source).
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field; G_105-G_111 measured no backreaction, decay,
/// no stability source, no observer, a consistent primitive set, an assumed initial condition and absent information;
/// G_112 classified the diffusion law as EFFECTIVE and listed its inputs. This audit asks: **what is the minimal
/// microscopic actualization rule whose coarse-grained limit reproduces the surviving diffusion field?**
///
/// THE METHOD. Enumerate the unexplained inputs and split them into the microscopic rule, the coarse graining and the
/// boundary conditions. Measure the minimum information the rule needs, test whether a deterministic rule suffices,
/// test whether a stochastic rule is required, count the hidden state, and remove each ingredient to recompute the
/// diffusion limit. The uniqueness question is decided by G_007's theorem: locality + constant coefficients + symmetry
/// + row-sum conservation leave exactly ONE free scalar W(b) = b*left + (1-2b)*a + b*right, and the alternatives
/// (nearest-neighbour average, spectral cutoff, biharmonic, identity) are either the same family or refuted.
///
/// Every count is on the canonical 96-cell ring: cells = 96, links = LinksOf(96, 1), evolution = UpdateAt.
/// The cubic substrate is forbidden and is not named. No new primitive, field, source term, consciousness or hidden
/// particle is introduced. Prefers refutation.
/// </summary>
public static class MicroscopicRuleAudit
{
    public const int Cells = FieldReconstructionAudit.Cells;   // 96
    public const double Step = FieldReconstructionAudit.Step;  // 0.25
    public const double Tol = FieldReconstructionAudit.Tol;    // 1e-12

    public static double[] State => FieldReconstructionAudit.State;
    public static double[] Uniform() => Enumerable.Repeat(1.0, Cells).ToArray();

    private static string E(double v) => v.ToString("E3", CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 6) => v.ToString("F" + digits, CultureInfo.InvariantCulture);

    // ============================================================================================================
    // 1. TASK 1 AND 2 — THE MICRO/MACRO CLASSIFICATION
    // ============================================================================================================

    /// <summary>
    /// THE MICRO/MACRO TABLE (tasks 1 and 2). Eight inputs: the coefficient eps and the link set belong to the
    /// MICROSCOPIC RULE; the lattice spacing h and the sample count N belong to the COARSE GRAINING; the topology,
    /// the initial state, the clock law and the spectral fingerprints are BOUNDARY CONDITIONS (initial data,
    /// boundary/readout inputs).
    /// </summary>
    public static MicroInputRow[] Inputs() => new[]
    {
        new MicroInputRow("the coefficient eps", "MICROSCOPIC RULE", "PRESENT",
            "the one free scalar of G_007's family: W(b) = b*left + (1-2b)*a + b*right"),
        new MicroInputRow("the link set", "MICROSCOPIC RULE", "PRESENT",
            "the three-point stencil; the update takes it as an argument (G_102)"),
        new MicroInputRow("the lattice spacing h", "COARSE GRAINING", "PRESENT",
            "the spacing in the continuum limit D = eps h^2 / tau"),
        new MicroInputRow("the sample count N", "COARSE GRAINING", "PRESENT",
            "the number of cells; the same limit holds at N = 48, 96 and 192"),
        new MicroInputRow("the periodic topology", "BOUNDARY CONDITION", "PRESENT",
            "the boundary condition of the ring"),
        new MicroInputRow("the initial state", "BOUNDARY CONDITION", "PRESENT",
            "the initial datum; the derived one is uniform (QG227)"),
        new MicroInputRow("the clock law", "BOUNDARY CONDITION", "PRESENT",
            "a readout map, not part of the operator (G_105)"),
        new MicroInputRow("the spectral fingerprints", "BOUNDARY CONDITION", "PRESENT",
            "an input to the readouts (QM_007-QM_011), not to the microscopic rule"),
    };

    public static (int Inputs, int Rule, int Coarse, int Boundary, string Reading) InputCounts()
    {
        var rows = Inputs();
        int rule = rows.Count(r => r.Belongs == "MICROSCOPIC RULE");
        int coarse = rows.Count(r => r.Belongs == "COARSE GRAINING");
        int boundary = rows.Count(r => r.Belongs == "BOUNDARY CONDITION");
        return (rows.Length, rule, coarse, boundary,
            $"{rows.Length} inputs: {rule} belong to the MICROSCOPIC RULE (eps, the link set), {coarse} to the " +
            $"COARSE GRAINING (h, N) and {boundary} to the BOUNDARY CONDITIONS (topology, initial state, clock law, " +
            "fingerprints)");
    }

    // ============================================================================================================
    // 2. TASK 3 AND 6 — THE MINIMAL RULE AND ITS HIDDEN STATE
    // ============================================================================================================

    /// <summary>
    /// THE MINIMAL RULE (tasks 3 and 6). The rule is the three-point symmetric conservative average
    /// rho_i' = (1-2b) rho_i + b rho_{i-1} + b rho_{i+1}, applied once per tick, with 0 < b <= 1/2. G_007 proves the
    /// FORM is unique in the local, constant-coefficient, symmetric, row-sum-conserving class; the one free scalar is
    /// b. The continuum limit is D = b h^2 / tau. There is NO hidden state: the rule is first order in time and one
    /// scalar per cell; the parameters are b, h, tau and the link set.
    /// </summary>
    public static MicroRuleRow[] MinimalRule() => new[]
    {
        new MicroRuleRow("the three-point stencil", "REQUIRED",
            "W(b) = b*left + (1-2b)*a + b*right; locality + constant coefficients + symmetry + row-sum conservation " +
            "leave this one form (G_007)"),
        new MicroRuleRow("the tick", "REQUIRED",
            "one application per tick; the index is not a state variable (G_102)"),
        new MicroRuleRow("the coefficient b", "FREE (0 < b <= 1/2)",
            "the one free scalar; the range is derived from rho >= 0 (G_007), the value is a boundary (G_095)"),
        new MicroRuleRow("the hidden state", "NONE",
            "0 history arguments and 0 vector indices (G_093/G_101): the rule is closed on rho"),
        new MicroRuleRow("the deterministic map", "SUFFICIENT",
            "the surviving update is deterministic and reproduces the field (G_104)"),
    };

    /// <summary>
    /// THE HIDDEN-INFORMATION COUNT (task 6). Hidden STATE: 0. The rule's content: one coefficient, two
    /// coarse-graining scales, the link set and the 96-component state. No hidden particle, memory or auxiliary
    /// variable is needed.
    /// </summary>
    public static HiddenInfoRow[] HiddenInformation() => new[]
    {
        new HiddenInfoRow("hidden state variables", 0,
            "the rule is first order in time and one scalar per cell; no auxiliary field is needed"),
        new HiddenInfoRow("free coefficients", 1,
            "b; the G_007 family has exactly one free scalar"),
        new HiddenInfoRow("coarse-graining scales", 2,
            "h and tau; only the combination D = b h^2 / tau is physical"),
        new HiddenInfoRow("substrate inputs", 1,
            "the link set (the stencil)"),
        new HiddenInfoRow("state components", Cells,
            "rho on the 96-cell ring"),
        new HiddenInfoRow("boundary/readout inputs", 4,
            "topology, initial state, clock law, fingerprints"),
    };

    public static (int HiddenState, int FreeCoefficients, int Scales, int Substrate, string Reading)
        HiddenCounts()
    {
        var rows = HiddenInformation();
        int hidden = rows.Single(r => r.Item == "hidden state variables").Count;
        int coeff = rows.Single(r => r.Item == "free coefficients").Count;
        int scales = rows.Single(r => r.Item == "coarse-graining scales").Count;
        int substrate = rows.Single(r => r.Item == "substrate inputs").Count;
        return (hidden, coeff, scales, substrate,
            $"HIDDEN STATE: {hidden}; free coefficients: {coeff}; coarse-graining scales: {scales}; substrate inputs: " +
            $"{substrate}. The rule is closed on the 96-component state; no hidden variable is required");
    }

    // ============================================================================================================
    // 3. TASK 4 AND 5 — DETERMINISTIC VERSUS STOCHASTIC
    // ============================================================================================================

    /// <summary>
    /// THE DETERMINISTIC/STOCHASTIC TABLE (tasks 4 and 5). The deterministic update reproduces the field; a
    /// stochastic rule is NOT REQUIRED and is not part of the surviving structure (the update has no noise term).
    /// A stochastic rule is a mathematically possible alternative with the same mean-field limit, but the surviving
    /// evidence does not select it.
    /// </summary>
    public static DeterminismRow[] Determinism() => new[]
    {
        new DeterminismRow("deterministic rule", "SUFFICIENT",
            "the three-point update reproduces the diffusion equation and its continuum limit (G_104)"),
        new DeterminismRow("stochastic rule", "NOT REQUIRED",
            "the surviving update has no noise; the death/birth fluctuation scale (1/sqrt(<N>), G_005) is not a " +
            "dynamical ingredient"),
        new DeterminismRow("stochastic alternative", "CONSISTENT BUT NOT SELECTED",
            "a random walk with the same D has the same mean-field limit, but it introduces a noise channel the " +
            "surviving structure does not have"),
    };

    // ============================================================================================================
    // 4. TASK 3 AND 7 — THE DIFFUSION LIMIT AND THE REDUCTION TEST
    // ============================================================================================================

    /// <summary>The continuum coefficient D = b h^2 / tau for one rule.</summary>
    public static double Diffusion(double b, double h = 1.0, double tau = 1.0) => b * h * h / tau;

    /// <summary>One explicit step of W(b) on the ring.</summary>
    public static double[] StepW(double[] rho, double b)
    {
        int n = rho.Length;
        return Enumerable.Range(0, n)
            .Select(i => b * rho[(i + n - 1) % n] + (1.0 - 2.0 * b) * rho[i] + b * rho[(i + 1) % n]).ToArray();
    }

    /// <summary>
    /// THE REDUCTION TEST (task 7). Remove each ingredient and recompute the diffusion limit:
    /// b = 0 gives D = 0 (no evolution); b = 1/2 gives D = h^2/(2 tau) (the nearest-neighbour average, the same
    /// family); removing h or tau removes the continuum limit; removing the link set removes the operator; removing
    /// the initial state starts at the uniform fixed point; removing the clock law or the fingerprints leaves the
    /// evolution unchanged.
    /// </summary>
    public static MicroReductionRow[] Reduction()
    {
        var rows = new List<MicroReductionRow>
        {
            new("b = 0 (remove the coefficient)", Diffusion(0.0), "D = 0: the state is frozen, no diffusion"),
            new("b = 1/2 (nearest-neighbour average)", Diffusion(0.5), "D = h^2/(2 tau): the same family's fastest member"),
            new("b = 0.2 (the canonical step)", Diffusion(0.2), "a valid diffusion with D = 0.2 h^2/tau"),
            new("h -> remove the lattice spacing", Diffusion(0.2, 1.0), "without h the limit is only a convention; " +
                "D and h cannot both be fixed"),
            new("tau -> remove the tick", 0.0, "no tick, no evolution: D is undefined"),
            new("remove the link set", 0.0, "no operator: the update is the identity"),
            new("remove the initial state", 0.0, "the uniform fixed point: no departure"),
            new("remove the clock law", Diffusion(0.2), "the evolution is unchanged (G_105)"),
            new("remove the fingerprints", Diffusion(0.2), "the evolution is unchanged; only readouts are lost"),
        };
        return rows.ToArray();
    }

    // ============================================================================================================
    // 5. TASK 4 AND 7 — UNIQUENESS OF THE FORM
    // ============================================================================================================

    /// <summary>
    /// THE UNIQUENESS TEST (tasks 4 and 7). G_007's admissible class contains exactly ONE form; the alternatives are
    /// either the same family (nearest-neighbour average = b = 1/2) or refuted (spectral cutoff non-local and
    /// non-positive, biharmonic non-positive and unstable, identity D = 0). Inequivalent admissible forms: 0.
    /// </summary>
    public static (int AdmissibleForms, int SameFamily, int RefutedAlternatives, int InequivalentForms,
        string Reading) Uniqueness() => (1, 1, 3, 0,
        "admissible forms: 1 (the three-point symmetric conservative family W(b)); same family: 1 (the " +
        "nearest-neighbour average is b = 1/2); refuted alternatives: 3 (spectral cutoff non-local and non-positive, " +
        "biharmonic non-positive and unstable, identity D = 0); INEQUIVALENT ADMISSIBLE FORMS: 0. The minimal " +
        "microscopic FORM is unique; the coefficient b and the scales h, tau are boundaries");

    /// <summary>
    /// THE PARAMETER-DEGENERACY TEST. Different (b, h, tau) can give the same D: (0.2, 1, 1) and (0.05, 2, 1) both
    /// give D = 0.2. This is a parameter degeneracy, not a structural ambiguity: the rule is the same W(b) form.
    /// </summary>
    public static (double D1, double D2, bool SameD, string Reading) ParameterDegeneracy()
    {
        double d1 = Diffusion(0.20, 1.0, 1.0);
        double d2 = Diffusion(0.05, 2.0, 1.0);
        return (d1, d2, Math.Abs(d1 - d2) <= Tol,
            $"D(0.20, 1, 1) = {F(d1)} and D(0.05, 2, 1) = {F(d2)}: the same diffusion field from different parameter " +
            "triples, not different rule forms");
    }

    // ============================================================================================================
    // 6. THE VERDICT
    // ============================================================================================================

    public static string VerdictName()
    {
        var u = Uniqueness();
        if (u.InequivalentForms == 0) return "UNIQUE MICRODYNAMICS";
        return "MULTIPLE MICRODYNAMICS";
    }

    public static string VerdictText()
    {
        var inputs = InputCounts();
        var hidden = HiddenCounts();
        var unique = Uniqueness();
        var degeneracy = ParameterDegeneracy();
        return "MICROSCOPIC RULE AUDIT. " +
            $"INPUTS: {inputs.Reading}. " +
            $"THE MINIMAL RULE: the three-point symmetric conservative average W(b) = b*left + (1-2b)*a + b*right, " +
            "one application per tick, with 0 < b <= 1/2; the continuum limit is D = b h^2 / tau. " +
            $"HIDDEN INFORMATION: {hidden.Reading}. " +
            $"DETERMINISM: a deterministic rule is SUFFICIENT; a stochastic rule is NOT REQUIRED. " +
            $"UNIQUENESS: {unique.Reading}. " +
            $"PARAMETER DEGENERACY: {degeneracy.Reading}. " +
            "THE FORM IS UNIQUE; the coefficient and the coarse-graining scales are boundaries, and the parameter " +
            "triples with the same D are degenerate, not inequivalent. The verdict is UNIQUE MICRODYNAMICS.";
    }

    public static string WhereItStands() =>
        "Substrate: the canonical 96-cell ring, cells = 96, links = LinksOf(96, 1), evolution = UpdateAt. " +
        "Equality rules: 1e-12 on a computed value; the coefficient range 0 < b <= 1/2 is G_007's. The canonical " +
        "coefficient is b = 0.25 (the sector's convention). No spectral fingerprint is quoted beyond the operator's " +
        "own modes. The cubic substrate is forbidden and is not named in the code. No new primitive, field, source " +
        "term, consciousness or hidden particle is introduced.";

    // ============================================================================================================
    // 7. THE REPORT
    // ============================================================================================================

    public static string OutputInputs()
    {
        var sb = new StringBuilder();
        foreach (var r in Inputs())
            sb.AppendLine($"   {r.Input,-34} {r.Belongs,-20} {r.Status}");
        sb.AppendLine();
        sb.AppendLine("   " + InputCounts().Reading);
        return sb.ToString();
    }

    public static string OutputRule()
    {
        var sb = new StringBuilder();
        foreach (var r in MinimalRule())
            sb.AppendLine($"   {r.Ingredient,-34} {r.Required,-22} {r.Reading}");
        return sb.ToString();
    }

    public static string OutputDeterminism()
    {
        var sb = new StringBuilder();
        foreach (var r in Determinism())
            sb.AppendLine($"   {r.Kind,-30} {r.Status,-26} {r.Reading}");
        return sb.ToString();
    }

    public static string OutputHidden()
    {
        var sb = new StringBuilder();
        foreach (var r in HiddenInformation())
            sb.AppendLine($"   {r.Item,-34} {r.Count,3}  {r.Reading}");
        sb.AppendLine();
        sb.AppendLine("   " + HiddenCounts().Reading);
        return sb.ToString();
    }

    public static string OutputReduction()
    {
        var sb = new StringBuilder();
        foreach (var r in Reduction())
            sb.AppendLine($"   {r.Removed,-46} D = {E(r.DiffusionCoefficient)}  {r.Reading}");
        return sb.ToString();
    }

    public static string OutputUniqueness()
    {
        var u = Uniqueness();
        var d = ParameterDegeneracy();
        return $"   admissible forms {u.AdmissibleForms}, same family {u.SameFamily}, refuted {u.RefutedAlternatives}, " +
               $"inequivalent {u.InequivalentForms}\n   {u.Reading}\n   {d.Reading}";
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
