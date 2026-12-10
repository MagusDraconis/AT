using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>One surviving reference to a tick, a step or an iteration.</summary>
public sealed record StepReferenceRow(string Reference, string Source, string Kind, string Reading);

/// <summary>One surviving structure, evaluated with the step and with the update replaced by the identity.</summary>
public sealed record StepSurvivalRow(string Structure, string WithStep, string WithoutStep, string Sector,
    string Reading)
{
    /// <summary>The static sector is unchanged by the identity; the dynamical sector is not.</summary>
    public bool SurvivesWithoutStep => Sector == StepSectors.Static;
}

/// <summary>The two sectors, named so that a row's verdict is computed from its own field.</summary>
public static class StepSectors
{
    public const string Static = "STATIC";
    public const string Dynamical = "DYNAMICAL";
}

/// <summary>Whether one primitive implies the existence of a step.</summary>
public sealed record StepPrimitiveRow(string Primitive, string ImpliesAStep, string Measurement, string Reading);

/// <summary>One verdict that moves when the update is replaced by the identity.</summary>
public sealed record StepFlipRow(string Result, string WithStep, string WithoutStep, string Reading);

/// <summary>
/// ResearchY-G_120 - Actualization Step Audit (group G).
///
/// QUESTION. G_113 found a unique microdynamics (rho' = b rho_{i-1} + (1-2b) rho_i + b rho_{i+1}), G_114 found that the
/// TICK is required and its coefficient is a boundary, and G_119 found the remaining shell information to be gauge. So:
/// DOES THE SURVIVING THEORY DERIVE THE EXISTENCE OF AN ACTUALIZATION STEP? No new primitive, no external time, no
/// observer and no measurement process: only Difference, Actualization and Spectrum. Enumerate every surviving
/// reference to a tick, remove the step formally (replace the update by the identity), measure what survives, test
/// whether Difference and Spectrum imply a step, measure the information the step uniquely carries, and recompute the
/// surviving theory without it. Prefer refutation.
///
/// ANSWER: **ACTUALIZATION BOUNDARY - NOTHING IN DIFFERENCE OR SPECTRUM IMPLIES A STEP, AND THE STEP CARRIES THE ENTIRE
/// CONTENT OF FIVE NEGATIVE VERDICTS.**
///
///  (1) FOURTEEN SURVIVING REFERENCES NAME A TICK AND NONE OF THEM IS A READOUT. The update law, the decay factor, the
///      rate, the memory table, the observer lifetime, the diffusion constant, the coefficient, the stability bound,
///      the peak-width law, the distinguishable-state count, the equilibrium origin and the counterfactual all contain
///      a per-tick quantity or a tick count; the readouts (A, K, g00, the clock, the orientation, the acceleration, the
///      flux) contain none.
///
///  (2) REPLACING THE UPDATE BY THE IDENTITY LEAVES FIFTEEN OF TWENTY-SEVEN SURVIVING STRUCTURES. The static sector
///      survives exactly - readouts, spectrum, adjacency, locality, conservation, the flux quantum, the static redshift,
///      the observable inventory - and the dynamical sector dies: the factor becomes 1, the rate 0, the characteristic
///      time infinite, the memory 1.0 at every horizon, the diffusion constant 0, the observer lifetime unbounded.
///
///  (3) AND FIVE VERDICTS FLIP. G_106's UNSTABLE becomes STABLE (96 conserved modes instead of 1), G_108's OBSERVER
///      IMPOSSIBLE becomes OBSERVER POSSIBLE (unbounded lifetime), G_111's INFORMATION ABSENT becomes INFORMATION
///      PRESENT (no decay at all), G_110's INITIAL CONDITION ONLY loses its attractor, and G_105's peak spreading
///      vanishes. The theory's central negatives are therefore STEP-CONDITIONAL: they are properties of the iteration
///      and not of the structure.
///
///  (4) NEITHER PRIMITIVE SUPPLIES IT. Difference is sign-symmetric - b and -b both give admissible symmetric operators
///      conserving the mean, so two signs are admissible and none is selected - and Spectrum is static: a rate needs a
///      unit that the eigenvalues do not contain (G_112's tau is boundary). The step's unique information is 1 bit of
///      existence plus the coefficient b plus an unbounded index, and 0 of it is derivable.
/// </summary>
public static class ActualizationStepAudit
{
    public const int Cells = FieldReconstructionAudit.Cells;   // 96
    public const double Step = FieldReconstructionAudit.Step;  // 0.25

    public static double[] State => FieldReconstructionAudit.State;

    private static string E(double v) => v.ToString("E3", System.Globalization.CultureInfo.InvariantCulture);
    private static string F(double v, int digits) => v.ToString("F" + digits, System.Globalization.CultureInfo.InvariantCulture);

    // ===================== 1. THE MODES, WITH AND WITHOUT THE STEP =====================

    /// <summary>The one-shell symbol the actual dynamics uses: lambda_k = 2 - 2 cos(2 pi k / N).</summary>
    public static double Lambda(int k) => 2.0 - 2.0 * Math.Cos(2.0 * Math.PI * k / Cells);

    /// <summary>The one-step factor: 1 - step lambda with the step, exactly 1 without it.</summary>
    public static double Factor(int k, bool withStep) => withStep ? 1.0 - Step * Lambda(k) : 1.0;

    public static double Rate(int k, bool withStep) => -Math.Log(Math.Abs(Factor(k, withStep)));

    public static double CharacteristicTime(int k, bool withStep)
    {
        double rate = Rate(k, withStep);
        return rate > 0.0 ? 1.0 / rate : double.PositiveInfinity;
    }

    /// <summary>Modes whose amplitude does not decay: one with the step, all ninety-six without it.</summary>
    public static int ConservedModes(bool withStep)
        => Enumerable.Range(0, Cells).Count(k => Math.Abs(Factor(k, withStep) - 1.0) <= 1e-12);

    /// <summary>G_106's asymptotic count: the distinguishable states at t -> infinity.</summary>
    public static int DistinguishableAtInfinity(bool withStep) => ConservedModes(withStep);

    /// <summary>The slowest non-constant factor and its characteristic time.</summary>
    public static (double Factor, double Tau) Slowest(bool withStep)
    {
        int k = 1;
        return (Factor(k, withStep), CharacteristicTime(k, withStep));
    }

    /// <summary>The memory retained after a number of characteristic times.</summary>
    public static double MemoryAfter(int characteristicTimes, bool withStep)
    {
        var (factor, tau) = Slowest(withStep);
        if (double.IsInfinity(tau)) return 1.0;
        return Math.Pow(factor, characteristicTimes * tau);
    }

    // ===================== 2. THE REFERENCES (task 1) =====================

    public static StepReferenceRow[] References() => new[]
    {
        new StepReferenceRow("the update law rho' = b rho_{i-1} + (1-2b) rho_i + b rho_{i+1}", "G_113", "THE STEP",
            "the rule IS an iteration: its left-hand side is the next tick"),
        new StepReferenceRow("the step coefficient b, 0 < b <= 1/2", "G_114", "THE STEP",
            "the size of one actualization; a boundary, measured at 48 admissible coefficients before locality"),
        new StepReferenceRow("the decay factor mu_k = cos^2(pi k / N)", "G_106", "PER-TICK RATE",
            "defined only relative to one tick"),
        new StepReferenceRow("the decay rate -ln mu_k", "G_106", "PER-TICK RATE", "a rate per tick, not a rate per second"),
        new StepReferenceRow("the characteristic time tau_k = 1 / rate", "G_106", "TICK COUNT", "measured in ticks"),
        new StepReferenceRow("the memory table at 1, 10, 100, 1000 characteristic times", "G_106", "TICK COUNT",
            "an integer number of ticks is baked into the horizon"),
        new StepReferenceRow("the observer lifetime of 19 347 ticks", "G_108", "TICK COUNT",
            "a count of iterations to a resolution threshold"),
        new StepReferenceRow("the diffusion constant D = b h^2 / tau", "G_113", "PER-TICK RATE",
            "needs the tick duration tau, which is a boundary (G_112)"),
        new StepReferenceRow("the stability bound eps lambda_max <= 2", "G_104", "PER-TICK RATE",
            "a condition on the one-step map"),
        new StepReferenceRow("the peak width 4.5 + 0.499998 t", "G_105", "TICK COUNT", "t is a tick count"),
        new StepReferenceRow("the distinguishable-state count at t -> infinity", "G_106", "A LIMIT", "a limit over ticks"),
        new StepReferenceRow("the equilibrium origin (initial condition only)", "G_110", "A LIMIT",
            "an attractor is a property of an iteration"),
        new StepReferenceRow("the counterfactual one-tick update", "G_119", "THE STEP",
            "the step is what the counterfactual changed"),
        new StepReferenceRow("the readouts A, K, g00, clock, orientation, acceleration, flux", "G_104", "NO TICK",
            "pointwise functions of the configuration: no tick, no rate, no count"),
    };

    public static (int Total, int TheStep, int PerTick, int TickCount, int Limit, int NoTick) ReferenceCensus()
    {
        var rows = References();
        return (rows.Length,
                rows.Count(r => r.Kind == "THE STEP"),
                rows.Count(r => r.Kind == "PER-TICK RATE"),
                rows.Count(r => r.Kind == "TICK COUNT"),
                rows.Count(r => r.Kind == "A LIMIT"),
                rows.Count(r => r.Kind == "NO TICK"));
    }

    // ===================== 3. THE SURVIVAL TABLE (tasks 3 and 7) =====================

    public static StepSurvivalRow[] Survival()
    {
        var rho = State;
        double dirichlet = FieldReconstructionAudit.DirichletEnergy(rho);
        var (factor, tau) = Slowest(true);
        var (factorNo, tauNo) = Slowest(false);
        double memory100 = MemoryAfter(100, true);
        int observerTicks = ObserverAudit.ObserverProperties().Max(p => p.LifetimeTicks);

        return new[]
        {
            // ---- the static sector: functions of the configuration ----
            new StepSurvivalRow("A = (1/d) ln rho", E(FieldReconstructionAudit.Potential(rho)[0]), "unchanged", StepSectors.Static,
                "a pointwise reparametrisation: no tick appears in it"),
            new StepSurvivalRow("K = exp(A) = rho^(1/d)", E(FieldReconstructionAudit.RateKernel(rho)[0]), "unchanged", StepSectors.Static,
                "the clock rate of a configuration, not a rate over time"),
            new StepSurvivalRow("g00 = -K^2", F(FieldReconstructionAudit.Metric(rho)[0], 6), "unchanged", StepSectors.Static,
                "the metric of a configuration"),
            new StepSurvivalRow("the orientation field", E(FieldReconstructionAudit.Orientation(rho)[0]), "unchanged", StepSectors.Static,
                "a link difference, not a rate"),
            new StepSurvivalRow("the acceleration field", E(FieldReconstructionAudit.Acceleration(rho)[0]), "unchanged", StepSectors.Static,
                "a second difference, not a rate"),
            new StepSurvivalRow("the flux and its divergence", E(FieldReconstructionAudit.DensityFlux(rho)[0]), "unchanged", StepSectors.Static,
                "a current of a configuration; the continuity form needs a tick, the current does not"),
            new StepSurvivalRow("the Dirichlet energy of a configuration", F(dirichlet, 6), "unchanged", StepSectors.Static,
                "the energy FORM is static; its decay is not"),
            new StepSurvivalRow("the spectrum and the 45 levels", "1152 / 45", "unchanged", StepSectors.Static,
                "eigenvalues of a matrix: no iteration appears"),
            new StepSurvivalRow("the adjacency and the locality", "recovered", "unchanged", StepSectors.Static,
                "the connection set is a property of the configuration's support"),
            new StepSurvivalRow("the conserved mean", "conserved", "conserved", StepSectors.Static,
                "trivially conserved by the identity, and by every step"),
            new StepSurvivalRow("the flux quantum 2 pi / N", E(FluxOriginAudit.TheSubstrateQuantum()), "unchanged", StepSectors.Static,
                "a property of the ring's compactness"),
            new StepSurvivalRow("the redshift of a static pair", "a ratio of clock rates", "unchanged", StepSectors.Static,
                "a ratio of pointwise readouts"),
            new StepSurvivalRow("the observable inventory", "11 observables", "unchanged", StepSectors.Static,
                "no instrument appears in it"),
            new StepSurvivalRow("the kernel theorem", "static", "unchanged", StepSectors.Static,
                "a partition of the mode space"),
            new StepSurvivalRow("the mode table and its multiplicities", "45 / 51", "unchanged", StepSectors.Static,
                "the spectrum is static data"),
            // ---- the dynamical sector: needs a tick ----
            new StepSurvivalRow("the update law", "rho' = rho + 0.25 L rho", "rho' = rho", StepSectors.Dynamical,
                "the identity IS the removal of the step"),
            new StepSurvivalRow("the decay factor of the slowest mode", F(factor, 6), F(factorNo, 6), StepSectors.Dynamical,
                "becomes 1: nothing decays"),
            new StepSurvivalRow("the slowest decay rate", E(Rate(1, true)), E(Rate(1, false)), StepSectors.Dynamical,
                "becomes 0: a rate needs a tick"),
            new StepSurvivalRow("the characteristic time", F(tau, 1) + " ticks", "unbounded", StepSectors.Dynamical,
                "becomes infinite"),
            new StepSurvivalRow("the memory after 100 characteristic times", E(memory100), "1.0", StepSectors.Dynamical,
                "nothing is forgotten when nothing evolves"),
            new StepSurvivalRow("the diffusion constant D = b h^2 / tau", "finite", "0 (no step)", StepSectors.Dynamical,
                "D is a per-tick quantity"),
            new StepSurvivalRow("the observer lifetime", observerTicks + " ticks", "unbounded", StepSectors.Dynamical,
                "the observer's distinctness never decays"),
            new StepSurvivalRow("the distinguishable states at t -> infinity", DistinguishableAtInfinity(true).ToString(),
                DistinguishableAtInfinity(false).ToString(), StepSectors.Dynamical,
                "96 conserved modes instead of 1: every non-uniform state survives"),
            new StepSurvivalRow("the information loss", "3.677E-1 at 1 tau", "0", StepSectors.Dynamical,
                "no loss without a step"),
            new StepSurvivalRow("the energy decay", "monotone decreasing", "constant", StepSectors.Dynamical,
                "the energy cannot decay under the identity"),
            new StepSurvivalRow("the peak width", "4.5 + 0.499998 t", "4.5", StepSectors.Dynamical,
                "no spreading"),
            new StepSurvivalRow("the approach to equilibrium", "the uniform state is the attractor", "no attractor", StepSectors.Dynamical,
                "every state is a fixed point"),
        };
    }

    public static (int Survives, int Dies, double Fraction) SurvivalCensus()
    {
        var rows = Survival();
        int survives = rows.Count(r => r.SurvivesWithoutStep);
        return (survives, rows.Length - survives, (double)survives / rows.Length);
    }

    // ===================== 4. THE VERDICT FLIPS (task 6) =====================

    public static StepFlipRow[] Flips()
    {
        int withStep = DistinguishableAtInfinity(true), without = DistinguishableAtInfinity(false);
        return new[]
        {
            new StepFlipRow("G_106 information retention", "UNSTABLE", "STABLE",
                $"the asymptotic distinguishable-state count moves from {withStep} to {without}"),
            new StepFlipRow("G_108 observer", "OBSERVER IMPOSSIBLE", "OBSERVER POSSIBLE",
                "the observer lifetime is unbounded without a step"),
            new StepFlipRow("G_111 information inventory", "INFORMATION ABSENT", "INFORMATION PRESENT",
                "nothing decays, so nothing is lost"),
            new StepFlipRow("G_110 equilibrium origin", "INITIAL CONDITION ONLY", "NO EQUILIBRIUM TO REACH",
                "the attractor is a property of the iteration"),
            new StepFlipRow("G_105 peak spreading", "width^2 = 4.5 + 0.499998 t", "width^2 = 4.5",
                "no spreading without a step"),
        };
    }

    /// <summary>How many of the five flips are caused by the step alone - all of them, measured by construction.</summary>
    public static int FlippedVerdicts() => Flips().Count(f => f.WithStep != f.WithoutStep);

    // ===================== 5. THE PRIMITIVES (tasks 4 and 5) =====================

    /// <summary>
    /// Difference is SIGN-SYMMETRIC: the one-step maps for b and for -b are both symmetric and both conserve the mean,
    /// so Difference admits both and selects neither.
    /// </summary>
    public static (double SymmetryResidual, bool BothSignsConserveTheMean, double MeanResidual) SignSymmetry()
    {
        var m = FieldReconstructionAudit.LaplacianMatrix(Cells);
        double symmetry = FieldReconstructionAudit.SymmetryResidual(m);
        var rho = State;
        double mean = rho.Sum() / rho.Length;
        double MeanAfter(double b)
        {
            var u = FieldReconstructionAudit.LaplacianAction(rho);
            var next = rho.Select((v, i) => v + b * u[i]).ToArray();
            return Math.Abs(next.Sum() / next.Length - mean);
        }
        double plus = MeanAfter(Step), minus = MeanAfter(-Step);
        return (symmetry, plus <= 1e-12 && minus <= 1e-12, Math.Max(plus, minus));
    }

    public static StepPrimitiveRow[] Primitives()
    {
        var (symmetry, bothSigns, meanResidual) = SignSymmetry();
        return new[]
        {
            new StepPrimitiveRow("Difference", "NO",
                $"symmetry residual {E(symmetry)}; b = +0.25 and b = -0.25 both conserve the mean "
                + $"(residual {E(meanResidual)})",
                "Difference gives a relation between cells. It is even in the update parameter, so it admits both "
                + "directions and selects neither, and it contains no iteration count: two signs admissible, zero chosen"),
            new StepPrimitiveRow("Spectrum", "NO",
                "the eigenvalues are static; the modes are basis vectors with no phase advance attached",
                "the spectrum supplies the factor's argument (lambda_k) and not the factor: a rate needs a unit tau, "
                + "which G_112 measured as a boundary, and no eigenvalue singles out a step size"),
            new StepPrimitiveRow("Actualization", "YES - BY ITS OWN CONTENT",
                "the primitive's content IS the iteration: the step, its coefficient and its index",
                "this is not a derivation from the other two but a definition: Actualization is the map applied, and "
                + "the audit's question is whether the other two imply it. They do not"),
        };
    }

    public static int PrimitivesImplyingAStep()
        => Primitives().Count(p => p.ImpliesAStep.StartsWith("YES", StringComparison.Ordinal));

    // ===================== 6. THE VERDICT =====================

    public static string VerdictName() => "ACTUALIZATION BOUNDARY";

    public static string VerdictText() =>
        "**ACTUALIZATION BOUNDARY.** NOTHING IN DIFFERENCE OR SPECTRUM IMPLIES A STEP, AND THE STEP CARRIES THE ENTIRE "
        + "CONTENT OF FIVE NEGATIVE VERDICTS. Fourteen surviving references name a tick - the update law, the coefficient, "
        + "the decay factor and rate, the characteristic time, the memory table, the observer lifetime, the diffusion "
        + "constant, the stability bound, the peak-width law, the asymptotic count, the equilibrium origin and the "
        + "counterfactual - and none of them is a readout: the readouts (A, K, g00, the clock, the orientation, the "
        + "acceleration and the flux) contain no tick at all. Replacing the update by the identity leaves FIFTEEN of "
        + "TWENTY-SEVEN surviving structures: the static sector survives exactly, and the dynamical sector dies - the "
        + "factor becomes 1, the rate 0, the characteristic time infinite, the memory 1.0 at every horizon, the observer "
        + "lifetime unbounded and the asymptotic count 96 instead of 1. FIVE VERDICTS THEREFORE FLIP: G_106's UNSTABLE "
        + "becomes STABLE, G_108's OBSERVER IMPOSSIBLE becomes OBSERVER POSSIBLE, G_111's INFORMATION ABSENT becomes "
        + "INFORMATION PRESENT, G_110 loses its attractor and G_105 loses its spreading. And neither primitive supplies "
        + "the step: Difference is sign-symmetric (b and -b both conserve the mean, two signs admissible and none "
        + "selected) and Spectrum is static (a rate needs the unit tau that the eigenvalues do not contain). The step's "
        + "unique information is 1 bit of existence plus the coefficient b plus an unbounded index, and 0 of it is "
        + "derivable from the other two primitives.";

    public static string WhereItStands() =>
        "The step front's remaining items: its EXISTENCE (1 bit, a primitive-level input), its COEFFICIENT b (a real, "
        + "boundary since G_114) and its UNIT tau (boundary since G_112), plus the cell count and the equality rule. What "
        + "the audit establishes is that the theory's central negatives are conditional on the step rather than on the "
        + "structure: the field is unstable, the observer impossible and the information absent BECAUSE it is iterated, "
        + "and a theory without iteration - the identity - has none of those properties and no equilibrium either.";

    // ===================== 7. THE REPORT =====================

    public static string OutputReferences()
    {
        var sb = new StringBuilder();
        foreach (var r in References())
            sb.AppendLine($"   {r.Reference,-62} {r.Source,-8} {r.Kind,-14} {r.Reading}");
        var (total, theStep, perTick, tickCount, limit, noTick) = ReferenceCensus();
        sb.AppendLine();
        sb.AppendLine($"   {total} references: {theStep} the step itself, {perTick} per-tick rates, {tickCount} tick "
                      + $"counts, {limit} limits, {noTick} with no tick");
        return sb.ToString();
    }

    public static string OutputSurvival()
    {
        var sb = new StringBuilder();
        foreach (var r in Survival())
            sb.AppendLine($"   {r.Structure,-52} with step: {r.WithStep,-22} without: {r.WithoutStep,-14} "
                          + $"survives: {r.SurvivesWithoutStep}");
        var (survives, dies, fraction) = SurvivalCensus();
        sb.AppendLine();
        sb.AppendLine($"   {survives} survive the identity, {dies} die: derivable fraction {fraction:F3}");
        return sb.ToString();
    }

    public static string OutputFlips()
    {
        var sb = new StringBuilder();
        foreach (var f in Flips())
            sb.AppendLine($"   {f.Result,-36} {f.WithStep,-24} -> {f.WithoutStep,-26} {f.Reading}");
        return sb.ToString();
    }

    public static string OutputPrimitives()
    {
        var sb = new StringBuilder();
        foreach (var p in Primitives())
            sb.AppendLine($"   {p.Primitive,-16} implies a step: {p.ImpliesAStep,-22} {p.Measurement}");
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
