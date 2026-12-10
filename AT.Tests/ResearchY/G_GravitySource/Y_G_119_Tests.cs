using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_119 - SHELL BIT INFORMATION AUDIT.
///
/// G_118 measured the shell mask at 5.977 bits, found no primitive excluding any of the 63 masks, and found the mask
/// altering the spectral bookkeeping while leaving observables, locality and dynamics alone. This audit asks whether
/// those bits carry PHYSICAL information.
///
/// It crosses the 13 surviving claims with observability and with mask-sensitivity, measures the dynamical variation
/// both as the theory uses the operator and as a counterfactual would if the mask drove it, measures the adjacency,
/// applies a four-way classification ladder to the measured inputs, counts what survives the quotient by the
/// observables, and quotients the family by every equivalence it can define.
///
/// No new primitive and no new observable is introduced; every count is on the 96-cell ring; the cubic substrate is
/// forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_119_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_119_Tests(ITestOutputHelper output) : base(output) { }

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
    public void Y_G_119_01_TheSixtyThreeMasks()
    {
        PrintHeader("G_119 - task 1: the 63 admissible masks and the two compared here");
        var masks = ShellBitAudit.Masks();
        Output.WriteLine($"   masks: {masks.Length} (every non-empty subset of the six shells)");
        Output.WriteLine($"   native {string.Join(",", LaplacianDispersionAudit.ShellSet(ShellBitAudit.NativeMask))}; "
                         + $"other {string.Join(",", LaplacianDispersionAudit.ShellSet(ShellBitAudit.OtherMask))}");

        Assert.Equal(63, masks.Length);
        Assert.Equal(63, ShellBitAudit.NativeMask);
        Assert.Equal(1, ShellBitAudit.OtherMask);
        // the family is exactly the non-empty subsets, with no duplicates
        Assert.Equal(63, masks.Distinct().Count());
        Assert.All(masks, m => Assert.InRange(m, 1, 63));
    }

    [Fact]
    public void Y_G_119_02_TheEmptyIntersection()
    {
        PrintHeader("G_119 - task 2: claims x observability x mask-sensitivity");
        var sb = Start(
            "the 13 surviving claims are QM_011's table, extended to the coefficient and the fold;",
            "observability is decided by the repository's own inventory, not by the audit's opinion;",
            "mask-sensitivity is a count of distinct values over all 63 masks.");
        sb.Append(ShellBitAudit.OutputClaims());
        Output.WriteLine(sb.ToString());

        var (total, observable, varied, both, invariantObservable) = ShellBitAudit.Census();
        Assert.Equal(13, total);
        Assert.Equal(2, observable);
        Assert.Equal(9, varied);
        Assert.Equal(0, both);                 // THE HEADLINE: no claim is both
        Assert.Equal(2, invariantObservable);  // the clock rate and the redshift are observable-typed and mask-free
        // the observable-typed claims are exactly the two temporal ones
        var obsClaims = ShellBitAudit.Claims().Where(r => r.Observable).Select(r => r.Symbol).OrderBy(s => s).ToArray();
        Assert.Equal(new[] { "ClockRateAT", "RedshiftAT" }, obsClaims);
        Assert.All(ShellBitAudit.Claims().Where(r => r.Observable), r => Assert.False(r.Varies));
    }

    [Fact]
    public void Y_G_119_03_TheDynamicalCounterfactual()
    {
        PrintHeader("G_119 - task 3: the dynamics as used, and as it would be if the mask drove it");
        Output.WriteLine(ShellBitAudit.OutputDynamical());

        var rows = ShellBitAudit.Dynamical();
        Assert.Equal(9, rows.Length);
        Assert.Equal(0, rows[0].MasksThatChangeIt);        // the operator as used
        Assert.Equal(62, rows[1].MasksThatChangeIt);       // the counterfactual
        Assert.Equal(0, rows[2].MasksThatChangeIt);        // the rates
        Assert.Equal(62, rows[6].MasksThatChangeIt);       // the kinetic coefficient
        // the counterfactual disagreement is real, not a rounding artifact
        Assert.True(ShellBitAudit.LargestCounterfactualStep() > 0.1);
        Output.WriteLine($"   largest counterfactual one-tick disagreement {N(ShellBitAudit.LargestCounterfactualStep())}");
        // and the actual operator is the three-point stencil: the one-shell mask reproduces it exactly
        var actual = ShellBitAudit.ActualStep(ShellBitAudit.State);
        var singleton = ShellBitAudit.MaskStep(ShellBitAudit.State, 1);
        Assert.All(actual.Select((v, i) => Math.Abs(v - singleton[i])), d => Assert.True(d <= 1e-12));
    }

    [Fact]
    public void Y_G_119_04_TheAdjacencyIsMaskFree()
    {
        PrintHeader("G_119 - task 4: adjacency variation across the 63 masks");
        // the adjacency is the ring's connection set and the reconstruction never consults a mask
        Assert.Equal(0, ShellBitAudit.Dynamical().Single(r => r.Quantity == "the adjacency").MasksThatChangeIt);
        // G_116's reconstruction is mask-free: it is the inverse DFT of the ONE-SHELL ring spectrum
        double residual = AdjacencyRecoveryAudit.ReconstructionResidual();
        Output.WriteLine($"   adjacency reconstruction residual {N(residual)} (one-shell ring; no mask argument)");
        Assert.True(residual <= 1e-12);
        Assert.Equal(new[] { 1 }, AdjacencyRecoveryAudit.RecoveredConnectionSet().Select(Math.Abs).Distinct().OrderBy(x => x).ToArray());
    }

    [Fact]
    public void Y_G_119_05_TheClassificationLadder()
    {
        PrintHeader("G_119 - task 5: PHYSICAL / EFFECTIVE / COORDINATE / GAUGE");
        var c = ShellBitAudit.Classification();
        Output.WriteLine("   " + c.Reading);

        Assert.False(c.ObservableVaries);      // no observable moves
        Assert.True(c.PredictionVaries);       // a prediction no observable reads does move
        Assert.True(c.BookkeepingVaries);
        Assert.Equal("EFFECTIVE", c.Label);    // the ladder's answer
        // and the ladder is applied to measured inputs, not asserted
        Assert.Equal(0, ShellBitAudit.Census().VariedAndObservable);
    }

    [Fact]
    public void Y_G_119_06_TheQuotients()
    {
        PrintHeader("G_119 - tasks 6 and 7: the quotients of the 63-mask family");
        Output.WriteLine(ShellBitAudit.OutputQuotients());

        var rows = ShellBitAudit.Quotients();
        Assert.Equal(7, rows.Length);
        // three quotients collapse the family to one class: zero bits survive where it matters
        Assert.All(rows.Take(3), r => Assert.Equal(1, r.Classes));
        Assert.All(rows.Take(3), r => Assert.Equal(0.0, r.Bits));
        // the labelled table keeps all 5.977 bits, the multiset 62 classes, (D, fold) is injective
        Assert.Equal(63, rows[6].Classes);
        Assert.Equal(5.977, rows[6].Bits, 3);
        Assert.Equal(62, rows[5].Classes);
        Assert.Equal(63, rows[4].Classes);
        Assert.Equal(14, rows[3].Classes);
        // the surviving-information count the task asks for
        Assert.Equal(0.0, ShellBitAudit.InformationSurvivingTheObservables(), 12);
    }

    [Fact]
    public void Y_G_119_07_TheInformationIsNotARedundancy()
    {
        PrintHeader("G_119 - the mask is distinguishable, which is why the label is EFFECTIVE and not GAUGE-proper");
        // (coefficient, fold) is injective: 63 masks, 63 classes
        Assert.Equal(63, ShellBitAudit.Quotients()[4].Classes);
        // and the labelled mode tables are all distinct
        var keys = ShellBitAudit.Masks().Select(ShellBitAudit.LabelledKey).Distinct().Count();
        Assert.Equal(63, keys);
        // only the multiset merges one pair - the {1}/{5} collision G_118 measured
        var multisets = ShellBitAudit.Masks().Select(ShellBitAudit.MultisetKey).Distinct().Count();
        Assert.Equal(62, multisets);
    }

    [Fact]
    public void Y_G_119_08_NoObservableNamesASpectralObject()
    {
        PrintHeader("G_119 - the structural reason, measured on the inventory");
        var (inventorySize, spectralObservables, offenders) = FingerprintJustificationAudit.NoObservableIsSpectral();
        Output.WriteLine($"   observables in the inventory: {inventorySize}; naming a spectral object: {spectralObservables}");
        Assert.True(inventorySize >= 11);
        Assert.Equal(0, spectralObservables);
        Assert.Empty(offenders);
        // so no observable can be moved by a datum that only the spectrum carries
        Assert.Equal(0, ShellBitAudit.Census().VariedAndObservable);
    }

    [Fact]
    public void Y_G_119_09_TheVerdictIsGaugeInformation()
    {
        PrintHeader("G_119 - the verdict");
        Output.WriteLine(ShellBitAudit.OutputVerdict());

        Assert.Equal("GAUGE INFORMATION", ShellBitAudit.VerdictName());
        Assert.Contains("GAUGE INFORMATION", ShellBitAudit.VerdictText());
        Assert.Contains("NO SHELL-MASK BIT MOVES A SINGLE OBSERVABLE", ShellBitAudit.VerdictText());
        Assert.Contains("EFFECTIVE", ShellBitAudit.VerdictText());
        Assert.Contains("5.977", ShellBitAudit.VerdictText());
        // the numbers behind the verdict are live
        Assert.Equal(0, ShellBitAudit.Census().VariedAndObservable);
        Assert.Equal(1, ShellBitAudit.Quotients()[0].Classes);
        Assert.Equal(62, ShellBitAudit.MasksThatWouldChangeTheStep());
    }
}
