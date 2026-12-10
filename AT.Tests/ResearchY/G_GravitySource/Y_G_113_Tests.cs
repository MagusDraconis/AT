using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_113 - MICROSCOPIC RULE AUDIT.
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field; G_105-G_111 measured no backreaction, decay,
/// no stability source, no observer, a consistent primitive set, an assumed initial condition and absent information;
/// G_112 classified the law as EFFECTIVE and listed its inputs. This audit asks for the minimal microscopic
/// actualization rule whose coarse-grained limit reproduces the surviving diffusion field.
///
/// The audit splits the inputs into the microscopic rule, the coarse graining and the boundary conditions; states the
/// minimal rule (the three-point symmetric conservative average W(b), one coefficient, one tick, zero hidden state);
/// tests determinism versus stochasticity; counts the hidden information; and removes each ingredient to recompute
/// the diffusion limit. Uniqueness is decided by G_007's theorem and by the refutation of the alternatives.
///
/// No new primitive, field, source term, consciousness or hidden particle is introduced; every count is on the
/// 96-cell ring; the cubic substrate is forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_113_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_113_Tests(ITestOutputHelper output) : base(output) { }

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
    public void Y_G_113_01_TheMicroMacroClassification()
    {
        PrintHeader("G_113 - tasks 1 and 2: the micro/macro classification of every unexplained input");
        var sb = Start(
            "an input belongs to the MICROSCOPIC RULE if the rule's form or parameter needs it;",
            "to the COARSE GRAINING if it is a scale of the limit;",
            "to the BOUNDARY CONDITIONS if it is initial data, a topology or a readout.");
        sb.Append(MicroscopicRuleAudit.OutputInputs());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var counts = MicroscopicRuleAudit.InputCounts();
        Assert.Equal(8, counts.Inputs);
        Assert.Equal(2, counts.Rule);          // eps and the link set
        Assert.Equal(2, counts.Coarse);        // h and N
        Assert.Equal(4, counts.Boundary);      // topology, initial state, clock law, fingerprints
        Assert.All(MicroscopicRuleAudit.Inputs().Where(r => r.Belongs == "MICROSCOPIC RULE"),
            r => Assert.Contains(r.Input, new[] { "the coefficient eps", "the link set" }));
    }

    [Fact]
    public void Y_G_113_02_TheMinimalRule()
    {
        PrintHeader("G_113 - tasks 3 and 6: the minimal rule content");
        var sb = Start(
            "G_007: locality + constant coefficients + symmetry + row-sum conservation leave ONE form;",
            "the one free scalar is b; the range 0 < b <= 1/2 is derived from positivity;",
            "the rule is applied once per tick and is closed on rho.");
        sb.Append(MicroscopicRuleAudit.OutputRule());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = MicroscopicRuleAudit.MinimalRule();
        Assert.Equal(5, rows.Length);
        Assert.Contains(rows, r => r.Ingredient == "the three-point stencil" && r.Required == "REQUIRED");
        Assert.Contains(rows, r => r.Ingredient == "the tick" && r.Required == "REQUIRED");
        Assert.Contains(rows, r => r.Ingredient == "the coefficient b" && r.Required.Contains("FREE"));
        Assert.Contains(rows, r => r.Ingredient == "the hidden state" && r.Required == "NONE");
        Assert.Contains(rows, r => r.Ingredient == "the deterministic map" && r.Required == "SUFFICIENT");

        // the explicit rule agrees with the surviving update at b = 0.25
        var step = MicroscopicRuleAudit.StepW(MicroscopicRuleAudit.State, 0.25);
        var reference = FieldReconstructionAudit.EulerStep(MicroscopicRuleAudit.State, 0.25);
        Assert.All(step.Zip(reference, (x, y) => Math.Abs(x - y)), d => Assert.True(d <= 1e-12));
    }

    [Fact]
    public void Y_G_113_03_DeterministicVersusStochastic()
    {
        PrintHeader("G_113 - tasks 4 and 5: is a stochastic rule required?");
        var rows = MicroscopicRuleAudit.Determinism();
        foreach (var r in rows) Output.WriteLine($"   {r.Kind,-30} {r.Status,-26} {r.Reading}");

        Assert.Equal(3, rows.Length);
        Assert.Equal("SUFFICIENT", rows.Single(r => r.Kind == "deterministic rule").Status);
        Assert.Equal("NOT REQUIRED", rows.Single(r => r.Kind == "stochastic rule").Status);
        Assert.Equal("CONSISTENT BUT NOT SELECTED", rows.Single(r => r.Kind == "stochastic alternative").Status);
    }

    [Fact]
    public void Y_G_113_04_TheHiddenInformationCount()
    {
        PrintHeader("G_113 - task 6: the hidden-information count");
        var sb = Start(
            "hidden state means an auxiliary variable the rule needs beyond rho;",
            "the parameters are not hidden state: they are the rule's content.");
        sb.Append(MicroscopicRuleAudit.OutputHidden());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var counts = MicroscopicRuleAudit.HiddenCounts();
        Assert.Equal(0, counts.HiddenState);
        Assert.Equal(1, counts.FreeCoefficients);
        Assert.Equal(2, counts.Scales);
        Assert.Equal(1, counts.Substrate);
        Assert.Contains("no hidden variable is required", counts.Reading);
    }

    [Fact]
    public void Y_G_113_05_TheDiffusionCoefficientAndTheLimit()
    {
        PrintHeader("G_113 - task 3: the minimum information in the continuum limit");
        Assert.Equal(0.2, MicroscopicRuleAudit.Diffusion(0.20), 12);
        Assert.Equal(0.2, MicroscopicRuleAudit.Diffusion(0.05, 2.0), 12);
        Assert.Equal(0.5, MicroscopicRuleAudit.Diffusion(0.5), 12);
        Assert.Equal(0.0, MicroscopicRuleAudit.Diffusion(0.0), 12);

        // the same D from different parameter triples is a degeneracy, not a different form
        var d = MicroscopicRuleAudit.ParameterDegeneracy();
        Assert.True(d.SameD);
        Assert.Equal(d.D1, d.D2, 12);
        Assert.Contains("not different rule forms", d.Reading);
    }

    [Fact]
    public void Y_G_113_06_TheReductionTest()
    {
        PrintHeader("G_113 - task 7: remove each ingredient and recompute the diffusion limit");
        var rows = MicroscopicRuleAudit.Reduction();
        foreach (var r in rows) Output.WriteLine($"   {r.Removed,-46} D = {N(r.DiffusionCoefficient)}");

        Assert.Equal(9, rows.Length);
        Assert.Equal(0.0, rows.Single(r => r.Removed.StartsWith("b = 0 (", StringComparison.Ordinal)).DiffusionCoefficient, 12);
        Assert.Equal(0.5, rows.Single(r => r.Removed.StartsWith("b = 1/2", StringComparison.Ordinal)).DiffusionCoefficient, 12);
        Assert.Equal(0.2, rows.Single(r => r.Removed.StartsWith("b = 0.2", StringComparison.Ordinal)).DiffusionCoefficient, 12);
        Assert.Equal(0.0, rows.Single(r => r.Removed.StartsWith("tau", StringComparison.Ordinal)).DiffusionCoefficient, 12);
        Assert.Equal(0.0, rows.Single(r => r.Removed.StartsWith("remove the link set", StringComparison.Ordinal)).DiffusionCoefficient, 12);
        // the readout inputs do not change the limit
        Assert.Equal(0.2, rows.Single(r => r.Removed.StartsWith("remove the clock law", StringComparison.Ordinal)).DiffusionCoefficient, 12);
        Assert.Equal(0.2, rows.Single(r => r.Removed.StartsWith("remove the fingerprints", StringComparison.Ordinal)).DiffusionCoefficient, 12);
    }

    [Fact]
    public void Y_G_113_07_TheUniquenessOfTheForm()
    {
        PrintHeader("G_113 - tasks 4 and 7: is the minimal microscopic form unique?");
        var u = MicroscopicRuleAudit.Uniqueness();
        Output.WriteLine("   " + MicroscopicRuleAudit.OutputUniqueness());

        Assert.Equal(1, u.AdmissibleForms);
        Assert.Equal(1, u.SameFamily);
        Assert.Equal(3, u.RefutedAlternatives);
        Assert.Equal(0, u.InequivalentForms);      // THE HEADLINE
        Assert.Contains("FORM is unique", u.Reading);
    }

    [Fact]
    public void Y_G_113_08_TheRuleIsClosedOnTheState()
    {
        PrintHeader("G_113 - the rule uses no hidden state");
        var rho = MicroscopicRuleAudit.State;
        // one step of W(b) is a function of rho only; no history, no auxiliary array
        var a = MicroscopicRuleAudit.StepW(rho, 0.25);
        var b = MicroscopicRuleAudit.StepW(rho, 0.25);
        Assert.All(a.Zip(b, (x, y) => Math.Abs(x - y)), d => Assert.True(d <= 1e-15));
        Assert.Equal(96, a.Length);
        // positivity is preserved at b = 1/2 on the alternating state
        var alternating = Enumerable.Range(0, 96).Select(i => 1.0 + (i % 2 == 0 ? 1.0 : -1.0)).ToArray();
        var after = MicroscopicRuleAudit.StepW(alternating, 0.5);
        Assert.All(after, v => Assert.True(v >= -1e-12));
    }

    [Fact]
    public void Y_G_113_09_TheVerdictIsUniqueMicrodynamics()
    {
        PrintHeader("G_113 - the verdict");
        var sb = new StringBuilder();
        sb.AppendLine("   " + MicroscopicRuleAudit.VerdictText());
        sb.AppendLine();
        sb.AppendLine("   " + MicroscopicRuleAudit.WhereItStands());
        Output.WriteLine(sb.ToString());

        Assert.Equal("UNIQUE MICRODYNAMICS", MicroscopicRuleAudit.VerdictName());
        Assert.Contains("THE FORM IS UNIQUE", MicroscopicRuleAudit.VerdictText());
        Assert.Contains("UNIQUE MICRODYNAMICS", MicroscopicRuleAudit.VerdictText());
        Assert.Contains("b = 0.25", MicroscopicRuleAudit.WhereItStands());
        // the three counts behind the verdict
        Assert.Equal(0, MicroscopicRuleAudit.Uniqueness().InequivalentForms);
        Assert.Equal(0, MicroscopicRuleAudit.HiddenCounts().HiddenState);
        Assert.Equal(2, MicroscopicRuleAudit.InputCounts().Rule);
    }
}
