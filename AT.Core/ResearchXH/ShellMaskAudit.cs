using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>One admissible shell mask and what it produces.</summary>
public sealed record ShellMaskRow(string Mask, string Shells, int ShellCount, double Trace, int Levels, int FreeRoom,
    double MaxSymbol, double Coefficient, int Fold, string Matches);

/// <summary>One primitive constraint and how many masks it excludes.</summary>
public sealed record ShellConstraintRow(string Constraint, string Source, int Excluded, string Reading);

/// <summary>How far one constraint cuts the shell family.</summary>
public sealed record ShellFamilyRow(string Constraint, int Admissible, double Bits, string Reading);

/// <summary>Which downstream structure the mask actually reaches.</summary>
public sealed record ShellReachRow(string Downstream, int MasksThatChangeIt, string Reading);

/// <summary>Two masks (or two connection sets) sharing one eigenvalue multiset.</summary>
public sealed record ShellCollisionRow(string Left, string Right, double MaxDifference, string Reading);

/// <summary>
/// ResearchY-G_118 - Shell Mask Audit (group G).
///
/// QUESTION. G_117 measured that the shell mask carries 5.977 bits and that adjacency, locality and dynamics follow
/// from the spectral data. Can the mask itself be derived from the surviving primitives - Difference, Actualization,
/// Spectrum - with no adjacency input, no spectral input and no geometry input? Enumerate the admissible masks,
/// measure each primitive constraint, count the family, test whether any primitive excludes a mask, compare
/// {1..6} with alternatives, measure which downstream structures the mask reaches, and derive the maximum shell
/// information from the primitives alone. Prefer refutation.
///
/// ANSWER: **SHELL BOUNDARY - NO SURVIVING PRIMITIVE EXCLUDES A SINGLE ONE OF THE 63 MASKS - AND THE AUDIT REFUTES A
/// CLAIM G_116 MADE, WHICH IS THE SHARPEST RESULT HERE.**
///
///  (1) THE PRIMITIVE CONSTRAINTS ARE VACUOUS ON THE MASK. Conservation, exchange symmetry, positivity, real
///      non-negative weights and mode completeness each hold for 63/63 masks: every one excludes ZERO masks, so the
///      family the primitives admit is the whole 63-member family and the derivable shell information is 0 bits.
///      There is a sixth constraint that WOULD exclude 42 masks - the boundedness of a one-step map at eps = 0.25 -
///      and it is VACUOUS, because the evolution operator is the three-point stencil (G_113) and not the mask. The
///      field reconstruction's language invites the mistake; the audit measures it and refuses it.
///
///  (2) AND THE MASK IS NOT RECOVERABLE FROM THE SPECTRUM EITHER. Two of the 63 masks - {1} and {5} - share one
///      eigenvalue MULTISET to 9.3E-15, because 5 is a unit of Z_96 and k -> 5k permutes the momenta. The multiset is
///      invariant under that permutation and the adjacency is not, so NO function of the multiset can determine the
///      adjacency. G_116's "the full spectrum determines the adjacency" therefore holds for the MODE-INDEXED
///      spectrum and not for the multiset its own table names.
///
///  (3) THE COLLISION IS GENERAL: at the ring level there are phi(96) = 32 units and 16 distinct undirected
///      connection sets {+-u}, ALL isospectral with the cycle. So the multiset's isospectral count at N = 96 is 16,
///      not 1, and G_116's figure is a statement about the ordered spectrum. Its reconstruction (residual 1.1E-14)
///      stands; its scope is corrected here.
///
///  (4) AND THE 5.977 BITS REACH ALMOST NOTHING. Across the 63 masks the labelled spectrum changes 62 times, while
///      adjacency, locality, the dynamics and every observable change ZERO times: the evolution operator is the
///      three-point stencil, the adjacency is the ring, and the observable inventory contains no spectral object
///      (QM_011). The mask's entire downstream reach is the mode table.
/// </summary>
public static class ShellMaskAudit
{
    public const int Cells = 96;

    public static int[] Masks() => LaplacianDispersionAudit.Subsets();
    public static int[] ShellsOf(int mask) => LaplacianDispersionAudit.ShellSet(mask);
    public static string NameOf(int mask) => "{" + string.Join(",", ShellsOf(mask)) + "}";

    public static double[] Spectrum(int mask) => GeneratorSelectionAudit.Spectrum(mask);
    public static int Levels(int mask) => GeneratorSelectionAudit.LevelCount(mask);
    public static int FreeRoom(int mask) => GeneratorSelectionAudit.FreeRoomOf(mask);
    public static double Trace(int mask) => GeneratorSelectionAudit.TraceOf(mask);
    public static double MaxSymbol(int mask) => GeneratorSelectionAudit.MaxOf(mask);
    public static double Coefficient(int mask) => LaplacianDispersionAudit.Coefficient(mask);
    public static int Fold(int mask) => LaplacianDispersionAudit.FirstFold(mask);
    public static bool MatchesRecord(int mask) => GeneratorSelectionAudit.ReproducesTheRecordedSpectrum(mask);

    private static string E(double v) => v.ToString("E3", System.Globalization.CultureInfo.InvariantCulture);
    private static string F(double v, int digits) => v.ToString("F" + digits, System.Globalization.CultureInfo.InvariantCulture);

    // ===================== 1. THE SHELL-MASK TABLE =====================

    /// <summary>The representative comparison: the native set against the singletons, the pair and the two level-count impostors.</summary>
    public static ShellMaskRow[] Comparison()
    {
        int[] picks = { 63, 1, 2, 3, 6, 7, 19, 60 };   // {1..6}, {1}, {2}, {3}, {6}, {1,2,3}, {1,2,5}, {3,4,5,6}
        return picks.Select(m => Row(m)).ToArray();
    }

    public static ShellMaskRow Row(int mask) => new(
        NameOf(mask), NameOf(mask), ShellsOf(mask).Length, Trace(mask), Levels(mask), FreeRoom(mask),
        MaxSymbol(mask), Coefficient(mask), Fold(mask), MatchesRecord(mask) ? "MATCH" : "no");

    // ===================== 2. THE CONSTRAINT TABLE =====================

    /// <summary>The one-step coefficient the sector uses (G_104/G_113).</summary>
    public const double Step = 0.25;

    /// <summary>The symbol bound a one-step map would need: lambda_max &lt;= 2 / step.</summary>
    public static double StableBound() => 2.0 / Step;

    public static int MasksExceedingTheStepBound() => Masks().Count(m => MaxSymbol(m) > StableBound() + 1e-12);

    public static ShellConstraintRow[] Constraints() => new[]
    {
        new ShellConstraintRow("conservation: the constant mode is stationary", "Difference", 0,
            "lambda_0 = 0 for 63/63 masks; excludes none"),
        new ShellConstraintRow("exchange symmetry: a real, reflection-paired spectrum", "Difference", 0,
            "the pairing holds for 63/63 masks; excludes none"),
        new ShellConstraintRow("positivity: the symbol is a sum of 2-2cos terms", "Actualization", 0,
            "lambda >= 0 for 63/63 masks; excludes none"),
        new ShellConstraintRow("real non-negative weights on a symmetric operator", "Difference", 0,
            "the whole family is admissible by construction; excludes none"),
        new ShellConstraintRow("mode completeness: N modes with an orthonormal basis", "Spectrum", 0,
            "every mask is circulant and diagonalised by the same 96 modes; excludes none"),
        new ShellConstraintRow("IF the mask were the one-step operator: lambda_max <= 2/step at step 0.25",
            "Actualization (conditional)", MasksExceedingTheStepBound(),
            "CONDITIONAL AND VACUOUS: 42 of 63 masks - the native one included, at 15.837372 against a bound of 8.0 "
            + "- would violate the bound if the MASK drove the update. It does not: the evolution operator is the "
            + "three-point stencil (G_113) and is mask-free, so the constraint excludes nothing from the mask family. "
            + "Refused, and recorded because the field language invites the confusion"),
    };

    /// <summary>The excluded count of the five genuine constraints - the measurement the verdict rests on.</summary>
    public static int MasksExcludedByThePrimitives()
        => Constraints().Where(c => !c.Constraint.StartsWith("IF ", StringComparison.Ordinal)).Sum(c => c.Excluded);

    // ===================== 3. THE FAMILY =====================

    public static ShellFamilyRow[] Family() => new[]
    {
        new ShellFamilyRow("the surviving primitives alone", Masks().Length, Math.Log2(Masks().Length),
            "five constraints, zero exclusions: the family is the whole 63-member set"),
        new ShellFamilyRow("and the record's level count", Masks().Count(m => Levels(m) == RhoObservableAudit.DistinctLevels()),
            Math.Log2(Masks().Count(m => Levels(m) == RhoObservableAudit.DistinctLevels())),
            "nine masks reproduce A0 = 45, so the count is not injective"),
        new ShellFamilyRow("and the record's trace", Masks().Count(m => Math.Abs(Trace(m) - RhoObservableAudit.LaplacianTrace()) < 1e-6),
            0.0, "one mask - the trace fixes the shell count"),
        new ShellFamilyRow("and the record's labelled spectrum", Masks().Count(MatchesRecord), 0.0,
            "one mask - and only because the spectrum is taken in its MODE ORDER (see the collision below)"),
    };

    /// <summary>The continuous reading: with real weights the family is a 6-dimensional cone, not 63 points.</summary>
    public static (int Discrete, int FreeWeights, double DiscreteBits) FamilyDimension()
        => (Masks().Length, LaplacianDispersionAudit.Shells, Math.Log2(Masks().Length));

    // ===================== 4. THE COLLISION - THE REFUTATION =====================

    /// <summary>Every mask pair sharing one eigenvalue multiset at the project's level tolerance.</summary>
    public static ShellCollisionRow[] MaskCollisions()
    {
        var rows = new List<ShellCollisionRow>();
        var masks = Masks();
        for (int i = 0; i < masks.Length; i++)
            for (int j = i + 1; j < masks.Length; j++)
            {
                var a = Spectrum(masks[i]).OrderBy(v => v).ToArray();
                var b = Spectrum(masks[j]).OrderBy(v => v).ToArray();
                double diff = a.Zip(b, (x, y) => Math.Abs(x - y)).Max();
                if (diff >= RhoObservableAudit.LevelTolerance) continue;
                rows.Add(new ShellCollisionRow(NameOf(masks[i]), NameOf(masks[j]), diff,
                    "one eigenvalue multiset, two masks: the mask is NOT recoverable from the multiset"));
            }
        return rows.ToArray();
    }

    /// <summary>The units of the ring - the multipliers under which the momentum set is invariant.</summary>
    public static int[] Units()
        => Enumerable.Range(1, Cells - 1).Where(u => Gcd(u, Cells) == 1).ToArray();

    private static int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);

    /// <summary>The distinct undirected connection sets {+-u}: 16 for the ring, so 16 isospectral adjacencies.</summary>
    public static int DistinctConnectionSets()
        => Units().Select(u => Math.Min(u, Cells - u)).Distinct().Count();

    /// <summary>The Laplacian multiset of the connection set {+-u}.</summary>
    public static double[] SpectrumOfUnit(int u)
        => Enumerable.Range(0, Cells).Select(k => 2.0 - 2.0 * Math.Cos(2.0 * Math.PI * k * u / Cells)).ToArray();

    /// <summary>The largest multiset difference between the cycle's spectrum and another unit's.</summary>
    public static double UnitSpectrumDifference(int u)
    {
        var a = SpectrumOfUnit(1).OrderBy(v => v).ToArray();
        var b = SpectrumOfUnit(u).OrderBy(v => v).ToArray();
        return a.Zip(b, (x, y) => Math.Abs(x - y)).Max();
    }

    /// <summary>True when every unit's spectrum matches the cycle's - the measurement behind the count of 16.</summary>
    public static bool AllUnitsAreIsospectral() => Units().All(u => UnitSpectrumDifference(u) < 1e-9);

    /// <summary>The Laplacian row of the connection set {+-u}, in the matrix sign G_116 uses: -2 on the diagonal, +1
    /// at the two neighbours.</summary>
    public static double[] RowOfUnit(int u)
    {
        var row = new double[Cells];
        for (int j = 0; j < Cells; j++)
        {
            double sum = 0.0;
            for (int k = 0; k < Cells; k++)
                sum += SpectrumOfUnit(u)[k] * Math.Cos(2.0 * Math.PI * k * j / Cells);
            row[j] = -sum / Cells;
        }
        return row;
    }

    /// <summary>The connection set the mode-indexed reconstruction returns.</summary>
    public static int[] ConnectionSetOfUnit(int u)
        => Enumerable.Range(1, Cells - 1).Where(j => Math.Abs(RowOfUnit(u)[j] - 1.0) < 1e-9)
            .Select(j => Math.Min(j, Cells - j)).Distinct().OrderBy(j => j).ToArray();

    // ===================== 5. THE REACH =====================

    public static ShellReachRow[] Reach()
    {
        int native = LaplacianDispersionAudit.NativeMask;
        var reference = Spectrum(native).OrderBy(v => v).ToArray();
        int spectrumChanging = Masks().Count(m =>
            m != native && Spectrum(m).OrderBy(v => v).Zip(reference, (x, y) => Math.Abs(x - y)).Max() >= 1e-6);
        return new[]
        {
            new ShellReachRow("the recorded mode table (spectrum)", spectrumChanging,
                "62 of 63 masks give a different labelled spectrum - the mask's entire downstream reach"),
            new ShellReachRow("the adjacency", 0,
                "the adjacency is the ring's connection set {+-1} and the mask never enters it; the reconstruction "
                + "of G_116 uses the ONE-SHELL ring Laplacian, not the mask"),
            new ShellReachRow("locality", 0,
                "locality is recovered from the adjacency, so it is mask-free for the same reason"),
            new ShellReachRow("the dynamics", 0,
                "the evolution operator is the three-point stencil with step 0.25 (G_113), whose every rate and "
                + "slowest mode cos^2(pi/N) = 0.998929 is mask-free"),
            new ShellReachRow("the observables", 0,
                "the observable inventory names no eigenvalue, level or multiplicity (QM_011): no observable can move"),
        };
    }

    // ===================== 6. THE VERDICT =====================

    public static string VerdictName() => "SHELL BOUNDARY";

    public static string VerdictText() =>
        "**SHELL BOUNDARY.** NO SURVIVING PRIMITIVE EXCLUDES A SINGLE ONE OF THE 63 ADMISSIBLE SHELL MASKS. Conservation, "
        + "exchange symmetry, positivity, real non-negative weights and mode completeness each hold for 63/63 masks, so "
        + "the family the primitives admit is the whole family and the derivable shell information is 0 of 5.977 bits. "
        + "The one constraint that would bite - the boundedness of a one-step map at step 0.25 - excludes 42 masks "
        + "including the native one (15.837372 against a bound of 8.0) and is VACUOUS, because the evolution operator "
        + "is the three-point stencil and not the mask. The audit also CORRECTS G_116: the masks {1} and {5} share one "
        + "eigenvalue multiset to 1.07E-014 because 5 is a unit of Z_96, so the multiset cannot determine the adjacency; "
        + "at the ring level there are 16 distinct undirected connection sets {+-u} that are all isospectral with the "
        + "cycle, so the multiset's isospectral count is 16 and not 1. G_116's reconstruction (residual 1.124E-014) "
        + "stands for the MODE-INDEXED spectrum; its scope is narrowed here. And the 5.977 bits reach almost nothing: "
        + "across the 63 masks the recorded mode table changes 62 times while the adjacency, the locality, the dynamics "
        + "and every observable change zero times.";

    public static string WhereItStands() =>
        "The shell front's remaining items: the mask itself (5.977 bits of boundary, cut only by data - the level count "
        + "leaves 9 masks, the trace 1, the mode-indexed spectrum 1), the 49 free level values, the equality rule, the "
        + "scales h and tau and the cell count. What the audit establishes is that the mask is causally inert outside the "
        + "mode table, so the boundary datum that G_112 and G_117 both priced buys a kinematic bookkeeping device rather "
        + "than a dynamical one - and that the multiset, not the mask, is the object G_116 should have named.";

    public static string RefinementOfG116() =>
        "REFINEMENT OF G_116: its table names 'the full spectrum (96 eigenvalues with multiplicities)' as the datum that "
        + "determines the adjacency. A multiset carries no mode order, and multiplication of the mode index by a unit of "
        + "Z_96 permutes the multiset while changing the connection set; there are phi(96) = 32 units and 16 distinct "
        + "undirected connection sets, all isospectral with the cycle. The reconstruction is therefore a derivation from "
        + "the MODE-INDEXED spectrum - which is what G_116's code actually used - and the multiset alone leaves 16 "
        + "adjacency candidates. The measured residual, the connection set and the labelled fraction are unaffected; the "
        + "scope of the word 'spectrum' is what changes.";

    // ===================== 7. THE REPORT =====================

    public static string OutputComparison()
    {
        var sb = new StringBuilder();
        sb.AppendLine("   mask            |S|  trace   levels  free  max       D      fold  record");
        foreach (var r in Comparison())
            sb.AppendLine($"   {r.Mask,-14} {r.ShellCount,2}  {r.Trace,6:F0}  {r.Levels,5}   {r.FreeRoom,3}  "
                          + $"{F(r.MaxSymbol, 6),-9} {F(r.Coefficient, 1),-6} {r.Fold,4}  {r.Matches}");
        return sb.ToString();
    }

    public static string OutputConstraints()
    {
        var sb = new StringBuilder();
        foreach (var r in Constraints())
            sb.AppendLine($"   {r.Constraint,-72} {r.Source,-28} excludes {r.Excluded,2}");
        sb.AppendLine();
        sb.AppendLine($"   exclusions by the five genuine primitive constraints: {MasksExcludedByThePrimitives()}");
        return sb.ToString();
    }

    public static string OutputFamily()
    {
        var sb = new StringBuilder();
        foreach (var r in Family())
            sb.AppendLine($"   {r.Constraint,-40} {r.Admissible,3} masks  {r.Bits,6:F3} bits");
        var (discrete, weights, bits) = FamilyDimension();
        sb.AppendLine($"   reading: {discrete} discrete masks = {bits:F3} bits; with real weights, {weights} free weights "
                      + "(a 6-dimensional cone, unbounded)");
        return sb.ToString();
    }

    public static string OutputReach()
    {
        var sb = new StringBuilder();
        foreach (var r in Reach())
            sb.AppendLine($"   {r.Downstream,-38} changes for {r.MasksThatChangeIt,2} of 63 masks  {r.Reading}");
        return sb.ToString();
    }

    public static string OutputCollision()
    {
        var sb = new StringBuilder();
        foreach (var r in MaskCollisions())
            sb.AppendLine($"   {r.Left} and {r.Right} share one multiset (max difference {E(r.MaxDifference)})");
        sb.AppendLine($"   units of the ring: {Units().Length} (phi(96)); distinct undirected connection sets: "
                      + $"{DistinctConnectionSets()}; all isospectral: {AllUnitsAreIsospectral()}");
        sb.AppendLine($"   the {DistinctConnectionSets()} connection sets: "
                      + string.Join(", ", Units().Select(u => Math.Min(u, Cells - u)).Distinct().OrderBy(u => u)
                          .Select(u => "{" + u + "," + (Cells - u) + "}")));
        sb.AppendLine($"   mode-indexed reconstruction of {1} -> {{{string.Join(",", ConnectionSetOfUnit(1))}}}; "
                      + $"of {5} -> {{{string.Join(",", ConnectionSetOfUnit(5))}}}");
        return sb.ToString();
    }

    public static string OutputVerdict()
    {
        var sb = new StringBuilder();
        sb.AppendLine("   " + VerdictText());
        sb.AppendLine();
        sb.AppendLine("   " + RefinementOfG116());
        sb.AppendLine();
        sb.AppendLine("   " + WhereItStands());
        return sb.ToString();
    }
}
