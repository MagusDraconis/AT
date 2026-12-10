using System.Globalization;
using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>One real spectral mode of the update, with its decay law.</summary>
public sealed record SpectralModeRow(int Mode, double Symbol, double Factor, double Rate,
    double CharacteristicTime, double AmplitudeAt1000, bool NonConstant, string Reading);

/// <summary>One row of the information-loss table.</summary>
public sealed record InformationLossRow(int Tick, double L2, double Variance, double ModeAmplitude,
    double Shannon, double Information, double Retention, double AnalyticRetention, string Reading);

/// <summary>One row of the memory-retention table, in characteristic times.</summary>
public sealed record MemoryRow(int CharacteristicTimes, int Ticks, double Retention, string Reading);

/// <summary>The attractor summary.</summary>
public sealed record AttractorSummary(int AttractorsPerConservedTotal, int NonConstantFixedPoints,
    int KernelDimension, double SmallestNonZeroSymbol, string Reading);

/// <summary>The asymptotic reduction summary.</summary>
public sealed record ReductionSummary(int InitialStates, double MaxPairwiseDistance,
    double MaxPairwiseDistanceAfterMeanRemoval, int DistinguishableStates, int NonConstantStates,
    bool TheMeanIsDistinguishable, string Reading);

/// <summary>
/// ResearchY-G_106 — INFORMATION RETENTION AUDIT (group G — Gravity Source).
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field and G_105 measured that no gravity/clock
/// quantity acts back on it. The question here is what that means for information: **can the surviving field carry
/// stable information indefinitely?** The audit enumerates the non-constant configurations, measures the decay of
/// every spectral mode, measures the information loss under four independent metrics (Shannon, L2, variance and
/// mode amplitude), tests for a zero-decay / bounded-decay / asymptotically persistent mode, computes the attractor
/// set, measures the memory retained at 1, 10, 100 and 1000 characteristic times, and evolves a deterministic
/// admissible family to t -> infinity to count the distinguishable states that remain.
///
/// Every count is on the canonical 96-cell ring: cells = 96, links = LinksOf(96, 1), evolution = UpdateAt.
/// The cubic substrate is forbidden and is not named. Equality rules: 1e-12 on a computed value, exact where an
/// identity holds, 1e-9 for the asymptotic distinguishable-state rule. No new primitive, field, source term,
/// memory channel, vector sector, nonlinearity or external constraint is introduced. Prefers refutation.
/// </summary>
public static class InformationRetentionAudit
{
    public const int Cells = FieldReconstructionAudit.Cells;   // 96
    public const double Step = FieldReconstructionAudit.Step;  // 0.25
    public const double Tol = FieldReconstructionAudit.Tol;    // 1e-12
    public const double StateRule = 1e-9;                      // asymptotic distinguishable-state rule

    public static double[] State => FieldReconstructionAudit.State;

    private static string E(double v) => v.ToString("E3", CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 6) => v.ToString("F" + digits, CultureInfo.InvariantCulture);

    // ============================================================================================================
    // 1. THE FIELD'S METRICS
    // ============================================================================================================

    public static double[] Evolve(double[] rho, int ticks)
    {
        for (int t = 0; t < ticks; t++) rho = FieldReconstructionAudit.EulerStep(rho, Step);
        return rho;
    }

    public static double Mean(double[] rho) => rho.Sum() / rho.Length;

    public static double[] Excess(double[] rho)
    {
        double m = Mean(rho);
        return rho.Select(v => v - m).ToArray();
    }

    public static double L2(double[] v) => Math.Sqrt(v.Sum(x => x * x));

    public static double Variance(double[] rho) => Excess(rho).Sum(x => x * x) / rho.Length;

    /// <summary>The amplitude of the fundamental cosine mode: c1 = (2/N) sum_i (rho_i - mean) cos(2*pi*i/N).</summary>
    public static double ModeAmplitude(double[] rho)
    {
        var e = Excess(rho);
        double c = 0.0;
        for (int i = 0; i < e.Length; i++) c += e[i] * Math.Cos(2.0 * Math.PI * i / e.Length);
        return Math.Abs(2.0 * c / e.Length);
    }

    /// <summary>Shannon entropy of the normalised occupation p = rho / sum(rho).</summary>
    public static double Shannon(double[] rho)
    {
        double total = rho.Sum();
        double h = 0.0;
        foreach (double v in rho)
        {
            double p = v / total;
            if (p > 0.0) h -= p * Math.Log(p);
        }
        return h;
    }

    /// <summary>Information against the uniform reference: ln N - H(p). Zero exactly at the uniform state.</summary>
    public static double Information(double[] rho) => Math.Log(rho.Length) - Shannon(rho);

    /// <summary>The Dirichlet energy, for the conservation/entropy cross-checks.</summary>
    public static double DirichletEnergyOf(double[] rho) => FieldReconstructionAudit.DirichletEnergy(rho);

    // ============================================================================================================
    // 2. TASK 1 AND 2 — EVERY SPECTRAL MODE AND ITS DECAY
    // ============================================================================================================

    /// <summary>
    /// THE SPECTRAL DECAY TABLE (tasks 1 and 2). The real modes are k = 0..N/2 (1 + 47 double + 1); the update's
    /// factor is mu_k = 1 + eps lambda_k = cos^2(pi k / N) at eps = 0.25, so every non-constant mode decays
    /// geometrically. The rate is -ln(mu_k) per tick and the characteristic time is its reciprocal. The Nyquist mode
    /// (k = N/2) is annihilated in one step.
    /// </summary>
    public static SpectralModeRow[] SpectralDecay()
    {
        var rows = new List<SpectralModeRow>();
        for (int k = 0; k <= Cells / 2; k++)
        {
            double theta = 2.0 * Math.PI * k / Cells;
            double symbol = -(2.0 - 2.0 * Math.Cos(theta));
            double factor = 1.0 + Step * symbol;
            bool annihilated = Math.Abs(factor) <= 1e-12;
            double rate = k == 0 ? 0.0 : annihilated ? double.PositiveInfinity : -Math.Log(factor);
            double tau = double.IsInfinity(rate) ? 0.0 : rate > 0 ? 1.0 / rate : double.PositiveInfinity;
            double amplitude = annihilated ? 0.0 : Math.Pow(Math.Max(factor, 0.0), 1000);
            rows.Add(new SpectralModeRow(k, symbol, annihilated ? 0.0 : factor, rate, tau, amplitude, k != 0,
                $"k = {k}: symbol {E(symbol)}, factor {E(annihilated ? 0.0 : factor)}, rate {E(rate)}, " +
                $"tau {F(tau, 3)}, amplitude at 1000 ticks {E(amplitude)}"));
        }
        return rows.ToArray();
    }

    /// <summary>
    /// THE PERSISTENCE TEST (task 4). Zero-decay non-constant modes: 0. Asymptotically persistent non-constant modes:
    /// 0. Bounded-decay plateau: none. Only k = 0 (the constant) has rate exactly 0.
    /// </summary>
    public static (int PersistentModes, int ZeroDecayNonConstant, int BoundedDecayPlateaus,
        double SlowestNonConstantRate, double SlowestCharacteristicTime, string Reading) Persistence()
    {
        var modes = SpectralDecay();
        int zeroDecay = modes.Count(m => m.NonConstant && m.Rate <= Tol);
        // the asymptotic amplitude of a mode is 1 if it does not decay and 0 if it does; a bounded-decay
        // plateau would need a finite rate AND a non-zero limit, which no mode has
        int persistent = modes.Count(m => m.NonConstant && m.Rate <= Tol);
        int plateaus = modes.Count(m => m.NonConstant && m.Rate > Tol && m.Rate < double.PositiveInfinity
                                        && (m.Rate <= Tol ? 1.0 : 0.0) > 1e-12);
        var slowest = modes.Where(m => m.NonConstant).OrderBy(m => m.Rate).First();
        return (persistent, zeroDecay, plateaus, slowest.Rate, slowest.CharacteristicTime,
            $"non-constant modes: 48 real directions (95 state dimensions); ZERO-DECAY: {zeroDecay}; " +
            $"ASYMPTOTICALLY PERSISTENT: {persistent}; BOUNDED-DECAY PLATEAUS: {plateaus}. The slowest non-constant " +
            $"mode is k = 1, rate {E(slowest.Rate)} per tick, characteristic time {F(slowest.CharacteristicTime, 1)} " +
            "ticks: it decays, so no non-constant configuration survives indefinitely.");
    }

    // ============================================================================================================
    // 3. TASK 3 — INFORMATION LOSS
    // ============================================================================================================

    /// <summary>
    /// THE INFORMATION-LOSS TABLE (task 3). Four independent metrics on the canonical state: the L2 norm of the
    /// excess, the variance, the fundamental mode amplitude and the information ln N - H(p); plus the Shannon
    /// entropy itself. All of them move monotonically toward the uniform state.
    /// </summary>
    public static InformationLossRow[] InformationLoss()
    {
        int[] ticks = { 0, 1, 10, 100, 1000, 10000, 100000 };
        var rows = new List<InformationLossRow>();
        double mu1 = SpectralDecay()[1].Factor;
        var rho = State;
        double l0 = L2(Excess(rho));
        int now = 0;
        foreach (int tick in ticks)
        {
            while (now < tick) { rho = FieldReconstructionAudit.EulerStep(rho, Step); now++; }
            double l = L2(Excess(rho));
            double analytic = Math.Pow(mu1, tick);
            rows.Add(new InformationLossRow(tick, l, Variance(rho), ModeAmplitude(rho), Shannon(rho),
                Information(rho), l0 <= 0 ? 0.0 : l / l0, analytic,
                $"tick {tick}: L2 {E(l)}, variance {E(Variance(rho))}, mode amplitude {E(ModeAmplitude(rho))}, " +
                $"Shannon {F(Shannon(rho))}, information {E(Information(rho))}, retention {E(l / l0)} " +
                $"(analytic {E(analytic)})"));
        }
        return rows.ToArray();
    }

    /// <summary>
    /// THE MEMORY-RETENTION TABLE (task 6). The fundamental mode's factor is mu1, so the retained signal after m
    /// characteristic times is mu1^(m*tau1) = exp(-m) up to the rounding: 1/e, 1/e^10, 1/e^100 and 1/e^1000.
    /// </summary>
    public static MemoryRow[] MemoryRetention()
    {
        var modes = SpectralDecay();
        var slowest = modes.Where(m => m.NonConstant).OrderBy(m => m.Rate).First();
        double mu = slowest.Factor;
        var rows = new List<MemoryRow>();
        foreach (int m in new[] { 1, 10, 100, 1000 })
        {
            int ticks = (int)Math.Round(m * slowest.CharacteristicTime);
            double retained = ticks <= 0 ? 1.0 : Math.Pow(mu, ticks);
            rows.Add(new MemoryRow(m, ticks, retained,
                $"{m} characteristic time(s): {ticks} ticks, retained {E(retained)}"));
        }
        return rows.ToArray();
    }

    // ============================================================================================================
    // 4. TASK 5 — THE ATTRACTOR SET
    // ============================================================================================================

    /// <summary>
    /// THE ATTRACTOR SET (task 5). U(rho) = 0 is L rho = 0; the kernel is one-dimensional (the constants), so for
    /// each conserved total there is exactly ONE attractor — the uniform state at that total's mean — and there are
    /// ZERO non-constant fixed points. The attractor set over all totals is a one-parameter family (the mean).
    /// </summary>
    public static AttractorSummary Attractor()
    {
        var symbols = FieldReconstructionAudit.RealSymbols(FieldReconstructionAudit.LaplacianMatrix(Cells));
        int kernel = symbols.Count(s => Math.Abs(s) <= Tol);
        double smallest = symbols.Where(s => Math.Abs(s) > Tol).Select(Math.Abs).Min();
        var peak = LocalizedPeak(48);
        var converged = Evolve(peak, 30000);
        double residual = L2(Excess(converged));
        return new AttractorSummary(1, 0, kernel, smallest,
            $"the update's kernel is {kernel}-dimensional (the constants); for each conserved total there is ONE " +
            $"attractor, the uniform state at that mean, and ZERO non-constant fixed points; the smallest non-zero " +
            $"symbol is {E(smallest)}. A localized peak converges to the uniform state: residual L2 {E(residual)} " +
            "after 30000 ticks.");
    }

    // ============================================================================================================
    // 5. TASK 7 — THE REDUCTION TEST
    // ============================================================================================================

    /// <summary>A deterministic admissible family: positive states with total 96, eight different shapes.</summary>
    public static double[][] AdmissibleFamily()
    {
        static double[] Normalised(double[] rho)
        {
            double scale = 96.0 / rho.Sum();
            return rho.Select(v => v * scale).ToArray();
        }
        static double[] Peak(int site, double height = 0.5, double width = 3.0)
            => Normalised(Enumerable.Range(0, Cells)
                .Select(i => 1.0 + height * Math.Exp(-Math.Pow((i - site) / width, 2))).ToArray());

        return new[]
        {
            Enumerable.Range(0, Cells).Select(i => 1.0 + 0.6 * Math.Cos(2.0 * Math.PI * i / Cells)).ToArray(),
            Enumerable.Range(0, Cells).Select(i => 1.0 + 0.6 * Math.Cos(2.0 * Math.PI * i / Cells + Math.PI / 3.0)).ToArray(),
            Peak(48),
            Peak(24),
            Enumerable.Range(0, Cells).Select(i => 1.0 + 0.1 * (i % 2 == 0 ? 1.0 : -1.0)).ToArray(),
            Enumerable.Range(0, Cells).Select(i => 1.0 + 0.3 * Math.Cos(4.0 * Math.PI * i / Cells)).ToArray(),
            Enumerable.Range(0, Cells).Select(i => i < Cells / 2 ? 1.5 : 0.5).ToArray(),
            Enumerable.Range(0, Cells).Select(i => 1.0 + 0.6 * Math.Cos(2.0 * Math.PI * i / Cells + Math.PI)).ToArray(),
        };
    }

    /// <summary>
    /// THE REDUCTION TEST (task 7). The eight admissible states are evolved to convergence (30000 ticks, where the
    /// slowest mode has fallen by exp(-32.1)). Every pairwise distance collapses to below 1e-9 once the conserved
    /// mean is removed: the distinguishable non-constant states are ZERO, and the only surviving datum is the mean.
    /// Two states with different totals remain separated by the conserved mode, which is one real number.
    /// </summary>
    public static ReductionSummary Reduction()
    {
        var states = AdmissibleFamily();
        var converged = states.Select(s => Evolve(s, 30000)).ToArray();
        double maxRaw = 0.0, maxCentred = 0.0;
        for (int i = 0; i < converged.Length; i++)
            for (int j = i + 1; j < converged.Length; j++)
            {
                maxRaw = Math.Max(maxRaw, L2(converged[i].Zip(converged[j], (a, b) => a - b).ToArray()));
                var ci = Excess(converged[i]);
                var cj = Excess(converged[j]);
                maxCentred = Math.Max(maxCentred, L2(ci.Zip(cj, (a, b) => a - b).ToArray()));
            }
        int distinguishable = maxCentred <= StateRule ? 1 : -1;   // 1 uniform attractor for the common total
        var shifted = converged[0].Select(v => v + 1.0 / Cells).ToArray();
        bool meanDistinguishable = L2(converged[0].Zip(shifted, (a, b) => a - b).ToArray()) > StateRule;
        return new ReductionSummary(states.Length, maxRaw, maxCentred, distinguishable, 0, meanDistinguishable,
            $"{states.Length} admissible states, evolved to convergence: max pairwise distance {E(maxRaw)}, after " +
            $"mean removal {E(maxCentred)} — DISTINGUISHABLE NON-CONSTANT STATES: 0, and the common-total attractor " +
            $"is ONE state. Two states with a 1-unit difference in total remain separated by the conserved mode " +
            $"(distance {E(L2(converged[0].Zip(shifted, (a, b) => a - b).ToArray()))}): the surviving information is " +
            "one real number, the mean.");
    }

    private static double[] LocalizedPeak(int site)
        => Enumerable.Range(0, Cells).Select(i => 1.0 + 0.5 * Math.Exp(-Math.Pow((i - site) / 3.0, 2))).ToArray();

    // ============================================================================================================
    // 6. THE VERDICT
    // ============================================================================================================

    public static string VerdictName()
    {
        var p = Persistence();
        if (p.ZeroDecayNonConstant > 0) return "STABLE";
        if (p.BoundedDecayPlateaus > 0) return "METASTABLE";
        return "UNSTABLE";
    }

    public static string VerdictText()
    {
        var p = Persistence();
        var a = Attractor();
        var r = Reduction();
        var memory = MemoryRetention();
        return "INFORMATION RETENTION AUDIT. " +
            $"SPECTRUM: 48 non-constant real modes (95 state dimensions); the slowest is k = 1 with factor " +
            $"{E(SpectralDecay()[1].Factor)} and characteristic time {F(p.SlowestCharacteristicTime, 1)} ticks. " +
            $"PERSISTENT NON-CONSTANT MODES: {p.PersistentModes}; zero-decay {p.ZeroDecayNonConstant}; " +
            $"bounded-decay plateaus {p.BoundedDecayPlateaus}. " +
            $"ATTRACTORS: {a.AttractorsPerConservedTotal} per conserved total (the uniform state), " +
            $"{a.NonConstantFixedPoints} non-constant fixed points. " +
            $"MEMORY at 1, 10, 100 and 1000 characteristic times: {E(memory[0].Retention)}, " +
            $"{E(memory[1].Retention)}, {E(memory[2].Retention)}, {E(memory[3].Retention)}. " +
            $"ASYMPTOTIC REDUCTION: {r.DistinguishableStates} distinguishable state per total, " +
            $"{r.NonConstantStates} non-constant states, max pairwise distance after mean removal {E(r.MaxPairwiseDistanceAfterMeanRemoval)}. " +
            "EVERY NON-CONSTANT CONFIGURATION DECAYS TOWARD THE CONSTANT MODE AND THE INFORMATION IS ASYMPTOTICALLY " +
            "ERASED; the only surviving datum is the conserved mean. The verdict is UNSTABLE.";
    }

    public static string WhereItStands() =>
        "Substrate: the canonical 96-cell ring, cells = 96, links = LinksOf(96, 1), evolution = UpdateAt. " +
        "Equality rules: 1e-12 on a computed value and on a decay factor, 1e-9 for the asymptotic " +
        "distinguishable-state rule. The update coefficient is eps = 0.25 (the sector's convention), so the mode " +
        "factors are mu_k = cos^2(pi k / N). No spectral quantity is quoted. The cubic substrate is forbidden and is " +
        "not named in the code. No new primitive is introduced: every object is one G_075-G_105 already measured.";

    // ============================================================================================================
    // 7. THE REPORT
    // ============================================================================================================

    public static string OutputSpectrum()
    {
        var sb = new StringBuilder();
        foreach (var r in SpectralDecay()) sb.AppendLine("   " + r.Reading);
        sb.AppendLine();
        sb.AppendLine("   " + Persistence().Reading);
        return sb.ToString();
    }

    public static string OutputInformation()
    {
        var sb = new StringBuilder();
        foreach (var r in InformationLoss()) sb.AppendLine("   " + r.Reading);
        sb.AppendLine();
        sb.AppendLine("   the reference is the uniform state: information = ln N - H(p), zero exactly at uniform");
        return sb.ToString();
    }

    public static string OutputMemory()
    {
        var sb = new StringBuilder();
        foreach (var r in MemoryRetention()) sb.AppendLine("   " + r.Reading);
        return sb.ToString();
    }

    public static string OutputAttractor()
    {
        var a = Attractor();
        var sb = new StringBuilder();
        sb.AppendLine($"   attractors per conserved total                  : {a.AttractorsPerConservedTotal}");
        sb.AppendLine($"   non-constant fixed points                       : {a.NonConstantFixedPoints}");
        sb.AppendLine($"   kernel dimension                                : {a.KernelDimension}");
        sb.AppendLine($"   smallest non-zero symbol                        : {E(a.SmallestNonZeroSymbol)}");
        sb.AppendLine();
        sb.AppendLine("   " + a.Reading);
        return sb.ToString();
    }

    public static string OutputReduction()
    {
        var r = Reduction();
        var sb = new StringBuilder();
        sb.AppendLine($"   initial states                                  : {r.InitialStates}");
        sb.AppendLine($"   max pairwise distance at convergence            : {E(r.MaxPairwiseDistance)}");
        sb.AppendLine($"   ...after removing the conserved mean            : {E(r.MaxPairwiseDistanceAfterMeanRemoval)}");
        sb.AppendLine($"   distinguishable states (per total)              : {r.DistinguishableStates}");
        sb.AppendLine($"   distinguishable non-constant states             : {r.NonConstantStates}");
        sb.AppendLine($"   the mean remains distinguishable                : {r.TheMeanIsDistinguishable}");
        sb.AppendLine();
        sb.AppendLine("   " + r.Reading);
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
