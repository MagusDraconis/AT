using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_121 - ACTUALIZATION CONTENT AUDIT.
///
/// G_120 measured that the tick's EXISTENCE is not derived and that removing the update leaves 15 of 27 structures
/// intact. This audit asks for the MINIMAL MATHEMATICAL CONTENT of Actualization, with no locality assumption, no
/// diffusion assumption and no external time.
///
/// It enumerates every surviving consequence of Actualization, separates its four parts (step existence, update rule,
/// coefficient, iteration count), classifies each consequence as needing no step, any step, a specific step or repeated
/// steps, measures the information needed to distinguish the identity from a diffusion from an arbitrary update, builds
/// the maximal operator family the primitives allow, measures its dimension, and removes all update-specific
/// information.
///
/// Every count is on the 96-cell ring; the cubic substrate is forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_121_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_121_Tests(ITestOutputHelper output) : base(output) { }

    private static string N(double v) => v.ToString("E3", System.Globalization.CultureInfo.InvariantCulture);
    private static string F(double v, int digits) => v.ToString("F" + digits, System.Globalization.CultureInfo.InvariantCulture);

    private static StringBuilder Start(params string[] assumptions)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ASSUMPTIONS");
        foreach (var a in assumptions) sb.AppendLine("  - " + a);
        sb.AppendLine();
        return sb;
    }

    [Fact]
    public void Y_G_121_01_EveryConsequenceOfActualization()
    {
        PrintHeader("G_121 - task 1: the 17 surviving consequences of Actualization");
        var sb = Start(
            "a consequence is counted when it is a surviving claim whose content changes if the update changes;",
            "the four requirement classes are NO STEP / ANY STEP / SPECIFIC STEP / REPEATED STEPS;",
            "the classification is checked against measured operator behaviour, not asserted.");
        sb.Append(ActualizationContentAudit.OutputConsequences());
        Output.WriteLine(sb.ToString());

        var (total, noStep, anyStep, specific, repeated) = ActualizationContentAudit.ConsequenceCensus();
        Assert.Equal(17, total);
        Assert.Equal(2, noStep);        // conservation and positivity
        Assert.Equal(3, anyStep);       // a dynamics, the decay of the excess, the asymptotic count
        Assert.Equal(7, specific);      // rates, times, D, peak width, the bound, one-tick, the counterfactual
        Assert.Equal(5, repeated);      // memory table, lifetime, attractor, information loss, energy decay
    }

    [Fact]
    public void Y_G_121_02_TheFourPartsOfActualization()
    {
        PrintHeader("G_121 - task 2: step existence, update rule, coefficient, iteration count");
        var info = ActualizationContentAudit.Information();
        Output.WriteLine(ActualizationContentAudit.OutputInformation());

        Assert.Equal(6, info.Length);
        // the four parts are separable and only the first is a single bit
        Assert.Contains(info, r => r.Item.Contains("identity versus any update") && r.Count == "1 bit");
        Assert.Contains(info, r => r.Item.Contains("the operator inside the primitive family"));
        Assert.Contains(info, r => r.Item.Contains("the coefficient"));
        Assert.Contains(info, r => r.Item.Contains("the iteration count"));
        // the operator's cost is the number of free off-diagonal weights
        Assert.Equal(4560, ActualizationContentAudit.FreeWeights());
        Assert.Equal(48, ActualizationContentAudit.TranslationInvariantWeights());
    }

    [Fact]
    public void Y_G_121_03_WhatEachRequirementCosts()
    {
        PrintHeader("G_121 - task 3: any step, a specific step, repeated steps");
        // no step at all: conservation and positivity hold for the identity too
        Assert.Equal(2, ActualizationContentAudit.ConsequenceCensus().NoStep);
        // any non-identity step: the asymptotic count is 1 for EVERY admissible member
        var ok = ActualizationContentAudit.Operators().Where(r => r.Admissible == "yes" && r.Neighbours > 0).ToArray();
        Assert.All(ok, r => Assert.Equal(1, r.AtInfinity));
        // a specific step: the characteristic time spreads by a large factor across the family
        var (min, max, ratio) = ActualizationContentAudit.TimeSpread();
        Output.WriteLine($"   characteristic time {F(min, 1)} to {F(max, 1)} ticks (factor {F(ratio, 1)})");
        Assert.True(ratio > 100.0);
        // repeated steps: one tick still resolves 95 of 96 modes; the limit resolves one
        Assert.Equal(95, ActualizationContentAudit.Distinguishable(1, 0.25, 1));
        Assert.Equal(1, ActualizationContentAudit.Distinguishable(1, 0.25, 100000));
        Assert.Equal(96, ActualizationContentAudit.Distinguishable(1, 0.25, 0));
    }

    [Fact]
    public void Y_G_121_04_DistinguishingIdentityFromDiffusionFromArbitrary()
    {
        PrintHeader("G_121 - task 4: the minimum information that separates the three");
        // identity versus any update: one bit, and the identity is INSIDE the primitive family
        var identity = ActualizationContentAudit.Operators()[0];
        Assert.Equal("the identity", identity.Operator);
        Assert.Equal("yes", identity.Admissible);        // the primitives do not even exclude it
        Assert.Equal(96, identity.AtInfinity);
        // diffusion versus arbitrary: locality, at ~491 bits, plus one real coefficient
        Assert.Equal(1, ActualizationContentAudit.Family()[2].Dimension);
        Assert.Equal(4560, ActualizationContentAudit.Family()[0].Dimension);
        // and the coefficient itself remains free: dimension 0 in FORM only
        Assert.Equal(0, ActualizationContentAudit.Family()[3].Dimension);
        Output.WriteLine("   1 bit (identity or not) + 4560 weights, or 1 bit + ~491 bits (locality) + 1 real");
    }

    [Fact]
    public void Y_G_121_05_TheMaximalOperatorFamily()
    {
        PrintHeader("G_121 - tasks 5 and 6: the maximal family and its dimension");
        Output.WriteLine(ActualizationContentAudit.OutputFamily());
        Output.WriteLine(ActualizationContentAudit.OutputOperators());

        var family = ActualizationContentAudit.Family();
        Assert.Equal(4, family.Length);
        Assert.Equal(4560, family[0].Dimension);    // N(N-1)/2 free weights
        Assert.Equal(48, family[1].Dimension);      // translation invariance
        Assert.Equal(1, family[2].Dimension);       // nearest-neighbour locality
        Assert.Equal(0, family[3].Dimension);       // the coefficient's value
        var (dimension, fraction) = ActualizationContentAudit.FamilyDimension();
        Assert.Equal(4560, dimension);
        Assert.Equal(0.0, fraction, 12);            // the primitives fix none of the weights
    }

    [Fact]
    public void Y_G_121_06_TheBoundThatIsNotVacuousHere()
    {
        PrintHeader("G_121 - eps lambda_max <= 2: vacuous on the mask, binding on the operator");
        Assert.Equal(0.5, ActualizationContentAudit.EpsilonMax(1), 12);
        Assert.True(ActualizationContentAudit.Admissible(1, 0.25));
        Assert.False(ActualizationContentAudit.Admissible(1, 0.6));
        // lambda_max grows with the shell count, so the admissible step shrinks
        Assert.Equal(4.0, ActualizationContentAudit.LambdaMax(1), 6);
        Assert.Equal(15.837372, ActualizationContentAudit.LambdaMax(6), 6);
        Assert.True(ActualizationContentAudit.EpsilonMax(6) < ActualizationContentAudit.EpsilonMax(1));
        // the operator census
        var (rows, admissible, inadmissible, asymptoticOne) = ActualizationContentAudit.OperatorCensus();
        Assert.Equal(10, rows);
        Assert.Equal(9, admissible);
        Assert.Equal(1, inadmissible);
        Assert.Equal(8, asymptoticOne);
    }

    [Fact]
    public void Y_G_121_07_RemoveAllUpdateSpecificInformation()
    {
        PrintHeader("G_121 - task 7: the reduction");
        // with all update-specific information removed, only the two primitive-fixed consequences survive
        Assert.Equal(2, ActualizationContentAudit.ConsequenceCensus().NoStep);
        Assert.Equal(2.0 / 17.0, ActualizationContentAudit.ConsequenceDerivableFraction(), 6);
        // and the step's own parameter content is entirely free
        Assert.Equal(0.0, ActualizationContentAudit.FamilyDimension().DerivableFraction, 12);
        // the one structural fact that survives the reduction: the constant mode is conserved
        Assert.Equal(1, ActualizationContentAudit.ConservedModes(1, 0.25));
        Assert.Equal(1, ActualizationContentAudit.ConservedModes(6, 0.1));
    }

    [Fact]
    public void Y_G_121_08_TheSectorIsOneMemberOfTheFamily()
    {
        PrintHeader("G_121 - the sector's own step as one point of the 4560-dimensional family");
        // k = 1, eps = 0.25 reproduces the measured sector: mu_1 = cos^2(pi/96)
        Assert.Equal(Math.Cos(Math.PI / 96.0) * Math.Cos(Math.PI / 96.0),
                     ActualizationContentAudit.SlowestFactor(1, 0.25), 9);
        Assert.Equal(933.6, ActualizationContentAudit.SlowestTime(1, 0.25), 1);
        // the Nyquist mode is annihilated exactly at this step, which is why one tick resolves 95
        Assert.Equal(0.0, ActualizationContentAudit.Factor(1, 0.25, 48), 12);
        Assert.Equal(95, ActualizationContentAudit.Distinguishable(1, 0.25, 1));
        // and a different admissible member gives a different time: the family is not a relabelling
        Assert.NotEqual(ActualizationContentAudit.SlowestTime(1, 0.25),
                        ActualizationContentAudit.SlowestTime(6, 0.1));
    }

    [Fact]
    public void Y_G_121_09_TheVerdictIsActualizationOpen()
    {
        PrintHeader("G_121 - the verdict");
        Output.WriteLine(ActualizationContentAudit.OutputVerdict());

        Assert.Equal("ACTUALIZATION OPEN", ActualizationContentAudit.VerdictName());
        Assert.Contains("ACTUALIZATION OPEN", ActualizationContentAudit.VerdictText());
        Assert.Contains("4560", ActualizationContentAudit.VerdictText());
        Assert.Contains("factor of 184", ActualizationContentAudit.VerdictText());
        // the three counts behind the verdict are live
        Assert.Equal(4560, ActualizationContentAudit.Family()[0].Dimension);
        Assert.Equal(17, ActualizationContentAudit.ConsequenceCensus().Total);
        Assert.Equal(8, ActualizationContentAudit.OperatorCensus().AsymptoticOne);
    }
}
