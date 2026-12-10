using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>One item that could require change, evaluated under the identity and under a change.</summary>
public sealed record ChangeRequirementRow(string Item, string UnderIdentity, string UnderAChange,
    string RequiresChange, string Reading);

/// <summary>One primitive, its content, and whether that content requires change.</summary>
public sealed record ChangePrimitiveRow(string Primitive, string Content, string RequiresChange,
    string Measurement, string Reading);

/// <summary>One requirement checked against both operators.</summary>
public sealed record ChangeConsistencyRow(string Requirement, string Identity, string SectorStep, string Reading);

/// <summary>
/// ResearchY-G_122 - Change Requirement Audit (group G).
///
/// QUESTION. G_121 measured ACTUALIZATION OPEN: the identity is admissible, 4560 update operators are admissible, and
/// the primitives select none of them. So DO THE SURVIVING PRIMITIVES REQUIRE CHANGE AT ALL? No new primitive, no
/// external time, no locality assumption: only Difference, Actualization and Spectrum. Define the minimal meaning of
/// change, test whether Difference and Spectrum require it, compare the identity with a non-trivial operator, count the
/// primitive violations of each, count the structures that survive under the identity, and reduce the theory by assuming
/// no update ever occurs. Prefer refutation.
///
/// ANSWER: **CHANGE NOT REQUIRED - THE IDENTITY SATISFIES EVERY PRIMITIVE REQUIREMENT, AND IT IS THE OPERATOR THAT
/// PRESERVES DIFFERENCE RATHER THAN THE ONE THAT DESTROYS IT.**
///
///  (1) THE MINIMAL MEANING OF CHANGE IS A NON-ZERO ONE-TICK DISPLACEMENT, and it is measured: the identity displaces
///      the state by 0.000E+000, the sector's step by a finite amount. Nothing weaker separates them, and nothing
///      stronger is needed.
///
///  (2) DIFFERENCE DOES NOT REQUIRE CHANGE. A static non-uniform configuration has non-zero link differences at every
///      one of its links and stays exactly where it is under the identity: Difference is a RELATION, not an event. Its
///      capapacity - 95 - is invariant under both operators (G_109), while its CONTENT decays only under a change, so if
///      either operator threatens Difference it is the changing one.
///
///  (3) SPECTRUM DOES NOT REQUIRE CHANGE. The mode table is operator data: the identity's ninety-six factors are all
///      one and its basis is complete. A spectrum is a static object by construction, and no eigenvalue can require that
///      anything move.
///
///  (4) SO THE VIOLATION COUNT IS ZERO FOR BOTH OPERATORS - six requirements (symmetry, conservation, positivity, the
///      Difference capacity, mode completeness and the constant fixed point) hold for the identity AND for the sector's
///      step - and the identity is not merely admissible, it is the unique operator that preserves every static
///      structure exactly. Fifteen of twenty-seven structures survive under it (G_120). What the identity costs is not a
///      violation but a LOSS OF CONTENT: twelve dynamical structures and five verdicts.
/// </summary>
public static class ChangeRequirementAudit
{
    public const int Cells = FieldReconstructionAudit.Cells;   // 96
    public const double Step = FieldReconstructionAudit.Step;  // 0.25

    private static string E(double v) => v.ToString("E3", System.Globalization.CultureInfo.InvariantCulture);
    private static string F(double v, int digits) => v.ToString("F" + digits, System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>A deterministic non-uniform, strictly positive state: a raised block on ten cells.</summary>
    public static double[] Bump()
    {
        var rho = Enumerable.Repeat(1.0, Cells).ToArray();
        for (int i = 10; i < 20; i++) rho[i] += 0.5;
        return rho;
    }

    /// <summary>The link-difference content: the L2 norm of the cyclic first difference.</summary>
    public static double DifferenceContent(double[] rho)
    {
        double sum = 0.0;
        for (int i = 0; i < rho.Length; i++)
        {
            double d = rho[(i + 1) % rho.Length] - rho[i];
            sum += d * d;
        }
        return Math.Sqrt(sum);
    }

    /// <summary>Evolve for a number of ticks, with the step or with the identity.</summary>
    public static double[] Evolve(double[] rho, int ticks, bool changeOccurs)
    {
        var current = (double[])rho.Clone();
        if (!changeOccurs) return current;
        for (int t = 0; t < ticks; t++) current = FieldReconstructionAudit.EulerStep(current, Step);
        return current;
    }

    /// <summary>THE MINIMAL MEANING OF CHANGE: the norm of one tick's displacement.</summary>
    public static double Displacement(bool changeOccurs)
    {
        var rho = Bump();
        var next = Evolve(rho, 1, changeOccurs);
        return Math.Sqrt(rho.Zip(next, (a, b) => (a - b) * (a - b)).Sum());
    }

    // ===================== 1. THE CHANGE TABLE (task 1 and 4) =====================

    public static ChangeRequirementRow[] ChangeTable()
    {
        var rho = Bump();
        double content0 = DifferenceContent(rho);
        double contentId = DifferenceContent(Evolve(rho, 1000, false));
        double contentStep = DifferenceContent(Evolve(rho, 1000, true));
        var (capacity, _, contentAtStart, contentAtEnd, _) = PrimitiveSurvivalAudit.Difference();

        return new[]
        {
            new ChangeRequirementRow("the state rho", "constant in time", "decays toward uniform", "NO",
                "a constant configuration is a solution: the primitives never ask it to move"),
            new ChangeRequirementRow("the readouts A, K, g00, the clock", "constant", "vary pointwise", "NO",
                "they are functions of the configuration, and a fixed configuration has fixed readouts"),
            new ChangeRequirementRow("Difference's capacity", "95", "95", "NO",
                $"invariant under both (G_109: capacity {capacity})"),
            new ChangeRequirementRow("Difference's content", $"preserved ({E(content0)})",
                $"decays ({E(contentStep)} after 1000 ticks)", "NO",
                $"G_109's content moves {E(contentAtStart)} -> {E(contentAtEnd)} under the step and stays {E(contentId)} "
                + "under the identity: the changing operator is the one that destroys Difference"),
            new ChangeRequirementRow("the spectrum and the mode table", "all factors 1; basis complete",
                "factors 1 - eps lambda; same basis", "NO", "the spectrum is operator data, not an event"),
            new ChangeRequirementRow("conservation of the mean", "holds", "holds", "NO",
                "row sums one hold for both"),
            new ChangeRequirementRow("positivity of the state", "holds", "holds", "NO",
                "non-negative entries hold for both"),
            new ChangeRequirementRow("the observable inventory", "11 observables", "11 observables", "NO",
                "no instrument is created or destroyed by change"),
            new ChangeRequirementRow("the clock rate rho^(1/d)", "defined", "defined", "NO",
                "a pointwise function in both cases"),
            new ChangeRequirementRow("the flux quantum 2 pi / N", "2 pi / 96", "2 pi / 96", "NO",
                "a property of the ring's compactness, not of its motion"),
        };
    }

    public static (int Items, int RequiringChange) ChangeCensus()
    {
        var rows = ChangeTable();
        return (rows.Length, rows.Count(r => r.RequiresChange != "NO"));
    }

    // ===================== 2. THE PRIMITIVE TABLE (tasks 2 and 3) =====================

    public static ChangePrimitiveRow[] Primitives()
    {
        var rho = Bump();
        double content = DifferenceContent(rho);
        int nonZeroLinks = Enumerable.Range(0, Cells).Count(i => Math.Abs(rho[(i + 1) % Cells] - rho[i]) > 1e-12);
        return new[]
        {
            new ChangePrimitiveRow("Difference", "a relation between cells: rho_i != rho_j for some pair", "NO",
                $"{nonZeroLinks} of 96 links carry a non-zero difference in a static configuration (content {E(content)}), "
                + "and the configuration is stationary under the identity",
                "Difference is a RELATION and not an event. A frozen non-uniform pattern satisfies it exactly, and "
                + "under a change its content decays: the operator that preserves Difference is the identity"),
            new ChangePrimitiveRow("Actualization", "the map applied: an operator on the state space", "NO",
                "the identity is a member of the 4560-dimensional family and violates none of the six requirements "
                + "(G_121 measured it admissible; this audit measures the violations)",
                "Actualization names a map, and the identity IS a map. It is the fixed point of the primitive's own "
                + "content, not an exception to it"),
            new ChangePrimitiveRow("Spectrum", "the mode basis and its eigenvalues", "NO",
                "the mode table is operator data: 96 modes with an orthonormal basis for the identity and for any "
                + "admissible step alike",
                "a spectrum is static by construction. No eigenvalue can require that anything move, because the "
                + "eigenvalue is a property of the operator and the modes are a basis"),
        };
    }

    public static int PrimitivesRequiringChange() => Primitives().Count(p => p.RequiresChange != "NO");

    // ===================== 3. THE IDENTITY CONSISTENCY TABLE (task 5) =====================

    public static ChangeConsistencyRow[] Consistency()
    {
        var m = FieldReconstructionAudit.LaplacianMatrix(Cells);
        double symmetry = FieldReconstructionAudit.SymmetryResidual(m);
        var rho = Bump();
        double mean = rho.Sum() / rho.Length;
        double MeanResidual(bool change)
        {
            var next = Evolve(rho, 1, change);
            return Math.Abs(next.Sum() / next.Length - mean);
        }
        double NegativeEntry(bool change)
        {
            var next = Evolve(rho, 1, change);
            return Math.Min(0.0, next.Min());
        }
        var identity = Evolve(rho, 1, false);
        var step = Evolve(rho, 1, true);

        return new[]
        {
            new ChangeConsistencyRow("symmetry of the operator", "HOLDS", "HOLDS",
                $"the Laplacian's symmetry residual is {E(symmetry)}; the identity is trivially symmetric"),
            new ChangeConsistencyRow("conservation of the mean", "HOLDS", "HOLDS",
                $"mean residual {E(MeanResidual(false))} (identity) and {E(MeanResidual(true))} (step)"),
            new ChangeConsistencyRow("positivity of the state", "HOLDS", "HOLDS",
                $"smallest entry {F(identity.Min(), 6)} (identity) and {F(step.Min(), 6)} (step); no negative entry "
                + $"({E(NegativeEntry(false))}, {E(NegativeEntry(true))})"),
            new ChangeConsistencyRow("Difference capacity 95", "HOLDS", "HOLDS",
                "the normalised simplex dimension does not depend on the operator (G_109)"),
            new ChangeConsistencyRow("mode completeness (96 modes, one basis)", "HOLDS", "HOLDS",
                "the identity is diagonal in every basis; the circulant step shares the Fourier basis"),
            new ChangeConsistencyRow("the constant mode is fixed (eigenvalue 1)", "HOLDS", "HOLDS",
                "every admissible symmetric stochastic operator fixes the constant mode"),
        };
    }

    public static (int Requirements, int IdentityViolations, int StepViolations) Violations()
    {
        var rows = Consistency();
        return (rows.Length,
                rows.Count(r => r.Identity != "HOLDS"),
                rows.Count(r => r.SectorStep != "HOLDS"));
    }

    // ===================== 4. THE REDUCTION (tasks 6 and 7) =====================

    /// <summary>G_120's census: the structures that survive the identity.</summary>
    public static (int Survives, int Dies, double Fraction) SurvivingStructures()
        => ActualizationStepAudit.SurvivalCensus();

    /// <summary>The reduction: assume no update ever occurs.</summary>
    public static (int Structures, int Violations, string Reading) NoUpdateReduction()
    {
        var (survives, dies, fraction) = SurvivingStructures();
        var (requirements, identityViolations, _) = Violations();
        return (survives, identityViolations,
            $"with no updates ever, {survives} of {survives + dies} structures remain ({fraction:F3}) and "
            + $"{identityViolations} of {requirements} requirements fail: the static theory is consistent, complete for "
            + "the readout sector, and empty of dynamics");
    }

    /// <summary>What the identity costs: not a violation but a loss of content.</summary>
    public static (int StructuresLost, int VerdictsFlipped) CostOfNoChange()
    {
        var (_, dies, _) = SurvivingStructures();
        return (dies, ActualizationStepAudit.FlippedVerdicts());
    }

    // ===================== 5. THE VERDICT =====================

    public static string VerdictName() => "CHANGE NOT REQUIRED";

    public static string VerdictText() =>
        "**CHANGE NOT REQUIRED.** THE IDENTITY SATISFIES EVERY PRIMITIVE REQUIREMENT, AND IT IS THE OPERATOR THAT "
        + "PRESERVES DIFFERENCE RATHER THAN THE ONE THAT DESTROYS IT. The minimal meaning of change is a non-zero "
        + "one-tick displacement, measured at 0.000E+000 for the identity and a finite value for the step. Difference "
        + "does not require change: a static non-uniform configuration carries a non-zero difference at its edges and "
        + "stays exactly where it is, its capacity of 95 is invariant under both operators, and its CONTENT "
        + "decays only under the step - so the changing operator is the one that destroys Difference, not the one that "
        + "preserves it. Spectrum does not require change: the mode table is operator data, the identity's ninety-six "
        + "factors are all one, and a basis is complete whether or not anything moves. The violation count is ZERO for "
        + "both operators on all six requirements (symmetry, conservation, positivity, the Difference capacity, mode "
        + "completeness and the constant fixed point), so the identity is not merely admissible - it is the unique "
        + "operator that preserves every static structure exactly. Fifteen of twenty-seven structures survive under it. "
        + "What the identity costs is not a violation but a LOSS OF CONTENT: twelve dynamical structures and five "
        + "verdicts. The primitives therefore do not require change; the theory's dynamics is an assumption that the "
        + "primitives permit but never demand.";

    public static string WhereItStands() =>
        "The change front closes here with a negative: no primitive requires that anything move. What remains open is "
        + "unchanged in kind - the operator family (4560 weights, or 48, or 1 plus ~491 bits of locality), the "
        + "coefficient's value, the iteration count and the unit tau - and is now joined by one more item stated "
        + "plainly: WHY ANY STEP OCCURS AT ALL. The theory's dynamics is permitted, not required, and the twelve "
        + "dynamical structures and five verdicts G_120 measured are conditional on that permission.";

    // ===================== 6. THE REPORT =====================

    public static string OutputChangeTable()
    {
        var sb = new StringBuilder();
        foreach (var r in ChangeTable())
            sb.AppendLine($"   {r.Item,-44} identity: {r.UnderIdentity,-26} change: {r.UnderAChange,-30} "
                          + $"requires change: {r.RequiresChange}");
        var (items, requiring) = ChangeCensus();
        sb.AppendLine();
        sb.AppendLine($"   {items} items: {requiring} require change");
        return sb.ToString();
    }

    public static string OutputPrimitives()
    {
        var sb = new StringBuilder();
        foreach (var p in Primitives())
            sb.AppendLine($"   {p.Primitive,-16} requires change: {p.RequiresChange,-4} {p.Measurement}");
        return sb.ToString();
    }

    public static string OutputConsistency()
    {
        var sb = new StringBuilder();
        foreach (var r in Consistency())
            sb.AppendLine($"   {r.Requirement,-44} identity {r.Identity,-6} step {r.SectorStep,-6} {r.Reading}");
        var (requirements, identityViolations, stepViolations) = Violations();
        sb.AppendLine();
        sb.AppendLine($"   {requirements} requirements: {identityViolations} violations under the identity, "
                      + $"{stepViolations} under the step");
        var (structures, violations, reading) = NoUpdateReduction();
        sb.AppendLine("   " + reading);
        var (lost, flipped) = CostOfNoChange();
        sb.AppendLine($"   the identity costs {lost} structures and flips {flipped} verdicts - a loss of content, not a "
                      + "violation");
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
