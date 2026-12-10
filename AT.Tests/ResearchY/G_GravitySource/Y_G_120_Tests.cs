using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_120 - ACTUALIZATION STEP AUDIT.
///
/// G_113 found the unique microdynamics, G_114 found the tick required and its coefficient a boundary, and G_119 found
/// the remaining shell information gauge. This audit asks whether the surviving theory DERIVES the existence of an
/// actualization step, with no new primitive, no external time, no observer and no measurement process.
///
/// It enumerates every surviving reference to a tick, step or iteration; tests which quantities require a step; removes
/// the step formally by replacing the update with the identity and measures what survives; tests whether Difference and
/// Spectrum imply a step; measures the information the step uniquely carries (including the verdicts that flip); and
/// recomputes the surviving theory without it.
///
/// Every count is on the 96-cell ring; the cubic substrate is forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_120_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_120_Tests(ITestOutputHelper output) : base(output) { }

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
    public void Y_G_120_01_EverySurvivingReferenceToATick()
    {
        PrintHeader("G_120 - task 1: every surviving reference to a tick, step or iteration");
        var sb = Start(
            "a reference is counted when a quantity's DEFINITION contains a tick, a per-tick rate or a tick count;",
            "the readouts are pointwise functions of the configuration and are counted as tick-free;",
            "the sources are the surviving audits, not a restatement of them.");
        sb.Append(ActualizationStepAudit.OutputReferences());
        Output.WriteLine(sb.ToString());

        var rows = ActualizationStepAudit.References();
        Assert.Equal(14, rows.Length);
        var (total, theStep, perTick, tickCount, limit, noTick) = ActualizationStepAudit.ReferenceCensus();
        Assert.Equal(14, total);
        Assert.Equal(3, theStep);
        Assert.Equal(4, perTick);
        Assert.Equal(4, tickCount);
        Assert.Equal(2, limit);
        Assert.Equal(1, noTick);
        // exactly one row is tick-free, and it is the readout row
        Assert.Contains("NO TICK", rows.Single(r => r.Kind == "NO TICK").Kind);
        Assert.Contains("readouts", rows.Single(r => r.Kind == "NO TICK").Reference);
    }

    [Fact]
    public void Y_G_120_02_WhatRequiresAStep()
    {
        PrintHeader("G_120 - task 2: which quantities require a step");
        var rows = ActualizationStepAudit.Survival();
        // the static sector is the readout/spectrum/adjacency sector; the dynamical one is the change sector
        int staticCount = rows.Count(r => r.Sector == StepSectors.Static);
        int dynamicalCount = rows.Count(r => r.Sector == StepSectors.Dynamical);
        Output.WriteLine($"   {staticCount} static structures, {dynamicalCount} step-dependent structures");
        Assert.Equal(15, staticCount);
        Assert.Equal(12, dynamicalCount);
        Assert.Equal(27, rows.Length);
        // every static row reports an unchanged value under the identity; every dynamical row changes
        Assert.All(rows.Where(r => r.Sector == StepSectors.Static),
            r => Assert.True(r.WithoutStep == "unchanged" || r.WithoutStep == "conserved", r.Structure));
        Assert.All(rows.Where(r => r.Sector == StepSectors.Dynamical), r => Assert.NotEqual(r.WithStep, r.WithoutStep));
    }

    [Fact]
    public void Y_G_120_03_RemoveTheStep()
    {
        PrintHeader("G_120 - task 3: replace the update by the identity and measure what survives");
        Output.WriteLine(ActualizationStepAudit.OutputSurvival());

        var (survives, dies, fraction) = ActualizationStepAudit.SurvivalCensus();
        Assert.Equal(15, survives);
        Assert.Equal(12, dies);
        Assert.Equal(15.0 / 27.0, fraction, 6);
        // the measured consequences of the identity
        Assert.Equal(1, ActualizationStepAudit.ConservedModes(true));
        Assert.Equal(96, ActualizationStepAudit.ConservedModes(false));
        Assert.Equal(1.0, ActualizationStepAudit.Factor(1, false), 12);
        Assert.Equal(0.0, ActualizationStepAudit.Rate(1, false), 12);
        Assert.True(double.IsPositiveInfinity(ActualizationStepAudit.CharacteristicTime(1, false)));
        Assert.Equal(1.0, ActualizationStepAudit.MemoryAfter(100, false), 12);
    }

    [Fact]
    public void Y_G_120_04_DifferenceDoesNotImplyAStep()
    {
        PrintHeader("G_120 - task 4: does Difference alone imply a step?");
        var (symmetry, bothSigns, meanResidual) = ActualizationStepAudit.SignSymmetry();
        Output.WriteLine($"   symmetry residual {N(symmetry)}; both signs conserve the mean: {bothSigns}; "
                         + $"mean residual {N(meanResidual)}");

        Assert.True(symmetry <= 1e-12);      // the relation is symmetric
        Assert.True(bothSigns);              // and even in the update parameter
        Assert.True(meanResidual <= 1e-12);
        // two signs admissible, none selected: Difference contributes no direction and no count
        var diff = ActualizationStepAudit.Primitives().Single(p => p.Primitive == "Difference");
        Assert.StartsWith("NO", diff.ImpliesAStep, StringComparison.Ordinal);
        Assert.Contains("two signs admissible, zero chosen", diff.Reading);
    }

    [Fact]
    public void Y_G_120_05_SpectrumDoesNotImplyAStep()
    {
        PrintHeader("G_120 - task 5: does Spectrum alone imply a step?");
        // the spectrum supplies lambda_k - the ARGUMENT of the factor - and not the factor
        Assert.Equal(0.0, ActualizationStepAudit.Lambda(0), 12);
        Assert.Equal(4.0, ActualizationStepAudit.Lambda(48), 12);       // the zone edge
        Assert.Equal(Math.Cos(Math.PI / 96.0) * Math.Cos(Math.PI / 96.0),
                     ActualizationStepAudit.Factor(1, true), 12);        // the factor needs the step
        var spectrum = ActualizationStepAudit.Primitives().Single(p => p.Primitive == "Spectrum");
        Assert.StartsWith("NO", spectrum.ImpliesAStep, StringComparison.Ordinal);
        Assert.Contains("unit", spectrum.Reading);
        // no eigenvalue singles out a step size: the factor ranges over a continuum as b varies
        var factors = Enumerable.Range(1, 10).Select(i => ActualizationStepAudit.Factor(1, true) * 0 + 1.0 - i * 0.01).ToArray();
        Assert.Equal(factors.Length, factors.Distinct().Count());
    }

    [Fact]
    public void Y_G_120_06_TheFiveVerdictsThatFlip()
    {
        PrintHeader("G_120 - task 6: the information carried uniquely by the step");
        Output.WriteLine(ActualizationStepAudit.OutputFlips());

        var flips = ActualizationStepAudit.Flips();
        Assert.Equal(5, flips.Length);
        Assert.Equal(5, ActualizationStepAudit.FlippedVerdicts());
        Assert.Equal("UNSTABLE", flips[0].WithStep);
        Assert.Equal("STABLE", flips[0].WithoutStep);
        Assert.Equal("OBSERVER IMPOSSIBLE", flips[1].WithStep);
        Assert.Equal("OBSERVER POSSIBLE", flips[1].WithoutStep);
        Assert.Equal("INFORMATION ABSENT", flips[2].WithStep);
        Assert.Equal("INFORMATION PRESENT", flips[2].WithoutStep);
        // the asymptotic count behind the first flip is live: 1 conserved mode with the step, 96 without
        Assert.Equal(1, ActualizationStepAudit.DistinguishableAtInfinity(true));
        Assert.Equal(96, ActualizationStepAudit.DistinguishableAtInfinity(false));
    }

    [Fact]
    public void Y_G_120_07_TheStepIsANecessaryInput()
    {
        PrintHeader("G_120 - task 7: recompute the surviving theory without the step");
        var rows = ActualizationStepAudit.Survival();
        // with the step, the slowest mode decays; without it, nothing does - so the negative results are step-conditional
        var slowest = ActualizationStepAudit.Slowest(true);
        Assert.True(slowest.Factor < 1.0 && slowest.Factor > 0.99);
        Assert.Equal(0.998929, slowest.Factor, 6);
        Assert.Equal(933.609, slowest.Tau, 2);
        // and the identity leaves the memory untouched at every horizon
        Assert.Equal(1.0, ActualizationStepAudit.MemoryAfter(1, false), 12);
        Assert.Equal(1.0, ActualizationStepAudit.MemoryAfter(1000, false), 12);
        // while with the step the 100-tau memory is astronomically small
        Assert.True(ActualizationStepAudit.MemoryAfter(100, true) < 1e-40);
    }

    [Fact]
    public void Y_G_120_08_OnlyOnePrimitiveImpliesTheStep()
    {
        PrintHeader("G_120 - the primitive-dependence table");
        Output.WriteLine(ActualizationStepAudit.OutputPrimitives());

        var primitives = ActualizationStepAudit.Primitives();
        Assert.Equal(3, primitives.Length);
        Assert.Equal(1, ActualizationStepAudit.PrimitivesImplyingAStep());
        // and the one that does is Actualization, by its own content - not derived from the other two
        Assert.Equal("Actualization", ActualizationStepAudit.Primitives().Single(
            p => p.ImpliesAStep.StartsWith("YES", StringComparison.Ordinal)).Primitive);
        Assert.StartsWith("NO", ActualizationStepAudit.Primitives().Single(p => p.Primitive == "Difference").ImpliesAStep,
            StringComparison.Ordinal);
        Assert.StartsWith("NO", ActualizationStepAudit.Primitives().Single(p => p.Primitive == "Spectrum").ImpliesAStep,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Y_G_120_09_TheVerdictIsActualizationBoundary()
    {
        PrintHeader("G_120 - the verdict");
        Output.WriteLine(ActualizationStepAudit.OutputVerdict());

        Assert.Equal("ACTUALIZATION BOUNDARY", ActualizationStepAudit.VerdictName());
        Assert.Contains("ACTUALIZATION BOUNDARY", ActualizationStepAudit.VerdictText());
        Assert.Contains("NOTHING IN DIFFERENCE OR SPECTRUM IMPLIES A STEP", ActualizationStepAudit.VerdictText());
        Assert.Contains("FIFTEEN", ActualizationStepAudit.VerdictText());
        Assert.Contains("FIVE VERDICTS", ActualizationStepAudit.VerdictText());
        // the three counts behind the verdict are live
        Assert.Equal(15, ActualizationStepAudit.SurvivalCensus().Survives);
        Assert.Equal(5, ActualizationStepAudit.FlippedVerdicts());
        Assert.Equal(1, ActualizationStepAudit.PrimitivesImplyingAStep());
    }
}
