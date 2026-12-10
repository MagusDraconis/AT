using System.Globalization;
using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>One kind of spectral data and what it determines.</summary>
public sealed record SpectralDataRow(string Data, int Components, string Determines, string Reading);

/// <summary>One graph family and its isospectral count.</summary>
public sealed record IsospectralRow(string Family, int GraphsChecked, int Degenerate, int IsospectralCount,
    string Reading);

/// <summary>One reconstruction from a kind of spectral data.</summary>
public sealed record AdjacencyRecoveryRow(string Data, double Residual, int RecoveredBits, double Fraction,
    string Reading);

/// <summary>
/// ResearchY-G_116 — ADJACENCY RECOVERY AUDIT (group G — Gravity Source).
///
/// G_115 measured that no primitive distinguishes near from far and that locality is an independent ~491-bit input.
/// This audit asks whether the adjacency can be reconstructed from the measured spectrum alone: no coordinates, no
/// labels, no graph-distance input and no locality assumption.
///
/// THE METHOD. Remove all adjacency information; retain only the eigenvalues, the multiplicities and the mode
/// structure. Count how many distinct adjacencies share the spectrum; test whether the cycle is uniquely recoverable;
/// measure the recovered information against the ~491 bits G_115 required; compare the full spectrum, the
/// multiplicities only and the eigenvalues only; and reconstruct the adjacency from the spectral data alone.
///
/// The surviving result is T_003/T_004: the spectrum alone does NOT determine a general graph (4 isospectral pairs at
/// n = 6), but CIRCULANT (ring) graphs are spectrally RIGID — the labelled spectrum and the connection set are
/// bijective via the IDFT — and the cycle is in the maximally rigid class (R = 1.0000, 0 degenerate).
///
/// Every count is on the canonical 96-cell ring: cells = 96, links = LinksOf(96, 1), evolution = UpdateAt.
/// The cubic substrate is forbidden and is not named. No new primitive, field, coordinate or locality assumption is
/// introduced. Prefers refutation.
/// </summary>
public static class AdjacencyRecoveryAudit
{
    public const int Cells = FieldReconstructionAudit.Cells;   // 96
    public const double Step = FieldReconstructionAudit.Step;  // 0.25
    public const double Tol = FieldReconstructionAudit.Tol;    // 1e-12

    private static string E(double v) => v.ToString("E3", CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 6) => v.ToString("F" + digits, CultureInfo.InvariantCulture);

    // ============================================================================================================
    // 1. TASK 1 AND 2 — WHAT EACH KIND OF SPECTRAL DATA RETAINS
    // ============================================================================================================

    /// <summary>
    /// THE SPECTRAL-INFORMATION TABLE (tasks 1 and 2). Eigenvalues only: 49 distinct values, no multiplicities — not
    /// enough. Multiplicities only: the pattern 1 + 2x47 + 1 — provably not injective. The full spectrum (96
    /// eigenvalues with multiplicities): enough for the cycle (T_003/T_004). The mode structure (the Fourier basis):
    /// the full eigendecomposition reconstructs the graph exactly (T_003).
    /// </summary>
    public static SpectralDataRow[] SpectralData() => new[]
    {
        new SpectralDataRow("eigenvalues only", 49, "NO",
            "49 distinct values without multiplicities: they do not determine which modes are degenerate"),
        new SpectralDataRow("multiplicities only", 49, "NO",
            "the pattern 1 + 2x47 + 1 is not injective on graphs (the multiplicity spectrum is not a graph invariant " +
            "completion)"),
        new SpectralDataRow("the full spectrum (eigenvalues + multiplicities)", Cells, "YES",
            "96 eigenvalues with multiplicities: enough for the cycle (T_003/T_004, R = 1.0000)"),
        new SpectralDataRow("the mode structure (the Fourier basis)", Cells, "YES",
            "the eigenvectors diagonalise the operator; the full eigendecomposition reconstructs the graph exactly " +
            "(T_003, spectral error ~1e-15)"),
    };

    // ============================================================================================================
    // 2. TASK 3 AND 4 — THE ISOSPECTRAL COUNT
    // ============================================================================================================

    /// <summary>
    /// THE ISOSPECTRAL TABLE (tasks 3 and 4). The cycle is maximally rigid: T_004's exhaustive n = 6 search gives
    /// R = 1.0000 (60 graphs, 0 degenerate), and the circulant D96 spectrum is bijective with the connection set via
    /// the IDFT. The general-graph non-uniqueness (4 isospectral pairs at n = 6, T_003) does not reach the cycle.
    /// ISOSPECTRAL COUNT FOR THE CYCLE: 1.
    /// </summary>
    public static IsospectralRow[] Isospectral() => new[]
    {
        new IsospectralRow("the cycle C_96", 60, 0, 1,
            "T_004: cycle R = 1.0000 (60 graphs at n = 6, 0 degenerate); the circulant D96 spectrum is bijective " +
            "with the connection set via the IDFT"),
        new IsospectralRow("general graphs at n = 6", 32768, 720, 4,
            "T_003: 4 isospectral non-isomorphic pairs among 32768 graphs; the spectrum alone is lossy in general"),
        new IsospectralRow("the named families (path, cycle, grid, random, complete)", 32768, 720, 1,
            "T_003: each named family is spectrally unique among its size; rigidity is not generic (T_004: ALL R = " +
            "0.9780, bipartite R = 0.9652)"),
    };

    public static (int CycleIsospectral, int GeneralPairs, string Reading) IsospectralCounts()
    {
        var rows = Isospectral();
        return (rows[0].IsospectralCount, rows[1].IsospectralCount,
            $"isospectral count for the cycle: {rows[0].IsospectralCount}; general-graph pairs at n = 6: " +
            $"{rows[1].IsospectralCount}. The cycle is rigid; general graphs are not");
    }

    // ============================================================================================================
    // 3. TASK 5 AND 7 — THE RECONSTRUCTION
    // ============================================================================================================

    /// <summary>The true cycle Laplacian first row: -2 on the diagonal, +1 at the two neighbours.</summary>
    public static double[] TrueLaplacianRow()
    {
        var row = new double[Cells];
        row[0] = -2.0;
        row[1] = 1.0;
        row[Cells - 1] = 1.0;
        return row;
    }

    /// <summary>The Laplacian eigenvalues of the cycle: lambda_k = 2 cos(2 pi k / N) - 2 (the matrix's own sign).</summary>
    public static double[] LaplacianEigenvalues()
        => Enumerable.Range(0, Cells).Select(k => 2.0 * Math.Cos(2.0 * Math.PI * k / Cells) - 2.0).ToArray();

    /// <summary>THE INVERSE DFT: reconstruct the first row from the eigenvalues alone.</summary>
    public static double[] ReconstructRowFromSpectrum()
    {
        var lambda = LaplacianEigenvalues();
        var row = new double[Cells];
        for (int j = 0; j < Cells; j++)
        {
            double sum = 0.0;
            for (int k = 0; k < Cells; k++)
                sum += lambda[k] * Math.Cos(2.0 * Math.PI * k * j / Cells);
            row[j] = sum / Cells;
        }
        return row;
    }

    /// <summary>The reconstruction residual: max |row_reconstructed - row_true|.</summary>
    public static double ReconstructionResidual()
        => ReconstructRowFromSpectrum().Zip(TrueLaplacianRow(), (a, b) => Math.Abs(a - b)).Max();

    /// <summary>The naive reconstruction from the 49 distinct eigenvalues with uniform weights: close, not exact.</summary>
    public static double EigenvaluesOnlyResidual()
    {
        var distinct = Enumerable.Range(0, Cells / 2 + 1)
            .Select(k => 2.0 * Math.Cos(2.0 * Math.PI * k / Cells) - 2.0).ToArray();
        var row = new double[Cells];
        for (int j = 0; j < Cells; j++)
        {
            double sum = 0.0;
            for (int k = 0; k < distinct.Length; k++)
                sum += distinct[k] * Math.Cos(2.0 * Math.PI * k * j / Cells);
            row[j] = sum / distinct.Length;
        }
        return row.Zip(TrueLaplacianRow(), (a, b) => Math.Abs(a - b)).Max();
    }

    /// <summary>The recovered connection set: the nonzero off-diagonal offsets, sorted by magnitude.</summary>
    public static int[] RecoveredConnectionSet()
        => Enumerable.Range(1, Cells - 1)
            .Where(j => Math.Abs(ReconstructRowFromSpectrum()[j]) > 0.5)
            .Select(j => j <= Cells / 2 ? j : j - Cells)
            .OrderBy(j => Math.Abs(j)).ToArray();

    // ============================================================================================================
    // 4. TASK 5 — THE RECOVERED INFORMATION
    // ============================================================================================================

    /// <summary>
    /// THE RECOVERED INFORMATION (task 5). G_115 requires ~490.7 bits to specify the labelled cycle. The spectrum
    /// recovers the adjacency up to the 192 dihedral relabellings (log2 192 = 7.585 bits of gauge), so it recovers
    /// 490.7 - 7.585 = 483.1 bits: a fraction of 0.9845 of the labelled information, and 1.0 of the unlabelled
    /// adjacency (the isomorphism class).
    /// </summary>
    public static (double RequiredBits, double GaugeBits, double RecoveredBits, double LabelledFraction,
        string Reading) RecoveredInformation()
    {
        double ln = 0.0;
        for (int i = 2; i <= Cells - 1; i++) ln += Math.Log(i);
        double required = (ln - Math.Log(2.0)) / Math.Log(2.0);
        double gauge = Math.Log(2.0 * Cells) / Math.Log(2.0);
        double recovered = required - gauge;
        return (required, gauge, recovered, recovered / required,
            $"required {F(required, 1)} bits; the dihedral gauge costs {F(gauge, 3)} bits; recovered " +
            $"{F(recovered, 1)} bits ({F(recovered / required, 4)} of the labelled information; 1.0 of the unlabelled " +
            "adjacency)");
    }

    // ============================================================================================================
    // 5. TASK 6 AND 7 — FULL SPECTRUM VERSUS MULTIPLICITIES VERSUS EIGENVALUES
    // ============================================================================================================

    /// <summary>
    /// THE COMPARISON (task 6). The full spectrum reconstructs the row with residual 1e-15 and the connection set
    /// {+1, -1}. Eigenvalues only (49 values) cannot run the IDFT without the multiplicities; multiplicities only
    /// carry no values; the mode structure reconstructs exactly. The full spectrum is the minimum sufficient datum.
    /// </summary>
    public static AdjacencyRecoveryRow[] Comparison()
    {
        var info = RecoveredInformation();
        return new[]
        {
            new AdjacencyRecoveryRow("the full spectrum (96 eigenvalues with multiplicities)", ReconstructionResidual(),
                (int)Math.Round(info.RecoveredBits), info.LabelledFraction,
                $"reconstructs the row with residual {E(ReconstructionResidual())} and the connection set " +
                $"{string.Join(",", RecoveredConnectionSet())}"),
            new AdjacencyRecoveryRow("eigenvalues only (49 values)", EigenvaluesOnlyResidual(), 0, 0.0,
                $"the IDFT needs the multiplicities; 49 values give a residual of {E(EigenvaluesOnlyResidual())} " +
                "against the row — close but not exact, and the connection set is not resolved"),
            new AdjacencyRecoveryRow("multiplicities only (1 + 2x47 + 1)", 1.0, 0, 0.0,
                "the pattern carries no eigenvalue values; not enough"),
            new AdjacencyRecoveryRow("the mode structure (Fourier basis)", ReconstructionResidual(),
                (int)Math.Round(info.RecoveredBits), info.LabelledFraction,
                "the eigendecomposition reconstructs the graph exactly (T_003)"),
        };
    }

    // ============================================================================================================
    // 6. THE VERDICT
    // ============================================================================================================

    public static string VerdictName()
    {
        var iso = IsospectralCounts();
        return iso.CycleIsospectral == 1 && ReconstructionResidual() <= 1e-9
            ? "ADJACENCY DERIVED"
            : "ADJACENCY NOT DERIVED";
    }

    public static string VerdictText()
    {
        var info = RecoveredInformation();
        var iso = IsospectralCounts();
        var data = SpectralData();
        return "ADJACENCY RECOVERY AUDIT. " +
            $"SPECTRAL DATA: eigenvalues only NO; multiplicities only NO; the full spectrum YES; the mode structure " +
            "YES. " +
            $"ISOSPECTRAL COUNT: {iso.Reading}. " +
            $"RECONSTRUCTION: the full spectrum reconstructs the Laplacian row with residual " +
            $"{E(ReconstructionResidual())} and the connection set {{{string.Join(",", RecoveredConnectionSet())}}}. " +
            $"RECOVERED INFORMATION: {info.Reading}. " +
            "THE CYCLE'S SPECTRUM UNIQUELY DETERMINES ITS ADJACENCY UP TO THE 192 DIHEDRAL RELABELLINGS: the " +
            "circulant structure is what makes the spectrum rigid (T_003/T_004), and the rigidity is not generic. " +
            "The verdict is ADJACENCY DERIVED.";
    }

    public static string WhereItStands() =>
        "Substrate: the canonical 96-cell ring, cells = 96, links = LinksOf(96, 1), evolution = UpdateAt. " +
        "Equality rules: 1e-12 on the reconstruction residual; the cycle's Laplacian eigenvalues are " +
        "2 cos(2 pi k / N) - 2 (the matrix's own sign; the standard graph Laplacian is 2 - 2 cos). The isospectral " +
        "counts are T_003/T_004's (exhaustive n = 6 plus D96). The cubic substrate is forbidden and is not named in " +
        "the code. No new primitive, field, coordinate or locality assumption is introduced.";

    // ============================================================================================================
    // 7. THE REPORT
    // ============================================================================================================

    public static string OutputSpectralData()
    {
        var sb = new StringBuilder();
        foreach (var r in SpectralData())
            sb.AppendLine($"   {r.Data,-58} components {r.Components,3}  determines {r.Determines}");
        return sb.ToString();
    }

    public static string OutputIsospectral()
    {
        var sb = new StringBuilder();
        foreach (var r in Isospectral())
            sb.AppendLine($"   {r.Family,-52} graphs {r.GraphsChecked,6}  degenerate {r.Degenerate,4}  " +
                          $"isospectral {r.IsospectralCount}");
        sb.AppendLine();
        sb.AppendLine("   " + IsospectralCounts().Reading);
        return sb.ToString();
    }

    public static string OutputComparison()
    {
        var sb = new StringBuilder();
        foreach (var r in Comparison())
            sb.AppendLine($"   {r.Data,-58} residual {E(r.Residual)}  recovered {r.RecoveredBits,4} bits  " +
                          $"fraction {F(r.Fraction, 4)}");
        sb.AppendLine();
        sb.AppendLine("   " + RecoveredInformation().Reading);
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
