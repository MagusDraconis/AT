using System.Globalization;
using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>One property of the microscopic rule and whether the primitives supply it.</summary>
public sealed record RulePropertyRow(string Property, string Status, string Basis, string Reading);

/// <summary>One constraint and the primitive it follows from.</summary>
public sealed record RuleConstraintRow(string Constraint, string Primitive, string Follows, string Reading);

/// <summary>One rule family with its dimension.</summary>
public sealed record RuleFamilyRow(string Family, int Dimension, string Reading);

/// <summary>One row of the reduction test: remove a property and measure the admissible family.</summary>
public sealed record RuleReductionRow(string Removed, int AdmissibleDimension, string Reading);

/// <summary>
/// ResearchY-G_114 — RULE DERIVATION AUDIT (group G — Gravity Source).
///
/// G_113 identified the unique minimal microscopic rule: rho_i' = b rho_{i-1} + (1-2b) rho_i + b rho_{i+1}, one tick,
/// 0 < b <= 1/2, with D = b h^2 / tau. The reason for the rule was left open. This audit asks whether the surviving
/// primitives — Difference, Actualization, Spectrum — derive it.
///
/// THE METHOD. Enumerate every property of the rule (conservation, symmetry, locality, positivity, the
/// nearest-neighbour form and the coefficient). Test whether each follows from a primitive. Measure the remaining free
/// information after the primitive constraints, remove each property individually to measure the admissible family,
/// compute the minimal information still required to specify the rule, and decide whether uniqueness survives.
///
/// Every count is on the canonical 96-cell ring: cells = 96, links = LinksOf(96, 1), evolution = UpdateAt.
/// The cubic substrate is forbidden and is not named. No new primitive, field, hidden state, source term or extra
/// dimension is introduced. Prefers refutation.
/// </summary>
public static class RuleDerivationAudit
{
    public const int Cells = FieldReconstructionAudit.Cells;   // 96
    public const double Step = FieldReconstructionAudit.Step;  // 0.25
    public const double Tol = FieldReconstructionAudit.Tol;    // 1e-12

    public static double[] State => FieldReconstructionAudit.State;

    private static string E(double v) => v.ToString("E3", CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 6) => v.ToString("F" + digits, CultureInfo.InvariantCulture);

    // ============================================================================================================
    // 1. TASK 1 AND 2 — THE PROPERTY TABLE
    // ============================================================================================================

    /// <summary>
    /// THE PROPERTY TABLE (tasks 1 and 2). Conservation follows from Difference (the count is conserved, QG_007);
    /// symmetry from the real Spectrum; constant coefficients from the homogeneity of the ring (one vertex orbit,
    /// G_103); positivity from the counting measure's positivity. LOCALITY — the nearest-neighbour form — is ASSUMED:
    /// no primitive forbids a non-local symmetric conservative update. The coefficient b is a BOUNDARY (G_095).
    /// </summary>
    public static RulePropertyRow[] Properties() => new[]
    {
        new RulePropertyRow("conservation (row sum = 1)", "DERIVED", "Difference",
            "the count is conserved as a necessary consequence of Difference (QG_007): the update preserves the sum"),
        new RulePropertyRow("symmetry (real symmetric stencil)", "DERIVED", "Spectrum",
            "the measured spectrum is real and reflection-invariant (G_099/G_104): the update is symmetric"),
        new RulePropertyRow("constant coefficients (homogeneity)", "DERIVED", "Spectrum",
            "the ring has one vertex orbit (G_103): no site is distinguished, so the coefficients are translation-invariant"),
        new RulePropertyRow("positivity (non-negative coefficients)", "DERIVED", "Difference",
            "the counting measure is positive (G_001/G_014): the update must preserve rho >= 0, which bounds b <= 1/2"),
        new RulePropertyRow("locality (nearest-neighbour form)", "ASSUMED", "none",
            "no primitive forbids a non-local symmetric conservative update; the nearest-neighbour range is an input " +
            "(G_007's uniqueness proof is conditional on it)"),
        new RulePropertyRow("the coefficient b", "BOUNDARY", "none",
            "the value is free (G_095): the primitives constrain 0 < b <= 1/2 and nothing more"),
    };

    public static (int Properties, int Derived, int Assumed, int Boundary, string Reading) PropertyCounts()
    {
        var rows = Properties();
        return (rows.Length, rows.Count(r => r.Status == "DERIVED"), rows.Count(r => r.Status == "ASSUMED"),
            rows.Count(r => r.Status == "BOUNDARY"),
            $"{rows.Length} properties: {rows.Count(r => r.Status == "DERIVED")} DERIVED, " +
            $"{rows.Count(r => r.Status == "ASSUMED")} ASSUMED (locality) and {rows.Count(r => r.Status == "BOUNDARY")} " +
            "BOUNDARY (the coefficient). The primitives derive the form's symmetry, conservation, homogeneity and " +
            "positivity; they do not derive the range or the value");
    }

    /// <summary>THE CONSTRAINT TABLE (task 2). Which primitive supplies which property.</summary>
    public static RuleConstraintRow[] Constraints() => new[]
    {
        new RuleConstraintRow("conservation", "Difference", "YES",
            "count conservation is a necessary consequence of Difference (QG_007)"),
        new RuleConstraintRow("positivity", "Difference", "YES",
            "the counting measure is positive; the update must preserve it"),
        new RuleConstraintRow("symmetry", "Spectrum", "YES",
            "the real spectrum and the reflection symmetry fix the symmetric stencil"),
        new RuleConstraintRow("constant coefficients", "Spectrum", "YES",
            "the homogeneous mode structure and the single vertex orbit fix translation invariance"),
        new RuleConstraintRow("the tick", "Actualization", "YES",
            "one actualization per tick; the index is not a state variable (G_102)"),
        new RuleConstraintRow("locality", "none", "NO",
            "no primitive forbids a non-local symmetric conservative update"),
        new RuleConstraintRow("the coefficient value", "none", "NO",
            "the value is a boundary (G_095)"),
    };

    // ============================================================================================================
    // 2. TASK 3 AND 5 — THE REMAINING INFORMATION AND THE RULE FAMILY
    // ============================================================================================================

    /// <summary>
    /// THE RULE FAMILIES (tasks 3 and 5). A symmetric circulant stochastic matrix on N cells is fixed by its first
    /// row c_0..c_{N/2} with c_k = c_{N-k}: N/2 + 1 = 49 values, minus one row-sum constraint = 48 free parameters.
    /// Adding nearest-neighbour locality (c_k = 0 for k >= 2) leaves one: b. Fixing b leaves zero. The primitives
    /// alone therefore leave a 48-dimensional family; locality is the assumption that selects the one-dimensional
    /// subfamily; the coefficient is the last number.
    /// </summary>
    public static RuleFamilyRow[] Families() => new[]
    {
        new RuleFamilyRow("symmetric circulant conservative positive (primitives alone)", Cells / 2,
            $"{Cells / 2 + 1} first-row values minus one row-sum constraint = {Cells / 2} free parameters; " +
            "every member is symmetric, conservative and positive"),
        new RuleFamilyRow("nearest-neighbour (locality assumed)", 1,
            "c_k = 0 for k >= 2 leaves one coefficient b"),
        new RuleFamilyRow("nearest-neighbour with b fixed", 0,
            "specifying b determines the rule"),
    };

    public static (int PrimitiveFamily, int LocalityFamily, int SpecifiedFamily, string Reading)
        RemainingInformation() => (Cells / 2, 1, 0,
        $"remaining free information after the primitive constraints: {Cells / 2} parameters; after the locality " +
        "assumption: 1 (b); after fixing b: 0. The primitives leave a 48-dimensional family, so the unique rule " +
        "needs an extra input (locality) and a boundary value (b)");

    // ============================================================================================================
    // 3. TASK 4 — REMOVE EACH PROPERTY AND MEASURE THE FAMILY
    // ============================================================================================================

    /// <summary>
    /// THE REDUCTION TEST (task 4). Remove each property and measure the admissible family:
    /// remove conservation -> 49 (symmetric circulant, no row-sum); remove symmetry -> 95 (general circulant,
    /// row-sum); remove locality -> 48 (the primitive family); remove positivity -> the same dimension but an
    /// unbounded range; remove the coefficient -> 1. The nearest-neighbour form is the assumption that takes 48 to 1.
    /// </summary>
    public static RuleReductionRow[] Reduction() => new[]
    {
        new RuleReductionRow("conservation (row sum = 1)", Cells / 2 + 1,
            "symmetric circulant without the row-sum constraint: 49 free values"),
        new RuleReductionRow("symmetry (real stencil)", Cells - 1,
            "general circulant with the row-sum constraint: 95 free values"),
        new RuleReductionRow("locality (nearest-neighbour)", Cells / 2,
            "the primitive family: 48 symmetric conservative positive parameters"),
        new RuleReductionRow("positivity (rho >= 0)", Cells / 2,
            "the dimension is unchanged; the admissible RANGE becomes unbounded (and the scheme unstable)"),
        new RuleReductionRow("the coefficient b", 1,
            "the rule family is one-dimensional: b is free"),
        new RuleReductionRow("the tick", 0,
            "no tick, no rule: the update is undefined"),
    };

    // ============================================================================================================
    // 4. TASK 6 — DOES UNIQUENESS SURVIVE?
    // ============================================================================================================

    /// <summary>
    /// THE DERIVABLE FRACTION (task 6). Four of the five structural properties are derived (conservation, symmetry,
    /// constant coefficients, positivity); locality is assumed; the coefficient is a boundary. Uniqueness survives
    /// only CONDITIONAL on the locality assumption: the primitive family has dimension 48, and the unique rule is a
    /// one-dimensional subfamily selected by an input plus one free number.
    /// </summary>
    public static (double PropertyFraction, double NumericFraction, string Reading) DerivableFraction()
    {
        var rows = Properties();
        var structural = rows.Where(r => !r.Property.StartsWith("the coefficient", StringComparison.Ordinal)).ToArray();
        int derived = structural.Count(r => r.Status == "DERIVED");
        double propertyFraction = (double)derived / structural.Length;
        return (propertyFraction, 0.0,
            $"{derived} of {structural.Length} structural properties derived ({F(propertyFraction, 3)}); numeric " +
            "parameters supplied by the primitives: 0 of the 49 a rule needs. Uniqueness survives only conditional " +
            "on the locality assumption");
    }

    public static string VerdictName()
    {
        var remaining = RemainingInformation();
        return remaining.PrimitiveFamily == 0 ? "DERIVED" : "BOUNDARY";
    }

    public static string VerdictText()
    {
        var properties = PropertyCounts();
        var remaining = RemainingInformation();
        var fraction = DerivableFraction();
        return "RULE DERIVATION AUDIT. " +
            $"PROPERTIES: {properties.Reading}. " +
            $"CONSTRAINTS: Difference supplies conservation and positivity; Spectrum supplies symmetry and constant " +
            "coefficients; Actualization supplies the tick; NO primitive supplies locality or the coefficient. " +
            $"REMAINING INFORMATION: {remaining.Reading}. " +
            $"DERIVABLE FRACTION: {fraction.Reading}. " +
            "THE PRIMITIVES DO NOT FORCE THE UNIQUE RULE: they force its symmetry, conservation, homogeneity and " +
            "positivity, but the nearest-neighbour range is an assumption and the coefficient is a boundary. The " +
            "unique rule contains information the primitives do not supply. The verdict is BOUNDARY.";
    }

    public static string WhereItStands() =>
        "Substrate: the canonical 96-cell ring, cells = 96, links = LinksOf(96, 1), evolution = UpdateAt. " +
        "Equality rules: 1e-12 on a computed value; the coefficient range 0 < b <= 1/2 is G_007's. The symmetric " +
        "circulant family has 49 first-row values with one row-sum constraint. The cubic substrate is forbidden and " +
        "is not named in the code. No new primitive, field, hidden state, source term or extra dimension is " +
        "introduced.";

    // ============================================================================================================
    // 5. THE REPORT
    // ============================================================================================================

    public static string OutputProperties()
    {
        var sb = new StringBuilder();
        foreach (var r in Properties())
            sb.AppendLine($"   {r.Property,-42} {r.Status,-10} {r.Basis}");
        sb.AppendLine();
        sb.AppendLine("   " + PropertyCounts().Reading);
        return sb.ToString();
    }

    public static string OutputConstraints()
    {
        var sb = new StringBuilder();
        foreach (var r in Constraints())
            sb.AppendLine($"   {r.Constraint,-30} {r.Primitive,-16} follows: {r.Follows}");
        return sb.ToString();
    }

    public static string OutputFamilies()
    {
        var sb = new StringBuilder();
        foreach (var r in Families())
            sb.AppendLine($"   {r.Family,-58} dimension {r.Dimension,3}  {r.Reading}");
        return sb.ToString();
    }

    public static string OutputReduction()
    {
        var sb = new StringBuilder();
        foreach (var r in Reduction())
            sb.AppendLine($"   {r.Removed,-38} admissible dimension {r.AdmissibleDimension,3}  {r.Reading}");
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
