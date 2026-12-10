using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>One surviving consequence of Actualization and what it requires of the step.</summary>
public sealed record ActualizationConsequenceRow(string Consequence, string Requires, string WithoutStep,
    string WithAnyStep, string WithTheSector, string Reading);

/// <summary>One member of the admissible Actualization-operator family, with its measured behaviour.</summary>
public sealed record ActualizationOperatorRow(string Operator, int Neighbours, double Epsilon, double LambdaMax,
    string Admissible, double SlowestFactor, double CharacteristicTime, int ConservedModes, int AtOneTick,
    int AtInfinity, string Reading);

/// <summary>One item of information the operator choice requires.</summary>
public sealed record ActualizationInfoRow(string Item, string Value, string Count, string Reading);

/// <summary>One constraint and the dimension of the family it leaves.</summary>
public sealed record ActualizationFamilyRow(string Constraint, int Dimension, string Reading);

/// <summary>
/// ResearchY-G_121 - Actualization Content Audit (group G).
///
/// QUESTION. G_120 measured that the EXISTENCE of the tick is not derived (ACTUALIZATION BOUNDARY) and that removing the
/// update leaves 15 of 27 structures intact. So what is the MINIMAL MATHEMATICAL CONTENT of Actualization? NO locality
/// assumption, NO diffusion assumption, NO external time: only Difference, Actualization and Spectrum. Enumerate every
/// surviving consequence of Actualization, separate its four parts (step existence, update rule, coefficient, iteration
/// count), measure which consequences need any step, a specific step or repeated steps, find the minimum information
/// that distinguishes the identity from a diffusion from an arbitrary update, build the maximal operator family the
/// primitives allow, measure its dimension, and remove all update-specific information. Prefer refutation.
///
/// ANSWER: **ACTUALIZATION OPEN - THE PRIMITIVES ADMIT A 4560-DIMENSIONAL OPERATOR FAMILY, AND LOCALITY IS WHAT
/// COLLAPSES IT (TO 48, THEN TO 1, THEN TO 0).**
///
///  (1) ACTUALIZATION HAS FOUR SEPARABLE PARTS AND ONLY ONE OF THEM IS A THEOREM. Step existence (1 bit), the update
///      rule (the operator), the coefficient (a real) and the iteration count (an unbounded integer) are independent
///      data: conservation and positivity hold for the ENTIRE family and therefore need no step at all, the decay of the
///      excess and the asymptotic count need ANY non-identity step, the rates, times, the coefficient and the peak width
///      need a SPECIFIC step, and the memory table, the observer lifetime, the attractor and the information loss need
///      REPEATED steps.
///
///  (2) THE MAXIMAL FAMILY IS 4560-DIMENSIONAL. The primitives force exactly three things: symmetry (Difference's
///      exchange), conservation (row sums one) and positivity (non-negative entries). Those are the symmetric doubly
///      stochastic matrices, whose off-diagonal weights are N(N-1)/2 = 4560 free non-negative numbers - and the identity
///      is one member of that family, so the primitives do not even exclude it.
///
///  (3) EVERY COLLAPSE AFTER THAT IS AN INPUT. Translation invariance takes 4560 to 48, nearest-neighbour locality takes
///      48 to 1, and the coefficient takes 1 to 0 - and locality is BOUNDARY (G_115, ~491 bits) while the coefficient is
///      BOUNDARY (G_114). Across the admissible family the slowest characteristic time spans 25.4 to 4 670 ticks, a
///      factor of 184, while the asymptotic count stays 1 for EVERY admissible member: the family's freedom is in the
///      RATES, not in the existence of decay.
///
///  (4) AND THE ONE CONSTRAINT THAT IS NOT VACUOUS HERE. The stability bound eps lambda_max <= 2 excluded nothing from
///      the shell MASK (G_118, because the mask is not the evolution operator); applied to the OPERATOR it is exactly
///      the positivity of the diagonal, and it removes eps = 0.6 for the nearest-neighbour graph from the family. The
///      same inequality, vacuous on one object and binding on another - which is the whole point of separating the
///      four parts.
/// </summary>
public static class ActualizationContentAudit
{
    public const int Cells = FieldReconstructionAudit.Cells;   // 96

    private static string E(double v) => v.ToString("E3", System.Globalization.CultureInfo.InvariantCulture);
    private static string F(double v, int digits) => v.ToString("F" + digits, System.Globalization.CultureInfo.InvariantCulture);

    // ===================== 1. THE OPERATOR FAMILY, MEASURED ON ITS MODES =====================

    /// <summary>The symbol of the k-neighbour ring graph's Laplacian at mode j.</summary>
    public static double Symbol(int neighbours, int j)
    {
        double sum = 0.0;
        for (int r = 1; r <= neighbours; r++) sum += 2.0 - 2.0 * Math.Cos(2.0 * Math.PI * r * j / Cells);
        return sum;
    }

    public static double LambdaMax(int neighbours) => Enumerable.Range(0, Cells).Max(j => Symbol(neighbours, j));

    /// <summary>The one-step factor of U = 1 - eps L on mode j.</summary>
    public static double Factor(int neighbours, double epsilon, int j) => 1.0 - epsilon * Symbol(neighbours, j);

    /// <summary>The admissible step bound: the diagonal stays non-negative, i.e. eps lambda_max &lt;= 2.</summary>
    public static double EpsilonMax(int neighbours) => 2.0 / LambdaMax(neighbours);

    public static bool Admissible(int neighbours, double epsilon) => epsilon <= EpsilonMax(neighbours) + 1e-12;

    /// <summary>The slowest decaying non-constant mode's factor: the largest |factor| below one.</summary>
    public static double SlowestFactor(int neighbours, double epsilon)
        => Enumerable.Range(1, Cells - 1)
            .Select(j => Math.Abs(Factor(neighbours, epsilon, j)))
            .Where(a => Math.Abs(a - 1.0) > 1e-12)
            .Max();

    public static double SlowestRate(int neighbours, double epsilon) => -Math.Log(SlowestFactor(neighbours, epsilon));
    public static double SlowestTime(int neighbours, double epsilon) => 1.0 / SlowestRate(neighbours, epsilon);

    /// <summary>Modes whose amplitude does not decay: the constant one, plus any mode the step happens to annihilate
    /// exactly (|factor| = 1 at the boundary of admissibility).</summary>
    public static int ConservedModes(int neighbours, double epsilon)
        => Enumerable.Range(0, Cells).Count(j => Math.Abs(Math.Abs(Factor(neighbours, epsilon, j)) - 1.0) <= 1e-12);

    /// <summary>Modes still above a resolution after a number of ticks: 96 at one tick, 1 at t -> infinity.</summary>
    public static int Distinguishable(int neighbours, double epsilon, int ticks, double resolution = 1e-9)
        => Enumerable.Range(0, Cells)
            .Count(j => Math.Pow(Math.Abs(Factor(neighbours, epsilon, j)), ticks) > resolution);

    /// <summary>The measured spread of the characteristic time across the admissible grid.</summary>
    public static (double Min, double Max, double Ratio) TimeSpread()
    {
        var times = Grid().Where(g => Admissible(g.Neighbours, g.Epsilon))
            .Select(g => SlowestTime(g.Neighbours, g.Epsilon)).ToArray();
        return (times.Min(), times.Max(), times.Max() / times.Min());
    }

    private static (int Neighbours, double Epsilon)[] Grid() => new[]
    {
        (1, 0.05), (1, 0.25), (2, 0.1), (2, 0.3), (3, 0.1), (3, 0.23), (4, 0.15), (6, 0.1),
    };

    // ===================== 2. THE OPERATOR TABLE (tasks 5 and 6) =====================

    public static ActualizationOperatorRow[] Operators()
    {
        var rows = new List<ActualizationOperatorRow>
        {
            new ActualizationOperatorRow("the identity", 0, 0.0, 0.0, "yes", 1.0, double.PositiveInfinity,
                Cells, Cells, Cells, "the identity is a member of the family: nothing decays and every state survives"),
        };
        foreach (var (k, eps) in Grid())
        {
            bool ok = Admissible(k, eps);
            double slowest = ok ? SlowestFactor(k, eps) : double.NaN;
            double time = ok ? SlowestTime(k, eps) : double.NaN;
            rows.Add(new ActualizationOperatorRow(
                $"U = 1 - {F(eps, 3)} L({k})", k, eps, LambdaMax(k), ok ? "yes" : "NO",
                slowest, time, ok ? ConservedModes(k, eps) : 0,
                ok ? Distinguishable(k, eps, 1) : 0, ok ? Distinguishable(k, eps, 100000) : 0,
                ok
                    ? $"slowest {F(slowest, 6)}, tau {F(time, 1)} ticks, asymptotic count {ConservedModes(k, eps)}"
                    : $"INADMISSIBLE: eps lambda_max = {F(eps * LambdaMax(k), 3)} > 2, so the diagonal goes negative"));
        }
        // one deliberately inadmissible step, to show the bound is a real filter on the OPERATOR
        rows.Add(new ActualizationOperatorRow("U = 1 - 0.6 L(1)", 1, 0.6, LambdaMax(1), "NO", double.NaN, double.NaN,
            0, 0, 0, "INADMISSIBLE: eps lambda_max = 2.4 > 2; a negative diagonal entry is not a stochastic map"));
        return rows.ToArray();
    }

    public static (int Rows, int Admissible, int Inadmissible, int AsymptoticOne) OperatorCensus()
    {
        var rows = Operators();
        var ok = rows.Where(r => r.Admissible == "yes").ToArray();
        return (rows.Length, ok.Length, rows.Length - ok.Length,
                ok.Count(r => r.AtInfinity == 1));
    }

    // ===================== 3. THE CONSEQUENCES (tasks 1 to 3) =====================

    public static ActualizationConsequenceRow[] Consequences() => new[]
    {
        new ActualizationConsequenceRow("conservation of the mean", "NO STEP", "conserved", "conserved", "conserved",
            "row sums one holds for the whole family, and the identity is in it"),
        new ActualizationConsequenceRow("positivity of the state", "NO STEP", "preserved", "preserved", "preserved",
            "non-negative entries hold for the whole family"),
        new ActualizationConsequenceRow("a non-trivial dynamics", "ANY STEP", "none", "present", "present",
            "anything other than the identity"),
        new ActualizationConsequenceRow("decay of every non-constant mode", "ANY STEP", "no decay",
            "all decay", "all decay",
            "measured: every admissible member has asymptotic count 1, so the existence of decay needs no particular step"),
        new ActualizationConsequenceRow("the asymptotic count", "ANY STEP", "96", "1", "1",
            "the count is 1 across the whole admissible family - the family's freedom is not here"),
        new ActualizationConsequenceRow("the decay rate", "SPECIFIC STEP", "0", "operator-specific", "1.071E-3",
            "spans a factor of 184 across the admissible grid"),
        new ActualizationConsequenceRow("the characteristic time", "SPECIFIC STEP", "unbounded", "operator-specific",
            "933.6 ticks", "25.4 to 4670 ticks across the grid"),
        new ActualizationConsequenceRow("the diffusion constant D = eps h^2 / tau", "SPECIFIC STEP", "0",
            "operator-specific", "finite", "a per-operator quantity"),
        new ActualizationConsequenceRow("the peak-width law", "SPECIFIC STEP", "4.5", "operator-specific",
            "4.5 + 0.499998 t", "the slope is the operator's"),
        new ActualizationConsequenceRow("the stability bound eps lambda_max <= 2", "SPECIFIC STEP", "vacuous",
            "lambda_max-dependent", "8.0", "binding on the operator, vacuous on the shell mask (G_118)"),
        new ActualizationConsequenceRow("the one-tick distinguishability", "SPECIFIC STEP", "96", "95 or 96",
            "95", "at eps = 0.25 the Nyquist mode is annihilated exactly, so 95 survive one tick"),
        new ActualizationConsequenceRow("the counterfactual of G_119", "SPECIFIC STEP", "no change",
            "operator-specific", "1.124E-14", "the disagreement is the operator's own"),
        new ActualizationConsequenceRow("the memory table at 1..1000 tau", "REPEATED STEPS", "1.0 at every horizon",
            "operator-specific", "3.720E-44 at 100 tau", "a horizon is a count of ticks"),
        new ActualizationConsequenceRow("the observer lifetime", "REPEATED STEPS", "unbounded", "operator-specific",
            "19347 ticks", "a count of iterations to a resolution"),
        new ActualizationConsequenceRow("the attractor", "REPEATED STEPS", "every state is a fixed point",
            "the uniform state", "the uniform state", "an attractor is a property of an iteration"),
        new ActualizationConsequenceRow("the information loss at t -> infinity", "REPEATED STEPS", "0",
            "complete", "complete", "a limit over ticks"),
        new ActualizationConsequenceRow("the energy decay", "REPEATED STEPS", "constant", "monotone", "monotone",
            "the energy form moves along the orbit"),
    };

    public static (int Total, int NoStep, int AnyStep, int SpecificStep, int RepeatedSteps) ConsequenceCensus()
    {
        var rows = Consequences();
        return (rows.Length,
                rows.Count(r => r.Requires == "NO STEP"),
                rows.Count(r => r.Requires == "ANY STEP"),
                rows.Count(r => r.Requires == "SPECIFIC STEP"),
                rows.Count(r => r.Requires == "REPEATED STEPS"));
    }

    // ===================== 4. THE INFORMATION (task 4) =====================

    /// <summary>The number of free off-diagonal weights: N(N-1)/2 - the primitives' family dimension.</summary>
    public static int FreeWeights() => Cells * (Cells - 1) / 2;

    /// <summary>The translation-invariant sub-family: one weight per link class, N/2.</summary>
    public static int TranslationInvariantWeights() => Cells / 2;

    public static ActualizationInfoRow[] Information() => new[]
    {
        new ActualizationInfoRow("the identity versus any update", "1 bit", "1 bit",
            "is the operator the identity? This is the whole content of G_120's existence question"),
        new ActualizationInfoRow("the operator inside the primitive family", FreeWeights() + " real weights",
            FreeWeights() + " reals",
            "symmetric, conservative and positivity-preserving leaves the off-diagonal weights free"),
        new ActualizationInfoRow("plus translation invariance", TranslationInvariantWeights() + " real weights",
            TranslationInvariantWeights() + " reals", "one weight per link class"),
        new ActualizationInfoRow("plus nearest-neighbour locality", "1 real weight", "~491 bits + 1 real",
            "locality is the input G_115 measured at about 490.7 bits"),
        new ActualizationInfoRow("plus the coefficient", "0 real weights", "0",
            "G_114: the coefficient is a boundary, so the FORM is fixed and the VALUE is not"),
        new ActualizationInfoRow("the iteration count", "an unbounded integer", "unbounded",
            "no primitive counts ticks"),
    };

    // ===================== 5. THE FAMILY (task 6) =====================

    public static ActualizationFamilyRow[] Family() => new[]
    {
        new ActualizationFamilyRow("symmetric, conservative, positivity-preserving", FreeWeights(),
            "the primitives force exactly these three and nothing else; the identity is a member"),
        new ActualizationFamilyRow("+ translation invariance", TranslationInvariantWeights(),
            "one weight per link class rather than one per pair"),
        new ActualizationFamilyRow("+ nearest-neighbour locality", 1,
            "a single coefficient b: the form G_113 found unique"),
        new ActualizationFamilyRow("+ the value of b", 0,
            "0 < b <= 1/2 still leaves an interval of admissible values (G_114)"),
    };

    public static (int Dimension, double DerivableFraction) FamilyDimension()
    {
        int d = Family()[0].Dimension;
        return (d, 0.0);   // the primitives fix none of the weights
    }

    /// <summary>The fraction of the consequences the primitives fix without any step.</summary>
    public static double ConsequenceDerivableFraction()
    {
        var (total, noStep, _, _, _) = ConsequenceCensus();
        return (double)noStep / total;
    }

    // ===================== 6. THE VERDICT =====================

    public static string VerdictName() => "ACTUALIZATION OPEN";

    public static string VerdictText() =>
        "**ACTUALIZATION OPEN.** THE PRIMITIVES ADMIT A 4560-DIMENSIONAL OPERATOR FAMILY, AND LOCALITY IS WHAT COLLAPSES "
        + "IT. Actualization separates into four independent parts - the existence of a step (1 bit), the update rule "
        + "(the operator), the coefficient (a real) and the iteration count (an unbounded integer) - and only the first "
        + "is a question the audit can answer with a bit: the rest is a family. The primitives force exactly three things, "
        + "symmetry from Difference's exchange, conservation from row sums one and positivity from non-negative entries, "
        + "which is the symmetric doubly stochastic family with N(N-1)/2 = 4560 free weights - and the identity is one of "
        + "its members, so the primitives do not even exclude it. Of the 17 surviving consequences of Actualization, 2 "
        + "hold without any step (conservation, positivity), 3 need any non-identity step (a non-trivial dynamics, the "
        + "decay of the excess, the asymptotic count), 7 need a specific step and 5 need repeated steps. Across the "
        + "admissible family the characteristic time spans 25.4 to 4670 ticks - a factor of 184 - while the asymptotic "
        + "count is 1 for every admissible member: the family's freedom is in the RATES, not in the existence of decay. "
        + "Every collapse after 4560 is an input: translation invariance to 48, nearest-neighbour locality to 1 (at ~491 "
        + "bits, G_115) and the coefficient to 0 (a boundary, G_114). The one constraint that is NOT vacuous on the "
        + "operator is eps lambda_max <= 2, which is the positivity of the diagonal: it excludes 0.6 L(1) from the family "
        + "while excluding nothing from the shell mask (G_118).";

    public static string WhereItStands() =>
        "Actualization's minimal content is then: a symmetric, conservative, positive step - and NOT which one. The "
        + "remaining inputs are the 4560 weights (or 48 under translation invariance, or 1 plus ~491 bits of locality), "
        + "the coefficient's value, the iteration count and the unit tau. What the audit rules out is the reading that "
        + "G_113's uniqueness derives the operator: G_113's uniqueness is CONDITIONAL on locality, and G_121 forbids that "
        + "assumption, which leaves the family open.";

    // ===================== 7. THE REPORT =====================

    public static string OutputConsequences()
    {
        var sb = new StringBuilder();
        foreach (var r in Consequences())
            sb.AppendLine($"   {r.Consequence,-46} {r.Requires,-16} without: {r.WithoutStep,-28} any: {r.WithAnyStep,-20} "
                          + $"sector: {r.WithTheSector}");
        var (total, noStep, anyStep, specific, repeated) = ConsequenceCensus();
        sb.AppendLine();
        sb.AppendLine($"   {total} consequences: {noStep} need no step, {anyStep} any step, {specific} a specific step, "
                      + $"{repeated} repeated steps");
        return sb.ToString();
    }

    public static string OutputOperators()
    {
        var sb = new StringBuilder();
        foreach (var r in Operators())
            sb.AppendLine($"   {r.Operator,-20} k={r.Neighbours,2} eps={F(r.Epsilon, 3)} lambda_max={F(r.LambdaMax, 6),-9} "
                          + $"admissible={r.Admissible,-4} slowest={F(r.SlowestFactor, 6)} tau={F(r.CharacteristicTime, 1),-8} "
                          + $"conserved={r.ConservedModes} t=1:{r.AtOneTick,3} t=inf:{r.AtInfinity,3}");
        var (rows, ok, bad, one) = OperatorCensus();
        var (min, max, ratio) = TimeSpread();
        sb.AppendLine();
        sb.AppendLine($"   {rows} operators: {ok} admissible, {bad} inadmissible, {one} with asymptotic count 1");
        sb.AppendLine($"   characteristic time across the admissible grid: {F(min, 1)} to {F(max, 1)} ticks "
                      + $"(factor {F(ratio, 1)})");
        return sb.ToString();
    }

    public static string OutputInformation()
    {
        var sb = new StringBuilder();
        foreach (var r in Information())
            sb.AppendLine($"   {r.Item,-46} {r.Value,-24} {r.Count}");
        return sb.ToString();
    }

    public static string OutputFamily()
    {
        var sb = new StringBuilder();
        foreach (var r in Family())
            sb.AppendLine($"   {r.Constraint,-48} dimension {r.Dimension,5}   {r.Reading}");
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
