using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_118 - SHELL MASK AUDIT.
///
/// G_117 measured that the shell mask carries 5.977 bits and that adjacency, locality and dynamics follow from the
/// spectral data. This audit asks whether the mask itself can be derived from Difference, Actualization and Spectrum,
/// with no adjacency input, no spectral input and no geometry input.
///
/// It enumerates the 63 admissible masks, measures each primitive constraint and the number of masks it excludes,
/// counts the family, compares {1..6} with alternatives, measures which downstream structures the mask reaches, and
/// derives the maximum shell information from the primitives alone. It also tests the multiset against the adjacency:
/// two masks turn out to share one spectrum, and that collision is reported rather than smoothed over.
///
/// No new primitive, adjacency input, spectral input or geometry input is introduced; every count is on the 96-cell
/// ring; the cubic substrate is forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_118_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_118_Tests(ITestOutputHelper output) : base(output) { }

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
    public void Y_G_118_01_TheAdmissibleMasks()
    {
        PrintHeader("G_118 - task 1: the 63 admissible shell masks, native against alternatives");
        var sb = Start(
            "a mask is a non-empty subset of the six shells; the family is closed by construction;",
            "each row is computed from the mask's own symbol, not restated;",
            "the record is the repository's 45-level, trace-1152 spectrum.");
        sb.Append(ShellMaskAudit.OutputComparison());
        Output.WriteLine(sb.ToString());

        Assert.Equal(63, ShellMaskAudit.Masks().Length);
        var rows = ShellMaskAudit.Comparison();
        Assert.Equal(8, rows.Length);
        var native = rows[0];
        Assert.Equal("{1,2,3,4,5,6}", native.Mask);
        Assert.Equal("MATCH", native.Matches);
        Assert.Equal(45, native.Levels);
        Assert.Equal(1152.0, native.Trace, 6);
        Assert.Equal(91.0, native.Coefficient, 9);
        // and the alternatives are admissible but do not match
        Assert.All(rows.Skip(1), r => Assert.Equal("no", r.Matches));
        // the singleton is the Schrödinger-optimal case: coefficient 1 against 91
        Assert.Equal(1.0, rows.Single(r => r.Mask == "{1}").Coefficient, 9);
    }

    [Fact]
    public void Y_G_118_02_WhatThePrimitivesActuallyExclude()
    {
        PrintHeader("G_118 - task 2: every primitive constraint and the masks it excludes");
        Output.WriteLine(ShellMaskAudit.OutputConstraints());

        var rows = ShellMaskAudit.Constraints();
        Assert.Equal(6, rows.Length);
        // the five genuine constraints exclude NOTHING
        Assert.All(rows.Take(5), r => Assert.Equal(0, r.Excluded));
        Assert.Equal(0, ShellMaskAudit.MasksExcludedByThePrimitives());
        // the sixth is conditional and vacuous, and it is the only one that would bite
        var conditional = rows[5];
        Assert.StartsWith("IF ", conditional.Constraint, StringComparison.Ordinal);
        Assert.Equal(42, conditional.Excluded);
        Assert.Contains("VACUOUS", conditional.Reading);
        Assert.Equal(8.0, ShellMaskAudit.StableBound(), 9);
    }

    [Fact]
    public void Y_G_118_03_TheFamilyDimension()
    {
        PrintHeader("G_118 - tasks 3 and 4: how far the family is cut, and by what");
        Output.WriteLine(ShellMaskAudit.OutputFamily());

        var rows = ShellMaskAudit.Family();
        Assert.Equal(4, rows.Length);
        Assert.Equal(63, rows[0].Admissible);       // the primitives cut nothing
        Assert.Equal(5.977, rows[0].Bits, 3);
        Assert.Equal(9, rows[1].Admissible);        // the record's level count
        Assert.Equal(1, rows[2].Admissible);        // the record's trace
        Assert.Equal(1, rows[3].Admissible);        // the mode-indexed spectrum
        var (discrete, weights, bits) = ShellMaskAudit.FamilyDimension();
        Assert.Equal(63, discrete);
        Assert.Equal(6, weights);
        Assert.Equal(5.977, bits, 3);
        // the reduction from the primitives is literally zero
        Assert.Equal(0, 63 - rows[0].Admissible);
    }

    [Fact]
    public void Y_G_118_04_TwoMasksShareOneSpectrum()
    {
        PrintHeader("G_118 - the collision: {1} and {5} are isospectral");
        Output.WriteLine(ShellMaskAudit.OutputCollision());

        var collisions = ShellMaskAudit.MaskCollisions();
        Assert.Single(collisions);
        var c = collisions[0];
        Assert.Equal("{1}", c.Left);
        Assert.Equal("{5}", c.Right);
        // equal to the project's level tolerance, not to exact double equality
        Assert.True(c.MaxDifference < RhoObservableAudit.LevelTolerance);
        // their coefficients differ, so the collision is not a relabelling
        var five = ShellMaskAudit.Masks().Single(m => ShellMaskAudit.NameOf(m) == "{5}");
        Assert.NotEqual(ShellMaskAudit.Coefficient(1), ShellMaskAudit.Coefficient(five));
        Assert.Equal(1.0, ShellMaskAudit.Coefficient(1), 9);
        Assert.Equal(25.0, ShellMaskAudit.Coefficient(five), 9);
    }

    [Fact]
    public void Y_G_118_05_TheMultisetCannotDetermineTheAdjacency()
    {
        PrintHeader("G_118 - tasks 5 and 7: the unit group and the sixteen isospectral connection sets");
        Output.WriteLine(ShellMaskAudit.OutputCollision());

        Assert.Equal(32, ShellMaskAudit.Units().Length);              // phi(96)
        Assert.Equal(16, ShellMaskAudit.DistinctConnectionSets());    // +-u
        Assert.True(ShellMaskAudit.AllUnitsAreIsospectral());
        Assert.True(ShellMaskAudit.UnitSpectrumDifference(5) < 1e-9);

        // the MODE-INDEXED reconstruction still separates them: {+-1} versus {+-5}
        Assert.Equal(new[] { 1 }, ShellMaskAudit.ConnectionSetOfUnit(1));
        Assert.Equal(new[] { 5 }, ShellMaskAudit.ConnectionSetOfUnit(5));
        // one multiset, two connection sets: no function of the multiset determines the adjacency
        var five = ShellMaskAudit.Masks().Single(m => ShellMaskAudit.NameOf(m) == "{5}");
        Assert.NotEqual(ShellMaskAudit.Coefficient(1), ShellMaskAudit.Coefficient(five));
        Assert.True(ShellMaskAudit.UnitSpectrumDifference(5) < 1e-9);
    }

    [Fact]
    public void Y_G_118_06_TheReachOfTheFingerprint()
    {
        PrintHeader("G_118 - task 6: what the mask actually changes downstream");
        Output.WriteLine(ShellMaskAudit.OutputReach());

        var reach = ShellMaskAudit.Reach();
        Assert.Equal(5, reach.Length);
        Assert.Equal(62, reach[0].MasksThatChangeIt);   // the labelled spectrum
        Assert.All(reach.Skip(1), r => Assert.Equal(0, r.MasksThatChangeIt));   // adjacency, locality, dynamics, observables
        Assert.Contains("three-point stencil", reach[3].Reading);
        // and the dynamics is the one-shell stencil, so its slowest factor cannot depend on the mask
        double mu1 = InformationRetentionAudit.SpectralDecay()[1].Factor;
        Assert.Equal(Math.Cos(Math.PI / 96.0) * Math.Cos(Math.PI / 96.0), mu1, 12);
        Output.WriteLine($"   slowest mode factor mu_1 = {mu1:F12} = cos^2(pi/96), independent of the mask");
    }

    [Fact]
    public void Y_G_118_07_TheBoundThatWouldBite()
    {
        PrintHeader("G_118 - the vacuous stability constraint, measured");
        // if the mask drove a one-step map at step 0.25, only masks with lambda_max <= 8 would be stable
        Assert.Equal(42, ShellMaskAudit.MasksExceedingTheStepBound());
        Assert.True(ShellMaskAudit.MaxSymbol(LaplacianDispersionAudit.NativeMask) > ShellMaskAudit.StableBound());
        Output.WriteLine($"   native lambda_max = {N(ShellMaskAudit.MaxSymbol(LaplacianDispersionAudit.NativeMask))} "
                         + $"against a bound of {ShellMaskAudit.StableBound():F1}");
        // 21 masks satisfy it - and the constraint is refused because the mask is not the evolution operator
        Assert.Equal(21, 63 - ShellMaskAudit.MasksExceedingTheStepBound());
        // the evolution operator is mask-free: the three-point stencil's total is zero for every mask's count
        Assert.Equal(0, ShellMaskAudit.Reach()[3].MasksThatChangeIt);
    }

    [Fact]
    public void Y_G_118_08_ShellInformationIsNotDerivable()
    {
        PrintHeader("G_118 - task 7: the maximum shell information from the primitives alone");
        int excluded = ShellMaskAudit.MasksExcludedByThePrimitives();
        double total = Math.Log2(ShellMaskAudit.Masks().Length);
        Output.WriteLine($"   masks excluded by the primitives: {excluded} of 63");
        Output.WriteLine($"   derivable shell information: {excluded} exclusions of {total:F3} bits = 0.000");

        Assert.Equal(0, excluded);
        Assert.Equal(0.0, excluded / total, 12);
        // and what does cut the family is data: the level count removes 2.807 bits, the trace the rest
        Assert.Equal(9, ShellMaskAudit.Family()[1].Admissible);
        Assert.Equal(2.807, Math.Log2(63.0 / 9.0), 3);
        // the strongest statement available: the pinned mask is matched by exactly one of 63 - by DATA
        Assert.Single(ShellMaskAudit.Masks().Where(ShellMaskAudit.MatchesRecord));
    }

    [Fact]
    public void Y_G_118_09_TheVerdictIsShellBoundary()
    {
        PrintHeader("G_118 - the verdict");
        Output.WriteLine(ShellMaskAudit.OutputVerdict());

        Assert.Equal("SHELL BOUNDARY", ShellMaskAudit.VerdictName());
        Assert.Contains("SHELL BOUNDARY", ShellMaskAudit.VerdictText());
        Assert.Contains("NO SURVIVING PRIMITIVE EXCLUDES", ShellMaskAudit.VerdictText());
        Assert.Contains("CORRECTS G_116", ShellMaskAudit.VerdictText());
        Assert.Contains("16", ShellMaskAudit.VerdictText());
        // the correction is stated explicitly rather than left to the reader
        Assert.Contains("MODE-INDEXED", ShellMaskAudit.RefinementOfG116());
        Assert.Contains("16 adjacency candidates", ShellMaskAudit.RefinementOfG116());
        // and the three counts behind the verdict are live
        Assert.Equal(0, ShellMaskAudit.MasksExcludedByThePrimitives());
        Assert.Single(ShellMaskAudit.MaskCollisions());
        Assert.Equal(16, ShellMaskAudit.DistinctConnectionSets());
    }
}
