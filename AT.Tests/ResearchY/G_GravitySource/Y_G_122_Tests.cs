using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_122 - CHANGE REQUIREMENT AUDIT.
///
/// G_121 measured ACTUALIZATION OPEN: the identity is admissible, 4560 update operators are admissible, and the
/// primitives select none. This audit asks whether the surviving primitives require change AT ALL, with no new
/// primitive, no external time and no locality assumption.
///
/// It defines the minimal meaning of change as a non-zero one-tick displacement, tests whether Difference and Spectrum
/// require change, compares the identity with a non-trivial operator, counts the primitive violations of each, counts the
/// structures that survive under the identity, and reduces the theory by assuming no update ever occurs.
///
/// Every count is on the 96-cell ring; the cubic substrate is forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_122_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_122_Tests(ITestOutputHelper output) : base(output) { }

    private static string N(double v) => v.ToString("E3", System.Globalization.CultureInfo.InvariantCulture);

    private static StringBuilder Start(params string[] assumptions)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ASSUMPTIONS");
        foreach (var a in assumptions) sb.AppendLine("  - " + a);
        sb.AppendLine();
        return sb;
    }

    [Fact]
    public void Y_G_122_01_TheMinimalMeaningOfChange()
    {
        PrintHeader("G_122 - task 1: change as a non-zero one-tick displacement");
        double idle = ChangeRequirementAudit.Displacement(false);
        double moving = ChangeRequirementAudit.Displacement(true);
        Output.WriteLine($"   displacement under the identity: {N(idle)}");
        Output.WriteLine($"   displacement under the step:     {N(moving)}");

        Assert.True(idle <= 1e-15);              // the identity displaces nothing
        Assert.Equal(0.25, moving, 12);          // and the step's displacement is finite and measured
        // nothing weaker separates them: the displacement is the whole difference between the two operators
        Assert.True(moving > 1e-3);
    }

    [Fact]
    public void Y_G_122_02_NoItemRequiresChange()
    {
        PrintHeader("G_122 - tasks 1 and 4: the change table, identity against a change");
        var sb = Start(
            "identity: no update ever occurs; change: the sector's own step (G_113);",
            "each item is evaluated on both and its requirement is read from the two columns;",
            "the probe state is a deterministic raised block of ten cells.");
        sb.Append(ChangeRequirementAudit.OutputChangeTable());
        Output.WriteLine(sb.ToString());

        var (items, requiring) = ChangeRequirementAudit.ChangeCensus();
        Assert.Equal(10, items);
        Assert.Equal(0, requiring);
        // the sharpest row: Difference's CONTENT is preserved by the identity and destroyed by the step
        var content = ChangeRequirementAudit.ChangeTable().Single(r => r.Item == "Difference's content");
        Assert.Equal("NO", content.RequiresChange);
        Assert.Contains("destroy", content.Reading);
    }

    [Fact]
    public void Y_G_122_03_DifferenceDoesNotRequireChange()
    {
        PrintHeader("G_122 - task 2: Difference is a relation, not an event");
        var rho = ChangeRequirementAudit.Bump();
        double content0 = ChangeRequirementAudit.DifferenceContent(rho);
        double contentIdle = ChangeRequirementAudit.DifferenceContent(ChangeRequirementAudit.Evolve(rho, 1000, false));
        double contentStep = ChangeRequirementAudit.DifferenceContent(ChangeRequirementAudit.Evolve(rho, 1000, true));
        Output.WriteLine($"   content at t=0     {N(content0)}");
        Output.WriteLine($"   after 1000 idle    {N(contentIdle)}");
        Output.WriteLine($"   after 1000 steps   {N(contentStep)}");

        Assert.True(content0 > 0.5);                          // the probe carries Difference
        Assert.Equal(content0, contentIdle, 12);              // and the identity preserves it exactly
        Assert.True(contentStep < content0 / 40.0);           // while the step destroys most of it
        // the capacity is invariant under both (G_109)
        var (capacity, _, _, _, _) = PrimitiveSurvivalAudit.Difference();
        Assert.Equal(95, capacity);
    }

    [Fact]
    public void Y_G_122_04_SpectrumDoesNotRequireChange()
    {
        PrintHeader("G_122 - task 3: the spectrum is operator data");
        // the identity's factors are all one; the step's are bounded by one
        Assert.All(Enumerable.Range(0, 96), j => Assert.Equal(1.0, ActualizationContentAudit.Factor(0, 0.0, j), 12));
        Assert.All(Enumerable.Range(0, 96), j => Assert.True(Math.Abs(ActualizationContentAudit.Factor(1, 0.25, j)) <= 1.0 + 1e-12));
        // and the same basis diagonalises both: a basis does not need to move
        Assert.Equal(1.0, ActualizationContentAudit.Factor(0, 0.0, 48), 12);
        Assert.Equal(0.0, ActualizationContentAudit.Factor(1, 0.25, 48), 12);
        var spectrum = ChangeRequirementAudit.Primitives().Single(p => p.Primitive == "Spectrum");
        Assert.Equal("NO", spectrum.RequiresChange);
        Assert.Contains("static by construction", spectrum.Reading);
    }

    [Fact]
    public void Y_G_122_05_PrimitiveViolationsAreZeroForBoth()
    {
        PrintHeader("G_122 - task 5: the identity consistency table");
        Output.WriteLine(ChangeRequirementAudit.OutputConsistency());

        var rows = ChangeRequirementAudit.Consistency();
        Assert.Equal(6, rows.Length);
        Assert.All(rows, r => Assert.Equal("HOLDS", r.Identity));
        Assert.All(rows, r => Assert.Equal("HOLDS", r.SectorStep));
        var (requirements, identityViolations, stepViolations) = ChangeRequirementAudit.Violations();
        Assert.Equal(6, requirements);
        Assert.Equal(0, identityViolations);   // THE HEADLINE
        Assert.Equal(0, stepViolations);
    }

    [Fact]
    public void Y_G_122_06_NoPrimitiveRequiresChange()
    {
        PrintHeader("G_122 - the primitive table");
        Output.WriteLine(ChangeRequirementAudit.OutputPrimitives());

        var primitives = ChangeRequirementAudit.Primitives();
        Assert.Equal(3, primitives.Length);
        Assert.Equal(0, ChangeRequirementAudit.PrimitivesRequiringChange());
        Assert.All(primitives, p => Assert.Equal("NO", p.RequiresChange));
        // and the identity is a member of the family the primitives admit
        var identity = ActualizationContentAudit.Operators()[0];
        Assert.Equal("yes", identity.Admissible);
    }

    [Fact]
    public void Y_G_122_07_SurvivingStructuresUnderTheIdentity()
    {
        PrintHeader("G_122 - task 6: what survives when nothing changes");
        var (survives, dies, fraction) = ChangeRequirementAudit.SurvivingStructures();
        Output.WriteLine($"   {survives} survive, {dies} die, fraction {fraction:F3}");
        Assert.Equal(15, survives);
        Assert.Equal(12, dies);
        Assert.Equal(15.0 / 27.0, fraction, 6);
        // and the cost of no change is content, not consistency
        var (lost, flipped) = ChangeRequirementAudit.CostOfNoChange();
        Assert.Equal(12, lost);
        Assert.Equal(5, flipped);
    }

    [Fact]
    public void Y_G_122_08_TheNoUpdateReduction()
    {
        PrintHeader("G_122 - task 7: assume no update ever occurs");
        var (structures, violations, reading) = ChangeRequirementAudit.NoUpdateReduction();
        Output.WriteLine("   " + reading);

        Assert.Equal(15, structures);
        Assert.Equal(0, violations);      // the static theory is consistent
        // and it is empty of dynamics: the identity's conserved-mode count is the whole state space
        Assert.Equal(96, ActualizationStepAudit.ConservedModes(false));
        Assert.Equal(96, ActualizationStepAudit.DistinguishableAtInfinity(false));
    }

    [Fact]
    public void Y_G_122_09_TheVerdictIsChangeNotRequired()
    {
        PrintHeader("G_122 - the verdict");
        Output.WriteLine(ChangeRequirementAudit.OutputVerdict());

        Assert.Equal("CHANGE NOT REQUIRED", ChangeRequirementAudit.VerdictName());
        Assert.Contains("CHANGE NOT REQUIRED", ChangeRequirementAudit.VerdictText());
        Assert.Contains("SATISFIES EVERY PRIMITIVE REQUIREMENT", ChangeRequirementAudit.VerdictText());
        Assert.Contains("PRESERVES DIFFERENCE", ChangeRequirementAudit.VerdictText());
        // the three counts behind the verdict are live
        Assert.Equal(0, ChangeRequirementAudit.Violations().IdentityViolations);
        Assert.Equal(0, ChangeRequirementAudit.ChangeCensus().RequiringChange);
        Assert.Equal(15, ChangeRequirementAudit.SurvivingStructures().Survives);
    }
}
