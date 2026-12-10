using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_106 - INFORMATION RETENTION AUDIT.
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field and G_105 measured that nothing acts back on
/// it. This audit asks what that means for information: CAN THE SURVIVING FIELD CARRY STABLE INFORMATION
/// INDEFINITELY? It enumerates the non-constant configurations, measures the decay of every spectral mode, measures
/// the information loss under Shannon, L2, variance and mode amplitude, tests for a zero-decay / bounded-decay /
/// asymptotically persistent mode, computes the attractor set, measures the memory retained at 1, 10, 100 and 1000
/// characteristic times, and evolves a deterministic admissible family to convergence to count the distinguishable
/// states that remain.
///
/// No new field, source, memory channel, vector sector, nonlinearity or external constraint is introduced; every
/// count is on the 96-cell ring; the cubic substrate is forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_106_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_106_Tests(ITestOutputHelper output) : base(output) { }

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
    public void Y_G_106_01_EveryNonConstantModeAndItsDecay()
    {
        PrintHeader("G_106 - tasks 1 and 2: every spectral mode and its measured decay");
        var sb = Start(
            "the real modes are k = 0..N/2: one constant, 47 double cos/sin modes and one Nyquist mode;",
            "the update factor is mu_k = 1 + eps lambda_k with eps = 0.25, so mu_k = cos^2(pi k / N);",
            "the decay rate is -ln(mu_k) per tick and the characteristic time is its reciprocal;",
            "k = 0 is the constant (conserved) mode and is excluded from the non-constant count;",
            "the cubic substrate is forbidden and not named.");
        sb.Append(InformationRetentionAudit.OutputSpectrum());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = InformationRetentionAudit.SpectralDecay();
        Assert.Equal(49, rows.Length);
        Assert.Equal(0.0, rows[0].Rate, 12);                 // the conserved mode
        Assert.False(rows[0].NonConstant);
        Assert.Equal(48, rows.Count(r => r.NonConstant));    // 47 doubles + Nyquist = 95 dimensions
        Assert.Equal(95, 47 * 2 + 1);                        // the dimension count, stated

        // every non-constant mode has a strictly positive rate
        Assert.All(rows.Where(r => r.NonConstant), r => Assert.True(r.Rate > 0.0));

        // the factor is exactly cos^2(pi k / N) for every non-Nyquist mode
        foreach (var row in rows.Where(r => r.Mode < 48))
        {
            double predicted = Math.Pow(Math.Cos(Math.PI * row.Mode / InformationRetentionAudit.Cells), 2.0);
            Assert.True(Math.Abs(row.Factor - predicted) <= 1e-12);
        }

        // the slowest non-constant mode is k = 1
        var slowest = rows.Where(r => r.NonConstant).OrderBy(r => r.Rate).First();
        Assert.Equal(1, slowest.Mode);
        Assert.InRange(slowest.Rate, 1.05e-3, 1.09e-3);
        Assert.InRange(slowest.CharacteristicTime, 920.0, 950.0);

        // the Nyquist mode is annihilated in one step
        var nyquist = rows.Single(r => r.Mode == 48);
        Assert.Equal(0.0, nyquist.Factor, 12);
        Assert.True(double.IsPositiveInfinity(nyquist.Rate));
        Assert.Equal(0.0, nyquist.AmplitudeAt1000, 12);
    }

    [Fact]
    public void Y_G_106_02_NoPersistentNonConstantMode()
    {
        PrintHeader("G_106 - task 4: zero decay, bounded decay, asymptotic persistence");
        var p = InformationRetentionAudit.Persistence();
        Output.WriteLine("   " + p.Reading);
        Output.WriteLine($"   zero-decay non-constant {p.ZeroDecayNonConstant}, persistent {p.PersistentModes}, " +
                         $"bounded-decay plateaus {p.BoundedDecayPlateaus}");

        Assert.Equal(0, p.ZeroDecayNonConstant);
        Assert.Equal(0, p.PersistentModes);
        Assert.Equal(0, p.BoundedDecayPlateaus);
        Assert.True(p.SlowestNonConstantRate > 0.0);
        Assert.True(p.SlowestCharacteristicTime > 1.0);
    }

    [Fact]
    public void Y_G_106_03_InformationLoss()
    {
        PrintHeader("G_106 - task 3: information loss under four independent metrics");
        var sb = Start(
            "the canonical state is 1 + 0.6 cos(2 pi i / N), whose excess is exactly the fundamental mode;",
            "the reference for information is the uniform state: I = ln N - H(p), zero exactly at uniform;",
            "L2 is the norm of the excess, variance its mean square, amplitude the fundamental cosine coefficient;",
            "the four metrics must agree that the non-constant content decays.");
        sb.Append(InformationRetentionAudit.OutputInformation());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = InformationRetentionAudit.InformationLoss();
        Assert.Equal(7, rows.Length);
        Assert.Equal(1.0, rows[0].Retention, 12);
        Assert.True(rows[0].Information > 1e-3);

        for (int i = 1; i < rows.Length; i++)
        {
            Assert.True(rows[i].L2 < rows[i - 1].L2, "L2 must fall");
            Assert.True(rows[i].Variance < rows[i - 1].Variance, "variance must fall");
            Assert.True(rows[i].ModeAmplitude < rows[i - 1].ModeAmplitude, "the mode amplitude must fall");
            Assert.True(rows[i].Information <= rows[i - 1].Information + 1e-15, "information must not rise");
            Assert.True(rows[i].Shannon >= rows[i - 1].Shannon - 1e-15, "Shannon entropy must not fall");
        }

        // the retention follows the fundamental factor until floating-point cancellation floors it: at 10000 ticks
        // the measured value is the analytic exp(-10.71), and at 100000 the analytic value is below 1e-40 while the
        // measured one saturates near 1e-13 (the roundoff floor of differencing values near 1)
        double mu = InformationRetentionAudit.SpectralDecay()[1].Factor;
        foreach (var row in rows.Where(r => r.Tick <= 10000))
            Assert.True(Math.Abs(row.Retention - Math.Pow(mu, row.Tick)) <= 1e-9);
        Assert.True(rows[^1].L2 < 1e-10);                     // asymptotically erased, above the roundoff floor
        Assert.True(rows[^1].AnalyticRetention < 1e-40);      // the analytic decay
        Assert.True(rows[^1].Retention > rows[^1].AnalyticRetention);   // the floor is the arithmetic, not the law
        Assert.True(Math.Abs(rows[^1].Information) < 1e-12);  // Shannon saturates at the rounding floor
    }

    [Fact]
    public void Y_G_106_04_MemoryRetention()
    {
        PrintHeader("G_106 - task 6: memory retained at 1, 10, 100 and 1000 characteristic times");
        var rows = InformationRetentionAudit.MemoryRetention();
        foreach (var r in rows) Output.WriteLine("   " + r.Reading);

        Assert.Equal(4, rows.Length);
        Assert.Equal(1, rows[0].CharacteristicTimes);
        Assert.InRange(rows[0].Retention, 0.367, 0.369);       // 1/e
        Assert.InRange(rows[1].Retention, 4.0e-5, 5.0e-5);     // 1/e^10
        Assert.True(rows[2].Retention < 1e-40);                // 1/e^100
        Assert.True(rows[3].Retention < 1e-300);               // 1/e^1000
        // the ticks scale with the characteristic time
        Assert.True(rows[1].Ticks > rows[0].Ticks);
        Assert.True(rows[2].Ticks > rows[1].Ticks);
        Assert.True(rows[3].Ticks > rows[2].Ticks);
    }

    [Fact]
    public void Y_G_106_05_TheAttractorSet()
    {
        PrintHeader("G_106 - task 5: the attractor set");
        var sb = Start(
            "stationarity is U(rho) = 0, i.e. L rho = 0;",
            "the kernel dimension is measured from the update's real symbol at 1e-12;",
            "for each conserved total there is one attractor, the uniform state at that mean;",
            "a localized peak must converge to it.");
        sb.Append(InformationRetentionAudit.OutputAttractor());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var a = InformationRetentionAudit.Attractor();
        Assert.Equal(1, a.AttractorsPerConservedTotal);
        Assert.Equal(0, a.NonConstantFixedPoints);
        Assert.Equal(1, a.KernelDimension);
        Assert.InRange(a.SmallestNonZeroSymbol, 4.2e-3, 4.4e-3);
        Assert.True(a.Reading.Contains("ZERO non-constant fixed points", StringComparison.Ordinal));
        // the convergence is measured, not asserted: a localized peak reaches the uniform state
        var peak = InformationRetentionAudit.AdmissibleFamily()[2];
        var converged = InformationRetentionAudit.Evolve(peak, 30000);
        Assert.True(InformationRetentionAudit.L2(InformationRetentionAudit.Excess(converged)) <= 1e-9);
    }

    [Fact]
    public void Y_G_106_06_ReductionToDistinguishableStates()
    {
        PrintHeader("G_106 - task 7: evolve the admissible family to convergence and count what remains");
        var sb = Start(
            "the family is deterministic: eight positive states with total 96 and different shapes;",
            "convergence is 30000 ticks, where the slowest mode has fallen by exp(-32.1);",
            "distinguishability is measured after removing the conserved mean, at the stated rule 1e-9;",
            "the mean itself is a conserved one-parameter label and is measured separately.");
        sb.Append(InformationRetentionAudit.OutputReduction());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var r = InformationRetentionAudit.Reduction();
        Assert.Equal(8, r.InitialStates);
        Assert.True(r.MaxPairwiseDistanceAfterMeanRemoval <= 1e-9);
        Assert.Equal(1, r.DistinguishableStates);       // one uniform attractor per conserved total
        Assert.Equal(0, r.NonConstantStates);
        Assert.True(r.TheMeanIsDistinguishable);        // the conserved mode survives as one real number

        // every member of the family is admissible: positive and total 96
        Assert.All(InformationRetentionAudit.AdmissibleFamily(), s =>
        {
            Assert.All(s, v => Assert.True(v > 0.0));
            Assert.Equal(96.0, s.Sum(), 9);
        });
    }

    [Fact]
    public void Y_G_106_07_ConservationPositivityAndEntropy()
    {
        PrintHeader("G_106 - cross-checks: what survives and what does not");
        var rho0 = InformationRetentionAudit.State;
        var rho = InformationRetentionAudit.Evolve(rho0, 1000);

        Assert.Equal(rho0.Sum(), rho.Sum(), 9);                       // the total is conserved
        Assert.All(rho, v => Assert.True(v > 0.0));                  // positivity is maintained
        Assert.True(InformationRetentionAudit.DirichletEnergyOf(rho)
                    < InformationRetentionAudit.DirichletEnergyOf(rho0));   // the energy falls
        Assert.True(InformationRetentionAudit.Shannon(rho)
                    > InformationRetentionAudit.Shannon(rho0));      // Shannon rises toward ln N
        Assert.True(InformationRetentionAudit.Information(rho)
                    < InformationRetentionAudit.Information(rho0));  // the information against uniform falls
        Assert.InRange(InformationRetentionAudit.Shannon(rho), Math.Log(96) - 0.02, Math.Log(96));
    }

    [Fact]
    public void Y_G_106_08_TheReductionIsNotBlind()
    {
        PrintHeader("G_106 - the reduction test can see a difference the mean does not absorb");
        var family = InformationRetentionAudit.AdmissibleFamily();
        var a = InformationRetentionAudit.Evolve(family[0], 30000);
        var b = InformationRetentionAudit.Evolve(family[3], 30000);
        double distance = InformationRetentionAudit.L2(a.Zip(b, (x, y) => x - y).ToArray());
        double centred = InformationRetentionAudit.L2(InformationRetentionAudit.Excess(a)
            .Zip(InformationRetentionAudit.Excess(b), (x, y) => x - y).ToArray());

        Output.WriteLine($"   a peak and a cosine after convergence: distance {N(distance)}, " +
                         $"after mean removal {N(centred)}");
        Assert.True(distance <= 1e-9);
        Assert.True(centred <= 1e-9);

        // a state with a different total remains distinguishable, and only by the conserved mean
        var shifted = a.Select(v => v + 1.0 / 96.0).ToArray();
        double shiftedDistance = InformationRetentionAudit.L2(a.Zip(shifted, (x, y) => x - y).ToArray());
        double shiftedCentred = InformationRetentionAudit.L2(InformationRetentionAudit.Excess(a)
            .Zip(InformationRetentionAudit.Excess(shifted), (x, y) => x - y).ToArray());
        Assert.True(shiftedDistance > 0.1);
        Assert.True(shiftedCentred <= 1e-12);
    }

    [Fact]
    public void Y_G_106_09_TheVerdictIsUnstable()
    {
        PrintHeader("G_106 - the verdict");
        var sb = new StringBuilder();
        sb.AppendLine("   " + InformationRetentionAudit.VerdictText());
        sb.AppendLine();
        sb.AppendLine("   " + InformationRetentionAudit.WhereItStands());
        Output.WriteLine(sb.ToString());

        Assert.Equal("UNSTABLE", InformationRetentionAudit.VerdictName());
        Assert.Contains("UNSTABLE", InformationRetentionAudit.VerdictText());
        Assert.Contains("ASYMPTOTICALLY ERASED", InformationRetentionAudit.VerdictText());
        Assert.Contains("1e-12 on a computed value", InformationRetentionAudit.WhereItStands());

        // the three failure criteria are all met
        Assert.Equal(0, InformationRetentionAudit.Persistence().PersistentModes);
        Assert.Equal(0, InformationRetentionAudit.Attractor().NonConstantFixedPoints);
        Assert.Equal(0, InformationRetentionAudit.Reduction().NonConstantStates);
    }
}
