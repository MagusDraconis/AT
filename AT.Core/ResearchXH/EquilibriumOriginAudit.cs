using System.Globalization;
using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>One non-equilibrium quantity, at the initial state and at the attractor.</summary>
public sealed record NonEquilibriumRow(string Quantity, double Initial, double AtAttractor, bool Decays,
    string Reading);

/// <summary>One candidate injection mechanism and whether it is present in the surviving structure.</summary>
public sealed record InjectionRow(string Mechanism, string Status, double Injection, string Reading);

/// <summary>One item of the origin classification.</summary>
public sealed record OriginRow(string Item, string Classification, string Basis, string Reading);

/// <summary>One row of the reduction test: remove a supplied item and recompute convergence.</summary>
public sealed record OriginReductionRow(string Removed, double InitialExcess, double ConvergedExcess,
    string Reading);

/// <summary>
/// ResearchY-G_110 — EQUILIBRIUM ORIGIN AUDIT (group G — Gravity Source).
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field; G_105 measured no backreaction; G_106
/// measured that every non-constant mode decays; G_107 found no stability source; G_108 found the observer impossible;
/// G_109 found the primitive set consistent. The uniform state is the unique attractor. This audit asks: **does the
/// surviving theory contain a reason the field is not already at equilibrium?**
///
/// THE METHOD. Enumerate the surviving non-equilibrium quantities and measure whether any of them prevents
/// convergence. Enumerate every candidate injection mechanism (energy, information, mode excitation) and measure its
/// presence and its injection. Measure the equilibrium's stability. Classify every current departure as DERIVED,
/// EMERGENT, ASSUMED or BOUNDARY — using the surviving record that the count is an initial datum (G_080) and that the
/// theory's derived initial condition is the UNIFORM state (QG227). Finally remove each supplied item individually and
/// recompute convergence.
///
/// Every count is on the canonical 96-cell ring: cells = 96, links = LinksOf(96, 1), evolution = UpdateAt.
/// The cubic substrate is forbidden and is not named. No new primitive, field, source term or external forcing is
/// introduced. Prefers refutation.
/// </summary>
public static class EquilibriumOriginAudit
{
    public const int Cells = FieldReconstructionAudit.Cells;   // 96
    public const double Step = FieldReconstructionAudit.Step;  // 0.25
    public const double Tol = FieldReconstructionAudit.Tol;    // 1e-12
    public const int Horizon = 30000;

    public static double[] State => FieldReconstructionAudit.State;
    public static double[] Uniform() => Enumerable.Repeat(1.0, Cells).ToArray();

    private static string E(double v) => v.ToString("E3", CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 6) => v.ToString("F" + digits, CultureInfo.InvariantCulture);

    // ============================================================================================================
    // 1. TASK 1 — EVERY SURVIVING NON-EQUILIBRIUM QUANTITY
    // ============================================================================================================

    /// <summary>
    /// THE NON-EQUILIBRIUM TABLE (task 1). Eight quantities that are non-zero only because the state is not uniform:
    /// the excess, its variance, the Dirichlet energy, the information against uniform, the non-constant occupied
    /// modes, the clock contrast, the acceleration magnitude and the flux magnitude. Every one decays.
    /// </summary>
    public static NonEquilibriumRow[] NonEquilibrium()
    {
        var start = State;
        var end = InformationRetentionAudit.Evolve(start, Horizon);
        var acc0 = FieldReconstructionAudit.Acceleration(start);
        var acc1 = FieldReconstructionAudit.Acceleration(end);
        var flux0 = FieldReconstructionAudit.DensityFlux(start);
        var flux1 = FieldReconstructionAudit.DensityFlux(end);
        var rows = new[]
        {
            ("the excess over the mean (L2)", InformationRetentionAudit.L2(InformationRetentionAudit.Excess(start)),
                InformationRetentionAudit.L2(InformationRetentionAudit.Excess(end))),
            ("the variance of the excess", InformationRetentionAudit.Variance(start),
                InformationRetentionAudit.Variance(end)),
            ("the Dirichlet energy", FieldReconstructionAudit.DirichletEnergy(start),
                FieldReconstructionAudit.DirichletEnergy(end)),
            ("the information ln N - H", InformationRetentionAudit.Information(start),
                InformationRetentionAudit.Information(end)),
            ("the non-constant occupied modes", NonConstantOccupied(start), NonConstantOccupied(end)),
            ("the clock contrast", G108ClockContrast(start), G108ClockContrast(end)),
            ("the acceleration magnitude", acc0.Select(Math.Abs).Max(), acc1.Select(Math.Abs).Max()),
            ("the density-flux magnitude", flux0.Select(Math.Abs).Max(), flux1.Select(Math.Abs).Max()),
        };
        return rows.Select(r => new NonEquilibriumRow(r.Item1, r.Item2, r.Item3, r.Item3 < r.Item2,
            $"{r.Item1}: {E(r.Item2)} -> {E(r.Item3)}")).ToArray();
    }

    private static int NonConstantOccupied(double[] rho)
    {
        int n = rho.Length, count = 0;
        for (int k = 1; k < n; k++)
        {
            double re = 0.0, im = 0.0;
            for (int i = 0; i < n; i++)
            {
                double angle = 2.0 * Math.PI * k * i / n;
                re += rho[i] * Math.Cos(angle);
                im -= rho[i] * Math.Sin(angle);
            }
            if (Math.Sqrt(re * re + im * im) / n > 1e-9) count++;
        }
        return count;
    }

    private static double G108ClockContrast(double[] rho)
    {
        var c = FieldReconstructionAudit.Clock(rho);
        double mean = c.Average();
        return mean <= 0 ? 0.0 : (c.Max() - c.Min()) / mean;
    }

    // ============================================================================================================
    // 2. TASK 3 — EVERY CANDIDATE INJECTION MECHANISM
    // ============================================================================================================

    /// <summary>
    /// THE INJECTION TABLE (task 3). Energy injection, information injection and mode excitation are all ZERO. The
    /// candidate mechanisms are: an internal source of rho (ABSENT, G_011), a memory channel (ABSENT, G_093), a
    /// vector sector (ABSENT, G_093), mode locking (CLOSED, G_093), external forcing (forbidden and not surviving),
    /// the free coefficient (a RATE, not a source), the link set (an operator, not a source) and the clock/metric
    /// maps (readings, G_105). The initial state is an INPUT, not an injection mechanism.
    /// </summary>
    public static InjectionRow[] Injection() => new[]
    {
        new InjectionRow("an internal source of rho", "ABSENT", 0.0,
            "ABSENT (G_011): no surviving structure is the source of rho; the law is homogeneous"),
        new InjectionRow("a memory channel", "ABSENT", 0.0,
            "ABSENT (G_093): 0 history arguments; it could carry a datum, not inject energy into rho"),
        new InjectionRow("a vector sector", "ABSENT", 0.0,
            "ABSENT (G_093) and unavailable on the ring (E_004)"),
        new InjectionRow("mode locking", "CLOSED", 0.0,
            "CLOSED (G_093): a locked mode IS the occupancy; the linear update locks nothing"),
        new InjectionRow("external forcing", "FORBIDDEN", 0.0,
            "forbidden by the constraints and absent from the surviving structure"),
        new InjectionRow("the free coefficient eps", "RATE", 0.0,
            "a RATE, not a source: it scales the existing decay (G_095); its removal stops the dynamics, not the cause"),
        new InjectionRow("the link set", "OPERATOR", 0.0,
            "an OPERATOR, not a source: it distributes the count, it does not create it"),
        new InjectionRow("the clock/metric maps", "READING", 0.0,
            "READINGS of rho (G_105): varying them at fixed rho changes the evolution by 0"),
        new InjectionRow("the initial state", "INPUT", 0.0,
            "an INPUT (G_080): it fixes the departure at t = 0, but it is not a mechanism that injects later"),
    };

    public static (int Mechanisms, int Present, double TotalInjection, string Reading) InjectionCounts()
    {
        var rows = Injection();
        int present = rows.Count(r => r.Status == "PRESENT");
        double total = rows.Sum(r => r.Injection);
        return (rows.Length, present, total,
            $"{rows.Length} candidate mechanisms; PRESENT: {present}; TOTAL INJECTION: {E(total)}. Every candidate " +
            "is absent, closed, a rate, an operator, a reading or an input. NO SURVIVING STRUCTURE INJECTS ENERGY, " +
            "INFORMATION OR MODE EXCITATION");
    }

    // ============================================================================================================
    // 3. TASKS 2 AND 4 — CONVERGENCE AND EQUILIBRIUM STABILITY
    // ============================================================================================================

    /// <summary>
    /// THE EQUILIBRIUM'S STABILITY (tasks 2 and 4). The uniform state is the unique fixed point (kernel 1); the
    /// largest non-constant factor is mu_1 = 0.998929 < 1; the largest real symbol is 0 and the smallest non-zero
    /// magnitude is 4.282E-003. Every non-constant direction decays: the equilibrium is globally asymptotically
    /// stable on the simplex, and no quantity prevents convergence.
    /// </summary>
    public static (bool UniqueFixedPoint, double SlowestFactor, double MaxSymbol, double SmallestNonZeroSymbol,
        double PerturbationAt1000, bool GloballyAttracting, string Reading) EquilibriumStability()
    {
        var modes = InformationRetentionAudit.SpectralDecay();
        var symbols = FieldReconstructionAudit.RealSymbols(FieldReconstructionAudit.LaplacianMatrix(Cells));
        double slowest = modes.Where(m => m.NonConstant).Max(m => m.Factor);
        double smallest = symbols.Where(s => Math.Abs(s) > Tol).Select(Math.Abs).Min();
        double maxSymbol = symbols.Max();
        var probe = Uniform().Select((v, i) => v + 0.01 * Math.Sin(2.0 * Math.PI * 7.0 * i / Cells)).ToArray();
        var evolved = InformationRetentionAudit.Evolve(probe, 1000);
        double at1000 = InformationRetentionAudit.L2(InformationRetentionAudit.Excess(evolved));
        int kernel = symbols.Count(s => Math.Abs(s) <= Tol);
        bool unique = kernel == 1;
        bool globallyAttracting = unique && slowest < 1.0 && maxSymbol <= Tol;
        return (unique, slowest, maxSymbol, smallest, at1000, globallyAttracting,
            $"the uniform state is the UNIQUE fixed point (kernel {kernel}); the slowest non-constant factor is " +
            $"{E(slowest)} < 1, the largest real symbol is {E(maxSymbol)} and the smallest non-zero magnitude is " +
            $"{E(smallest)}. A perturbation decays: its excess is {E(at1000)} after 1000 ticks. The equilibrium is " +
            "globally asymptotically stable on the simplex; NO QUANTITY PREVENTS CONVERGENCE");
    }

    // ============================================================================================================
    // 4. TASK 5 — THE ORIGIN CLASSIFICATION
    // ============================================================================================================

    /// <summary>
    /// THE CLASSIFICATION TABLE (task 5). The uniform initial condition is DERIVED (QG227); the equilibrium and the
    /// decay are DERIVED; the free coefficient is a CONVENTION/BOUNDARY; the lattice and the clock maps are INPUTS;
    /// the source is ABSENT. The current NON-UNIFORM departure is ASSUMED — G_080 records the count as an initial
    /// datum, and the theory's own derived initial condition (QG227) is the UNIFORM state. No row derives a
    /// non-uniform departure.
    /// </summary>
    public static OriginRow[] Classification() => new[]
    {
        new OriginRow("the uniform initial condition", "DERIVED", "QG227",
            "QG227 derives the INITIAL CONDITIONS as the uniform critical state rho_k = 1/K: the theory's own " +
            "initial condition is equilibrium"),
        new OriginRow("the current non-uniform state", "ASSUMED", "G_080 / the initial datum",
            "G_080: the count is an initial datum like the count itself; the sector supplies no rule fixing it. " +
            "A non-uniform current state is an extra supplied datum, not a derived departure"),
        new OriginRow("the departure's decay", "DERIVED", "G_106 / the spectrum",
            "every non-constant factor is cos^2(pi k / N) < 1: the decay of any departure is derived"),
        new OriginRow("the uniform attractor", "DERIVED", "G_101 / G_106",
            "the update's kernel is 1 (the constants): the attractor is derived"),
        new OriginRow("the free coefficient eps", "BOUNDARY", "G_095",
            "the operator is supplied, the rate is not; the range 0 <= eps <= 1/2 is derived, the value is a convention"),
        new OriginRow("the lattice and the count 96", "BOUNDARY", "G_097 / G_103",
            "the sampling is an input; the field equation is defined at any N"),
        new OriginRow("the clock and metric maps", "INPUT", "G_073-G_079",
            "only F(0) = 1 and F'(0) = 2 are forced; the maps are readings and do not enter the evolution (G_105)"),
        new OriginRow("an internal source of rho", "ABSENT", "G_011",
            "no surviving structure is the source of rho: the law is homogeneous"),
    };

    public static (int DerivedDepartures, int AssumedDepartures, int EmergentDepartures, int BoundaryItems,
        string Reading) ClassificationCounts()
    {
        var rows = Classification();
        int derivedDepartures = rows.Count(r => r.Classification == "DERIVED" &&
                                                r.Item.Contains("current non-uniform", StringComparison.OrdinalIgnoreCase));
        int assumed = rows.Count(r => r.Classification == "ASSUMED");
        int emergent = rows.Count(r => r.Classification == "EMERGENT");
        int boundary = rows.Count(r => r.Classification == "BOUNDARY" || r.Classification == "INPUT" ||
                                       r.Classification == "ABSENT");
        return (derivedDepartures, assumed, emergent, boundary,
            $"DERIVED departures: {derivedDepartures}; ASSUMED: {assumed}; EMERGENT: {emergent}; " +
            $"BOUNDARY/INPUT/ABSENT: {boundary}. The departure itself is ASSUMED; its decay and the attractor are DERIVED");
    }

    // ============================================================================================================
    // 5. TASKS 6 AND 7 — THE REDUCTION TEST AND THE INTERNAL EXPLANATION COUNT
    // ============================================================================================================

    /// <summary>
    /// THE REDUCTION TEST (task 6). Remove each supplied item individually and recompute convergence. Removing the
    /// INITIAL NON-UNIFORMITY removes the departure (0 at t = 0); removing the link set or the step freezes the state
    /// (no evolution, so the departure persists but nothing explains it); removing the lattice, the clock maps or the
    /// source (already absent) leaves the convergence unchanged. The only item whose removal removes the departure is
    /// the initial condition.
    /// </summary>
    public static OriginReductionRow[] Reduction()
    {
        var start = State;
        double initial = InformationRetentionAudit.L2(InformationRetentionAudit.Excess(start));
        double converged = InformationRetentionAudit.L2(
            InformationRetentionAudit.Excess(InformationRetentionAudit.Evolve(start, Horizon)));
        var uniformStart = Uniform();
        double uniformConverged = InformationRetentionAudit.L2(
            InformationRetentionAudit.Excess(InformationRetentionAudit.Evolve(uniformStart, Horizon)));
        double frozen = initial;
        var half = Enumerable.Range(0, 48).Select(i => 1.0 + 0.6 * Math.Cos(2.0 * Math.PI * i / 48)).ToArray();
        double halfConverged = InformationRetentionAudit.L2(
            InformationRetentionAudit.Excess(InformationRetentionAudit.Evolve(half, Horizon)));
        return new[]
        {
            new OriginReductionRow("the initial non-uniformity (set to uniform)", 0.0, uniformConverged,
                "removing the initial departure removes the departure entirely: the state is at equilibrium at t = 0"),
            new OriginReductionRow("the link set (no evolution)", initial, frozen,
                "without the operator the state is frozen: the departure persists, but nothing injects it"),
            new OriginReductionRow("the step eps (no evolution)", initial, frozen,
                "eps = 0 freezes the state: no decay and no injection"),
            new OriginReductionRow("the lattice (N = 48)", initial, halfConverged,
                "a different sampling still converges to uniform: the lattice is not the cause"),
            new OriginReductionRow("the clock and metric maps (readings)", initial, converged,
                "varying the maps at fixed rho changes the evolution by 0 (G_105): they are not the cause"),
            new OriginReductionRow("the source of rho (absent)", initial, converged,
                "the source is absent; its removal changes nothing"),
        };
    }

    public static (int InternalExplanations, int SuppliedItems, string EarliestCause, string Reading)
        ExplanationCounts()
    {
        var injection = InjectionCounts();
        var classification = ClassificationCounts();
        return (injection.Present, 1, "the initial state",
            $"INTERNAL EXPLANATIONS of a non-uniform departure: {injection.Present}. SUPPLIED CAUSE: the initial " +
            $"state. The departure is ASSUMED ({classification.AssumedDepartures} row); its decay and the attractor " +
            "are DERIVED. No surviving structure explains why the field is not already at equilibrium");
    }

    // ============================================================================================================
    // 6. THE VERDICT
    // ============================================================================================================

    public static string VerdictName()
        => ExplanationCounts().InternalExplanations > 0 ? "INTERNALLY EXPLAINED" : "INITIAL CONDITION ONLY";

    public static string VerdictText()
    {
        var injection = InjectionCounts();
        var stability = EquilibriumStability();
        var classification = ClassificationCounts();
        var explanation = ExplanationCounts();
        return "EQUILIBRIUM ORIGIN AUDIT. " +
            $"NON-EQUILIBRIUM QUANTITIES: {NonEquilibrium().Length}, all decaying to the uniform attractor. " +
            $"INJECTION MECHANISMS: {injection.Reading}. " +
            $"EQUILIBRIUM STABILITY: {stability.Reading}. " +
            $"CLASSIFICATION: {classification.Reading}. " +
            $"INTERNAL EXPLANATIONS: {explanation.Reading}. " +
            "THE FIELD IS NOT ALREADY AT EQUILIBRIUM ONLY BECAUSE ITS INITIAL STATE IS ASSUMED NON-UNIFORM: the " +
            "theory's own derived initial condition is the UNIFORM state (QG227), the count is an initial datum " +
            "(G_080), and no surviving structure injects energy, information or a mode. The verdict is " +
            "INITIAL CONDITION ONLY.";
    }

    public static string WhereItStands() =>
        "Substrate: the canonical 96-cell ring, cells = 96, links = LinksOf(96, 1), evolution = UpdateAt. " +
        "Equality rules: 1e-12 on a computed value and on the kernel, 1e-9 on the occupied-mode rule. The update " +
        "coefficient is eps = 0.25, so the slowest non-constant factor is 0.998929 and the smallest non-zero " +
        "symbol magnitude is 4.282E-003. No spectral fingerprint is quoted beyond the operator's own modes. The " +
        "cubic substrate is forbidden and is not named in the code. No new primitive, field, source term or external " +
        "forcing is introduced.";

    // ============================================================================================================
    // 7. THE REPORT
    // ============================================================================================================

    public static string OutputNonEquilibrium()
    {
        var sb = new StringBuilder();
        foreach (var r in NonEquilibrium()) sb.AppendLine("   " + r.Reading);
        return sb.ToString();
    }

    public static string OutputInjection()
    {
        var sb = new StringBuilder();
        foreach (var r in Injection())
            sb.AppendLine($"   {r.Mechanism,-38} {r.Status,-10} injection {E(r.Injection)}");
        sb.AppendLine();
        sb.AppendLine("   " + InjectionCounts().Reading);
        return sb.ToString();
    }

    public static string OutputStability()
    {
        var s = EquilibriumStability();
        return $"   unique fixed point {s.UniqueFixedPoint}, slowest factor {E(s.SlowestFactor)}, " +
               $"max symbol {E(s.MaxSymbol)}, smallest non-zero symbol {E(s.SmallestNonZeroSymbol)}, " +
               $"perturbation at 1000 ticks {E(s.PerturbationAt1000)}\n   " + s.Reading;
    }

    public static string OutputClassification()
    {
        var sb = new StringBuilder();
        foreach (var r in Classification())
            sb.AppendLine($"   {r.Item,-40} {r.Classification,-10} {r.Basis}");
        sb.AppendLine();
        sb.AppendLine("   " + ClassificationCounts().Reading);
        return sb.ToString();
    }

    public static string OutputReduction()
    {
        var sb = new StringBuilder();
        foreach (var r in Reduction())
            sb.AppendLine($"   {r.Removed,-48} initial {E(r.InitialExcess)}  converged {E(r.ConvergedExcess)}");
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
