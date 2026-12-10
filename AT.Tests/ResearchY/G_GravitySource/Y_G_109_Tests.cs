using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_109 - PRIMITIVE SURVIVAL AUDIT.
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field; G_105 measured no backreaction; G_106 measured
/// that every non-constant mode decays; G_107 found no stability source; G_108 found the observer impossible. This
/// audit asks the foundational question: IS PERSISTENT DIFFERENCE REQUIRED BY THE AT PRIMITIVES THEMSELVES?
///
/// The surviving definition (D_039/QG_007) makes Difference DISTINGUISHABILITY - a property of the state space (the 95
/// non-constant directions), separate from the occupation. The audit measures the STRUCTURE (95 directions, 49
/// distinct eigenvalues) and the CONTENT (the excess and the occupied-mode count) separately, evaluates Difference,
/// Actualization and Spectrum in the asymptotic uniform state, and tests the primitive set for self-consistency.
///
/// No new field, dynamics, memory channel, vector sector or source term is introduced; every count is on the 96-cell
/// ring; the cubic substrate is forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_109_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_109_Tests(ITestOutputHelper output) : base(output) { }

    private static string N(double v) => v.ToString("E3", System.Globalization.CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 6) => v.ToString("F" + digits, System.Globalization.CultureInfo.InvariantCulture);

    private static StringBuilder Start(params string[] assumptions)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ASSUMPTIONS");
        foreach (var a in assumptions) sb.AppendLine("  - " + a);
        sb.AppendLine();
        return sb;
    }

    [Fact]
    public void Y_G_109_01_DifferenceFormalised()
    {
        PrintHeader("G_109 - task 1: Difference from the surviving definitions");
        var sb = Start(
            "Difference IS distinguishability (D_039): the act of distinguishing one state from another;",
            "QG_007 records that the QUALITY of Difference survives removal of the count normalization - the 95",
            "states remain distinct, a property of the state space, separate from the occupation;",
            "the audit therefore measures the CAPACITY (95 directions) and the CONTENT (the excess) separately;",
            "the content is the derived information, not the primitive.");
        var d = PrimitiveSurvivalAudit.Difference();
        sb.AppendLine($"   capacity {d.Capacity}, kernel {d.Kernel}, content {N(d.ContentAtStart)} -> {N(d.ContentAtEnd)}");
        sb.AppendLine("   " + d.Reading);
        Output.WriteLine(sb.ToString());
        sb.Clear();

        Assert.Equal(95, d.Capacity);
        Assert.Equal(1, d.Kernel);
        Assert.True(d.ContentAtStart > 1.0);
        Assert.True(d.ContentAtEnd < 1e-9);       // the CONTENT decays
        // the capacity is the state-space property, not the content
        Assert.Equal(95, PrimitiveSurvivalAudit.Difference().Capacity);
    }

    [Fact]
    public void Y_G_109_02_DifferenceDoesNotDecayInItsSurvivingDefinition()
    {
        PrintHeader("G_109 - task 2: may Difference decay to zero everywhere?");
        var d = PrimitiveSurvivalAudit.Difference();
        Output.WriteLine($"   capacity {d.Capacity} (invariant), content {N(d.ContentAtStart)} -> {N(d.ContentAtEnd)}");
        // the capacity is the rank of the non-constant projection and is a property of the state space
        Assert.Equal(95, d.Capacity);
        Assert.Equal(95, PrimitiveSurvivalAudit.Cells - 1);
        // what decays is the content; the surviving definition is the capacity
        Assert.True(d.ContentAtEnd < 1e-9);
        Assert.True(PrimitiveSurvivalAudit.Difference().Capacity == d.Capacity);
    }

    [Fact]
    public void Y_G_109_03_ActualizationIsDefinedWithNoDifferenceContent()
    {
        PrintHeader("G_109 - task 3: Actualization when no Difference content exists");
        var a = PrimitiveSurvivalAudit.Actualization();
        Output.WriteLine($"   defined everywhere {a.DefinedEverywhere}, uniform fixed-point residual {N(a.UniformFixedPointResidual)}");
        Output.WriteLine("   " + a.Reading);

        Assert.True(a.DefinedEverywhere);
        Assert.True(a.UniformFixedPointResidual <= 1e-12);
        Assert.True(a.SampleStates >= 5);
        // a fixed point is a valid transition: the uniform state maps to itself
        var uniform = PrimitiveSurvivalAudit.Uniform();
        var next = FieldReconstructionAudit.EulerStep(uniform, PrimitiveSurvivalAudit.Step);
        Assert.All(next.Zip(uniform, (x, y) => Math.Abs(x - y)), d => Assert.True(d <= 1e-12));
    }

    [Fact]
    public void Y_G_109_04_SpectrumWithOnlyTheUniformModeOccupied()
    {
        PrintHeader("G_109 - task 4: the Spectrum when only the uniform mode survives");
        var s = PrimitiveSurvivalAudit.Spectrum();
        Output.WriteLine($"   modes {s.Modes}, distinct eigenvalues {s.DistinctEigenvalues}, occupied {s.OccupiedAtStart} -> {s.OccupiedAtEnd}");
        Output.WriteLine("   " + s.Reading);

        Assert.Equal(96, s.Modes);
        Assert.Equal(49, s.DistinctEigenvalues);       // 1 + 2*47 + 1, clustered at 1e-12
        Assert.Equal(3, s.OccupiedAtStart);           // k = 0, 1 and 95
        Assert.Equal(1, s.OccupiedAtEnd);             // k = 0
        // the spectrum is a property of the operator, not of the occupation
        Assert.Equal(49, PrimitiveSurvivalAudit.DistinctEigenvalues());
    }

    [Fact]
    public void Y_G_109_05_ThePrimitiveTable()
    {
        PrintHeader("G_109 - tasks 2, 3 and 4: the primitive table");
        var rows = PrimitiveSurvivalAudit.Primitives();
        foreach (var r in rows) Output.WriteLine($"   {r.Primitive,-16} structural {N(r.StructuralMeasure)}  " +
                                                 $"content {N(r.ContentAtStart)} -> {N(r.ContentAtEnd)}  survives {r.Survives}");

        Assert.Equal(3, rows.Length);
        Assert.All(rows, r => Assert.True(r.Survives));
        Assert.Equal(95, rows[0].StructuralMeasure);   // Difference capacity
        Assert.Equal(1, rows[1].StructuralMeasure);    // one total map
        Assert.Equal(49, rows[2].StructuralMeasure);   // distinct eigenvalues
        Assert.Equal(3, rows[2].ContentAtStart);       // occupied modes: k = 0, 1, 95
        Assert.Equal(1, rows[2].ContentAtEnd);
        // the content falls for Difference and Actualization; the structure does not
        Assert.True(rows[0].ContentAtEnd < 1e-9);
        Assert.True(rows[1].ContentAtEnd <= 1e-12);
    }

    [Fact]
    public void Y_G_109_06_TheAsymptoticState()
    {
        PrintHeader("G_109 - task 5: the asymptotic state of G_108");
        var a = PrimitiveSurvivalAudit.Asymptotic();
        Output.WriteLine("   " + a.Reading);

        Assert.Equal(96.0, a.Total, 9);
        Assert.True(a.Residual < 1e-12);
        Assert.InRange(a.Shannon, Math.Log(96) - 1e-9, Math.Log(96));
        Assert.True(Math.Abs(a.Information) < 1e-12);
        Assert.All(a.Rho, v => Assert.True(Math.Abs(v - 1.0) < 1e-6));
    }

    [Fact]
    public void Y_G_109_07_ThePrimitivesInTheAsymptoticState()
    {
        PrintHeader("G_109 - task 6: the primitive status in the asymptotic state");
        var rows = PrimitiveSurvivalAudit.AsymptoticPrimitives();
        foreach (var r in rows) Output.WriteLine($"   {r.Primitive,-16} {r.Status,-34} defined {r.Defined}");

        Assert.Equal(3, rows.Length);
        Assert.All(rows, r => Assert.True(r.Defined));
        Assert.Equal("Difference", rows[0].Primitive);
        Assert.Equal("Actualization", rows[1].Primitive);
        Assert.Equal("Spectrum", rows[2].Primitive);
        Assert.Contains("CONTENT zero", rows[0].Status);
        Assert.Contains("fixed point", rows[1].Status);
        Assert.Contains("1 occupied", rows[2].Status);
    }

    [Fact]
    public void Y_G_109_08_TheConsistencyTests()
    {
        PrintHeader("G_109 - task 7: does AT remain self-consistent after complete diffusion?");
        var rows = PrimitiveSurvivalAudit.Consistency();
        foreach (var r in rows) Output.WriteLine($"   {(r.Passes ? "PASS" : "FAIL")} {r.Test}: {r.Reading}");

        Assert.Equal(5, rows.Length);
        Assert.All(rows, r => Assert.True(r.Passes));
        Assert.Contains(rows, r => r.Test.Contains("capacity", StringComparison.Ordinal));
        Assert.Contains(rows, r => r.Test.Contains("total map", StringComparison.Ordinal));
        Assert.Contains(rows, r => r.Test.Contains("state-independent", StringComparison.Ordinal));
        Assert.Contains(rows, r => r.Test.Contains("Derived quantities", StringComparison.Ordinal));
        Assert.Contains(rows, r => r.Test.Contains("non-zero content", StringComparison.Ordinal));
    }

    [Fact]
    public void Y_G_109_09_TheVerdictIsConsistent()
    {
        PrintHeader("G_109 - the verdict");
        var sb = new StringBuilder();
        sb.AppendLine("   " + PrimitiveSurvivalAudit.VerdictText());
        sb.AppendLine();
        sb.AppendLine("   " + PrimitiveSurvivalAudit.WhereItStands());
        Output.WriteLine(sb.ToString());

        var counts = PrimitiveSurvivalAudit.PrimitiveSurvivalCounts();
        Assert.Equal(3, counts.Primitives);
        Assert.Equal(3, counts.Surviving);
        Assert.Equal("CONSISTENT", PrimitiveSurvivalAudit.VerdictName());
        Assert.Contains("CONSISTENT", PrimitiveSurvivalAudit.VerdictText());
        Assert.Contains("PERSISTENT DIFFERENCE OF CONTENT IS NOT REQUIRED", PrimitiveSurvivalAudit.VerdictText());
        Assert.Contains("D_039", PrimitiveSurvivalAudit.WhereItStands());
        // the three primitive counts are independent of the content
        Assert.Equal(95, PrimitiveSurvivalAudit.Difference().Capacity);
        Assert.Equal(49, PrimitiveSurvivalAudit.DistinctEigenvalues());
        Assert.True(PrimitiveSurvivalAudit.Actualization().DefinedEverywhere);
    }
}
