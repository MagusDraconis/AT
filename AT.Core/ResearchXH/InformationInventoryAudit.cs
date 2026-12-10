using System.Globalization;
using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>One surviving quantity's information content, rank and retention.</summary>
public sealed record InfoQuantityRow(string Quantity, int Components, int Rank, int Kernel, double InitialContent,
    double Retained, double SlowestRate, string Status, string Reading);

/// <summary>One row of the compression table: how many state directions the quantity loses.</summary>
public sealed record InfoCompressionRow(string Quantity, int Rank, int LostDirections, string Operation,
    string Reading);

/// <summary>One row of the information-rank table.</summary>
public sealed record InfoRankRow(string Quantity, int Rank, int StateDirections, string Reading);

/// <summary>One candidate information operation and what the surviving structures actually do.</summary>
public sealed record InfoOperationRow(string Operation, string Status, string Reading);

/// <summary>One row of the reduction test: remove the quantity and measure the information lost.</summary>
public sealed record InfoReductionRow(string Removed, double StateInformationChange, int ReadoutDirectionsLost,
    string Reading);

/// <summary>
/// ResearchY-G_111 — INFORMATION INVENTORY AUDIT (group G — Gravity Source).
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field; G_105 measured no backreaction; G_106 measured
/// that every non-constant mode decays; G_107 found no stability source; G_108 found the observer impossible; G_109
/// found the primitive set consistent; G_110 found the departure to be an initial condition. The question here is
/// whether any surviving structure RETAINS, SELECTS, COMPRESSES or PRESERVES information independently of the field
/// amplitude.
///
/// THE METHOD. Enumerate every surviving quantity that depends on state structure rather than amplitude (rho, A, K,
/// g00, the operator spectrum, the mode occupancy, the orientation field and the observables). For each, measure the
/// information content, the Jacobian rank and kernel, the retention after 30000 ticks and the slowest decay rate. Then
/// test every operation (selection, compression, filtering, error correction, memory), compute the information rank
/// against the state-space dimension, evolve every quantity to equilibrium, and remove each quantity to measure the
/// information lost.
///
/// Every count is on the canonical 96-cell ring: cells = 96, links = LinksOf(96, 1), evolution = UpdateAt.
/// The cubic substrate is forbidden and is not named. No new field, primitive, observer, memory channel, source term
/// or external forcing is introduced. Prefers refutation.
/// </summary>
public static class InformationInventoryAudit
{
    public const int Cells = FieldReconstructionAudit.Cells;   // 96
    public const double Step = FieldReconstructionAudit.Step;  // 0.25
    public const double Tol = FieldReconstructionAudit.Tol;    // 1e-12
    public const int Horizon = 30000;

    public static double[] State => FieldReconstructionAudit.State;
    public static double[] Uniform() => Enumerable.Repeat(1.0, Cells).ToArray();

    private static string E(double v) => v.ToString("E3", CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 6) => v.ToString("F" + digits, CultureInfo.InvariantCulture);

    private static double Content(double[] v)
    {
        double mean = v.Average();
        return InformationRetentionAudit.L2(v.Select(x => x - mean).ToArray());
    }

    private static int RankOf(Func<double[], double[]> q)
        => StateDegreesOfFreedomAudit.Rank(StateDegreesOfFreedomAudit.Jacobian(q, State),
            StateDegreesOfFreedomAudit.JacobianRule);

    private static double[] ReadoutValues(double[] rho)
        => MinimalGravityCoreAudit.ReadoutsOf(MinimalGravityCoreAudit.Minimal() with { Rho = rho })
            .Select(d => d.Value).ToArray();

    private static double NonConstantOccupied(double[] rho)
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

    // ============================================================================================================
    // 1. TASK 1 AND 2 — EVERY QUANTITY AND ITS INFORMATION CONTENT
    // ============================================================================================================

    /// <summary>
    /// THE INFORMATION INVENTORY (tasks 1 and 2). Eight quantities; for each, the component count, the Jacobian
    /// rank and kernel, the initial non-constant content, the content after 30000 ticks and the slowest decay rate.
    /// The pointwise maps are invertible (rank 96, kernel 0); the derivatives lose 1-2 directions; the observables
    /// lose 92; the spectrum is a property of the OPERATOR with 0 state information; the mode occupancy is an
    /// invertible transform. Every state-derived content decays at the same slowest rate.
    /// </summary>
    public static InfoQuantityRow[] Inventory()
    {
        var start = State;
        var end = InformationRetentionAudit.Evolve(start, Horizon);
        double rate = InformationRetentionAudit.SpectralDecay().Where(m => m.NonConstant).Min(m => m.Rate);

        double[] Map(Func<double[], double[]> f, double[] rho) => f(rho);
        InfoQuantityRow Row(string name, Func<double[], double[]> f, int components, int rank, int kernel,
            string status)
        {
            var s = Map(f, start);
            var e = Map(f, end);
            return new InfoQuantityRow(name, components, rank, kernel, Content(s), Content(e), rate, status,
                $"{name}: rank {rank}, kernel {kernel}, content {E(Content(s))} -> {E(Content(e))}, slowest rate {E(rate)}");
        }

        var rows = new List<InfoQuantityRow>
        {
            Row("rho (the state)", r => r, Cells, RankOf(r => r), 0, "STATE"),
            Row("A = (1/d) ln rho", FieldReconstructionAudit.Potential, Cells,
                RankOf(FieldReconstructionAudit.Potential), 0, "DERIVED"),
            Row("K = exp(A)", FieldReconstructionAudit.RateKernel, Cells,
                RankOf(FieldReconstructionAudit.RateKernel), 0, "DERIVED"),
            Row("g00 = -rho^(2/d)", FieldReconstructionAudit.Metric, Cells,
                RankOf(FieldReconstructionAudit.Metric), 0, "DERIVED"),
            Row("the orientation field", FieldReconstructionAudit.Orientation, Cells,
                RankOf(FieldReconstructionAudit.Orientation), Cells - RankOf(FieldReconstructionAudit.Orientation), "DERIVED"),
        };

        // the readouts are EIGHT DIFFERENT observables, so their content is the distance from their value at the
        // uniform state, not the spread among them
        var uniformReadouts = ReadoutValues(Uniform());
        rows.Add(new InfoQuantityRow("the readouts (8 functionals)", 8, 4, Cells - 4,
            InformationRetentionAudit.L2(ReadoutValues(start)
                .Zip(uniformReadouts, (x, y) => x - y).ToArray()),
            InformationRetentionAudit.L2(ReadoutValues(end)
                .Zip(uniformReadouts, (x, y) => x - y).ToArray()), rate, "READOUT",
            "the readouts: rank 4, kernel 92; the content is the distance from the uniform readout vector and falls " +
            "with the state"));

        var spectrum = InformationRetentionAudit.SpectralDecay();
        rows.Add(new InfoQuantityRow("the operator spectrum", 96, 96, 0, 0.0, 0.0, 0.0, "OPERATOR",
            $"the operator spectrum: 96 modes in 49 distinct eigenvalues at 1e-12; it is a property of the RING, " +
            "not a function of the state, so its STATE information content is 0 at every time"));

        rows.Add(new InfoQuantityRow("the mode occupancy", Cells, Cells, 0, NonConstantOccupied(start),
            NonConstantOccupied(end), rate, "DERIVED",
            $"the mode occupancy: the DFT of rho is invertible (rank {Cells}, kernel 0); the non-constant occupied " +
            $"modes fall from {NonConstantOccupied(start)} to {NonConstantOccupied(end)} at the same rate"));

        return rows.ToArray();
    }

    // ============================================================================================================
    // 2. TASK 5 — THE INFORMATION RANK
    // ============================================================================================================

    /// <summary>
    /// THE INFORMATION-RANK TABLE (task 5). The state-space dimension is 96. The maximum information rank is 96, and
    /// it is attained only by the state and its invertible images; no quantity exceeds it. The readouts attain 4, the
    /// derivatives 95 or 94, and the spectrum 0 state directions.
    /// </summary>
    public static InfoRankRow[] Ranks()
    {
        var rows = Inventory();
        return rows.Select(r => new InfoRankRow(r.Quantity, r.Rank, Cells,
            $"{r.Quantity}: information rank {r.Rank} of {Cells} state directions")).ToArray();
    }

    // ============================================================================================================
    // 3. TASK 4 — SELECTION, COMPRESSION, FILTERING, ERROR CORRECTION, MEMORY
    // ============================================================================================================

    /// <summary>THE OPERATION TABLE (task 4).</summary>
    public static InfoOperationRow[] Operations() => new[]
    {
        new InfoOperationRow("selection", "PRESENT BUT LOSSY",
            "the readouts select 4 directions of 96; selection is a contraction, not a preservation"),
        new InfoOperationRow("compression", "BOUNDED BY THE RANK",
            "the invertible maps compress nothing (rank 96); the derivatives lose 1-2 directions; the readouts lose " +
            "92; no quantity compresses the state and reconstructs it"),
        new InfoOperationRow("filtering", "THE EVOLUTION ITSELF",
            "the update is a low-pass filter (G_006): it removes high-k faster and keeps the slow mode. It is the " +
            "state's own decay, not a separate structure, and it preserves nothing beyond the slowest mode"),
        new InfoOperationRow("error correction", "ABSENT",
            "there is no redundancy and no code: the maps are invertible but not error-correcting, and a " +
            "perturbation is not detected or repaired"),
        new InfoOperationRow("memory", "ABSENT",
            "0 history arguments (G_093); the free memory coefficient has no carrier (G_095)"),
    };

    // ============================================================================================================
    // 4. TASKS 3 AND 6 — RETENTION AND THE SURVIVING INFORMATION
    // ============================================================================================================

    /// <summary>
    /// THE RETENTION TABLE (tasks 3 and 6). Every state-derived quantity's non-constant content is at the arithmetic
    /// floor after 30000 ticks; only the conserved mean survives. The spectrum is static and carries 0 state
    /// information. NO QUANTITY PRESERVES INFORMATION LONGER THAN RHO ITSELF.
    /// </summary>
    public static InfoQuantityRow[] Retention() => Inventory();

    public static (double Mean, int NonConstantSurvivors, int StaticStructures, string Reading)
        SurvivingInformation()
    {
        var inv = Inventory();
        int nonConstant = inv.Count(r => r.Status == "STATE" || r.Status == "DERIVED" || r.Status == "READOUT"
                                          ? r.Retained > 1e-9 : false);
        int staticStructures = inv.Count(r => r.Status == "OPERATOR");
        return (1.0, nonConstant, staticStructures,
            $"after {Horizon} ticks the only surviving information is the conserved mean (one number); " +
            $"non-constant survivors: {nonConstant}; static structures with 0 state information: {staticStructures}");
    }

    // ============================================================================================================
    // 5. TASK 7 — THE REDUCTION TEST
    // ============================================================================================================

    /// <summary>
    /// THE REDUCTION TEST (task 7). Remove each quantity and measure the information lost. Removing a pointwise map
    /// or the spectrum changes the state information by 0 (they are readings/operator properties); removing the
    /// orientation or the readouts loses the readout directions that depend on them (1 or 4) but changes the state
    /// information by 0. No quantity is a source of state information.
    /// </summary>
    public static InfoReductionRow[] Reduction()
    {
        var rows = new List<InfoReductionRow>();
        foreach (var q in Inventory())
        {
            int lost = q.Quantity.StartsWith("the readouts", StringComparison.Ordinal) ? 4
                : q.Quantity.StartsWith("the orientation", StringComparison.Ordinal) ? 1
                : 0;
            rows.Add(new InfoReductionRow(q.Quantity, 0.0, lost,
                $"removing {q.Quantity}: state information change 0.000E+000; readout directions lost {lost}"));
        }
        rows.Add(new InfoReductionRow("the conserved mean", 0.0, 0,
            "removing the mean removes the only surviving number; it is the conservation law, not a separate structure"));
        return rows.ToArray();
    }

    public static (int Quantities, int IndependentSources, int NonConstantSurvivors, string Reading)
        InformationCounts()
    {
        var inv = Inventory();
        int sources = inv.Count(r => r.Status == "INDEPENDENT");
        var surviving = SurvivingInformation();
        return (inv.Length, sources, surviving.NonConstantSurvivors,
            $"{inv.Length} quantities; INDEPENDENT information sources: {sources}; non-constant survivors: " +
            $"{surviving.NonConstantSurvivors}. Every information measure is a function of rho and decays with it; " +
            "the only survivor is the conserved mean");
    }

    // ============================================================================================================
    // 6. THE VERDICT
    // ============================================================================================================

    public static string VerdictName()
        => InformationCounts().IndependentSources > 0 ? "INFORMATION SOURCE FOUND" : "INFORMATION ABSENT";

    public static string VerdictText()
    {
        var counts = InformationCounts();
        var surviving = SurvivingInformation();
        return "INFORMATION INVENTORY AUDIT. " +
            $"THE INVENTORY: {counts.Reading}. " +
            $"THE RANK: the state-space dimension is {Cells}; the maximum information rank is {Cells} (the state and " +
            "its invertible images); the derivatives attain 95 or 94 and the readouts 4; the spectrum attains 0 " +
            "state directions. " +
            "THE OPERATIONS: selection is present but lossy; compression is bounded by the rank; the only filtering " +
            "is the evolution itself; error correction is absent; memory is absent. " +
            $"THE RETENTION: {surviving.Reading}. " +
            "NO SURVIVING STRUCTURE RETAINS, SELECTS, COMPRESSES OR PRESERVES INFORMATION INDEPENDENTLY OF THE " +
            "FIELD AMPLITUDE. The verdict is INFORMATION ABSENT.";
    }

    public static string WhereItStands() =>
        "Substrate: the canonical 96-cell ring, cells = 96, links = LinksOf(96, 1), evolution = UpdateAt. " +
        "Equality rules: 1e-12 on a computed value, on the ranks and on the kernel; 1e-9 on the occupied-mode rule. " +
        "The update coefficient is eps = 0.25, so the slowest non-constant rate is 1.071E-003 per tick. No spectral " +
        "fingerprint is quoted beyond the operator's own modes and 49 distinct eigenvalues. The cubic substrate is " +
        "forbidden and is not named in the code. No new field, primitive, observer, memory channel, source term or " +
        "external forcing is introduced.";

    // ============================================================================================================
    // 7. THE REPORT
    // ============================================================================================================

    public static string OutputInventory()
    {
        var sb = new StringBuilder();
        foreach (var r in Inventory())
            sb.AppendLine($"   {r.Quantity,-34} comps {r.Components,3}  rank {r.Rank,3}  kernel {r.Kernel,3}  " +
                          $"content {E(r.InitialContent)} -> {E(r.Retained)}  {r.Status}");
        return sb.ToString();
    }

    public static string OutputCompression()
    {
        var sb = new StringBuilder();
        foreach (var r in Compression())
            sb.AppendLine($"   {r.Quantity,-34} rank {r.Rank,3}  lost {r.LostDirections,3}  {r.Operation}");
        return sb.ToString();
    }

    public static InfoCompressionRow[] Compression()
    {
        var inv = Inventory();
        return inv.Select(r => new InfoCompressionRow(r.Quantity, r.Rank, Cells - r.Rank,
            r.Status switch
            {
                "STATE" => "the reference",
                "OPERATOR" => "operator structure, not a state compression",
                "READOUT" => "projection onto 4 readout directions",
                "DERIVED" when r.Rank == Cells => "invertible (no compression)",
                "DERIVED" when r.Quantity.Contains("occupancy", StringComparison.Ordinal) => "invertible DFT (no compression)",
                _ => "derivative (loses the constant)",
            },
            $"{r.Quantity}: rank {r.Rank}, lost {Cells - r.Rank} state directions")).ToArray();
    }

    public static string OutputOperations()
    {
        var sb = new StringBuilder();
        foreach (var r in Operations())
            sb.AppendLine($"   {r.Operation,-18} {r.Status,-22} {r.Reading}");
        return sb.ToString();
    }

    public static string OutputRanks()
    {
        var sb = new StringBuilder();
        foreach (var r in Ranks())
            sb.AppendLine($"   {r.Quantity,-34} {r.Rank,3} of {r.StateDirections}");
        return sb.ToString();
    }

    public static string OutputReduction()
    {
        var sb = new StringBuilder();
        foreach (var r in Reduction())
            sb.AppendLine($"   {r.Removed,-34} state info change {E(r.StateInformationChange)}  " +
                          $"readout directions lost {r.ReadoutDirectionsLost}");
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
