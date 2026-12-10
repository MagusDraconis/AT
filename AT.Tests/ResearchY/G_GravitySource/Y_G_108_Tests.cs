using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_108 - OBSERVER AUDIT.
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field, G_105 measured that nothing acts back, G_106
/// measured that every non-constant mode decays and G_107 found no surviving stability source. This audit asks the
/// question those four leave: CAN THE SURVIVING G-SECTOR SUPPORT A PERSISTENT OBSERVER?
///
/// The minimal observer is a distinguishable non-uniform state. The audit encodes one bit in the fundamental mode,
/// defines a 1e-9 relative resolution threshold, and measures the lifetime of the bit, memory, the clock contrast and
/// distinguishability under the surviving evolution. It then evolves to the asymptotic state and lists what survives.
///
/// No new primitive, field or dynamics is introduced; every count is on the 96-cell ring and the cubic substrate is
/// forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_108_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_108_Tests(ITestOutputHelper output) : base(output) { }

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
    public void Y_G_108_01_TheMinimalObserver()
    {
        PrintHeader("G_108 - task 1: the minimal observer information");
        var (a, b) = ObserverAudit.MinimalBit();
        double distance = ObserverAudit.Distance(a, b);
        Output.WriteLine($"   the bit's configurations: two sign choices of the fundamental mode");
        Output.WriteLine($"   separation {N(distance)}, total A {F(a.Sum())}, total B {F(b.Sum())}");
        Output.WriteLine($"   slowest rate {N(ObserverAudit.Rate())}, characteristic time {F(ObserverAudit.CharacteristicTime(), 3)} ticks");

        Assert.All(a, v => Assert.True(v > 0.0));
        Assert.All(b, v => Assert.True(v > 0.0));
        Assert.Equal(a.Sum(), b.Sum(), 9);                 // the bit does not change the conserved mean
        Assert.True(distance > 1.0);                       // the two states are distinguishable
        Assert.InRange(ObserverAudit.Rate(), 1.05e-3, 1.09e-3);
        Assert.InRange(ObserverAudit.CharacteristicTime(), 920.0, 950.0);
    }

    [Fact]
    public void Y_G_108_02_TheObserverLifetime()
    {
        PrintHeader("G_108 - task 2: the observer's lifetime under the surviving evolution");
        var sb = Start(
            "the observer is a distinguishable non-uniform state, not a new field;",
            "its resolution is 1e-9 RELATIVE to the initial separation;",
            "the lifetime is the time at which the property reaches that threshold, ln(1e9)/rate;",
            "four independent properties are measured, and all must agree on the lifetime.");
        sb.Append(ObserverAudit.OutputProperties());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var props = ObserverAudit.ObserverProperties();
        Assert.Equal(4, props.Length);
        Assert.All(props, p => Assert.InRange(p.LifetimeTicks, 19000, 19700));
        Assert.All(props, p => Assert.True(p.DecaysBelowThreshold));
        Assert.All(props, p => Assert.InRange(p.LifetimeInCharacteristicTimes, 20.0, 21.5));
        // the bit is a real signal at t = 0 and is gone at the lifetime
        Assert.True(props[0].Initial > 1.0);
        Assert.True(props[0].MeasuredAtLifetime <= props[0].Threshold * 1.01);
        Assert.True(props[1].MeasuredAtLifetime <= 1.01e-9);
        Assert.True(props[3].MeasuredAtLifetime <= props[3].Threshold * 1.01);
    }

    [Fact]
    public void Y_G_108_03_TheMemoryLifetime()
    {
        PrintHeader("G_108 - task 3: the memory-retention table");
        var rows = ObserverAudit.MemoryTable();
        foreach (var r in rows) Output.WriteLine("   " + r.Reading);

        Assert.Equal(5, rows.Length);
        Assert.Equal(0, rows[0].CharacteristicTimes);
        Assert.Equal(1.0, rows[0].Retention, 9);
        Assert.InRange(rows[1].Retention, 0.36, 0.37);       // 1/e
        Assert.InRange(rows[2].Retention, 4.0e-5, 5.0e-5);   // 1/e^10
        Assert.True(rows[3].Retention < 1e-9);                // the resolution lifetime
        Assert.True(rows[4].Retention < 1e-10);               // 1/e^100 analytically; the measured floor is ~1.5E-13
        Assert.True(rows[1].Ticks > 0 && rows[2].Ticks > rows[1].Ticks);
    }

    [Fact]
    public void Y_G_108_04_TheClockLifetime()
    {
        PrintHeader("G_108 - task 4: the clock's lifetime");
        var c = ObserverAudit.ClockLifetime();
        Output.WriteLine("   " + ObserverAudit.OutputClock());

        Assert.True(c.InitialContrast > 0.1);
        Assert.InRange(c.LifetimeTicks, 19000, 19700);
        Assert.True(c.ContrastAtLifetime <= 1e-9 * c.InitialContrast * 1.01);
        // no periodic clock: the update's symbol is real
        Assert.Equal(0.0, c.MaxImaginarySymbol, 12);
        Assert.Contains("no periodic clock", c.Reading);
    }

    [Fact]
    public void Y_G_108_05_TheDistinguishabilityLifetime()
    {
        PrintHeader("G_108 - task 5: distinguishability between configurations");
        var family = InformationRetentionAudit.AdmissibleFamily();
        var initial = family.ToArray();
        var converged = initial.Select(s => ObserverAudit.Evolve(s, ObserverAudit.AsymptoticTicks)).ToArray();
        double spread0 = 0.0, spreadAfter = 0.0;
        for (int i = 0; i < initial.Length; i++)
            for (int j = i + 1; j < initial.Length; j++)
            {
                spread0 = Math.Max(spread0, ObserverAudit.Distance(initial[i], initial[j]));
                spreadAfter = Math.Max(spreadAfter, ObserverAudit.Distance(converged[i], converged[j]));
            }
        Output.WriteLine($"   family spread initially {N(spread0)}, after {ObserverAudit.AsymptoticTicks} ticks {N(spreadAfter)}");

        Assert.True(spread0 > 1.0);
        Assert.True(spreadAfter <= 1e-9 * spread0);
        // the same lifetime governs the pair distance
        var props = ObserverAudit.ObserverProperties();
        Assert.InRange(props[3].LifetimeTicks, 19000, 19700);
    }

    [Fact]
    public void Y_G_108_06_TheAsymptoticState()
    {
        PrintHeader("G_108 - task 6: the asymptotic state");
        var a = ObserverAudit.Asymptotic();
        Output.WriteLine("   " + ObserverAudit.OutputAsymptotic());

        Assert.True(a.Residual < 1e-12);
        Assert.Equal(96.0, a.Total, 9);
        Assert.True(a.Maximum - a.Minimum < 1e-9);
        Assert.InRange(a.Shannon, Math.Log(96) - 1e-9, Math.Log(96));
        Assert.True(Math.Abs(a.Minimum - 1.0) < 1e-6);
    }

    [Fact]
    public void Y_G_108_07_WhatSurvives()
    {
        PrintHeader("G_108 - task 7: what survives apart from the conserved mean");
        var sb = Start(
            "the asymptotic state is uniform, so every pointwise reading is the mean's image;",
            "a survivor is non-uniform only if it carries configuration content;",
            "one independent number survives: the mean (equivalently the total).");
        sb.Append(ObserverAudit.OutputSurvivors());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var counts = ObserverAudit.SurvivorCounts();
        Assert.Equal(1, counts.IndependentSurvivors);
        Assert.Equal(0, counts.NonUniformSurvivors);

        var rows = ObserverAudit.Survivors();
        Assert.Equal(6, rows.Length);
        Assert.All(rows, r => Assert.False(r.NonUniform));
        Assert.Equal(1.0, rows[0].Value, 6);
        Assert.True(Math.Abs(rows[1].Value) < 1e-9);       // A = 0
        Assert.True(Math.Abs(rows[2].Value - 1.0) < 1e-9); // K = 1
        Assert.True(Math.Abs(rows[3].Value + 1.0) < 1e-9); // g00 = -1
        Assert.True(Math.Abs(rows[4].Value - 1.0) < 1e-9); // clock = 1
        Assert.True(rows[5].Value < 1e-12);                // excess = 0
    }

    [Fact]
    public void Y_G_108_08_TheObserverIsTransientNotPersistent()
    {
        PrintHeader("G_108 - the transient/persistent distinction");
        var (a, b) = ObserverAudit.MinimalBit();
        int life = ObserverAudit.Lifetime(ObserverAudit.Distance(a, b), 1e-9 * ObserverAudit.Distance(a, b));
        Output.WriteLine($"   observer lifetime {life} ticks; asymptotic test at {ObserverAudit.AsymptoticTicks} ticks");

        // the observer exists at t = 0 and is gone at the lifetime (the threshold is 1e-9 RELATIVE)
        double threshold = 1e-9 * ObserverAudit.Distance(a, b);
        Assert.True(ObserverAudit.Distance(a, b) > 1.0);
        Assert.True(ObserverAudit.Distance(ObserverAudit.Evolve(a, life), ObserverAudit.Evolve(b, life)) <= threshold * 1.01);
        // and it is still gone at twice the lifetime
        Assert.True(ObserverAudit.Distance(ObserverAudit.Evolve(a, 2 * life), ObserverAudit.Evolve(b, 2 * life)) <= 1e-9);
        // the lifetime is finite and far below the asymptotic horizon
        Assert.InRange(life, 19000, 19700);
        Assert.True(life < ObserverAudit.AsymptoticTicks);
        // at twice the lifetime the memory is below the resolution too
        double retained = InformationRetentionAudit.L2(InformationRetentionAudit.Excess(ObserverAudit.Evolve(a, 2 * life)))
                          / InformationRetentionAudit.L2(InformationRetentionAudit.Excess(a));
        Assert.True(retained < 1e-9);
    }

    [Fact]
    public void Y_G_108_09_TheVerdictIsObserverImpossible()
    {
        PrintHeader("G_108 - the verdict");
        var sb = new StringBuilder();
        sb.AppendLine("   " + ObserverAudit.VerdictText());
        sb.AppendLine();
        sb.AppendLine("   " + ObserverAudit.WhereItStands());
        Output.WriteLine(sb.ToString());

        Assert.Equal("OBSERVER IMPOSSIBLE", ObserverAudit.VerdictName());
        Assert.Contains("OBSERVER IMPOSSIBLE", ObserverAudit.VerdictText());
        Assert.Contains("TRANSIENT", ObserverAudit.VerdictText());
        Assert.Contains("PERSISTENT", ObserverAudit.VerdictText());
        Assert.Contains("1e-9 for the observer's resolution", ObserverAudit.WhereItStands());

        // the three zeros behind the verdict
        Assert.Equal(0, ObserverAudit.SurvivorCounts().NonUniformSurvivors);
        Assert.True(ObserverAudit.Asymptotic().Residual < 1e-12);
        var bit = ObserverAudit.ObserverProperties()[0];
        Assert.True(bit.MeasuredAtLifetime <= bit.Threshold * 1.01);
    }
}
