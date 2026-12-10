using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_115 - LOCALITY AUDIT.
///
/// G_114 showed that the unique microscopic rule becomes unique only after assuming locality: without it the primitive
/// constraints leave a 48-dimensional family, with nearest-neighbour locality one parameter. This audit asks whether
/// the primitives - Difference, Actualization, Spectrum - can derive locality.
///
/// The audit enumerates every surviving notion of separation, tests whether any primitive distinguishes near from far,
/// measures the operator family dimension with the primitives alone and after each locality condition, counts the
/// minimum information needed to specify the nearest neighbours, tests whether locality follows from conservation,
/// positivity, symmetry or the spectrum, and removes locality to compare the explanatory coverage.
///
/// No new primitive, geometric axiom, metric or distance postulate is introduced; every count is on the 96-cell ring;
/// the cubic substrate is forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_115_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_115_Tests(ITestOutputHelper output) : base(output) { }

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
    public void Y_G_115_01_EverySurvivingNotionOfSeparation()
    {
        PrintHeader("G_115 - task 1: every surviving notion of separation");
        var sb = Start(
            "a notion of separation is a way to say that two cells are nearer or farther;",
            "it is DERIVED only if a surviving primitive supplies it without a coordinate, a link set or a state;",
            "the ring's automorphism orbit is transitive (G_103), so the group itself cannot distinguish pairs.");
        sb.Append(LocalityAudit.OutputSeparations());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var counts = LocalityAudit.SeparationCounts();
        Assert.Equal(6, counts.Notions);
        Assert.Equal(0, counts.Derived);       // THE HEADLINE
        Assert.All(LocalityAudit.Separations(), r => Assert.Equal("NO", r.Derived));
        Assert.Contains(LocalityAudit.Separations(), r => r.Notion.Contains("hop distance", StringComparison.Ordinal));
        Assert.Contains(LocalityAudit.Separations(), r => r.Notion.Contains("spectral mode", StringComparison.Ordinal));
        Assert.Contains(LocalityAudit.Separations(), r => r.Notion.Contains("automorphism", StringComparison.Ordinal));
    }

    [Fact]
    public void Y_G_115_02_NoPrimitiveDistinguishesNearFromFar()
    {
        PrintHeader("G_115 - task 2: does any primitive distinguish near from far?");
        var near = LocalityAudit.NearFar();
        Output.WriteLine("   " + near.Reading);

        Assert.Equal(0, near.DistinguishingPrimitives);
        Assert.Contains("Difference distinguishes states", near.Reading);
        Assert.Contains("Actualization is an event", near.Reading);
        Assert.Contains("Spectrum is the global mode structure", near.Reading);
    }

    [Fact]
    public void Y_G_115_03_TheFamilyDimensions()
    {
        PrintHeader("G_115 - tasks 3 and 4: the family dimension with and without locality");
        var rows = LocalityAudit.Families();
        foreach (var r in rows) Output.WriteLine($"   {r.Condition,-58} dimension {r.Dimension}");

        Assert.Equal(4, rows.Length);
        Assert.Equal(4560, rows[0].Dimension);   // symmetric doubly stochastic: N(N-1)/2
        Assert.Equal(48, rows[1].Dimension);     // translation invariant
        Assert.Equal(1, rows[2].Dimension);      // nearest neighbour
        Assert.Equal(0, rows[3].Dimension);      // b fixed
        var counts = LocalityAudit.FamilyCounts();
        Assert.Equal(4560, counts.Primitives);
        Assert.Equal(48, counts.Translation);
        Assert.Equal(1, counts.Local);
        Assert.Contains("Locality is the condition", counts.Reading);
    }

    [Fact]
    public void Y_G_115_04_TheRequiredInformation()
    {
        PrintHeader("G_115 - task 5: the information needed to specify the nearest neighbours");
        var r = LocalityAudit.RequiredInformation();
        Output.WriteLine("   " + r.Reading);

        Assert.Equal(96, r.Links);
        Assert.InRange(r.Bits, 480.0, 500.0);    // log2(95!/2) ~ 490.7
        Assert.Contains("information the primitives do not contain", r.Reading);
    }

    [Fact]
    public void Y_G_115_05_NoConditionImpliesLocality()
    {
        PrintHeader("G_115 - task 6: does conservation, positivity, symmetry or the spectrum imply locality?");
        var rows = LocalityAudit.Dependence();
        foreach (var r in rows) Output.WriteLine($"   {r.Condition,-20} implies locality: {r.ImpliesLocality}  {r.Reading}");

        Assert.Equal(4, rows.Length);
        Assert.All(rows, r => Assert.Equal("NO", r.ImpliesLocality));
        var counts = LocalityAudit.DependenceCounts();
        Assert.Equal(4, counts.Conditions);
        Assert.Equal(0, counts.ImplyingLocality);
    }

    [Fact]
    public void Y_G_115_06_NonLocalRulesSatisfyThePrimitives()
    {
        PrintHeader("G_115 - non-local rules that satisfy conservation, positivity and symmetry");
        var rho = Enumerable.Range(0, 96).Select(i => 1.0 + 0.6 * Math.Cos(2.0 * Math.PI * i / 96)).ToArray();

        // the all-to-all average: symmetric, positive, conservative, maximally non-local
        var allToAll = Enumerable.Repeat(rho.Average(), 96).ToArray();
        Assert.Equal(rho.Sum(), allToAll.Sum(), 9);
        Assert.All(allToAll, v => Assert.True(v > 0.0));

        // the next-nearest stencil: c_1 = 0.2, c_2 = 0.1, c_0 = 1 - 2*(0.2+0.1) = 0.4
        var nextNearest = Enumerable.Range(0, 96).Select(i =>
            0.4 * rho[i] + 0.2 * (rho[(i + 95) % 96] + rho[(i + 1) % 96])
            + 0.1 * (rho[(i + 94) % 96] + rho[(i + 2) % 96])).ToArray();
        Assert.Equal(rho.Sum(), nextNearest.Sum(), 9);
        Assert.All(nextNearest, v => Assert.True(v > 0.0));

        // both differ from the nearest-neighbour rule
        var nearest = MicroscopicRuleAudit.StepW(rho, 0.25);
        Assert.True(nextNearest.Zip(nearest, (a, b) => Math.Abs(a - b)).Max() > 1e-6);
        Assert.True(nextNearest.Zip(nearest, (a, b) => Math.Abs(a - b)).Max() < 1.0);
    }

    [Fact]
    public void Y_G_115_07_TheReductionTest()
    {
        PrintHeader("G_115 - task 7: remove locality and compare the coverage");
        var rows = LocalityAudit.Reduction();
        foreach (var r in rows)
            Output.WriteLine($"   {r.Removed,-44} dimension {r.Dimension,4}  coverage {F(r.RuleCoverage, 4)}");

        Assert.Equal(3, rows.Length);
        Assert.Equal(1, rows[0].Dimension);
        Assert.Equal(1.0, rows[0].RuleCoverage, 12);
        Assert.Equal(48, rows[1].Dimension);
        Assert.Equal(1.0 / 48.0, rows[1].RuleCoverage, 6);
        Assert.Equal(4560, rows[2].Dimension);
        Assert.Equal(1.0 / 4560.0, rows[2].RuleCoverage, 9);
    }

    [Fact]
    public void Y_G_115_08_LocalityIsIndependentInformation()
    {
        PrintHeader("G_115 - locality contributes independent information");
        var f = LocalityAudit.DerivableFraction();
        Output.WriteLine("   " + f.Reading);
        Assert.Equal(0.0, f.Fraction, 12);       // 0 locality conditions derived

        // the family shrinks 4560 -> 48 -> 1, and each step is an independent condition
        var fam = LocalityAudit.FamilyCounts();
        Assert.True(fam.Primitives > fam.Translation);
        Assert.True(fam.Translation > fam.Local);
        Assert.True(fam.Local > fam.Fixed);
    }

    [Fact]
    public void Y_G_115_09_TheVerdictIsLocalityBoundary()
    {
        PrintHeader("G_115 - the verdict");
        var sb = new StringBuilder();
        sb.AppendLine("   " + LocalityAudit.VerdictText());
        sb.AppendLine();
        sb.AppendLine("   " + LocalityAudit.WhereItStands());
        Output.WriteLine(sb.ToString());

        Assert.Equal("LOCALITY BOUNDARY", LocalityAudit.VerdictName());
        Assert.Contains("NO SURVIVING PRIMITIVE DISTINGUISHES NEAR FROM FAR", LocalityAudit.VerdictText());
        Assert.Contains("LOCALITY BOUNDARY", LocalityAudit.VerdictText());
        Assert.Contains("No new primitive, geometric axiom", LocalityAudit.WhereItStands());
        // the three zeros behind the verdict
        Assert.Equal(0, LocalityAudit.SeparationCounts().Derived);
        Assert.Equal(0, LocalityAudit.NearFar().DistinguishingPrimitives);
        Assert.Equal(0, LocalityAudit.DependenceCounts().ImplyingLocality);
    }
}
