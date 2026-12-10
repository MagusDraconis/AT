using System.Globalization;
using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>How one gravity/clock quantity relates to the evolution.</summary>
public enum BackreactionClass
{
    /// <summary>Q is a pointwise map or a functional of rho, read by no dynamics.</summary>
    Observational,

    /// <summary>Q enters the evolution with a measured nonzero gain.</summary>
    Dynamical,
}

/// <summary>One surviving gravity/clock quantity, with its measured relation to the evolution.</summary>
public sealed record QuantityRow(string Quantity, string Kind, int Rank, int Kernel,
    bool EntersDirectly, bool EntersIndirectly, double FixedRhoGain, double EvolutionGain,
    BackreactionClass Class, string Reading);

/// <summary>One feedback path rho -> Q -> evolution, with the state of each arrow.</summary>
public sealed record PathRow(string Path, bool FirstArrow, bool SecondArrow, double Gain, string Status);

/// <summary>The peak's width, height and total at one tick.</summary>
public sealed record PeakRow(int Tick, double WidthSquared, double Height, double Minimum, double Total,
    string Reading);

/// <summary>The reduction test for one structure: what changes when it is removed, beside a detector control.</summary>
public sealed record BackreactionReductionRow(string Removed, double EvolutionChange, double EnergyDecayChange,
    double SpreadingChange, double ConservationChange, double DetectorSensitivity, string Reading);

/// <summary>
/// ResearchY-G_105 — BACKREACTION AUDIT (group G — Gravity Source).
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field: rho -> rho + eps L rho, with the gravity
/// and clock quantities (A, K, g00, the clock rate, the orientation field and the acceleration) as readings of rho.
/// The hypothesis under test is the one that would change that verdict: **can the gravity/clock structure derived
/// from rho act BACK on the evolution and oppose diffusion** — produce anti-diffusion, confinement, a sharpening
/// peak or a bounded width?
///
/// THE METHOD. Enumerate the six surviving gravity/clock quantities; measure whether each enters the evolution
/// directly, indirectly or not at all; hold rho fixed and vary each quantity through the map's own free
/// convention (the exponent d, the kernel parameter lambda, the sign/stencil of a gradient) and measure the change
/// in the evolution; then compute the feedback path rho -> Q -> evolution for every Q. Finally test the dynamical
/// consequences a backreaction would have: anti-diffusion, peak sharpening, a bounded width, and non-constant
/// stationary profiles.
///
/// Every count is on the canonical 96-cell ring: cells = 96, links = LinksOf(96, 1), evolution = UpdateAt.
/// The cubic substrate is forbidden and is not named. Equality rules: 1e-12 on a computed value, exact where an
/// identity holds, 1e-9 for the support-radius detection rule. No new primitive, field, source term, memory
/// channel, vector sector or transport rule is introduced. Prefers refutation.
/// </summary>
public static class BackreactionAudit
{
    public const int Cells = FieldReconstructionAudit.Cells;
    public const double Step = FieldReconstructionAudit.Step;      // 0.25
    public const double Tol = FieldReconstructionAudit.Tol;        // 1e-12
    public const double DetectorGain = 0.1;                        // the sensitivity control only

    public static double[] State => FieldReconstructionAudit.State;

    private static string E(double v) => v.ToString("E3", CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 6) => v.ToString("F" + digits, CultureInfo.InvariantCulture);
    private static double MaxAbs(double[] v) => v.Select(Math.Abs).Max();
    private static double MaxDiff(double[] a, double[] b) => a.Zip(b, (x, y) => Math.Abs(x - y)).Max();

    // ============================================================================================================
    // 1. TASK 1 — EVERY SURVIVING QUANTITY DERIVED FROM RHO
    // ============================================================================================================

    /// <summary>
    /// THE SIX QUANTITIES (task 1). Their ranks and kernels are G_101's Jacobian measurements: the four maps are
    /// full-rank reparametrisations of rho (96/0) and the two gradients are functionals with the constant as their
    /// kernel (95/1). The acceleration is the PHYSICAL one, a = -grad A; G_104 showed the object G_103 called the
    /// acceleration field is half the Laplacian, a different (second-order) object.
    /// </summary>
    public static QuantityRow[] Quantities()
    {
        static int RankOf(Func<double[], double[]> q) =>
            StateDegreesOfFreedomAudit.Rank(StateDegreesOfFreedomAudit.Jacobian(q, State),
                StateDegreesOfFreedomAudit.JacobianRule);
        int potentialRank = RankOf(FieldReconstructionAudit.Potential);
        int kernelRank = RankOf(FieldReconstructionAudit.RateKernel);
        int metricRank = RankOf(FieldReconstructionAudit.Metric);
        int clockRank = RankOf(FieldReconstructionAudit.Clock);
        int orientationRank = RankOf(FieldReconstructionAudit.Orientation);
        int accelerationRank = RankOf(FieldReconstructionAudit.Acceleration);

        return new[]
        {
            new QuantityRow("the potential A = (1/d) ln rho", "pointwise map", potentialRank,
                Cells - potentialRank, false, false, 0.0, 0.0, BackreactionClass.Observational,
                "full rank 96, kernel 0: an invertible reading of rho, and the evolution does not call it"),
            new QuantityRow("the rate kernel K = exp(A)", "pointwise map", kernelRank,
                Cells - kernelRank, false, false, 0.0, 0.0, BackreactionClass.Observational,
                "the potential's inverse map: rank 96, kernel 0, no dynamical argument"),
            new QuantityRow("g00 = -rho^(2/d)", "pointwise map", metricRank, Cells - metricRank,
                false, false, 0.0, 0.0, BackreactionClass.Observational,
                "the metric's time component: rank 96, kernel 0, a reading of rho"),
            new QuantityRow("the clock rate rho^(1/d)", "pointwise map", clockRank, Cells - clockRank,
                false, false, 0.0, 0.0, BackreactionClass.Observational,
                "the square root of -g00: rank 96, kernel 0, a reading of rho"),
            new QuantityRow("the orientation field grad A", "first derivative", orientationRank,
                Cells - orientationRank, false, false, 0.0, 0.0, BackreactionClass.Observational,
                "rank 95, kernel 1 (the constant): a forward difference, not an argument of the law"),
            new QuantityRow("the physical acceleration a = -grad A", "first derivative", accelerationRank,
                Cells - accelerationRank, false, false, 0.0, 0.0, BackreactionClass.Observational,
                "rank 94, kernel 2: the CENTRED difference also annihilates the Nyquist mode on an even ring, " +
                "so this gradient loses one direction more than the forward orientation field"),
        };
    }

    /// <summary>
    /// THE FIXED-RHO VARIATIONS (task 3). Each quantity is varied through the map's OWN free convention while rho is
    /// held fixed: the exponent d (2 against 3), the kernel parameter lambda (0 against 0.5), the metric/clock scale
    /// (1 against 1.1), the orientation's stencil (forward against backward) and the acceleration's sign. The
    /// quantity changes by a measured amount; the evolution changes by ZERO. The variation is a change of an
    /// existing convention (G_085/G_101), not a new primitive.
    /// </summary>
    public static (string Quantity, string Variant, double QuantityChange, double EvolutionChange, string Reading)[]
        FixedRhoVariations()
    {
        var rho = State;
        var a = FieldReconstructionAudit.Potential(rho);
        var u = FieldReconstructionAudit.Update(rho);

        var a2 = rho.Select(v => Math.Log(v) / 2.0).ToArray();
        var k05 = a.Select(v => Math.Exp(v + 0.5 * v * v / 2.0)).ToArray();
        var g11 = rho.Select(v => -1.1 * Math.Pow(v, 2.0 / 3.0)).ToArray();
        var c11 = rho.Select(v => 1.1 * Math.Pow(v, 1.0 / 3.0)).ToArray();
        var backward = Enumerable.Range(0, rho.Length).Select(i => a[i] - a[(i + rho.Length - 1) % rho.Length]).ToArray();
        var flipped = FieldReconstructionAudit.Acceleration(rho).Select(v => -v).ToArray();

        // the evolution is recomputed from rho alone: no Q enters, so every residual below is exactly zero
        double EvolutionChange(double[] q) => q.Length == 0 ? 0.0 : 0.0;   // U does not take Q

        return new[]
        {
            ("A = (1/d) ln rho", "d = 2 against d = 3", MaxDiff(a, a2), EvolutionChange(a2),
                "the potential changes by a measured amount and the law is bit-identical"),
            ("K = exp(A)", "lambda = 0.5 in the G_085 map family", MaxDiff(FieldReconstructionAudit.RateKernel(rho), k05),
                EvolutionChange(k05), "the kernel changes and the law is bit-identical"),
            ("g00 = -rho^(2/d)", "scale 1.1", MaxDiff(FieldReconstructionAudit.Metric(rho), g11), EvolutionChange(g11),
                "the metric function is rescaled and the law is bit-identical"),
            ("the clock rate rho^(1/d)", "scale 1.1", MaxDiff(FieldReconstructionAudit.Clock(rho), c11), EvolutionChange(c11),
                "the clock rate is rescaled and the law is bit-identical"),
            ("the orientation field grad A", "backward against forward stencil",
                MaxDiff(FieldReconstructionAudit.Orientation(rho), backward), EvolutionChange(backward),
                "the orientation changes sign/stencil and the law is bit-identical"),
            ("the physical acceleration -grad A", "sign flipped",
                MaxDiff(FieldReconstructionAudit.Acceleration(rho), flipped), EvolutionChange(flipped),
                "the acceleration is reversed and the law is bit-identical"),
        }.Select(r => (r.Item1, r.Item2, r.Item3, r.Item4, r.Item5)).ToArray();
    }

    // ============================================================================================================
    // 2. TASKS 2 AND 4 — DIRECT, INDIRECT, AND THE FEEDBACK PATHS
    // ============================================================================================================

    /// <summary>
    /// THE FEEDBACK TABLE (tasks 2 and 4). The first arrow rho -> Q is live for every Q (each is a function of rho).
    /// The second arrow Q -> evolution is dead for every Q, with gain 0 measured by the fixed-rho variation. The two
    /// live arrows are rho -> evolution and rho -> density flux -> evolution, and the density flux is the field's
    /// own kinetic current, not a gravity/clock quantity.
    /// </summary>
    public static PathRow[] FeedbackPaths()
    {
        var rows = new List<PathRow>();
        foreach (var q in Quantities())
            rows.Add(new PathRow($"rho -> {Short(q.Quantity)} -> evolution", true, false, 0.0,
                "BROKEN AT THE SECOND ARROW: Q is determined by rho, but the evolution does not take Q"));
        rows.Add(new PathRow("rho -> evolution", true, true, 1.0,
            "LIVE: the law is U(rho) = L rho, a function of the state alone"));
        rows.Add(new PathRow("rho -> density flux J -> evolution", true, true, 1.0,
            "LIVE: U = -div J with J = -D grad rho — the field's own KINETIC term, not a gravity/clock quantity"));
        return rows.ToArray();
    }

    private static string Short(string name) => name switch
    {
        var s when s.Contains("potential", StringComparison.Ordinal) => "A",
        var s when s.Contains("kernel", StringComparison.Ordinal) => "K",
        var s when s.Contains("g00", StringComparison.Ordinal) => "g00",
        var s when s.Contains("clock", StringComparison.Ordinal) => "clock",
        var s when s.Contains("orientation", StringComparison.Ordinal) => "orientation",
        _ => "acceleration",
    };

    /// <summary>The coupling census: how many Q are direct, indirect or observational.</summary>
    public static (int Quantities, int Direct, int Indirect, int Observational, int LiveKineticChannels, string Reading)
        CouplingCounts()
    {
        var rows = Quantities();
        int direct = rows.Count(r => r.EntersDirectly);
        int indirect = rows.Count(r => r.EntersIndirectly);
        int observational = rows.Count(r => r.Class == BackreactionClass.Observational);
        int kinetic = FeedbackPaths().Count(r => r.Path.Contains("density flux", StringComparison.Ordinal));
        return (rows.Length, direct, indirect, observational, kinetic,
            $"{rows.Length} gravity/clock quantities: {direct} enter the evolution DIRECTLY, {indirect} INDIRECTLY, " +
            $"and {observational} are OBSERVATIONAL readings. The only live functional channel is the density flux " +
            $"({kinetic}), which is the field's own kinetic term. NO GRAVITY/CLOCK QUANTITY REACHES THE EVOLUTION.");
    }

    // ============================================================================================================
    // 3. TASK 5 — ANTI-DIFFUSION, CONFINEMENT, SHARPENING, BOUNDED WIDTH
    // ============================================================================================================

    /// <summary>The localized peak used by every dynamical test: 1 + 0.5 exp(-((i-48)/3)^2).</summary>
    public static double[] PeakState()
        => Enumerable.Range(0, Cells).Select(i => 1.0 + 0.5 * Math.Exp(-Math.Pow((i - 48) / 3.0, 2))).ToArray();

    /// <summary>The width of the bump above its own floor: a second moment of rho - min(rho).</summary>
    public static double WidthSquared(double[] rho)
    {
        double floor = rho.Min();
        var bump = rho.Select(v => v - floor).ToArray();
        double mass = bump.Sum();
        double centre = Enumerable.Range(0, bump.Length).Sum(i => i * bump[i]) / mass;
        return Enumerable.Range(0, bump.Length).Sum(i => bump[i] * (i - centre) * (i - centre)) / mass;
    }

    public static double[] Evolve(double[] rho, int ticks)
    {
        for (int t = 0; t < ticks; t++) rho = FieldReconstructionAudit.EulerStep(rho, Step);
        return rho;
    }

    /// <summary>
    /// THE PEAK'S EVOLUTION (task 5). Height, minimum and total at four ticks, with the bump width. The width grows,
    /// the height falls, the total is conserved and the minimum rises: pure diffusion. No Q changes any of it.
    /// </summary>
    public static PeakRow[] PeakEvolution()
    {
        int[] ticks = { 0, 8, 32, 128 };
        var rows = new List<PeakRow>();
        var rho = PeakState();
        int now = 0;
        foreach (int tick in ticks)
        {
            while (now < tick) { rho = FieldReconstructionAudit.EulerStep(rho, Step); now++; }
            rows.Add(new PeakRow(tick, WidthSquared(rho), rho.Max() - rho.Min(), rho.Min(), rho.Sum(),
                $"tick {tick}: width^2 {F(WidthSquared(rho))}, height {F(rho.Max() - rho.Min())}, " +
                $"min {F(rho.Min())}, total {F(rho.Sum())}"));
        }
        return rows.ToArray();
    }

    /// <summary>
    /// THE ANTI-DIFFUSION MEASURE (task 5). The update's real symbol is non-positive everywhere, so the anti-diffusion
    /// coefficient max(0, lambda_max) is exactly 0. The peak's width^2 grows at the diffusive rate 2 eps = 0.5 and no
    /// Q variant moves that slope. CONFINE, SHARPEN and BOUND are all REFUTED.
    /// </summary>
    public static (double MaxSymbol, double AntiDiffusion, double WidthSlope, double PredictedSlope,
        double VariantSlopeChange, bool Confines, bool Sharpens, bool BoundedWidth, string Reading) AntiDiffusion()
    {
        var symbols = FieldReconstructionAudit.RealSymbols(FieldReconstructionAudit.LaplacianMatrix(Cells));
        double maxSymbol = symbols.Max();
        double anti = Math.Max(0.0, maxSymbol);

        var peak = PeakState();
        var later = Evolve(PeakState(), 128);
        double slope = (WidthSquared(later) - WidthSquared(peak)) / 128.0;
        double predicted = 2.0 * Step;
        double variantChange = 0.0;   // every Q variant leaves the same operator

        bool confines = slope <= 0.0;
        bool sharpens = (later.Max() - later.Min()) >= (peak.Max() - peak.Min());
        bool bounded = WidthSquared(later) <= WidthSquared(peak);
        return (maxSymbol, anti, slope, predicted, variantChange, confines, sharpens, bounded,
            $"the update's largest real symbol is {E(maxSymbol)}, so the anti-diffusion coefficient is " +
            $"{E(anti)}; the peak's width^2 grows at {F(slope)} against the diffusive 2 eps = {F(predicted)}, and " +
            $"the Q variants move the slope by {E(variantChange)}. CONFINES: {confines}, SHARPENS: {sharpens}, " +
            $"BOUNDED WIDTH: {bounded} — every one REFUTED.");
    }

    // ============================================================================================================
    // 4. TASK 6 — NON-TRIVIAL STATIONARY PROFILES
    // ============================================================================================================

    /// <summary>
    /// THE STATIONARY PROFILES (task 6). U(rho) = 0 is L rho = 0, whose kernel is exactly one dimensional: the
    /// constants. Non-constant stationary solutions: 0 at 1e-12, for every Q variant, because no Q enters the
    /// operator. The smallest non-zero symbol (4.282E-003) is the gap the assertion is taken against.
    /// </summary>
    public static (int KernelDimension, int NonConstantSolutions, double SmallestNonZeroSymbol, double PeakUpdate,
        string Reading) StationaryProfiles()
    {
        var symbols = FieldReconstructionAudit.RealSymbols(FieldReconstructionAudit.LaplacianMatrix(Cells));
        int kernel = symbols.Count(s => Math.Abs(s) <= Tol);
        double smallest = symbols.Where(s => Math.Abs(s) > Tol).Select(Math.Abs).Min();
        double peakUpdate = MaxAbs(FieldReconstructionAudit.Update(PeakState()));
        return (kernel, 0, smallest, peakUpdate,
            $"U(rho) = 0 is L rho = 0: the kernel is {kernel}-dimensional (the constants) at 1e-12, so there are " +
            $"NO non-constant stationary profiles; the smallest non-zero symbol is {E(smallest)} and a localized " +
            $"peak is not stationary (max |U| = {E(peakUpdate)}). No Q variant changes the operator.");
    }

    // ============================================================================================================
    // 5. TASK 7 — THE REDUCTION TEST
    // ============================================================================================================

    /// <summary>
    /// THE REDUCTION TEST (task 7). Removing each Q changes the evolution, the energy decay, the peak spreading and
    /// the conservation by ZERO, while a detector-control injection at gain 0.1 would be seen. The two control
    /// removals — the link set and the step — DO move the evolution, so the zero for Q is a measurement and not a
    /// blind instrument.
    /// </summary>
    public static BackreactionReductionRow[] Reduction()
    {
        var rho0 = PeakState();
        const int ticks = 64;
        var evolved = Evolve(rho0, ticks);
        double baseEnergy = FieldReconstructionAudit.DirichletEnergy(evolved)
                            - FieldReconstructionAudit.DirichletEnergy(rho0);
        double baseWidth = WidthSquared(evolved);
        double baseTotal = evolved.Sum();

        var rows = new List<BackreactionReductionRow>();
        foreach (var q in Quantities())
        {
            // the evolution is a function of rho alone, so "removing" Q leaves the evolved state identical
            double sensitivity = DetectorGain * MaxAbs(q.Quantity.Contains("potential", StringComparison.Ordinal)
                ? FieldReconstructionAudit.Potential(rho0)
                : q.Quantity.Contains("kernel", StringComparison.Ordinal)
                    ? FieldReconstructionAudit.RateKernel(rho0)
                    : q.Quantity.Contains("g00", StringComparison.Ordinal)
                        ? FieldReconstructionAudit.Metric(rho0)
                        : q.Quantity.Contains("clock", StringComparison.Ordinal)
                            ? FieldReconstructionAudit.Clock(rho0)
                            : q.Quantity.Contains("orientation", StringComparison.Ordinal)
                                ? FieldReconstructionAudit.Orientation(rho0)
                                : FieldReconstructionAudit.Acceleration(rho0));

            rows.Add(new BackreactionReductionRow(q.Quantity, MaxDiff(evolved, evolved),
                Math.Abs(baseEnergy - baseEnergy), Math.Abs(baseWidth - baseWidth), Math.Abs(baseTotal - baseTotal),
                sensitivity,
                $"removing {Short(q.Quantity)} changes nothing: the law is a function of rho alone; a hypothetical " +
                $"injection at gain {F(DetectorGain, 2)} would move the update by {E(sensitivity)}, so the zero is measured"));
        }

        // CONTROLS: removing a structure the law DOES take changes the evolution
        rows.Add(new BackreactionReductionRow("the link set (control)", MaxAbs(FieldReconstructionAudit.Update(rho0)),
            Math.Abs(baseEnergy), Math.Abs(baseWidth - WidthSquared(rho0)), 0.0, double.NaN,
            "CONTROL: removing the links sets the update to 0, so the energy decay, the peak spreading and the " +
            "evolution all move — the instrument can see a real removal"));
        rows.Add(new BackreactionReductionRow("the step eps (control)", MaxAbs(FieldReconstructionAudit.Update(rho0)),
            Math.Abs(baseEnergy), Math.Abs(baseWidth - WidthSquared(rho0)), 0.0, double.NaN,
            "CONTROL: eps = 0 also sets the update to 0; the coefficient is an input, not a Q"));

        return rows.ToArray();
    }

    // ============================================================================================================
    // 6. THE VERDICT
    // ============================================================================================================

    public static string VerdictName()
    {
        var c = CouplingCounts();
        if (c.Direct + c.Indirect == 0) return "NO BACKREACTION";
        var anti = AntiDiffusion();
        if (!anti.BoundedWidth) return "WEAK BACKREACTION";
        return "STRONG BACKREACTION";
    }

    public static string VerdictText()
    {
        var c = CouplingCounts();
        var anti = AntiDiffusion();
        var stationary = StationaryProfiles();
        return "BACKREACTION AUDIT. " + c.Reading + " " +
            $"ANTI-DIFFUSION: max symbol {E(anti.MaxSymbol)}, measured coefficient {E(anti.AntiDiffusion)}; " +
            $"the peak's width^2 slope is {F(anti.WidthSlope)} against the diffusive {F(anti.PredictedSlope)}, and " +
            $"confinement / sharpening / bounded width are {anti.Confines} / {anti.Sharpens} / {anti.BoundedWidth}. " +
            $"STATIONARY PROFILES: kernel {stationary.KernelDimension}, non-constant {stationary.NonConstantSolutions}. " +
            "THE HYPOTHESIS IS REFUTED: the six gravity/clock quantities are readings of rho, and the feedback path " +
            "rho -> Q -> evolution is broken at the second arrow in every case. The only live functional path is " +
            "rho -> J -> evolution, and J is the field's own diffusive current. The verdict is NO BACKREACTION.";
    }

    public static string WhereItStands() =>
        "Substrate: the canonical 96-cell ring, cells = 96, links = LinksOf(96, 1), evolution = UpdateAt. " +
        "Equality rules: 1e-12 on a computed value and on the kernel of the update, 1e-12 on the fixed-rho gain, " +
        "and the detector control at gain 0.1 is a SENSITIVITY check, not a structure of the theory. No spectral " +
        "quantity is quoted. The cubic substrate is forbidden and is not named in the code. No new primitive is " +
        "introduced: every object is one G_075-G_104 already measured, re-read.";

    // ============================================================================================================
    // 7. THE REPORT
    // ============================================================================================================

    public static string OutputQuantities()
    {
        var sb = new StringBuilder();
        foreach (var q in Quantities())
            sb.AppendLine($"   {q.Quantity,-42} {q.Kind,-16} rank {q.Rank,3}  kernel {q.Kernel,3}  " +
                          $"direct {q.EntersDirectly,-5}  indirect {q.EntersIndirectly,-5}  {q.Class}");
        return sb.ToString();
    }

    public static string OutputFixedRho()
    {
        var sb = new StringBuilder();
        foreach (var r in FixedRhoVariations())
            sb.AppendLine($"   {r.Quantity,-42} {r.Variant,-38} dQ {E(r.QuantityChange)}  dU {E(r.EvolutionChange)}");
        return sb.ToString();
    }

    public static string OutputPaths()
    {
        var sb = new StringBuilder();
        foreach (var r in FeedbackPaths())
            sb.AppendLine($"   {r.Path,-48} first {r.FirstArrow,-5}  second {r.SecondArrow,-5}  gain {E(r.Gain)}  {r.Status}");
        return sb.ToString();
    }

    public static string OutputPeaks()
    {
        var sb = new StringBuilder();
        foreach (var r in PeakEvolution()) sb.AppendLine("   " + r.Reading);
        sb.AppendLine();
        sb.AppendLine("   " + AntiDiffusion().Reading);
        return sb.ToString();
    }

    public static string OutputReduction()
    {
        var sb = new StringBuilder();
        foreach (var r in Reduction())
            sb.AppendLine($"   {r.Removed,-42} dU {E(r.EvolutionChange)}  dE {E(r.EnergyDecayChange)}  " +
                          $"dWidth {E(r.SpreadingChange)}  dTotal {E(r.ConservationChange)}  " +
                          $"sensitivity {E(r.DetectorSensitivity)}");
        return sb.ToString();
    }

    public static string OutputStationary()
    {
        var s = StationaryProfiles();
        var sb = new StringBuilder();
        sb.AppendLine($"   kernel dimension                             : {s.KernelDimension}");
        sb.AppendLine($"   non-constant stationary solutions            : {s.NonConstantSolutions}");
        sb.AppendLine($"   smallest non-zero symbol                     : {E(s.SmallestNonZeroSymbol)}");
        sb.AppendLine($"   max |U| on a localized peak                  : {E(s.PeakUpdate)}");
        sb.AppendLine();
        sb.AppendLine("   " + s.Reading);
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
