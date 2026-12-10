using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_110 - EQUILIBRIUM ORIGIN AUDIT.
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field; G_105 measured no backreaction; G_106 measured
/// that every non-constant mode decays; G_107 found no stability source; G_108 found the observer impossible; G_109
/// found the primitive set consistent. The uniform state is the unique attractor. This audit asks: DOES THE SURVIVING
/// THEORY CONTAIN A REASON THE FIELD IS NOT ALREADY AT EQUILIBRIUM?
///
/// The audit enumerates the non-equilibrium quantities, measures convergence and the equilibrium's stability, lists
/// every candidate injection mechanism, classifies the current departure (DERIVED / EMERGENT / ASSUMED / BOUNDARY)
/// using G_080's initial-datum status and QG227's UNIFORM derived initial condition, and removes each supplied item
/// individually to see which removal removes the departure.
///
/// No new primitive, field, source term or external forcing is introduced; every count is on the 96-cell ring; the
/// cubic substrate is forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_110_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_110_Tests(ITestOutputHelper output) : base(output) { }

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
    public void Y_G_110_01_EveryNonEquilibriumQuantity()
    {
        PrintHeader("G_110 - task 1: every surviving non-equilibrium quantity");
        var sb = Start(
            "a non-equilibrium quantity is one that is non-zero only because the state is not uniform;",
            "the initial state is the canonical 1 + 0.6 cos and the attractor is reached at 30 000 ticks;",
            "a quantity that decays is not a source of the departure.");
        sb.Append(EquilibriumOriginAudit.OutputNonEquilibrium());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = EquilibriumOriginAudit.NonEquilibrium();
        Assert.Equal(8, rows.Length);
        Assert.All(rows, r => Assert.True(r.Decays));
        Assert.All(rows, r => Assert.True(r.Initial > 0.0));
        Assert.All(rows, r => Assert.True(r.AtAttractor < r.Initial));
        Assert.True(rows[0].AtAttractor < 1e-9);          // the excess
        Assert.True(rows[3].AtAttractor < 1e-12);         // the information
        Assert.True(rows[4].AtAttractor < 1e-9);          // the non-constant occupied modes
    }

    [Fact]
    public void Y_G_110_02_TheInjectionMechanisms()
    {
        PrintHeader("G_110 - task 3: energy injection, information injection, mode excitation");
        var sb = Start(
            "a mechanism is PRESENT only if a surviving structure supplies it;",
            "the source of rho is absent (G_011), the memory and vector sectors are absent (G_093), mode locking is",
            "closed, external forcing is forbidden, and the coefficient, link set and maps are not sources.");
        sb.Append(EquilibriumOriginAudit.OutputInjection());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var counts = EquilibriumOriginAudit.InjectionCounts();
        Assert.Equal(9, counts.Mechanisms);
        Assert.Equal(0, counts.Present);
        Assert.Equal(0.0, counts.TotalInjection, 12);
        Assert.All(EquilibriumOriginAudit.Injection(), r => Assert.Equal(0.0, r.Injection, 12));
        Assert.All(EquilibriumOriginAudit.Injection(), r => Assert.NotEqual("PRESENT", r.Status));
        Assert.Contains("NO SURVIVING STRUCTURE INJECTS", counts.Reading);
    }

    [Fact]
    public void Y_G_110_03_EquilibriumStability()
    {
        PrintHeader("G_110 - tasks 2 and 4: convergence and equilibrium stability");
        var s = EquilibriumOriginAudit.EquilibriumStability();
        Output.WriteLine("   " + EquilibriumOriginAudit.OutputStability());

        Assert.True(s.UniqueFixedPoint);
        Assert.True(s.SlowestFactor < 1.0);
        Assert.True(s.MaxSymbol <= 0.0);
        Assert.InRange(s.SmallestNonZeroSymbol, 4.2e-3, 4.4e-3);
        Assert.True(s.PerturbationAt1000 < 1e-6);           // the perturbation decays
        Assert.True(s.GloballyAttracting);
        Assert.Contains("NO QUANTITY PREVENTS CONVERGENCE", s.Reading);
    }

    [Fact]
    public void Y_G_110_04_TheClassificationTable()
    {
        PrintHeader("G_110 - task 5: DERIVED, EMERGENT, ASSUMED or BOUNDARY");
        var sb = Start(
            "the current non-uniform state is an initial datum (G_080);",
            "the theory's own derived initial condition is the UNIFORM state (QG227);",
            "the decay and the attractor are derived; the free coefficient and the lattice are inputs.");
        sb.Append(EquilibriumOriginAudit.OutputClassification());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = EquilibriumOriginAudit.Classification();
        Assert.Equal(8, rows.Length);
        Assert.Equal("ASSUMED", rows.Single(r => r.Item.Contains("current non-uniform", StringComparison.Ordinal)).Classification);
        Assert.Equal("DERIVED", rows.Single(r => r.Item.Contains("uniform initial", StringComparison.Ordinal)).Classification);
        var counts = EquilibriumOriginAudit.ClassificationCounts();
        Assert.Equal(0, counts.DerivedDepartures);      // no derived explanation of a non-uniform departure
        Assert.Equal(1, counts.AssumedDepartures);      // the initial state
        Assert.Equal(0, counts.EmergentDepartures);
        Assert.Equal(4, counts.BoundaryItems);          // coefficient, lattice, maps, source
    }

    [Fact]
    public void Y_G_110_05_TheReductionTest()
    {
        PrintHeader("G_110 - task 6: remove each supplied item and recompute convergence");
        var rows = EquilibriumOriginAudit.Reduction();
        foreach (var r in rows)
            Output.WriteLine($"   {r.Removed,-48} initial {N(r.InitialExcess)}  converged {N(r.ConvergedExcess)}");

        Assert.Equal(6, rows.Length);
        // the initial non-uniformity is the only removal that removes the departure
        Assert.Equal(0.0, rows[0].InitialExcess, 12);
        Assert.True(rows[0].ConvergedExcess < 1e-9);
        // the controls freeze or leave the convergence intact
        Assert.Equal(rows[1].InitialExcess, rows[1].ConvergedExcess, 12);   // no evolution
        Assert.Equal(rows[2].InitialExcess, rows[2].ConvergedExcess, 12);   // no evolution
        Assert.True(rows[3].ConvergedExcess < 1e-9);                        // different lattice converges
        Assert.True(rows[4].ConvergedExcess < 1e-9);                        // maps do not matter
        Assert.True(rows[5].ConvergedExcess < 1e-9);                        // source absent
    }

    [Fact]
    public void Y_G_110_06_TheInternalExplanationCount()
    {
        PrintHeader("G_110 - task 7: is the non-uniform content explained internally?");
        var counts = EquilibriumOriginAudit.ExplanationCounts();
        Output.WriteLine("   " + counts.Reading);

        Assert.Equal(0, counts.InternalExplanations);
        Assert.Equal(1, counts.SuppliedItems);
        Assert.Equal("the initial state", counts.EarliestCause);
        Assert.Contains("No surviving structure explains", counts.Reading);
    }

    [Fact]
    public void Y_G_110_07_TheUniformStateIsTheDerivedInitialCondition()
    {
        PrintHeader("G_110 - cross-check with QG227 and the attractor");
        // QG227 derives the initial condition as the uniform critical state: the theory's own initial condition is
        // equilibrium, so a non-uniform current state is an ADDED datum, not a derived departure.
        var uniform = EquilibriumOriginAudit.Uniform();
        var evolved = InformationRetentionAudit.Evolve(uniform, 1000);
        double residual = InformationRetentionAudit.L2(InformationRetentionAudit.Excess(evolved));
        Output.WriteLine($"   the uniform state evolved 1000 ticks: residual {N(residual)}");
        Assert.True(residual <= 1e-12);
        Assert.Contains(EquilibriumOriginAudit.Classification(),
            r => r.Item.Contains("uniform initial", StringComparison.Ordinal) && r.Basis == "QG227");
        Assert.Contains(EquilibriumOriginAudit.Classification(),
            r => r.Item.Contains("current non-uniform", StringComparison.Ordinal) && r.Basis.Contains("G_080"));
    }

    [Fact]
    public void Y_G_110_08_TheNonUniformStateIsNotDerived()
    {
        PrintHeader("G_110 - the non-uniform departure is an assumed initial condition");
        var classification = EquilibriumOriginAudit.Classification();
        Assert.DoesNotContain(classification,
            r => r.Item.Contains("current non-uniform", StringComparison.Ordinal) &&
                 r.Classification is "DERIVED" or "EMERGENT");
        Assert.Equal(0, EquilibriumOriginAudit.ExplanationCounts().InternalExplanations);
        // the departure is measured, not assumed away: the initial excess is nonzero and the attractor is uniform
        Assert.True(InformationRetentionAudit.L2(InformationRetentionAudit.Excess(EquilibriumOriginAudit.State)) > 1.0);
        var asymptotic = InformationRetentionAudit.Evolve(EquilibriumOriginAudit.State, EquilibriumOriginAudit.Horizon);
        Assert.True(InformationRetentionAudit.L2(InformationRetentionAudit.Excess(asymptotic)) < 1e-12);
    }

    [Fact]
    public void Y_G_110_09_TheVerdictIsInitialConditionOnly()
    {
        PrintHeader("G_110 - the verdict");
        var sb = new StringBuilder();
        sb.AppendLine("   " + EquilibriumOriginAudit.VerdictText());
        sb.AppendLine();
        sb.AppendLine("   " + EquilibriumOriginAudit.WhereItStands());
        Output.WriteLine(sb.ToString());

        Assert.Equal("INITIAL CONDITION ONLY", EquilibriumOriginAudit.VerdictName());
        Assert.Contains("INITIAL CONDITION ONLY", EquilibriumOriginAudit.VerdictText());
        Assert.Contains("QG227", EquilibriumOriginAudit.VerdictText());
        Assert.Contains("G_080", EquilibriumOriginAudit.VerdictText());
        Assert.Contains("eps = 0.25", EquilibriumOriginAudit.WhereItStands());
        // the three independent zeros behind the verdict
        Assert.Equal(0, EquilibriumOriginAudit.InjectionCounts().Present);
        Assert.Equal(0, EquilibriumOriginAudit.ExplanationCounts().InternalExplanations);
        Assert.Equal(0, EquilibriumOriginAudit.ClassificationCounts().DerivedDepartures);
    }
}
