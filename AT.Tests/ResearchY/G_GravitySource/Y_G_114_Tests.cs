using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_114 - RULE DERIVATION AUDIT.
///
/// G_113 identified the unique minimal microscopic rule: rho_i' = b rho_{i-1} + (1-2b) rho_i + b rho_{i+1}, one tick,
/// 0 < b <= 1/2, with D = b h^2 / tau. The reason for the rule was left open. This audit asks whether the surviving
/// primitives - Difference, Actualization, Spectrum - derive it.
///
/// The audit enumerates the rule's properties, tests whether each follows from a primitive, measures the remaining
/// free information, removes each property to measure the admissible family, computes the minimal information still
/// required and decides whether uniqueness survives.
///
/// No new primitive, field, hidden state, source term or extra dimension is introduced; every count is on the 96-cell
/// ring; the cubic substrate is forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_114_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_114_Tests(ITestOutputHelper output) : base(output) { }

    private static string N(double v) => v.ToString("E3", System.Globalization.CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 3) => v.ToString("F" + digits, System.Globalization.CultureInfo.InvariantCulture);

    private static StringBuilder Start(params string[] assumptions)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ASSUMPTIONS");
        foreach (var a in assumptions) sb.AppendLine("  - " + a);
        sb.AppendLine();
        return sb;
    }

    [Fact]
    public void Y_G_114_01_ThePropertyTable()
    {
        PrintHeader("G_114 - tasks 1 and 2: every property and whether a primitive supplies it");
        var sb = Start(
            "a property is DERIVED if a surviving primitive forces it;",
            "ASSUMED if the uniqueness proof needs it but no primitive supplies it;",
            "BOUNDARY if it is a free value.");
        sb.Append(RuleDerivationAudit.OutputProperties());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = RuleDerivationAudit.Properties();
        var counts = RuleDerivationAudit.PropertyCounts();
        Assert.Equal(6, rows.Length);
        Assert.Equal(4, counts.Derived);      // conservation, symmetry, homogeneity, positivity
        Assert.Equal(1, counts.Assumed);      // locality
        Assert.Equal(1, counts.Boundary);     // the coefficient
        Assert.Equal("ASSUMED", rows.Single(r => r.Property.Contains("locality", StringComparison.Ordinal)).Status);
        Assert.Equal("BOUNDARY", rows.Single(r => r.Property.StartsWith("the coefficient", StringComparison.Ordinal)).Status);
        Assert.Equal("DERIVED", rows.Single(r => r.Property.Contains("conservation", StringComparison.Ordinal)).Status);
        Assert.Equal("DERIVED", rows.Single(r => r.Property.Contains("symmetry", StringComparison.Ordinal)).Status);
        Assert.Equal("DERIVED", rows.Single(r => r.Property.Contains("constant coefficients", StringComparison.Ordinal)).Status);
        Assert.Equal("DERIVED", rows.Single(r => r.Property.Contains("positivity", StringComparison.Ordinal)).Status);
    }

    [Fact]
    public void Y_G_114_02_TheConstraintTable()
    {
        PrintHeader("G_114 - task 2: which primitive supplies which constraint");
        var rows = RuleDerivationAudit.Constraints();
        foreach (var r in rows) Output.WriteLine($"   {r.Constraint,-30} {r.Primitive,-16} follows: {r.Follows}");

        Assert.Equal(7, rows.Length);
        Assert.Contains(rows, r => r.Constraint == "conservation" && r.Primitive == "Difference" && r.Follows == "YES");
        Assert.Contains(rows, r => r.Constraint == "positivity" && r.Primitive == "Difference" && r.Follows == "YES");
        Assert.Contains(rows, r => r.Constraint == "symmetry" && r.Primitive == "Spectrum" && r.Follows == "YES");
        Assert.Contains(rows, r => r.Constraint == "constant coefficients" && r.Primitive == "Spectrum" && r.Follows == "YES");
        Assert.Contains(rows, r => r.Constraint == "the tick" && r.Primitive == "Actualization" && r.Follows == "YES");
        Assert.Contains(rows, r => r.Constraint == "locality" && r.Follows == "NO");
        Assert.Contains(rows, r => r.Constraint == "the coefficient value" && r.Follows == "NO");
    }

    [Fact]
    public void Y_G_114_03_TheRuleFamilies()
    {
        PrintHeader("G_114 - tasks 3 and 5: the rule families and their dimensions");
        var rows = RuleDerivationAudit.Families();
        foreach (var r in rows) Output.WriteLine($"   {r.Family,-58} dimension {r.Dimension}");

        Assert.Equal(3, rows.Length);
        Assert.Equal(48, rows[0].Dimension);   // symmetric circulant, row-sum constrained
        Assert.Equal(1, rows[1].Dimension);    // nearest-neighbour: b
        Assert.Equal(0, rows[2].Dimension);    // b fixed
        Assert.Contains("48", rows[0].Reading);
        Assert.Contains("one coefficient b", rows[1].Reading);
    }

    [Fact]
    public void Y_G_114_04_TheRemainingInformation()
    {
        PrintHeader("G_114 - task 3: the remaining free information");
        var r = RuleDerivationAudit.RemainingInformation();
        Output.WriteLine("   " + r.Reading);

        Assert.Equal(48, r.PrimitiveFamily);
        Assert.Equal(1, r.LocalityFamily);
        Assert.Equal(0, r.SpecifiedFamily);
        Assert.Contains("extra input", r.Reading);
        Assert.Contains("boundary value", r.Reading);
    }

    [Fact]
    public void Y_G_114_05_TheDerivableFraction()
    {
        PrintHeader("G_114 - task 6: how much of the rule the primitives derive");
        var f = RuleDerivationAudit.DerivableFraction();
        Output.WriteLine("   " + f.Reading);

        Assert.Equal(0.8, f.PropertyFraction, 6);   // 4 of 5 structural properties
        Assert.Equal(0.0, f.NumericFraction, 12);   // 0 of 49 numeric parameters
        Assert.Contains("conditional on the locality assumption", f.Reading);
    }

    [Fact]
    public void Y_G_114_06_TheReductionTest()
    {
        PrintHeader("G_114 - task 4: remove each property and measure the admissible family");
        var rows = RuleDerivationAudit.Reduction();
        foreach (var r in rows)
            Output.WriteLine($"   {r.Removed,-38} dimension {r.AdmissibleDimension,3}");

        Assert.Equal(6, rows.Length);
        Assert.Equal(49, rows.Single(r => r.Removed.StartsWith("conservation", StringComparison.Ordinal)).AdmissibleDimension);
        Assert.Equal(95, rows.Single(r => r.Removed.StartsWith("symmetry", StringComparison.Ordinal)).AdmissibleDimension);
        Assert.Equal(48, rows.Single(r => r.Removed.StartsWith("locality", StringComparison.Ordinal)).AdmissibleDimension);
        Assert.Equal(48, rows.Single(r => r.Removed.StartsWith("positivity", StringComparison.Ordinal)).AdmissibleDimension);
        Assert.Equal(1, rows.Single(r => r.Removed.StartsWith("the coefficient", StringComparison.Ordinal)).AdmissibleDimension);
        Assert.Equal(0, rows.Single(r => r.Removed.StartsWith("the tick", StringComparison.Ordinal)).AdmissibleDimension);
    }

    [Fact]
    public void Y_G_114_07_ThePrimitivesDoNotSelectTheCoefficient()
    {
        PrintHeader("G_114 - the coefficient is not selected");
        var alternating = Enumerable.Range(0, 96).Select(i => 1.0 + (i % 2 == 0 ? 1.0 : -1.0)).ToArray();
        foreach (double b in new[] { 0.20, 0.25, 0.50 })
        {
            var next = MicroscopicRuleAudit.StepW(alternating, b);
            Assert.All(next, v => Assert.True(v >= -1e-12));   // all three are admissible
        }
        // the coefficient is not in the property table as derived
        Assert.Equal("BOUNDARY", RuleDerivationAudit.Properties()
            .Single(r => r.Property.StartsWith("the coefficient", StringComparison.Ordinal)).Status);
    }

    [Fact]
    public void Y_G_114_08_TheLocalityAssumptionIsTheMissingStructure()
    {
        PrintHeader("G_114 - the locality assumption reduces 48 to 1");
        var primitive = RuleDerivationAudit.Families()[0];
        var local = RuleDerivationAudit.Families()[1];
        Output.WriteLine($"   primitive family {primitive.Dimension} -> local family {local.Dimension}");
        Assert.Equal(48, primitive.Dimension);
        Assert.Equal(1, local.Dimension);
        // the unique rule is one direction of a 48-dimensional family, selected by an input
        Assert.Contains("locality", local.Family);
        Assert.Contains("c_k = 0", local.Reading);
    }

    [Fact]
    public void Y_G_114_09_TheVerdictIsBoundary()
    {
        PrintHeader("G_114 - the verdict");
        var sb = new StringBuilder();
        sb.AppendLine("   " + RuleDerivationAudit.VerdictText());
        sb.AppendLine();
        sb.AppendLine("   " + RuleDerivationAudit.WhereItStands());
        Output.WriteLine(sb.ToString());

        Assert.Equal("BOUNDARY", RuleDerivationAudit.VerdictName());
        Assert.Contains("THE PRIMITIVES DO NOT FORCE THE UNIQUE RULE", RuleDerivationAudit.VerdictText());
        Assert.Contains("BOUNDARY", RuleDerivationAudit.VerdictText());
        Assert.Contains("49 first-row values", RuleDerivationAudit.WhereItStands());
        // the three counts behind the verdict
        Assert.Equal(4, RuleDerivationAudit.PropertyCounts().Derived);
        Assert.Equal(1, RuleDerivationAudit.PropertyCounts().Assumed);
        Assert.Equal(48, RuleDerivationAudit.RemainingInformation().PrimitiveFamily);
    }
}
