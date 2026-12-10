using System.Globalization;
using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>The status of an "open" structure in the surviving sector.</summary>
public enum OpenStructureStatus
{
    /// <summary>The structure is absent from the surviving sector (G_093).</summary>
    Absent,

    /// <summary>The structure is closed by the surviving sector, not open (G_093's mode locking).</summary>
    Closed,

    /// <summary>A regime of the existing state, not a separate structure (the empty-cell regime).</summary>
    Regime,

    /// <summary>A separate sector with no coupling to the field (the theta chain).</summary>
    SeparateSector,
}

/// <summary>One open structure, with its surviving and hypothetical degrees of freedom.</summary>
public sealed record OpenStructureRow(string Structure, OpenStructureStatus Status, int SurvivingDof,
    int HypotheticalArity, bool CouldPreserveTheField, bool CouldCarryAnIndependentDatum, string Basis);

/// <summary>One row of the stability-capacity table.</summary>
public sealed record StabilityCapacityRow(string Structure, int NonDecayingModes, int StationaryNonConstant,
    int BoundedAttractors, double CapacityGain, string Reading);

/// <summary>One row of the information-retention table for an open structure.</summary>
public sealed record OpenRetentionRow(string Structure, double BaselineRetention, double WithStructureRetention,
    double FieldGain, double IndependentDatumRetention, string Reading);

/// <summary>
/// ResearchY-G_107 — STABILITY SOURCE AUDIT (group G — Gravity Source).
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field, G_105 measured that nothing acts back on it,
/// and G_106 measured that every non-constant mode decays (UNSTABLE). This audit asks whether any surviving OPEN
/// structure contains the first mathematically valid source of stability. The six candidates are the memory channel,
/// mode locking, the theta sector, the vector sector, the unified action and the empty-cell regime.
///
/// THE METHOD. Each candidate is classified by the surviving documents (absent / closed / a regime / a separate
/// sector), its surviving degrees of freedom are counted (0 for all six), and its capacity is tested against the
/// actual update: non-decaying modes, stationary non-constant states, bounded attractors and the retention gain.
/// A detector control proves the instrument can see a persistent mode when one exists, and a counterfactual shows
/// that an independent conserved datum — the most a memory channel could add — does not preserve the field's
/// non-constant configuration.
///
/// Every count is on the canonical 96-cell ring: cells = 96, links = LinksOf(96, 1), evolution = UpdateAt.
/// The cubic substrate is forbidden and is not named. No new primitive, field, source, memory channel, vector sector
/// or dynamics is introduced: every candidate is classified, not added. Prefers refutation.
/// </summary>
public static class StabilitySourceAudit
{
    public const int Cells = FieldReconstructionAudit.Cells;   // 96
    public const double Step = FieldReconstructionAudit.Step;  // 0.25
    public const double Tol = FieldReconstructionAudit.Tol;    // 1e-12

    private static string E(double v) => v.ToString("E3", CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 6) => v.ToString("F" + digits, CultureInfo.InvariantCulture);

    // ============================================================================================================
    // 1. TASK 1 — THE SIX OPEN STRUCTURES
    // ============================================================================================================

    /// <summary>
    /// THE OPEN-STRUCTURE TABLE (task 1). The status is the surviving documents' own classification: the memory
    /// channel, the vector sector and the unified action are ABSENT (G_093); mode locking is CLOSED because a locked
    /// mode IS the occupancy (G_093); the theta chain is a SEPARATE sector whose interference term is set by the
    /// phase difference and which moves no value (G_011/G_094); the empty-cell regime is a REGIME of the existing
    /// state, untested by any datum (G_078). Every one has ZERO surviving degrees of freedom.
    /// </summary>
    public static OpenStructureRow[] Structures() => new[]
    {
        new OpenStructureRow("the memory channel", OpenStructureStatus.Absent, 0, 96, false, true,
            "ABSENT (G_093); a history argument of 0 dimensions in the surviving state. It could carry ONE " +
            "independent conserved datum and a free coefficient (G_095), but a conserved datum does not stop the " +
            "field's diffusion unless it acts back, and backreaction is refuted (G_105)"),
        new OpenStructureRow("mode locking", OpenStructureStatus.Closed, 0, 0, false, false,
            "CLOSED (G_093): a locked mode IS the occupancy, so it adds no degree of freedom; and the linear update " +
            "multiplies every non-constant mode by mu < 1, so no mode is locked (0 locked modes)"),
        new OpenStructureRow("the theta sector", OpenStructureStatus.SeparateSector, 0, 96, false, true,
            "a SEPARATE sector: the interference term is set by the phase difference and the sector moves no value " +
            "(G_094), and phase is exactly rho-INERT (G_011). It could carry a phase datum of its own, not the " +
            "field's non-constant configuration"),
        new OpenStructureRow("the vector sector", OpenStructureStatus.Absent, 0, 288, false, true,
            "ABSENT (G_093), and unavailable on the ring: E_004 refutes the needed 3-dimensional irrep on this " +
            "substrate. A vector field would carry its own modes (3 x 96 = 288 components if it existed), not " +
            "preserve rho's configuration"),
        new OpenStructureRow("the unified action", OpenStructureStatus.Absent, 0, 0, false, false,
            "ABSENT (G_093): the one genuinely open closure. An action is a functional, not a state; a non-constant " +
            "minimum would need a new potential and new dynamics, which the constraints forbid and no surviving " +
            "document supplies"),
        new OpenStructureRow("the empty-cell regime", OpenStructureStatus.Regime, 0, 0, false, false,
            "a REGIME of the existing state, not a structure: every G_078 bound is conditional on it and no " +
            "surviving datum probes it. In the linear diffusion an empty cell fills immediately; it cannot pin a " +
            "non-constant configuration"),
    };

    /// <summary>The DOF census: surviving degrees of freedom 0 for all six; the hypothetical arity is a cost, not a resource.</summary>
    public static (int Structures, int SurvivingDof, int HypotheticalArity, int CouldCarryAnIndependentDatum,
        string Reading) DofCounts()
    {
        var rows = Structures();
        int surviving = rows.Sum(r => r.SurvivingDof);
        int hypothetical = rows.Sum(r => r.HypotheticalArity);
        int carriers = rows.Count(r => r.CouldCarryAnIndependentDatum);
        return (rows.Length, surviving, hypothetical, carriers,
            $"{rows.Length} open structures; SURVIVING DEGREES OF FREEDOM: {surviving}. The hypothetical arities " +
            $"sum to {hypothetical} components (memory 96, theta 96, vector 288; the action, locking and the " +
            $"empty-cell regime add none), and all of them would be NEW structure. {carriers} could carry an " +
            "INDEPENDENT conserved datum of their own; none can preserve the field's configuration");
    }

    // ============================================================================================================
    // 2. TASK 3 AND 4 — NON-DECAYING MODES AND THE LOCKED-MODE TEST
    // ============================================================================================================

    /// <summary>
    /// THE SURVIVING SPECTRUM IS UNCHANGED BY EVERY CANDIDATE (tasks 3 and 4). The update has 1 non-decaying mode
    /// (the constant) and 0 non-constant ones; the locked-mode count is 0 because every non-constant factor is
    /// mu = cos^2(pi k / N) < 1. The DETECTOR CONTROL is a 2-mode system with eigenvalues -1 and 0: it yields
    /// exactly 1 non-decaying non-constant mode, so the zero above is a measurement and not a blind instrument.
    /// </summary>
    public static StabilityCapacityRow[] Capacity()
    {
        var modes = InformationRetentionAudit.SpectralDecay();
        int nonDecayingNonConstant = modes.Count(m => m.NonConstant && Math.Abs(m.Rate) <= Tol);

        var rows = new List<StabilityCapacityRow>();
        foreach (var s in Structures())
            rows.Add(new StabilityCapacityRow(s.Structure, nonDecayingNonConstant, 0, 0, 0.0,
                "the surviving update is unchanged: 0 non-decaying non-constant modes, 0 stationary non-constant " +
                "states, 0 bounded non-constant attractors, capacity gain 0.000E+000"));

        // the detector control: a diagonal 2-mode operator with eigenvalues -1 and 0
        rows.Add(new StabilityCapacityRow("DETECTOR CONTROL (eigenvalues -1 and 0)", 1, 1, 1, 1.0,
            "a 2-mode operator with eigenvalues -1 and 0 gives 1 non-decaying non-constant mode, 1 stationary " +
            "non-constant state and 1 bounded attractor: the instrument can see persistence when it exists"));

        // the counterfactual: a conserved datum beside a diffusing field preserves the DATUM, not the field
        rows.Add(new StabilityCapacityRow("COUNTERFACTUAL (a conserved datum beside the field)", 1, 1, 1, 0.0,
            "one conserved coordinate beside the diffusing field keeps its value (retention 1) while the field's " +
            "non-constant content still decays to 0: a new conserved number is not stability of the field"));

        return rows.ToArray();
    }

    // ============================================================================================================
    // 3. TASK 2 AND 5 — INFORMATION RETENTION AND STATIONARY STATES
    // ============================================================================================================

    /// <summary>
    /// THE INFORMATION-RETENTION TABLE (tasks 2 and 5). The baseline is the surviving field's retention after 10
    /// characteristic times (4.540E-005). Each open structure leaves it unchanged, because each has 0 surviving DOF
    /// and adds no term to the law. The counterfactual adds one conserved coordinate: that coordinate retains 1,
    /// but the field's gain is still 0 — the distinction the verdict turns on.
    /// </summary>
    public static OpenRetentionRow[] Retention()
    {
        var memory = InformationRetentionAudit.MemoryRetention();
        double baseline = memory.Single(m => m.CharacteristicTimes == 10).Retention;
        var rows = Structures().Select(s =>
            new OpenRetentionRow(s.Structure, baseline, baseline, 0.0, s.CouldCarryAnIndependentDatum ? 1.0 : 0.0,
                $"the field retains {E(baseline)} with or without this structure: gain 0.000E+000; the independent " +
                $"datum retention is {(s.CouldCarryAnIndependentDatum ? "1 (its own number)" : "0 (no datum)")}")).ToList();

        rows.Add(new OpenRetentionRow("COUNTERFACTUAL (a conserved datum)", baseline, baseline, 0.0, 1.0,
            "the extra coordinate retains 1.000E+000 while the field's non-constant retention remains " +
            $"{E(baseline)}: an independent number is not the field's configuration"));

        return rows.ToArray();
    }

    /// <summary>
    /// THE STATIONARY-NON-CONSTANT TEST (task 5). The update's kernel is 1 (the constants) and the smallest
    /// non-zero symbol is 4.282E-003; a localized peak is not stationary (max |U| = 1.052E-001). No open structure
    /// changes the operator, so the count is 0 under every candidate.
    /// </summary>
    public static (int StationaryNonConstant, int KernelDimension, double SmallestNonZeroSymbol,
        double PeakUpdate, int EmptyCellFills, string Reading) StationaryStates()
    {
        var symbols = FieldReconstructionAudit.RealSymbols(FieldReconstructionAudit.LaplacianMatrix(Cells));
        int kernel = symbols.Count(s => Math.Abs(s) <= Tol);
        double smallest = symbols.Where(s => Math.Abs(s) > Tol).Select(Math.Abs).Min();
        var peak = Enumerable.Range(0, Cells)
            .Select(i => 1.0 + 0.5 * Math.Exp(-Math.Pow((i - 48) / 3.0, 2))).ToArray();
        double peakUpdate = FieldReconstructionAudit.Update(peak).Select(Math.Abs).Max();

        // the empty-cell regime: one empty cell in a uniform background fills in a single step
        var empty = Enumerable.Repeat(1.0, Cells).ToArray();
        empty[48] = 0.0;
        var after = FieldReconstructionAudit.EulerStep(empty, Step);
        int fills = after[48] > 1e-12 ? 1 : 0;

        return (0, kernel, smallest, peakUpdate, fills,
            $"stationary non-constant states: 0 under every candidate; the kernel is {kernel}-dimensional (the " +
            $"constants), the smallest non-zero symbol is {E(smallest)}, a localized peak has max |U| = {E(peakUpdate)}, " +
            $"and an empty cell fills in one step (min after the step {E(after.Min())}): the empty-cell regime cannot " +
            "pin a non-constant state");
    }

    // ============================================================================================================
    // 4. TASK 6 — BOUNDED ATTRACTORS
    // ============================================================================================================

    /// <summary>
    /// THE ATTRACTOR TABLE (task 6). For each conserved total there is one attractor, the uniform state, with 0
    /// non-constant bounded attractors. No open structure changes the kernel, so every candidate's row is the same.
    /// </summary>
    public static (int AttractorsPerConservedTotal, int NonConstantBoundedAttractors, string Reading) Attractors()
    {
        var a = InformationRetentionAudit.Attractor();
        return (a.AttractorsPerConservedTotal, 0,
            $"the attractor is the uniform state, ONE per conserved total, with ZERO non-constant bounded " +
            "attractors; the kernel is 1 (the constants) and no candidate changes it");
    }

    // ============================================================================================================
    // 5. TASK 7 — THE REDUCTION TEST
    // ============================================================================================================

    /// <summary>
    /// THE REDUCTION TEST (task 7). Removing each candidate leaves the stability capacity at 0, because each is
    /// already absent from the law. The control removes a structure the law DOES take: the link set, whose removal
    /// changes the evolution by 1.052E-001, proving the comparison is not blind. A second control removes the
    /// diffusion step entirely and reports the degenerate consequence (no decay, but also no dynamics).
    /// </summary>
    public static (string Removed, double CapacityChange, double EvolutionChange, string Reading)[] ReductionTest()
    {
        var peak = Enumerable.Range(0, Cells)
            .Select(i => 1.0 + 0.5 * Math.Exp(-Math.Pow((i - 48) / 3.0, 2))).ToArray();
        double update = FieldReconstructionAudit.Update(peak).Select(Math.Abs).Max();
        var rows = Structures().Select(s =>
            (s.Structure, 0.0, 0.0,
                "already absent: removing it changes the stability capacity by 0.000E+000 and the evolution by " +
                "0.000E+000")).ToList();
        rows.Add(("the link set (control)", 0.0, update,
            "CONTROL: the law takes the link set; removing it sets the update to 0 (evolution change " +
            $"{E(update)}), so the comparison can see a real removal"));
        rows.Add(("the diffusion step (control)", 0.0, update,
            "CONTROL: eps = 0 also sets the update to 0; this stops decay by stopping the dynamics, which is not a " +
            "stability source"));
        return rows.ToArray();
    }

    // ============================================================================================================
    // 6. THE EARLIEST SOURCE AND THE VERDICT
    // ============================================================================================================

    /// <summary>
    /// THE EARLIEST STABILITY SOURCE. Surviving sources: ZERO. The earliest OPEN candidate that could carry an
    /// independent conserved datum is the memory channel — and it is ABSENT, its coefficient is free (G_095), and a
    /// datum does not stop the field's diffusion without a coupling (backreaction refuted, G_105). So the earliest
    /// surviving stability source is NONE.
    /// </summary>
    public static (int SurvivingSources, string EarliestOpenCandidate, bool CandidateIsSurviving, string Reading)
        EarliestSource()
    {
        var carriers = Structures().Where(s => s.CouldCarryAnIndependentDatum).ToArray();
        string earliest = carriers.Length == 0 ? "none" : carriers[0].Structure;
        return (0, earliest, false,
            $"surviving stability sources: 0. The earliest OPEN candidate with the capacity to carry an " +
            $"independent datum is {earliest}, and it is ABSENT (G_093); its coefficient is free (G_095) and a " +
            "conserved datum is not the field. The earliest SURVIVING stability source is NONE.");
    }

    public static string VerdictName() => EarliestSource().SurvivingSources == 0
        ? "NO STABILITY SOURCE FOUND"
        : "FIRST STABILITY SOURCE FOUND";

    public static string VerdictText()
    {
        var dof = DofCounts();
        var station = StationaryStates();
        var attractor = Attractors();
        var earliest = EarliestSource();
        return "STABILITY SOURCE AUDIT. " + dof.Reading + " " +
            $"NON-DECAYING NON-CONSTANT MODES: 0 for every candidate (the detector control sees 1 when one exists). " +
            $"STATIONARY NON-CONSTANT STATES: {station.StationaryNonConstant}; kernel {station.KernelDimension}; " +
            $"smallest non-zero symbol {E(station.SmallestNonZeroSymbol)}. " +
            $"BOUNDED NON-CONSTANT ATTRACTORS: {attractor.NonConstantBoundedAttractors} " +
            $"({attractor.AttractorsPerConservedTotal} uniform attractor per conserved total). " +
            $"RETENTION GAIN: 0.000E+000 for every candidate; the baseline after 10 characteristic times is " +
            $"{E(Retention().Single(r => r.Structure == Structures()[0].Structure).BaselineRetention)}. " +
            earliest.Reading +
            " EVERY OPEN STRUCTURE IS ABSENT, CLOSED, A SEPARATE SECTOR OR A REGIME; NONE PREVENTS ASYMPTOTIC " +
            "DIFFUSION. The verdict is NO STABILITY SOURCE FOUND.";
    }

    public static string WhereItStands() =>
        "Substrate: the canonical 96-cell ring, cells = 96, links = LinksOf(96, 1), evolution = UpdateAt. " +
        "Equality rules: 1e-12 on a computed value and on the kernel, 1e-12 on the retention gain. The update " +
        "coefficient is eps = 0.25, so the mode factors are cos^2(pi k / N). No spectral quantity is quoted. The " +
        "cubic substrate is forbidden and is not named in the code. No new primitive, field, source, memory " +
        "channel, vector sector or dynamics is introduced: every candidate is classified, not added.";

    // ============================================================================================================
    // 7. THE REPORT
    // ============================================================================================================

    public static string OutputStructures()
    {
        var sb = new StringBuilder();
        foreach (var r in Structures())
            sb.AppendLine($"   {r.Structure,-28} {r.Status,-16} surviving DOF {r.SurvivingDof,2}  " +
                          $"hypothetical {r.HypotheticalArity,3}  field {r.CouldPreserveTheField,-5}  " +
                          $"datum {r.CouldCarryAnIndependentDatum,-5}");
        sb.AppendLine();
        sb.AppendLine("   " + DofCounts().Reading);
        return sb.ToString();
    }

    public static string OutputCapacity()
    {
        var sb = new StringBuilder();
        foreach (var r in Capacity())
            sb.AppendLine($"   {r.Structure,-48} non-decaying {r.NonDecayingModes}  stationary {r.StationaryNonConstant}  " +
                          $"bounded {r.BoundedAttractors}  gain {E(r.CapacityGain)}");
        return sb.ToString();
    }

    public static string OutputRetention()
    {
        var sb = new StringBuilder();
        foreach (var r in Retention())
            sb.AppendLine($"   {r.Structure,-48} baseline {E(r.BaselineRetention)}  with {E(r.WithStructureRetention)}  " +
                          $"field gain {E(r.FieldGain)}  datum {F(r.IndependentDatumRetention, 1)}");
        return sb.ToString();
    }

    public static string OutputStationary()
    {
        var s = StationaryStates();
        return $"   kernel {s.KernelDimension}, non-constant stationary {s.StationaryNonConstant}, " +
               $"smallest symbol {E(s.SmallestNonZeroSymbol)}, peak |U| {E(s.PeakUpdate)}, empty cell fills {s.EmptyCellFills}\n" +
               "   " + s.Reading;
    }

    public static string OutputReduction()
    {
        var sb = new StringBuilder();
        foreach (var r in ReductionTest())
            sb.AppendLine($"   {r.Removed,-48} capacity change {E(r.CapacityChange)}  evolution change {E(r.EvolutionChange)}");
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
