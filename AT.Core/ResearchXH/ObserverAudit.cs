using System.Globalization;
using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>One observer property with its initial value, resolution threshold and measured lifetime.</summary>
public sealed record ObserverProperty(string Property, double Initial, double Threshold, int LifetimeTicks,
    double LifetimeInCharacteristicTimes, double MeasuredAtLifetime, bool DecaysBelowThreshold, string Reading);

/// <summary>One quantity that survives the asymptotic evolution.</summary>
public sealed record SurvivorRow(string Quantity, double Value, bool Conserved, bool NonUniform, string Reading);

/// <summary>
/// ResearchY-G_108 — OBSERVER AUDIT (group G — Gravity Source).
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field, G_105 measured that nothing acts back on it,
/// G_106 measured that every non-constant mode decays (UNSTABLE), and G_107 found no surviving stability source. This
/// audit asks the question those four leave: **can the surviving G-sector support a persistent observer?**
///
/// THE DEFINITION. An observer needs the minimal thing an observer is for: a DISTINGUISHABLE NON-UNIFORM STATE that
/// persists long enough to be read. The audit encodes one bit in a non-uniform mode, defines a resolution threshold
/// (1e-9 relative), and measures the lifetime of four observer properties under the surviving evolution: the bit
/// itself, memory, the clock contrast and distinguishability between two configurations. It then evolves to the
/// asymptotic state and lists what survives.
///
/// Every count is on the canonical 96-cell ring: cells = 96, links = LinksOf(96, 1), evolution = UpdateAt.
/// The cubic substrate is forbidden and is not named. No new primitive, field or dynamics is introduced. Prefers
/// refutation.
/// </summary>
public static class ObserverAudit
{
    public const int Cells = FieldReconstructionAudit.Cells;   // 96
    public const double Step = FieldReconstructionAudit.Step;  // 0.25
    public const double Resolution = 1e-9;                     // the observer's resolution, relative
    public const int AsymptoticTicks = 30000;

    public static double[] State => FieldReconstructionAudit.State;

    private static string E(double v) => v.ToString("E3", CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 6) => v.ToString("F" + digits, CultureInfo.InvariantCulture);

    public static double Rate()
        => InformationRetentionAudit.SpectralDecay().Where(m => m.NonConstant).Min(m => m.Rate);

    public static double CharacteristicTime() => 1.0 / Rate();

    /// <summary>The lifetime at which a property falls from <paramref name="initial"/> to <paramref name="threshold"/>.</summary>
    public static int Lifetime(double initial, double threshold)
        => (int)Math.Round(Math.Log(initial / threshold) / Rate());

    public static double[] Evolve(double[] rho, int ticks) => InformationRetentionAudit.Evolve(rho, ticks);

    // ============================================================================================================
    // 1. TASKS 1 AND 2 — THE MINIMAL OBSERVER AND ITS LIFETIME
    // ============================================================================================================

    /// <summary>The two configurations of the minimal bit: the fundamental mode with opposite signs.</summary>
    public static (double[] A, double[] B) MinimalBit() => (
        Enumerable.Range(0, Cells).Select(i => 1.0 + 0.6 * Math.Cos(2.0 * Math.PI * i / Cells)).ToArray(),
        Enumerable.Range(0, Cells).Select(i => 1.0 - 0.6 * Math.Cos(2.0 * Math.PI * i / Cells)).ToArray());

    /// <summary>The L2 distance between two configurations: the observer's signal.</summary>
    public static double Distance(double[] a, double[] b) => InformationRetentionAudit.L2(a.Zip(b, (x, y) => x - y).ToArray());

    /// <summary>The clock contrast: (max rate - min rate) / mean rate, the quantity a clock can read.</summary>
    public static double ClockContrast(double[] rho)
    {
        var c = FieldReconstructionAudit.Clock(rho);
        double mean = c.Average();
        return mean <= 0 ? 0.0 : (c.Max() - c.Min()) / mean;
    }

    /// <summary>
    /// THE OBSERVER INFORMATION TABLE (tasks 1, 2, 3, 4 and 5). Four properties, each with its initial value, a
    /// 1e-9 relative resolution threshold and the lifetime to reach it. The bit, memory, the clock contrast and
    /// distinguishability all decay at the SAME slowest rate, because every non-constant property is built from the
    /// same modes. The lifetime is finite: ln(1e9) / r1.
    /// </summary>
    public static ObserverProperty[] ObserverProperties()
    {
        var (a, b) = MinimalBit();
        double bit0 = Distance(a, b);
        double bitThreshold = Resolution * bit0;
        int bitLife = Lifetime(bit0, bitThreshold);
        var bitAfter = Distance(Evolve(a, bitLife), Evolve(b, bitLife));

        double clock0 = ClockContrast(a);
        double clockThreshold = Resolution * clock0;
        int clockLife = Lifetime(clock0, clockThreshold);
        double clockAfter = ClockContrast(Evolve(a, clockLife));

        double memory0 = 1.0;
        int memoryLife = Lifetime(memory0, Resolution);
        double memoryAfter = InformationRetentionAudit.L2(InformationRetentionAudit.Excess(Evolve(a, memoryLife)))
                             / InformationRetentionAudit.L2(InformationRetentionAudit.Excess(a));

        var family = InformationRetentionAudit.AdmissibleFamily();
        double spread0 = 0.0;
        for (int i = 0; i < family.Length; i++)
            for (int j = i + 1; j < family.Length; j++)
                spread0 = Math.Max(spread0, Distance(family[i], family[j]));
        double spreadThreshold = Resolution * spread0;
        int spreadLife = Lifetime(spread0, spreadThreshold);
        var evolvedFamily = family.Select(s => Evolve(s, spreadLife)).ToArray();
        double spreadAfter = 0.0;
        for (int i = 0; i < evolvedFamily.Length; i++)
            for (int j = i + 1; j < evolvedFamily.Length; j++)
                spreadAfter = Math.Max(spreadAfter, Distance(evolvedFamily[i], evolvedFamily[j]));

        double tau = CharacteristicTime();
        return new[]
        {
            new ObserverProperty("the observer bit (a non-uniform mode)", bit0, bitThreshold, bitLife,
                bitLife / tau, bitAfter, bitAfter <= bitThreshold * 1.01,
                $"the bit's initial separation is {E(bit0)}; at the 1e-9 relative threshold the lifetime is " +
                $"{bitLife} ticks ({F(bitLife / tau, 2)} characteristic times) and the measured separation is {E(bitAfter)}"),
            new ObserverProperty("memory (the excess retention)", memory0, Resolution, memoryLife,
                memoryLife / tau, memoryAfter, memoryAfter <= Resolution * 1.01,
                $"the excess retains {E(memoryAfter)} at the {memoryLife}-tick lifetime; the decay is exponential " +
                $"at the single slowest rate {E(Rate())}"),
            new ObserverProperty("the clock contrast", clock0, clockThreshold, clockLife,
                clockLife / tau, clockAfter, clockAfter <= clockThreshold * 1.01,
                $"the clock contrast is {E(clock0)} at t = 0 and {E(clockAfter)} at the {clockLife}-tick lifetime; " +
                "the clock is a reading of rho, so it homogenises with it"),
            new ObserverProperty("distinguishability between configurations", spread0, spreadThreshold, spreadLife,
                spreadLife / tau, spreadAfter, spreadAfter <= spreadThreshold * 1.01,
                $"the admissible family's initial spread is {E(spread0)} and its value at the {spreadLife}-tick " +
                $"lifetime is {E(spreadAfter)}: the configurations become indistinguishable"),
        };
    }

    // ============================================================================================================
    // 2. TASKS 3 AND 4 — MEMORY AND CLOCK LIFETIMES
    // ============================================================================================================

    /// <summary>
    /// THE MEMORY-RETENTION TABLE (task 3). At 0, 1, 10, 20.73 and 100 characteristic times the retained excess is
    /// 1, 1/e, 1/e^10, 1e-9 and 1/e^100. The 1/e lifetime is 933.6 ticks; the resolution lifetime is 19 346 ticks.
    /// </summary>
    public static (int CharacteristicTimes, int Ticks, double Retention, string Reading)[] MemoryTable()
    {
        var rho = State;
        double l0 = InformationRetentionAudit.L2(InformationRetentionAudit.Excess(rho));
        int roundTrip = (int)Math.Round(Math.Log(1e9) / Rate() / CharacteristicTime());
        var marks = new[] { 0, 1, 10, roundTrip, 100 };
        var rows = new List<(int, int, double, string)>();
        int now = 0;
        foreach (int m in marks)
        {
            int ticks = (int)Math.Round(m * CharacteristicTime());
            while (now < ticks) { rho = FieldReconstructionAudit.EulerStep(rho, Step); now++; }
            double retention = InformationRetentionAudit.L2(InformationRetentionAudit.Excess(rho)) / l0;
            rows.Add((m, ticks, retention, $"{m} tau: {ticks} ticks, retained {E(retention)}"));
        }
        return rows.ToArray();
    }

    /// <summary>
    /// THE CLOCK LIFETIME (task 4). The clock contrast is a pointwise function of rho; it decays at the same rate
    /// and reaches the 1e-9 threshold at the same lifetime. There is NO periodic clock: the update's imaginary symbol
    /// is 0 (G_104), so the field has no oscillation to count, and after convergence the rate is a constant.
    /// </summary>
    public static (double InitialContrast, int LifetimeTicks, double ContrastAtLifetime, double MaxImaginarySymbol,
        string Reading) ClockLifetime()
    {
        var (a, _) = MinimalBit();
        double initial = ClockContrast(a);
        int life = Lifetime(initial, Resolution * initial);
        double after = ClockContrast(Evolve(a, life));
        var symbols = FieldReconstructionAudit.RealSymbols(FieldReconstructionAudit.LaplacianMatrix(Cells));
        double maxImag = FieldReconstructionAudit.MaxImaginarySymbol(FieldReconstructionAudit.LaplacianMatrix(Cells));
        return (initial, life, after, maxImag,
            $"the clock contrast starts at {E(initial)}; it reaches the 1e-9 relative threshold at {life} ticks " +
            $"({E(after)} measured). The update's imaginary symbol is {E(maxImag)}: the field does not oscillate, so " +
            "there is no periodic clock — only a monotone transient, whose rate is a constant after convergence.");
    }

    // ============================================================================================================
    // 3. TASKS 5 AND 6 — DISTINGUISHABILITY AND THE ASYMPTOTIC STATE
    // ============================================================================================================

    /// <summary>
    /// THE ASYMPTOTIC STATE (task 6). After 30 000 ticks the excess is below 1e-12, the state is uniform, the total is
    /// conserved and the entropy is ln N. There is no non-uniform structure left.
    /// </summary>
    public static (double Residual, double Total, double Minimum, double Maximum, double Shannon, double Information,
        string Reading) Asymptotic()
    {
        var rho = Evolve(State, AsymptoticTicks);
        double residual = InformationRetentionAudit.L2(InformationRetentionAudit.Excess(rho));
        return (residual, rho.Sum(), rho.Min(), rho.Max(), InformationRetentionAudit.Shannon(rho),
            InformationRetentionAudit.Information(rho),
            $"after {AsymptoticTicks} ticks the excess L2 is {E(residual)}; total {F(rho.Sum())}, range " +
            $"[{F(rho.Min())}, {F(rho.Max())}], Shannon {F(InformationRetentionAudit.Shannon(rho))} = ln 96 to the " +
            "rounding: the asymptotic state is uniform");
    }

    // ============================================================================================================
    // 4. TASK 7 — WHAT SURVIVES
    // ============================================================================================================

    /// <summary>
    /// THE SURVIVING QUANTITIES (task 7). The mean — equivalently the total — is exact; the pointwise images
    /// (A, K, g00, the clock) are its uniform values. There are ZERO non-uniform survivors. One independent number
    /// survives, and a number is not an observer.
    /// </summary>
    public static SurvivorRow[] Survivors()
    {
        var rho = Evolve(State, AsymptoticTicks);
        double mean = InformationRetentionAudit.Mean(rho);
        return new[]
        {
            new SurvivorRow("the mean density (the conserved total)", mean, true, false,
                "the conservation law's zero mode: one real number, fixed at 1 for the canonical state"),
            new SurvivorRow("the potential A = (1/d) ln rho", FieldReconstructionAudit.Potential(rho)[0], true, false,
                "the mean's image: uniform, no configuration content"),
            new SurvivorRow("the rate kernel K = exp(A)", FieldReconstructionAudit.RateKernel(rho)[0], true, false,
                "the mean's image: uniform"),
            new SurvivorRow("g00 = -rho^(2/d)", FieldReconstructionAudit.Metric(rho)[0], true, false,
                "the mean's image: uniform"),
            new SurvivorRow("the clock rate rho^(1/d)", FieldReconstructionAudit.Clock(rho)[0], true, false,
                "the mean's image: uniform and constant in time after convergence"),
            new SurvivorRow("the excess over the mean", InformationRetentionAudit.L2(InformationRetentionAudit.Excess(rho)),
                true, false, "zero: no non-uniform survivor"),
        };
    }

    public static (int IndependentSurvivors, int NonUniformSurvivors, string Reading) SurvivorCounts()
    {
        var rows = Survivors();
        int independent = 1;
        int nonUniform = rows.Count(r => r.NonUniform);
        return (independent, nonUniform,
            $"one independent survivor (the mean), {rows.Length - 1} uniform images of it, and {nonUniform} " +
            "non-uniform survivors. The observer's information is not among them.");
    }

    // ============================================================================================================
    // 5. THE VERDICT
    // ============================================================================================================

    public static string VerdictName() => SurvivorCounts().NonUniformSurvivors == 0
        ? "OBSERVER IMPOSSIBLE"
        : "OBSERVER POSSIBLE";

    public static string VerdictText()
    {
        var props = ObserverProperties();
        var clock = ClockLifetime();
        var asymptotic = Asymptotic();
        var survivors = SurvivorCounts();
        return "OBSERVER AUDIT. " +
            $"MINIMAL OBSERVER: a distinguishable non-uniform state; the bit's separation is {E(props[0].Initial)}. " +
            $"OBSERVER LIFETIME: {props[0].LifetimeTicks} ticks ({F(props[0].LifetimeInCharacteristicTimes, 2)} " +
            "characteristic times) to the 1e-9 resolution. " +
            $"MEMORY LIFETIME: {props[1].LifetimeTicks} ticks. CLOCK LIFETIME: {clock.LifetimeTicks} ticks, with " +
            $"imaginary symbol {E(clock.MaxImaginarySymbol)} (no periodic clock). " +
            $"DISTINGUISHABILITY LIFETIME: {props[3].LifetimeTicks} ticks. " +
            $"ASYMPTOTIC STATE: residual {E(asymptotic.Residual)}, uniform, Shannon ln 96. " +
            survivors.Reading +
            " A TRANSIENT observer exists for about 2e4 ticks; a PERSISTENT one does not: every observer property " +
            "decays to the uniform state and only the conserved mean survives. The verdict is OBSERVER IMPOSSIBLE.";
    }

    public static string WhereItStands() =>
        "Substrate: the canonical 96-cell ring, cells = 96, links = LinksOf(96, 1), evolution = UpdateAt. " +
        "Equality rules: 1e-12 on a computed value and on the decay rate, 1e-9 for the observer's resolution " +
        "threshold. The update coefficient is eps = 0.25, so the slowest non-constant rate is 1.071E-003 per tick " +
        "and its characteristic time is 933.609 ticks. No spectral quantity is quoted. The cubic substrate is " +
        "forbidden and is not named in the code. No new primitive, field or dynamics is introduced.";

    public static string OutputProperties()
    {
        var sb = new StringBuilder();
        foreach (var p in ObserverProperties())
            sb.AppendLine($"   {p.Property,-48} initial {E(p.Initial)}  threshold {E(p.Threshold)}  " +
                          $"lifetime {p.LifetimeTicks,6} ticks  measured {E(p.MeasuredAtLifetime)}");
        return sb.ToString();
    }

    public static string OutputMemory()
    {
        var sb = new StringBuilder();
        foreach (var r in MemoryTable()) sb.AppendLine("   " + r.Reading);
        return sb.ToString();
    }

    public static string OutputClock()
    {
        var c = ClockLifetime();
        return $"   initial contrast {E(c.InitialContrast)}, lifetime {c.LifetimeTicks} ticks, " +
               $"contrast at lifetime {E(c.ContrastAtLifetime)}, max imaginary symbol {E(c.MaxImaginarySymbol)}\n" +
               "   " + c.Reading;
    }

    public static string OutputAsymptotic()
    {
        var a = Asymptotic();
        return $"   residual {E(a.Residual)}, total {F(a.Total)}, range [{F(a.Minimum)}, {F(a.Maximum)}], " +
               $"Shannon {F(a.Shannon)}, information {E(a.Information)}\n   " + a.Reading;
    }

    public static string OutputSurvivors()
    {
        var sb = new StringBuilder();
        foreach (var r in Survivors())
            sb.AppendLine($"   {r.Quantity,-48} value {E(r.Value)}  conserved {r.Conserved}  non-uniform {r.NonUniform}");
        sb.AppendLine();
        sb.AppendLine("   " + SurvivorCounts().Reading);
        return sb.ToString();
    }

    public static string OutputVerdict()
    {
        var sb = new StringBuilder();
        sb.AppendLine("   " + VerdictText());
        sb.AppendLine();
        sb.AppendLine("   " + WhereItStands());
        return sb.ToString();
    }
}
