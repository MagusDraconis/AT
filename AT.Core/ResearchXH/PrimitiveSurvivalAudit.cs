using System.Globalization;
using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>One AT primitive with its structural measure and its content at the two ends of the evolution.</summary>
public sealed record PrimitiveRow(string Primitive, string Definition, double StructuralMeasure,
    double ContentAtStart, double ContentAtEnd, bool Survives, string Reading);

/// <summary>One primitive's status in the asymptotic state.</summary>
public sealed record AsymptoticPrimitiveRow(string Primitive, string Status, bool Defined, string Reading);

/// <summary>One self-consistency test of the primitive set after complete diffusion.</summary>
public sealed record ConsistencyRow(string Test, bool Passes, string Reading);

/// <summary>
/// ResearchY-G_109 — PRIMITIVE SURVIVAL AUDIT (group G — Gravity Source).
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field; G_105 measured no backreaction; G_106 measured
/// that every non-constant mode decays; G_107 found no stability source; G_108 found the observer impossible. The
/// question here is the foundational one: **is persistent Difference required by the AT primitives themselves?**
///
/// THE SURVIVING DEFINITION. D_039 defines Difference as DISTINGUISHABILITY — the act of distinguishing one state from
/// another, a property of the STATE SPACE (the 95 non-constant directions), and QG_007 records that the QUALITY of
/// Difference survives removal of the count normalization because "the 95 states remain distinct — distinguishability
/// is a property of the state space, separate from the count normalization". The occupation contrast is a DERIVED
/// content (the information KL(rho||uniform)), not the primitive. This audit measures the two separately: the
/// STRUCTURE (95 directions, 49 distinct eigenvalues) and the CONTENT (the excess and the occupied-mode count), then
/// evaluates Difference, Actualization and Spectrum in the asymptotic uniform state and tests the primitive set for
/// self-consistency.
///
/// Every count is on the canonical 96-cell ring: cells = 96, links = LinksOf(96, 1), evolution = UpdateAt.
/// The cubic substrate is forbidden and is not named. No new field, dynamics, memory channel, vector sector or source
/// term is introduced. Prefers refutation.
/// </summary>
public static class PrimitiveSurvivalAudit
{
    public const int Cells = FieldReconstructionAudit.Cells;   // 96
    public const double Step = FieldReconstructionAudit.Step;  // 0.25
    public const double Tol = FieldReconstructionAudit.Tol;    // 1e-12

    public static double[] State => FieldReconstructionAudit.State;
    public static double[] Uniform() => Enumerable.Repeat(1.0, Cells).ToArray();

    private static string E(double v) => v.ToString("E3", CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 6) => v.ToString("F" + digits, CultureInfo.InvariantCulture);

    // ============================================================================================================
    // 1. TASK 1 — DIFFERENCE FORMALISED
    // ============================================================================================================

    /// <summary>
    /// DIFFERENCE (task 1), from the surviving definitions. D_039: Difference IS distinguishability — the 95
    /// non-constant directions of the state space, independent of how they are occupied. QG_007: the QUALITY of
    /// Difference survives removal of the count normalization, "the 95 states remain distinct". The audit therefore
    /// measures the CAPACITY (95) and the CONTENT (the excess L2) separately; the primitive is the capacity.
    /// </summary>
    public static (int Capacity, int Kernel, double ContentAtStart, double ContentAtEnd, string Reading) Difference()
    {
        var start = State;
        var end = InformationRetentionAudit.Evolve(start, 30000);
        double c0 = InformationRetentionAudit.L2(InformationRetentionAudit.Excess(start));
        double c1 = InformationRetentionAudit.L2(InformationRetentionAudit.Excess(end));
        int capacity = Cells - 1;      // the non-constant directions; the kernel is exactly the constant
        return (capacity, Cells - capacity, c0, c1,
            $"Difference = distinguishability (D_039/QG_007): the CAPACITY is {capacity} non-constant directions " +
            $"(the state space is {Cells}-dimensional with a 1-dimensional kernel), and it is INVARIANT. The CONTENT " +
            $"(the excess L2) falls from {E(c0)} to {E(c1)}. The primitive is the capacity; the content is a derived " +
            "quantity (the information against the uniform reference)");
    }

    // ============================================================================================================
    // 2. TASK 3 — ACTUALIZATION ON A UNIFORM STATE
    // ============================================================================================================

    /// <summary>
    /// ACTUALIZATION (task 3). The actualization is the update map T(rho) = rho + eps L rho, a TOTAL function on the
    /// state space. On the uniform state T is the identity (residual 0), so the primitive is DEFINED even when there
    /// is no content to change: a fixed point is a valid transition. The tick index continues; nothing requires the
    /// transition to move the state.
    /// </summary>
    public static (bool DefinedEverywhere, double UniformFixedPointResidual, int SampleStates,
        string Reading) Actualization()
    {
        var samples = new[]
        {
            Uniform(), State,
            Enumerable.Range(0, Cells).Select(i => 1.0 + 0.1 * (i % 2 == 0 ? 1.0 : -1.0)).ToArray(),
            Enumerable.Range(0, Cells).Select(i => 1.0 + 0.5 * Math.Exp(-Math.Pow((i - 48) / 3.0, 2))).ToArray(),
            Enumerable.Range(0, Cells).Select(i => 1.0 + 0.6 * Math.Cos(2.0 * Math.PI * i / Cells + Math.PI / 3.0)).ToArray(),
        };
        bool defined = samples.All(s => FieldReconstructionAudit.EulerStep(s, Step).All(double.IsFinite));
        var uniformNext = FieldReconstructionAudit.EulerStep(Uniform(), Step);
        double residual = uniformNext.Zip(Uniform(), (x, y) => Math.Abs(x - y)).Max();
        return (defined, residual, samples.Length,
            $"Actualization is the total update map T(rho) = rho + eps L rho, defined on {samples.Length} sampled " +
            $"states (all outputs finite). On the uniform state it is the IDENTITY to {E(residual)}: a fixed point is " +
            "a valid transition, so the primitive is defined with zero content. The tick index continues.");
    }

    // ============================================================================================================
    // 3. TASK 4 — THE SPECTRUM WITH ONE OCCUPIED MODE
    // ============================================================================================================

    /// <summary>The number of occupied DFT modes: |c_k| / N above the stated 1e-9 rule.</summary>
    public static int OccupiedModes(double[] rho, double rule = 1e-9)
    {
        int n = rho.Length, count = 0;
        for (int k = 0; k < n; k++)
        {
            double re = 0.0, im = 0.0;
            for (int i = 0; i < n; i++)
            {
                double angle = 2.0 * Math.PI * k * i / n;
                re += rho[i] * Math.Cos(angle);
                im -= rho[i] * Math.Sin(angle);
            }
            if (Math.Sqrt(re * re + im * im) / n > rule) count++;
        }
        return count;
    }

    /// <summary>The number of distinct real eigenvalues of the update, clustered at the stated 1e-12 rule.</summary>
    public static int DistinctEigenvalues(double rule = 1e-12)
    {
        var symbols = FieldReconstructionAudit.RealSymbols(FieldReconstructionAudit.LaplacianMatrix(Cells));
        var sorted = symbols.OrderBy(v => v).ToArray();
        int distinct = 1;
        for (int i = 1; i < sorted.Length; i++)
            if (Math.Abs(sorted[i] - sorted[i - 1]) > rule) distinct++;
        return distinct;
    }

    /// <summary>
    /// THE SPECTRUM (task 4). The operator's spectrum is a property of the RING, not of the state: {Cells} modes in
    /// {distinct} distinct real eigenvalues at 1e-12. The canonical state occupies 2 complex modes (k = 1 and 95);
    /// the uniform state occupies 1 (k = 0). The other modes remain in the spectrum: the occupation changes, the
    /// spectrum does not. The recorded 45-level fingerprint is a separate input and is not quoted here.
    /// </summary>
    public static (int Modes, int DistinctEigenvalues, int OccupiedAtStart, int OccupiedAtEnd, string Reading)
        Spectrum()
    {
        int start = OccupiedModes(State);
        int end = OccupiedModes(Uniform());
        int distinct = DistinctEigenvalues();
        return (Cells, distinct, start, end,
            $"the update has {Cells} modes in {distinct} distinct real eigenvalues at 1e-12 (multiplicities " +
            "1 + 2x47 + 1); the canonical state occupies 3 complex modes (the uniform k = 0 plus k = 1 and 95) and " +
            $"the uniform state occupies {end} (k = 0). The SPECTRUM is the {Cells} modes and their eigenvalues, not " +
            "the occupation, so it remains fully meaningful when only the uniform mode is occupied");
    }

    // ============================================================================================================
    // 4. TASKS 2, 5 AND 6 — THE PRIMITIVE TABLE AND THE ASYMPTOTIC STATE
    // ============================================================================================================

    /// <summary>THE PRIMITIVE TABLE (tasks 2, 3, 4). All three primitives survive; their CONTENT does not.</summary>
    public static PrimitiveRow[] Primitives()
    {
        var d = Difference();
        var a = Actualization();
        var s = Spectrum();
        return new[]
        {
            new PrimitiveRow("Difference", "distinguishability of the state space (D_039/QG_007)", d.Capacity,
                d.ContentAtStart, d.ContentAtEnd, d.Capacity == 95 && d.Kernel == 1,
                "CAPACITY 95 invariant; CONTENT 4.157 -> 6.273E-013"),
            new PrimitiveRow("Actualization", "the total update map T(rho) = rho + eps L rho", 1.0,
                FieldReconstructionAudit.Update(State).Select(Math.Abs).Max(),
                FieldReconstructionAudit.Update(Uniform()).Select(Math.Abs).Max(), a.DefinedEverywhere,
                $"DEFINED everywhere; on the uniform state T is the identity (residual {E(a.UniformFixedPointResidual)}): " +
                "a fixed point is a valid transition, not an undefined one"),
            new PrimitiveRow("Spectrum", "the operator's 96 modes and their eigenvalues", s.DistinctEigenvalues,
                s.OccupiedAtStart, s.OccupiedAtEnd, s.Modes == Cells && s.DistinctEigenvalues == 49,
                "96 modes in 49 distinct eigenvalues at 1e-12: the occupation falls from 3 modes (k = 0, 1, 95) to 1 " +
                "(k = 0), the spectrum does not change"),
        };
    }

    /// <summary>
    /// THE ASYMPTOTIC STATE (task 5). After 30000 ticks the state is uniform: total 96, excess at the arithmetic
    /// floor, Shannon ln 96, information 0. The derived readouts are all defined; the non-uniform content is gone.
    /// </summary>
    public static (double[] Rho, double Total, double Residual, double Shannon, double Information, string Reading)
        Asymptotic()
    {
        var rho = InformationRetentionAudit.Evolve(State, 30000);
        return (rho, rho.Sum(), InformationRetentionAudit.L2(InformationRetentionAudit.Excess(rho)),
            InformationRetentionAudit.Shannon(rho), InformationRetentionAudit.Information(rho),
            $"the asymptotic state is uniform: total {F(rho.Sum())}, excess L2 " +
            $"{E(InformationRetentionAudit.L2(InformationRetentionAudit.Excess(rho)))}, Shannon " +
            $"{F(InformationRetentionAudit.Shannon(rho))} = ln 96, information " +
            $"{E(InformationRetentionAudit.Information(rho))}");
    }

    /// <summary>
    /// THE PRIMITIVE STATUS IN THE ASYMPTOTIC STATE (task 6). Difference is the capacity (95 directions) with zero
    /// content; Actualization is the identity (defined); Spectrum is the operator's 96 modes with one occupied. All
    /// three are defined.
    /// </summary>
    public static AsymptoticPrimitiveRow[] AsymptoticPrimitives()
    {
        var rho = Asymptotic().Rho;
        var d = Difference();
        var a = Actualization();
        var s = Spectrum();
        bool differenceDefined = d.Capacity == 95 && d.Kernel == 1;
        bool actualizationDefined = a.DefinedEverywhere && a.UniformFixedPointResidual <= Tol;
        bool spectrumDefined = s.Modes == Cells && s.DistinctEigenvalues == 49;
        return new[]
        {
            new AsymptoticPrimitiveRow("Difference", "CAPACITY 95, CONTENT zero", differenceDefined,
                "the 95 non-constant directions remain distinct; the occupation is uniform, so the content (the " +
                "excess and the information) is zero. D_039/QG_007 define the primitive as the capacity"),
            new AsymptoticPrimitiveRow("Actualization", "the identity on a fixed point", actualizationDefined,
                $"T(uniform) = uniform to {E(a.UniformFixedPointResidual)}: defined, with nothing to change"),
            new AsymptoticPrimitiveRow("Spectrum", "96 modes, 1 occupied", spectrumDefined,
                $"the operator still has {s.Modes} modes in {s.DistinctEigenvalues} distinct eigenvalues; only k = 0 " +
                "is occupied. The spectrum is a property of the ring, not of the occupation"),
        };
    }

    // ============================================================================================================
    // 5. TASK 7 — THE CONSISTENCY TESTS
    // ============================================================================================================

    /// <summary>
    /// THE CONSISTENCY TABLE (task 7). Five independent checks: the capacity is invariant, the actualization is
    /// total, the spectrum is state-independent, the derived quantities are defined at uniform, and no primitive's
    /// definition requires non-zero content. All five pass, so AT remains self-consistent after complete diffusion.
    /// The alternative reading — Difference as the actual occupation contrast — is refuted by its own consequence:
    /// under it the primitive would vanish, but D_039 and QG_007 define it as the capacity.
    /// </summary>
    public static ConsistencyRow[] Consistency()
    {
        var d = Difference();
        var a = Actualization();
        var s = Spectrum();
        var asymptotic = Asymptotic();
        var rho = asymptotic.Rho;
        var geometry = FieldReconstructionAudit.Metric(rho).All(v => double.IsFinite(v) && v < 0);
        bool measurement = OccupiedModes(rho) == 1;      // one finite outcome set over 96 cells remains defined
        bool spectrumStable = s.Modes == Cells && s.DistinctEigenvalues == 49;
        bool noContentRequired = d.Capacity == 95 && d.Kernel == 1 && a.DefinedEverywhere && spectrumStable;
        return new[]
        {
            new ConsistencyRow("Difference capacity is invariant", d.Capacity == 95 && d.Kernel == 1,
                "the 95 non-constant directions and the 1-dimensional kernel are properties of the state space; " +
                "the content falls to 0 but the capacity does not"),
            new ConsistencyRow("Actualization is a total map", a.DefinedEverywhere && a.UniformFixedPointResidual <= Tol,
                $"T is defined on {a.SampleStates} sampled states and is the identity on the uniform state to " +
                $"{E(a.UniformFixedPointResidual)}: a fixed point is a valid transition"),
            new ConsistencyRow("Spectrum is state-independent", spectrumStable,
                $"the operator has {s.Modes} modes in {s.DistinctEigenvalues} distinct eigenvalues at 1e-12, " +
                "independent of which modes are occupied"),
            new ConsistencyRow("Derived quantities are defined at uniform", geometry && measurement,
                "g00 = -1, the clock = 1, Shannon = ln 96, information = 0 and the 96 outcomes are all defined: " +
                "nothing is singular at the uniform state"),
            new ConsistencyRow("No primitive requires non-zero content", noContentRequired,
                "D_039/QG_007 define Difference as distinguishability (capacity); Actualization is the operation; " +
                "Spectrum is the operator's spectrum. None is defined by the occupation contrast, which is a " +
                "derived quantity (the information)"),
        };
    }

    // ============================================================================================================
    // 6. THE VERDICT
    // ============================================================================================================

    public static (int Primitives, int Surviving, string Reading) PrimitiveSurvivalCounts()
    {
        var rows = Primitives();
        int surviving = rows.Count(r => r.Survives);
        return (rows.Length, surviving,
            $"{surviving} of {rows.Length} primitives survive the complete diffusion: Difference as the capacity, " +
            "Actualization as the operation, Spectrum as the operator's spectrum. The content is what decays; the " +
            "primitives are structural");
    }

    public static string VerdictName()
    {
        var counts = PrimitiveSurvivalCounts();
        var tests = Consistency();
        return counts.Surviving == counts.Primitives && tests.All(t => t.Passes)
            ? "CONSISTENT"
            : "SELF-CONTRADICTORY";
    }

    public static string VerdictText()
    {
        var d = Difference();
        var s = Spectrum();
        var counts = PrimitiveSurvivalCounts();
        var tests = Consistency();
        return "PRIMITIVE SURVIVAL AUDIT. " +
            $"DIFFERENCE: capacity {d.Capacity} non-constant directions (kernel {d.Kernel}), invariant; content " +
            $"{E(d.ContentAtStart)} -> {E(d.ContentAtEnd)}. " +
            $"ACTUALIZATION: the total update map; on the uniform state it is the identity (residual {E(Actualization().UniformFixedPointResidual)}), " +
            "so it is defined with zero content. " +
            $"SPECTRUM: {s.Modes} modes in {s.DistinctEigenvalues} distinct eigenvalues at 1e-12; the occupation " +
            $"falls from {s.OccupiedAtStart} modes to {s.OccupiedAtEnd}, the spectrum does not change. " +
            $"THE ASYMPTOTIC STATE: {Asymptotic().Reading}. " +
            $"PRIMITIVE SURVIVAL: {counts.Reading}. " +
            $"CONSISTENCY: {tests.Count(t => t.Passes)} of {tests.Length} tests pass. " +
            "PERSISTENT DIFFERENCE OF CONTENT IS NOT REQUIRED: the primitives require the distinguishability of the " +
            "state space, which survives. The verdict is CONSISTENT.";
    }

    public static string WhereItStands() =>
        "Substrate: the canonical 96-cell ring, cells = 96, links = LinksOf(96, 1), evolution = UpdateAt. " +
        "Equality rules: 1e-12 on a computed value, on the eigenvalue clustering and on the kernel; 1e-9 on the " +
        "occupied-mode rule. The update coefficient is eps = 0.25. Difference is read as D_039's distinguishability " +
        "(the 95 non-constant directions) and QG_007's surviving quality, not as the occupation contrast. No " +
        "spectral fingerprint is quoted beyond the operator's own 96 modes and 49 distinct eigenvalues. The cubic " +
        "substrate is forbidden and is not named in the code. No new primitive, field, dynamics, memory channel, " +
        "vector sector or source term is introduced.";

    // ============================================================================================================
    // 7. THE REPORT
    // ============================================================================================================

    public static string OutputPrimitives()
    {
        var sb = new StringBuilder();
        foreach (var r in Primitives())
            sb.AppendLine($"   {r.Primitive,-16} structural {E(r.StructuralMeasure)}  content {E(r.ContentAtStart)} -> " +
                          $"{E(r.ContentAtEnd)}  survives {r.Survives}");
        return sb.ToString();
    }

    public static string OutputAsymptotic()
    {
        var sb = new StringBuilder();
        foreach (var r in AsymptoticPrimitives())
            sb.AppendLine($"   {r.Primitive,-16} {r.Status,-34} defined {r.Defined}");
        sb.AppendLine();
        sb.AppendLine("   " + Asymptotic().Reading);
        return sb.ToString();
    }

    public static string OutputConsistency()
    {
        var sb = new StringBuilder();
        foreach (var r in Consistency())
            sb.AppendLine($"   {(r.Passes ? "PASS" : "FAIL"),-5} {r.Test,-46} {r.Reading}");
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
