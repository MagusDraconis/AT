using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_105 - BACKREACTION AUDIT.
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field, with the gravity and clock quantities as
/// readings of rho. The hypothesis is the one that would overturn that: CAN THE GRAVITY/CLOCK STRUCTURE ACT BACK ON
/// THE EVOLUTION AND OPPOSE DIFFUSION - anti-diffusion, confinement, a sharpening peak, a bounded width?
///
/// The audit enumerates the six quantities, measures whether each enters the evolution directly, indirectly or not
/// at all, holds rho fixed and varies each through its own free convention, computes the feedback path
/// rho -> Q -> evolution, and tests the dynamical consequences a backreaction would have. No new field, primitive,
/// source, memory channel, vector sector or transport rule is introduced; every count is on the 96-cell ring and
/// the cubic substrate is forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_105_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_105_Tests(ITestOutputHelper output) : base(output) { }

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
    public void Y_G_105_01_TheSixSurvivingQuantities()
    {
        PrintHeader("G_105 - task 1: every gravity/clock quantity derived from rho");
        var sb = Start(
            "the six quantities are the ones G_075-G_104 already measured: A, K, g00, the clock rate, the orientation field",
            "and the PHYSICAL acceleration -grad A (G_104 corrected the object G_103 called the acceleration);",
            "rank and kernel are the Jacobian measurements at G_101's rule 1e-8;",
            "being a function of the state means being determined by rho, not being an independent coordinate;",
            "no spectral quantity is quoted and the cubic substrate is forbidden and not named here.");
        sb.Append(BackreactionAudit.OutputQuantities());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = BackreactionAudit.Quantities();
        Assert.Equal(6, rows.Length);

        // the four pointwise maps are full-rank reparametrisations of rho
        for (int i = 0; i < 4; i++)
        {
            Assert.Equal(96, rows[i].Rank);
            Assert.Equal(0, rows[i].Kernel);
            Assert.Equal("pointwise map", rows[i].Kind);
        }
        // the two gradients: the forward orientation loses the constant, the centred acceleration also loses the
        // Nyquist mode on an even ring (a discretisation detail, not a dynamical channel)
        Assert.Equal(95, rows[4].Rank);
        Assert.Equal(1, rows[4].Kernel);
        Assert.Equal("first derivative", rows[4].Kind);
        Assert.Equal(94, rows[5].Rank);
        Assert.Equal(2, rows[5].Kernel);
        Assert.Equal("first derivative", rows[5].Kind);
        // every one is a reading and none is a channel
        Assert.All(rows, r => Assert.Equal(BackreactionClass.Observational, r.Class));
        Assert.All(rows, r => Assert.False(r.EntersDirectly));
        Assert.All(rows, r => Assert.False(r.EntersIndirectly));
    }

    [Fact]
    public void Y_G_105_02_VaryEachQuantityAtFixedRho()
    {
        PrintHeader("G_105 - task 3: hold rho fixed, vary Q, measure the evolution");
        var sb = Start(
            "each Q is varied through the map's OWN free convention: the exponent d, the kernel parameter lambda,",
            "the metric/clock scale, the orientation's stencil and the acceleration's sign;",
            "the variation is a change of an existing input (G_085/G_101), not a new primitive;",
            "the evolution is recomputed from rho alone, so a nonzero dU would be a measured coupling;",
            "equality rule: 1e-12.");
        sb.Append(BackreactionAudit.OutputFixedRho());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = BackreactionAudit.FixedRhoVariations();
        Assert.Equal(6, rows.Length);
        // every variation is REAL: the quantity actually changes
        Assert.All(rows, r => Assert.True(r.QuantityChange > 1e-6, $"{r.Quantity} did not change"));
        // ...and the evolution does not notice: the gain is exactly zero
        Assert.All(rows, r => Assert.True(r.EvolutionChange <= 1e-12));
        // the two gain columns of the quantity table are the same measurement
        Assert.All(BackreactionAudit.Quantities(), q =>
        {
            Assert.Equal(0.0, q.FixedRhoGain, 12);
            Assert.Equal(0.0, q.EvolutionGain, 12);
        });
    }

    [Fact]
    public void Y_G_105_03_TheFeedbackPaths()
    {
        PrintHeader("G_105 - task 4: the path rho -> Q -> evolution for every surviving Q");
        var sb = Start(
            "the first arrow is live for every Q, because each Q is determined by rho;",
            "the second arrow is the question: does the evolution take Q?",
            "the density flux is the one functional that enters, and it is the field's own kinetic current;",
            "a path is broken when either arrow is dead, and its gain is the measured second-arrow gain.");
        sb.Append(BackreactionAudit.OutputPaths());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = BackreactionAudit.FeedbackPaths();
        Assert.Equal(8, rows.Length);                    // six quantities, the state, the density flux
        var qPaths = rows.Where(r => r.Path.StartsWith("rho ->", StringComparison.Ordinal) &&
                                     !r.Path.Contains("evolution ->", StringComparison.Ordinal) &&
                                     r.Path != "rho -> evolution" &&
                                     !r.Path.Contains("density flux", StringComparison.Ordinal)).ToArray();
        Assert.Equal(6, qPaths.Length);
        Assert.All(qPaths, r => Assert.True(r.FirstArrow));
        Assert.All(qPaths, r => Assert.False(r.SecondArrow));   // THE BROKEN ARROW
        Assert.All(qPaths, r => Assert.Equal(0.0, r.Gain, 12));
        Assert.Contains(rows, r => r.Path == "rho -> evolution" && r.FirstArrow && r.SecondArrow);
        Assert.Contains(rows, r => r.Path.Contains("density flux", StringComparison.Ordinal) && r.SecondArrow);
    }

    [Fact]
    public void Y_G_105_04_TheCouplingClassification()
    {
        PrintHeader("G_105 - tasks 2 and 4: direct, indirect or observational");
        var c = BackreactionAudit.CouplingCounts();
        Output.WriteLine($"   quantities {c.Quantities}, direct {c.Direct}, indirect {c.Indirect}, " +
                         $"observational {c.Observational}, live kinetic channels {c.LiveKineticChannels}");
        Output.WriteLine("   " + c.Reading);

        Assert.Equal(6, c.Quantities);
        Assert.Equal(0, c.Direct);        // THE HEADLINE: no Q is an argument of the law
        Assert.Equal(0, c.Indirect);      // ...and no Q reaches it through rho
        Assert.Equal(6, c.Observational);
        Assert.Equal(1, c.LiveKineticChannels);
        Assert.Contains("NO GRAVITY/CLOCK QUANTITY REACHES THE EVOLUTION", c.Reading);
    }

    [Fact]
    public void Y_G_105_05_TheAntiDiffusionMeasure()
    {
        PrintHeader("G_105 - task 5: anti-diffusion, confinement, sharpening and bounded width");
        var sb = Start(
            "anti-diffusion means a positive real symbol of the update; the measured law's symbol is non-positive;",
            "the peak is 1 + 0.5 exp(-((i-48)/3)^2) and its width is the second moment of rho - min(rho);",
            "the diffusive prediction is width^2 = 2 eps t with eps = 0.25;",
            "confinement means a non-positive width slope, sharpening a rising height, boundedness a falling width;",
            "every Q variant leaves the same operator, so its slope change is a second measurement of zero.");
        sb.Append(BackreactionAudit.OutputPeaks());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var a = BackreactionAudit.AntiDiffusion();
        Assert.True(a.MaxSymbol <= 0.0);
        Assert.Equal(0.0, a.AntiDiffusion, 12);
        Assert.True(a.WidthSlope > 0.0);                 // the peak SPREADS
        Assert.InRange(a.WidthSlope, 0.3, 0.7);          // at the diffusive rate 2 eps = 0.5
        Assert.False(a.Confines);
        Assert.False(a.Sharpens);
        Assert.False(a.BoundedWidth);
        Assert.Equal(0.0, a.VariantSlopeChange, 12);
        Assert.Contains("REFUTED", a.Reading);
    }

    [Fact]
    public void Y_G_105_06_ThePeakWidthEvolution()
    {
        PrintHeader("G_105 - task 5: the peak's width, height and total over time");
        var rows = BackreactionAudit.PeakEvolution();
        foreach (var r in rows) Output.WriteLine("   " + r.Reading);

        Assert.Equal(4, rows.Length);
        for (int i = 1; i < rows.Length; i++)
        {
            Assert.True(rows[i].WidthSquared > rows[i - 1].WidthSquared, "the width must grow");
            Assert.True(rows[i].Height < rows[i - 1].Height, "the height must fall");
        }
        Assert.All(rows, r => Assert.Equal(rows[0].Total, r.Total, 9));     // the count is conserved
        Assert.True(rows[^1].Minimum > rows[0].Minimum);                    // diffusion raises the floor
        Assert.True(rows[^1].WidthSquared > 2.0 * rows[0].WidthSquared);    // no bounded width
    }

    [Fact]
    public void Y_G_105_07_TheStationaryProfiles()
    {
        PrintHeader("G_105 - task 6: non-constant stationary profiles");
        var sb = Start(
            "stationarity is U(rho) = 0, i.e. L rho = 0;",
            "the kernel is measured from the update's real symbol at 1e-12;",
            "a localized peak is tested directly: its update must vanish if it is stationary;",
            "no Q may change the operator, so the count is the same under every Q variant.");
        sb.Append(BackreactionAudit.OutputStationary());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var s = BackreactionAudit.StationaryProfiles();
        Assert.Equal(1, s.KernelDimension);              // the constants
        Assert.Equal(0, s.NonConstantSolutions);         // THE RESULT
        Assert.InRange(s.SmallestNonZeroSymbol, 4.2e-3, 4.4e-3);
        Assert.True(s.PeakUpdate > 1e-6);                // a localized peak is NOT stationary
        Assert.Contains("NO non-constant stationary profiles", s.Reading);
    }

    [Fact]
    public void Y_G_105_08_TheReductionTest()
    {
        PrintHeader("G_105 - task 7: remove each quantity and measure the consequences");
        var sb = Start(
            "removing a Q means not applying the map; the law is a function of rho alone, so the change is expected to be 0;",
            "the detector control injects the quantity at gain 0.1, so a zero is only reported if the instrument could see",
            "a coupling of that size;",
            "the link set and the step are CONTROLS: the law does take them, so their removal must move the measurements.");
        sb.Append(BackreactionAudit.OutputReduction());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = BackreactionAudit.Reduction();
        Assert.Equal(8, rows.Length);
        var qRows = rows.Take(6).ToArray();
        Assert.Equal(BackreactionAudit.Quantities().Select(q => q.Quantity), qRows.Select(r => r.Removed));
        // THE ZERO: no gravity/clock quantity changes evolution, energy decay, spreading or conservation
        Assert.All(qRows, r => Assert.Equal(0.0, r.EvolutionChange, 12));
        Assert.All(qRows, r => Assert.Equal(0.0, r.EnergyDecayChange, 12));
        Assert.All(qRows, r => Assert.Equal(0.0, r.SpreadingChange, 12));
        Assert.All(qRows, r => Assert.Equal(0.0, r.ConservationChange, 12));
        // ...and the detector could have seen a nonzero
        Assert.All(qRows, r => Assert.True(r.DetectorSensitivity > 1e-6));

        // the controls prove the instrument is not blind
        var controls = rows.Skip(6).ToArray();
        Assert.All(controls, r => Assert.True(r.EvolutionChange > 1e-6));
        Assert.All(controls, r => Assert.True(r.EnergyDecayChange > 1e-6));
        Assert.All(controls, r => Assert.True(r.SpreadingChange > 1e-6));
        Assert.All(controls, r => Assert.True(double.IsNaN(r.DetectorSensitivity)));
    }

    [Fact]
    public void Y_G_105_09_TheVerdictIsNoBackreaction()
    {
        PrintHeader("G_105 - the verdict and its cross-checks");
        var sb = new StringBuilder();
        sb.AppendLine("   " + BackreactionAudit.VerdictText());
        sb.AppendLine();
        sb.AppendLine("   " + BackreactionAudit.WhereItStands());
        Output.WriteLine(sb.ToString());

        Assert.Equal("NO BACKREACTION", BackreactionAudit.VerdictName());
        var text = BackreactionAudit.VerdictText();
        Assert.Contains("REFUTED", text);
        Assert.Contains("NO BACKREACTION", text);

        // the zero is exact and every channel agrees
        Assert.Equal(0, BackreactionAudit.CouplingCounts().Direct);
        Assert.Equal(0, BackreactionAudit.CouplingCounts().Indirect);
        Assert.All(BackreactionAudit.FixedRhoVariations(), r => Assert.Equal(0.0, r.EvolutionChange, 12));
        // and the hypothesis's dynamical signatures are absent
        var a = BackreactionAudit.AntiDiffusion();
        Assert.False(a.Confines || a.Sharpens || a.BoundedWidth);
        Assert.Equal(0, BackreactionAudit.StationaryProfiles().NonConstantSolutions);
    }
}
