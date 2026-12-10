using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_112 - DIFFUSION STATUS AUDIT.
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field; G_105 measured no backreaction; G_106 measured
/// that every non-constant mode decays; G_107 found no stability source; G_108 found the observer impossible; G_109
/// found the primitive set consistent; G_110 found the departure to be an initial condition; G_111 found information
/// absent. The surviving G readouts are explained by d_t rho = D d_x^2 rho. Is that law FUNDAMENTAL, or EFFECTIVE?
///
/// The audit enumerates the inputs the diffusion field does not explain, classifies them, tests whether the six named
/// inputs (eps, h, N = 96, the initial state, the clock law and the spectral fingerprints) can be derived from
/// diffusion alone, counts inputs against outputs, and runs the explanatory-coverage and reverse tests.
///
/// No new primitive, field, source term, consciousness or hidden particle is introduced; every count is on the 96-cell
/// ring; the cubic substrate is forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_112_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_112_Tests(ITestOutputHelper output) : base(output) { }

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
    public void Y_G_112_01_EveryUnexplainedInput()
    {
        PrintHeader("G_112 - tasks 1 and 2: every surviving quantity the diffusion field does not explain");
        var sb = Start(
            "an input is a structure the diffusion equation takes and does not supply;",
            "the classification is DERIVED / EMERGENT / ASSUMED / BOUNDARY / ABSENT from the surviving documents;",
            "the equation and the readouts are DERIVED once the inputs are supplied.");
        sb.Append(DiffusionStatusAudit.OutputInputs());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = DiffusionStatusAudit.Inputs();
        var counts = DiffusionStatusAudit.InputCounts();
        Assert.Equal(11, rows.Length);
        Assert.Equal(11, counts.Inputs);
        Assert.Equal(0, counts.DerivationsFromDiffusion);   // THE HEADLINE
        Assert.Equal(8, counts.Boundary);
        Assert.Equal(1, counts.Assumed);
        Assert.Equal(2, counts.Absent);
        Assert.All(rows, r => Assert.Equal("NO", r.Derivable));
    }

    [Fact]
    public void Y_G_112_02_TheSixNamedInputsAreNotDerivable()
    {
        PrintHeader("G_112 - task 3: can eps, h, N = 96, the initial state, the clock law and the fingerprints be derived?");
        var rows = DiffusionStatusAudit.Derivability();
        foreach (var r in rows) Output.WriteLine($"   {r.Input,-26} {r.Derivable}  {r.Measurement}");

        Assert.Equal(6, rows.Length);
        Assert.All(rows, r => Assert.Equal("NO", r.Derivable));
        Assert.Contains(rows, r => r.Input == "eps");
        Assert.Contains(rows, r => r.Input == "h");
        Assert.Contains(rows, r => r.Input == "N = 96");
        Assert.Contains(rows, r => r.Input == "the initial state");
        Assert.Contains(rows, r => r.Input == "the clock law");
        Assert.Contains(rows, r => r.Input == "the spectral fingerprints");
        // the two eps values give different valid decay factors
        double a = 1.0 + 0.20 * -(2.0 - 2.0 * Math.Cos(2.0 * Math.PI / 96));
        double b = 1.0 + 0.25 * -(2.0 - 2.0 * Math.Cos(2.0 * Math.PI / 96));
        Assert.True(Math.Abs(a - b) > 1e-4);
        Assert.True(a < 1.0 && b < 1.0);
    }

    [Fact]
    public void Y_G_112_03_InputsAgainstOutputs()
    {
        PrintHeader("G_112 - task 4: surviving inputs against surviving outputs");
        var io = DiffusionStatusAudit.InputOutput();
        Output.WriteLine("   " + io.Reading);

        Assert.Equal(11, io.Inputs);
        Assert.Equal(6, io.Outputs);
        Assert.InRange(io.Ratio, 1.8, 1.9);
    }

    [Fact]
    public void Y_G_112_04_EveryInputIsDynamicallyUnexplained()
    {
        PrintHeader("G_112 - task 5: is any surviving input dynamically unexplained?");
        var u = DiffusionStatusAudit.UnexplainedInputs();
        Output.WriteLine("   " + u.Reading);

        Assert.Equal(11, u.Unexplained);        // all of them
        Assert.Equal(3, u.Dynamic);             // tick, step, link set
        Assert.Contains("tick", u.Reading);
        Assert.Contains("step", u.Reading);
        Assert.Contains("link set", u.Reading);
    }

    [Fact]
    public void Y_G_112_05_TheExplanatoryCoverage()
    {
        PrintHeader("G_112 - task 6: assume diffusion is fundamental and recompute the coverage");
        var sb = Start(
            "the coverage counts the structures the law explains by itself;",
            "the unexplained rows are exactly the inputs the law takes;",
            "coverage is explained / total.");
        sb.Append(DiffusionStatusAudit.OutputCoverage());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var counts = DiffusionStatusAudit.CoverageCounts();
        Assert.Equal(6, counts.Explained);
        Assert.Equal(6, counts.Unexplained);
        Assert.Equal(0.5, counts.Coverage, 6);
        Assert.All(DiffusionStatusAudit.Coverage().Where(r => r.Status == "UNEXPLAINED"),
            r => Assert.DoesNotContain("the evolution law", r.Structure));
    }

    [Fact]
    public void Y_G_112_06_TheReverseTest()
    {
        PrintHeader("G_112 - task 7: treat diffusion as effective and measure the minimum missing structure");
        var sb = Start(
            "the reverse test asks what a microscopic derivation of the law would need;",
            "four items are required for the law itself and nine for the full readout sector;",
            "the microscopic dynamics is the actualization tick, which the theory does not derive.");
        sb.Append(DiffusionStatusAudit.OutputReverse());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var counts = DiffusionStatusAudit.ReverseCounts();
        Assert.Equal(4, counts.ForTheLaw);
        Assert.Equal(9, counts.ForTheSector);
        Assert.Contains("actualization tick", counts.Reading);
    }

    [Fact]
    public void Y_G_112_07_TheLawIsEffectiveNotFundamental()
    {
        PrintHeader("G_112 - the fundamental-versus-effective decision");
        Assert.Equal("EFFECTIVE", DiffusionStatusAudit.VerdictName());
        Assert.NotEqual("FUNDAMENTAL", DiffusionStatusAudit.VerdictName());
        Assert.NotEqual("UNDECIDABLE", DiffusionStatusAudit.VerdictName());
        Assert.Contains("EFFECTIVE", DiffusionStatusAudit.VerdictText());
        Assert.Contains("supplies none of them", DiffusionStatusAudit.VerdictText());
        // the failure criterion is met: more than one input is not supplied by the field
        Assert.True(DiffusionStatusAudit.InputCounts().DerivationsFromDiffusion == 0);
        Assert.True(DiffusionStatusAudit.CoverageCounts().Unexplained > 0);
    }

    [Fact]
    public void Y_G_112_08_CrossChecksWithTheLaw()
    {
        PrintHeader("G_112 - cross-checks: convergence, the fixed point and the clock");
        // the equation converges at N = 48 and 192: N = 96 is not selected
        var small = Enumerable.Range(0, 48).Select(i => 1.0 + 0.6 * Math.Cos(2.0 * Math.PI * i / 48)).ToArray();
        var large = Enumerable.Range(0, 192).Select(i => 1.0 + 0.6 * Math.Cos(2.0 * Math.PI * i / 192)).ToArray();
        double rs = InformationRetentionAudit.L2(InformationRetentionAudit.Excess(
            InformationRetentionAudit.Evolve(small, 200000)));
        double rl = InformationRetentionAudit.L2(InformationRetentionAudit.Excess(
            InformationRetentionAudit.Evolve(large, 200000)));
        Assert.True(rs < 1e-9 && rl < 1e-9);

        // the uniform state is a fixed point: the initial state is the only departure
        var uniform = DiffusionStatusAudit.Uniform();
        var next = FieldReconstructionAudit.EulerStep(uniform, DiffusionStatusAudit.Step);
        Assert.All(next.Zip(uniform, (x, y) => Math.Abs(x - y)), d => Assert.True(d <= 1e-12));

        // the clock row says the map is not in the operator; G_105 measured the coupling 0
        var clock = DiffusionStatusAudit.Inputs().Single(r => r.Input == "the clock law");
        Assert.Contains("not in the operator", clock.Reading);
    }

    [Fact]
    public void Y_G_112_09_TheVerdictIsEffective()
    {
        PrintHeader("G_112 - the verdict");
        var sb = new StringBuilder();
        sb.AppendLine("   " + DiffusionStatusAudit.VerdictText());
        sb.AppendLine();
        sb.AppendLine("   " + DiffusionStatusAudit.WhereItStands());
        Output.WriteLine(sb.ToString());

        Assert.Equal("EFFECTIVE", DiffusionStatusAudit.VerdictName());
        Assert.Contains("THE LAW IS EFFECTIVE", DiffusionStatusAudit.VerdictText());
        Assert.Contains("eps = 0.25", DiffusionStatusAudit.WhereItStands());
        // the three independent counts behind the verdict
        Assert.Equal(0, DiffusionStatusAudit.InputCounts().DerivationsFromDiffusion);
        Assert.Equal(6, DiffusionStatusAudit.CoverageCounts().Unexplained);
        Assert.Equal(4, DiffusionStatusAudit.ReverseCounts().ForTheLaw);
    }
}
