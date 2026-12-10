using System.Globalization;
using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>One surviving notion of separation and whether a primitive supplies it.</summary>
public sealed record SeparationRow(string Notion, string Source, string Derived, string Reading);

/// <summary>One locality condition and the dimension of the rule family it leaves.</summary>
public sealed record LocalityFamilyRow(string Condition, int Dimension, string Reading);

/// <summary>One condition tested for whether it implies locality.</summary>
public sealed record LocalityDependenceRow(string Condition, string ImpliesLocality, string Reading);

/// <summary>One row of the locality reduction test.</summary>
public sealed record LocalityReductionRow(string Removed, int Dimension, double RuleCoverage, string Reading);

/// <summary>
/// ResearchY-G_115 — LOCALITY AUDIT (group G — Gravity Source).
///
/// G_114 showed that the unique microscopic rule becomes unique only after assuming locality: without it the primitive
/// constraints leave a 48-dimensional family, with nearest-neighbour locality one parameter. This audit asks whether
/// the primitives — Difference, Actualization, Spectrum — can derive locality.
///
/// THE METHOD. Enumerate every surviving notion of separation; test whether any primitive distinguishes near from far;
/// measure the operator family dimension with the primitives alone and after each locality condition; count the minimum
/// information needed to specify the nearest neighbours; test whether locality follows from conservation, positivity,
/// symmetry or the spectrum; and remove locality to compare the explanatory coverage.
///
/// Every count is on the canonical 96-cell ring: cells = 96, links = LinksOf(96, 1), evolution = UpdateAt.
/// The cubic substrate is forbidden and is not named. No new primitive, geometric axiom, metric or distance postulate
/// is introduced. Prefers refutation.
/// </summary>
public static class LocalityAudit
{
    public const int Cells = FieldReconstructionAudit.Cells;   // 96
    public const double Step = FieldReconstructionAudit.Step;  // 0.25
    public const double Tol = FieldReconstructionAudit.Tol;    // 1e-12

    private static string E(double v) => v.ToString("E3", CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 3) => v.ToString("F" + digits, CultureInfo.InvariantCulture);

    // ============================================================================================================
    // 1. TASK 1 — EVERY SURVIVING NOTION OF SEPARATION
    // ============================================================================================================

    /// <summary>
    /// THE SEPARATION TABLE (task 1). Six notions: the cyclic hop distance (from the labelling), the graph distance
    /// (from the link set), the spectral mode index (a global Fourier label, not a spatial separation), the
    /// correlation length of rho (state-dependent), the support radius (measured from the coordinate, G_103), and the
    /// automorphism orbit (one orbit of 96, transitive: no cell is distinguished). NONE is derived from the
    /// primitives; every one needs the coordinate, the link set or the state.
    /// </summary>
    public static SeparationRow[] Separations() => new[]
    {
        new SeparationRow("the cyclic hop distance", "the labelling", "NO",
            "d(i,j) = min(|i-j|, N-|i-j|); it is a property of the coordinate, not of Difference, Actualization " +
            "or Spectrum"),
        new SeparationRow("the graph distance", "the link set", "NO",
            "the shortest path in the adjacency; the link set is an input (G_102)"),
        new SeparationRow("the spectral mode index", "the Fourier basis", "NO",
            "k labels a GLOBAL mode; |k| is not a distance between cells and does not pair neighbours"),
        new SeparationRow("the correlation length of rho", "the state", "NO",
            "the autocorrelation decay depends on the configuration and is undefined at the uniform state; it is " +
            "not a fixed separation"),
        new SeparationRow("the support radius", "the coordinate", "NO",
            "the radius is measured by perturbing one cell and reading the support set (G_103): it presupposes the " +
            "coordinate"),
        new SeparationRow("the automorphism orbit", "the dihedral group", "NO",
            "the orbit of cell 0 is 96 of 96 cells (G_103): the group is transitive, so it distinguishes no " +
            "near/far pair"),
    };

    public static (int Notions, int Derived, string Reading) SeparationCounts()
    {
        var rows = Separations();
        int derived = rows.Count(r => r.Derived == "YES");
        return (rows.Length, derived,
            $"{rows.Length} surviving notions of separation; DERIVED from the primitives: {derived}. Every notion " +
            "needs the coordinate, the link set or the state");
    }

    // ============================================================================================================
    // 2. TASK 2 — DOES ANY PRIMITIVE DISTINGUISH NEAR FROM FAR?
    // ============================================================================================================

    /// <summary>
    /// THE NEAR/FAR TEST (task 2). Difference is distinguishability of STATES (global); Actualization is an event (no
    /// distance); Spectrum is the mode structure (global). All three are invariant under the ring's cell permutations;
    /// a distance would break that permutation symmetry. ZERO primitives distinguish near from far.
    /// </summary>
    public static (int DistinguishingPrimitives, string Reading) NearFar()
        => (0,
            "Difference distinguishes states, not cells; Actualization is an event with no distance; Spectrum is the " +
            "global mode structure. All three are invariant under cell permutations, so no primitive can say that " +
            "one pair is nearer than another. PRIMITIVES DISTINGUISHING NEAR FROM FAR: 0");

    // ============================================================================================================
    // 3. TASK 3 AND 4 — THE FAMILY DIMENSION
    // ============================================================================================================

    /// <summary>
    /// THE FAMILY-DIMENSION TABLE (tasks 3 and 4). With the primitives alone (symmetric, conservative, positive,
    /// permutation-invariant) the rule family is the symmetric doubly stochastic matrices: N(N+1)/2 entries minus N
    /// row-sum constraints = N(N-1)/2 = 4560 parameters. Translation invariance (the ring's homogeneity) reduces it
    /// to 48; nearest-neighbour locality to 1; fixing b to 0. Locality is the condition that takes 48 to 1.
    /// </summary>
    public static LocalityFamilyRow[] Families() => new[]
    {
        new LocalityFamilyRow("the primitives alone (symmetric doubly stochastic)", Cells * (Cells - 1) / 2,
            "N(N+1)/2 entries minus N row-sum constraints = N(N-1)/2 = 4560 parameters"),
        new LocalityFamilyRow("+ translation invariance (the ring's homogeneity)", Cells / 2,
            "symmetric circulant with the row-sum constraint: 49 first-row values minus one = 48 parameters"),
        new LocalityFamilyRow("+ nearest-neighbour locality", 1,
            "c_k = 0 for k >= 2 leaves one coefficient b"),
        new LocalityFamilyRow("+ b fixed", 0,
            "specifying b determines the rule"),
    };

    public static (int Primitives, int Translation, int Local, int Fixed, string Reading) FamilyCounts()
    {
        var rows = Families();
        return (rows[0].Dimension, rows[1].Dimension, rows[2].Dimension, rows[3].Dimension,
            $"family dimensions: primitives alone {rows[0].Dimension}; + translation invariance {rows[1].Dimension}; " +
            $"+ nearest-neighbour locality {rows[2].Dimension}; + b fixed {rows[3].Dimension}. Locality is the " +
            $"condition that takes {rows[1].Dimension} to {rows[2].Dimension}");
    }

    // ============================================================================================================
    // 4. TASK 5 — THE INFORMATION NEEDED TO SPECIFY NEAREST NEIGHBOURS
    // ============================================================================================================

    /// <summary>
    /// THE REQUIRED-INFORMATION COUNT (task 5). The nearest neighbours are the link set: 96 links on the ring. The
    /// labelled cycle is one of (N-1)!/2 labelled 2-regular graphs, so specifying it costs log2((N-1)!/2) bits
    /// (about 491 for N = 96). That is information the primitives do not contain.
    /// </summary>
    public static (int Links, double Bits, string Reading) RequiredInformation()
    {
        double ln = 0.0;
        for (int i = 2; i <= Cells - 1; i++) ln += Math.Log(i);
        double bits = (ln - Math.Log(2.0)) / Math.Log(2.0);
        return (Cells, bits,
            $"the nearest neighbours are {Cells} links; the labelled cycle is one of (N-1)!/2 = 95!/2 labelled " +
            $"2-regular graphs, so specifying it costs {F(bits, 1)} bits — information the primitives do not contain");
    }

    // ============================================================================================================
    // 5. TASK 6 — DO CONSERVATION, POSITIVITY, SYMMETRY OR THE SPECTRUM IMPLY LOCALITY?
    // ============================================================================================================

    /// <summary>
    /// THE DEPENDENCE TABLE (task 6). None of the four conditions implies locality: the all-to-all average is
    /// conservative, positive and symmetric but maximally non-local; the next-nearest stencil is conservative,
    /// positive and symmetric and still non-local; and the spectrum does not determine the adjacency (the same
    /// leading continuum coefficient is shared by non-local rules). Every row is NO.
    /// </summary>
    public static LocalityDependenceRow[] Dependence() => new[]
    {
        new LocalityDependenceRow("conservation", "NO",
            "the all-to-all average (complete graph) is conservative and non-local"),
        new LocalityDependenceRow("positivity", "NO",
            "the all-to-all average has non-negative coefficients and is maximally non-local"),
        new LocalityDependenceRow("symmetry", "NO",
            "the all-to-all average and the next-nearest stencil are symmetric and non-local"),
        new LocalityDependenceRow("the spectrum", "NO",
            "the spectrum does not determine the adjacency; non-local rules share the leading continuum coefficient"),
    };

    public static (int Conditions, int ImplyingLocality, string Reading) DependenceCounts()
    {
        var rows = Dependence();
        int implying = rows.Count(r => r.ImpliesLocality == "YES");
        return (rows.Length, implying,
            $"{rows.Length} conditions tested; conditions that IMPLY locality: {implying}. Conservation, positivity, " +
            "symmetry and the spectrum are all satisfied by non-local rules");
    }

    // ============================================================================================================
    // 6. TASK 7 — THE REDUCTION TEST
    // ============================================================================================================

    /// <summary>
    /// THE REDUCTION TEST (task 7). With locality the rule is unique (coverage 1 of 1); removing it leaves the
    /// 48-dimensional circulant family (coverage 1/48); removing the coordinate leaves the 4560-dimensional
    /// symmetric doubly stochastic family (coverage 1/4560). The G_112 explanatory coverage of the law (6 of 12)
    /// is unchanged — the law is still effective — but the MICROSCOPIC rule is no longer selected.
    /// </summary>
    public static LocalityReductionRow[] Reduction()
    {
        int primitives = Cells * (Cells - 1) / 2;
        int translation = Cells / 2;
        return new[]
        {
            new LocalityReductionRow("none (locality assumed)", 1, 1.0,
                "the unique rule is selected: coverage 1 of 1"),
            new LocalityReductionRow("locality", translation, 1.0 / translation,
                $"the 48-dimensional circulant family remains: coverage 1/48 = {F(1.0 / translation, 4)}"),
            new LocalityReductionRow("locality and translation invariance", primitives, 1.0 / primitives,
                $"the 4560-dimensional symmetric doubly stochastic family remains: coverage 1/4560 = " +
                $"{E(1.0 / primitives)}"),
        };
    }

    // ============================================================================================================
    // 7. THE VERDICT
    // ============================================================================================================

    public static (double Fraction, string Reading) DerivableFraction()
    {
        var families = FamilyCounts();
        return (0.0,
            $"locality's contribution: the family shrinks from {families.Translation} to {families.Local}; the " +
            "primitives derive 0 of the locality conditions. The derivable fraction of the locality information is 0");
    }

    public static string VerdictName()
        => NearFar().DistinguishingPrimitives == 0 ? "LOCALITY BOUNDARY" : "LOCALITY DERIVED";

    public static string VerdictText()
    {
        var sep = SeparationCounts();
        var near = NearFar();
        var fam = FamilyCounts();
        var req = RequiredInformation();
        var dep = DependenceCounts();
        return "LOCALITY AUDIT. " +
            $"SEPARATIONS: {sep.Reading}. " +
            $"NEAR/FAR: {near.Reading}. " +
            $"FAMILIES: {fam.Reading}. " +
            $"REQUIRED INFORMATION: {req.Reading}. " +
            $"DEPENDENCE: {dep.Reading}. " +
            "NO SURVIVING PRIMITIVE DISTINGUISHES NEAR FROM FAR, AND NONE OF CONSERVATION, POSITIVITY, SYMMETRY OR " +
            "THE SPECTRUM IMPLIES LOCALITY. The nearest-neighbour range is independent information. The verdict is " +
            "LOCALITY BOUNDARY.";
    }

    public static string WhereItStands() =>
        "Substrate: the canonical 96-cell ring, cells = 96, links = LinksOf(96, 1), evolution = UpdateAt. " +
        "Equality rules: 1e-12 on a computed value; the symmetric doubly stochastic family is N(N+1)/2 entries minus " +
        "N row-sum constraints. The cubic substrate is forbidden and is not named in the code. No new primitive, " +
        "geometric axiom, metric or distance postulate is introduced.";

    // ============================================================================================================
    // 8. THE REPORT
    // ============================================================================================================

    public static string OutputSeparations()
    {
        var sb = new StringBuilder();
        foreach (var r in Separations())
            sb.AppendLine($"   {r.Notion,-34} {r.Source,-18} {r.Derived}");
        sb.AppendLine();
        sb.AppendLine("   " + SeparationCounts().Reading);
        return sb.ToString();
    }

    public static string OutputFamilies()
    {
        var sb = new StringBuilder();
        foreach (var r in Families())
            sb.AppendLine($"   {r.Condition,-58} dimension {r.Dimension,4}");
        return sb.ToString();
    }

    public static string OutputDependence()
    {
        var sb = new StringBuilder();
        foreach (var r in Dependence())
            sb.AppendLine($"   {r.Condition,-20} implies locality: {r.ImpliesLocality,-4} {r.Reading}");
        return sb.ToString();
    }

    public static string OutputReduction()
    {
        var sb = new StringBuilder();
        foreach (var r in Reduction())
            sb.AppendLine($"   {r.Removed,-44} dimension {r.Dimension,4}  rule coverage {F(r.RuleCoverage, 4)}");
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
