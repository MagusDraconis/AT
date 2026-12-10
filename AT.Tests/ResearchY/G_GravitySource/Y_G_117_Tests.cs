using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_117 - FINGERPRINT DERIVATION AUDIT.
///
/// G_112 classified the spectral fingerprints as BOUNDARY; G_116 showed the full spectrum determines the adjacency.
/// This audit asks whether the fingerprints themselves follow from the surviving primitives - Difference,
/// Actualization, Spectrum - with no adjacency input, no locality assumption and no graph input.
///
/// It enumerates the fourteen surviving fingerprints, classifies each DERIVED / EMERGENT / ASSUMED / BOUNDARY,
/// measures the information they carry, removes each one and measures adjacency, locality and rule recovery, counts
/// the family the primitives admit, and derives the maximum fingerprint content from the primitives alone.
///
/// No new primitive, field, adjacency input or locality assumption is introduced; every count is on the 96-cell
/// ring; the cubic substrate is forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_117_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_117_Tests(ITestOutputHelper output) : base(output) { }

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
    public void Y_G_117_01_EverySurvivingFingerprintAndItsClass()
    {
        PrintHeader("G_117 - task 3: the fourteen fingerprints and their classification");
        var sb = Start(
            "the fingerprint is the shell mask and everything the mask determines;",
            "the six shells are the fixed vocabulary the mask selects from;",
            "classes: DERIVED from the primitives / EMERGENT from the mask / ASSUMED convention / BOUNDARY input.");
        sb.Append(FingerprintDerivationAudit.OutputFingerprints());
        Output.WriteLine(sb.ToString());

        var rows = FingerprintDerivationAudit.Fingerprints();
        Assert.Equal(14, rows.Length);
        var counts = FingerprintDerivationAudit.ClassCounts();
        Assert.Equal(5, counts.Derived);
        Assert.Equal(5, counts.Emergent);
        Assert.Equal(3, counts.Boundary);
        Assert.Equal(1, counts.Assumed);
        Assert.Equal(14, counts.Total);

        // the only fingerprint carrying a law rather than a number is the zero mode
        Assert.Equal("DERIVED", rows.Single(r => r.Fingerprint == "the zero mode").Class);
        Assert.Equal("BOUNDARY", rows.Single(r => r.Fingerprint == "the shell set").Class);
        Assert.Equal("ASSUMED", rows.Single(r => r.Fingerprint == "the level tolerance 1e-9").Class);
    }

    [Fact]
    public void Y_G_117_02_TheInformationTheFingerprintCarries()
    {
        PrintHeader("G_117 - task 2: bits, the free real levels and the derivable fraction");
        var info = FingerprintDerivationAudit.Information();
        Output.WriteLine(FingerprintDerivationAudit.OutputInformation());
        Output.WriteLine("   " + info.Reading);

        Assert.Equal(63, FingerprintDerivationAudit.Masks().Length);
        Assert.Equal(5.977, info.MaskBits, 3);                 // log2 63
        Assert.Equal(9, (int)Math.Round(Math.Pow(2.0, info.AfterLevelCountBits)));
        Assert.Equal(3.170, info.AfterLevelCountBits, 3);      // log2 9
        Assert.Equal(49, info.FreeRealLevels);                 // the reflection pairing leaves k = 0..48
        Assert.Equal(5.0 / 14.0, info.DerivableFraction, 6);
        // the derived rows carry no bits: the primitives supply the form and none of the value
        Assert.All(FingerprintDerivationAudit.Fingerprints().Where(r => r.Class == "DERIVED"), r => Assert.Equal(0.0, r.Bits));
    }

    [Fact]
    public void Y_G_117_03_ThePrimitivesCutTheFamilyByNothing()
    {
        PrintHeader("G_117 - task 5: primitive constraints against the 63-mask family");
        Output.WriteLine(FingerprintDerivationAudit.OutputFamily());

        var rows = FingerprintDerivationAudit.Family();
        Assert.Equal(4, rows.Length);
        Assert.Equal(63, rows[0].Admissible);     // the primitives admit every non-empty shell set
        Assert.Equal(5.977, rows[0].Bits, 3);
        Assert.Equal(9, rows[1].Admissible);      // the level count 45 is not injective
        Assert.Equal(1, rows[2].Admissible);      // the trace fixes the shell count
        Assert.Equal(1, rows[3].Admissible);      // the full spectrum fixes the same mask
        // the reduction from the primitives is ZERO - that is the measurement
        Assert.Equal(0, 63 - rows[0].Admissible);
    }

    [Fact]
    public void Y_G_117_04_DeriveTheMaximumContentFromThePrimitives()
    {
        PrintHeader("G_117 - task 7: what the primitives do force");
        // the primitive constraints, measured on every mask rather than asserted
        int zeroMode = FingerprintDerivationAudit.Masks().Count(m =>
            Math.Abs(FingerprintDerivationAudit.Spectrum(m)[0]) < 1e-9);
        int positive = FingerprintDerivationAudit.Masks().Count(m =>
            FingerprintDerivationAudit.Spectrum(m).All(v => v >= -1e-12));
        int paired = FingerprintDerivationAudit.Masks().Count(m =>
            Enumerable.Range(1, 95).All(k => Math.Abs(FingerprintDerivationAudit.Spectrum(m)[k]
                                                - FingerprintDerivationAudit.Spectrum(m)[96 - k]) < 1e-9));
        int traceIdentity = FingerprintDerivationAudit.Masks().Count(m =>
            Math.Abs(FingerprintDerivationAudit.TraceOf(m)
                     - 2.0 * LaplacianDispersionAudit.ShellSet(m).Length * 96.0) < 1e-6);
        Output.WriteLine($"   zero mode holds for {zeroMode}/63 masks");
        Output.WriteLine($"   positivity holds for {positive}/63 masks");
        Output.WriteLine($"   reflection pairing holds for {paired}/63 masks");
        Output.WriteLine($"   trace identity holds for {traceIdentity}/63 masks");

        // every primitive-derived property is UNIVERSAL: none of them discriminates
        Assert.Equal(63, zeroMode);
        Assert.Equal(63, positive);
        Assert.Equal(63, paired);
        Assert.Equal(63, traceIdentity);
    }

    [Fact]
    public void Y_G_117_05_RemoveEachFingerprint()
    {
        PrintHeader("G_117 - task 4: adjacency, locality and rule recovery under removal");
        Output.WriteLine(FingerprintDerivationAudit.OutputRemoval());

        var rows = FingerprintDerivationAudit.Removal();
        Assert.Equal(7, rows.Length);
        // the multiplicities and the values are each necessary; the mask, the trace, the fold and the rule are not
        Assert.Equal("NOT RECOVERED", rows[0].Adjacency);
        Assert.Equal("NOT RECOVERED", rows[1].Adjacency);
        Assert.Equal("RECOVERED", rows[2].Adjacency);        // remove the mask: the spectrum still reconstructs
        Assert.Equal("RECOVERED", rows[3].Adjacency);
        Assert.Equal("RECOVERED", rows[4].Adjacency);
        Assert.Equal("RECOVERED", rows[5].Adjacency);
        // and the ONLY removal that breaks the rule is conservation
        Assert.Equal("FAILS", rows[6].Rule);
        Assert.All(rows.Take(6), r => Assert.Equal("UNAFFECTED", r.Rule));
    }

    [Fact]
    public void Y_G_117_06_AdjacencyLoadSitsInTheFullSpectrum()
    {
        PrintHeader("G_117 - the three residuals the removal test is judged against");
        var (full, levels, multiplicities) = FingerprintDerivationAudit.AdjacencyResiduals();
        Output.WriteLine($"   full spectrum        {N(full)}");
        Output.WriteLine($"   eigenvalues only     {N(levels)}");
        Output.WriteLine($"   multiplicities only  {N(multiplicities)}");

        Assert.True(full <= 1e-12);
        Assert.True(levels > 1e-3 && levels < 0.5);
        Assert.Equal(1.0, multiplicities);
        Assert.Equal(1.0, FingerprintDerivationAudit.RecoveryFraction(full));
        Assert.Equal(0.0, FingerprintDerivationAudit.RecoveryFraction(levels));
        Assert.Equal(0.0, FingerprintDerivationAudit.RecoveryFraction(multiplicities));
    }

    [Fact]
    public void Y_G_117_07_TheEqualityRuleIsARuleNotANumber()
    {
        PrintHeader("G_117 - the level tolerance and A0 = 45");
        foreach (var (tolerance, levels) in FingerprintDerivationAudit.ToleranceSweep())
            Output.WriteLine($"   tolerance {tolerance:E0}  levels {levels}");

        // the count is invariant over ten decades on this 1-D spectrum - a property of the spectrum, not of counts
        Assert.Equal(0, FingerprintDerivationAudit.LargestToleranceMovement());
        Assert.All(FingerprintDerivationAudit.ToleranceSweep(), s => Assert.Equal(45, s.Levels));
        // and the count the record quotes is the count this rule produces
        Assert.Equal(RhoObservableAudit.DistinctLevels(),
                     FingerprintDerivationAudit.LevelCount(FingerprintDerivationAudit.NativeMask));
    }

    [Fact]
    public void Y_G_117_08_ADerivedPropertyIsNotADerivedFingerprint()
    {
        PrintHeader("G_117 - the distinction the verdict rests on");
        // the k^2 law holds on every mask (QM_005) while the coefficient does not: DERIVED FORM, BOUNDARY VALUE
        double dNative = LaplacianDispersionAudit.Coefficient(FingerprintDerivationAudit.NativeMask);
        double dSingleton = LaplacianDispersionAudit.Coefficient(1);
        Output.WriteLine($"   D(native) = {F(dNative, 1)}   D({{1}}) = {F(dSingleton, 1)}");
        Assert.Equal(91.0, dNative, 9);
        Assert.Equal(1.0, dSingleton, 9);
        Assert.True(LaplacianDispersionAudit.ThePowerLawIsRepresentationIndependent());
        // the power law is universal, the coefficient is the mask - so a derived FORM never implies a derived VALUE
        Assert.NotEqual(dNative, dSingleton);
    }

    [Fact]
    public void Y_G_117_09_TheVerdictIsFingerprintsBoundary()
    {
        PrintHeader("G_117 - the verdict");
        Output.WriteLine(FingerprintDerivationAudit.OutputVerdict());

        Assert.Equal("FINGERPRINTS BOUNDARY", FingerprintDerivationAudit.VerdictName());
        Assert.Contains("FINGERPRINTS BOUNDARY", FingerprintDerivationAudit.VerdictText());
        Assert.Contains("DERIVE THE FORM", FingerprintDerivationAudit.VerdictText());
        Assert.Contains("5.977", FingerprintDerivationAudit.VerdictText());
        // the three counts behind the verdict
        Assert.Equal(5, FingerprintDerivationAudit.ClassCounts().Derived);
        Assert.Equal(63, FingerprintDerivationAudit.Family()[0].Admissible);
        Assert.Equal(1, FingerprintDerivationAudit.Family()[2].Admissible);
    }
}
