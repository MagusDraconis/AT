using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_116 - ADJACENCY RECOVERY AUDIT.
///
/// G_115 measured that no primitive distinguishes near from far and that locality is an independent ~491-bit input.
/// This audit asks whether the adjacency can be reconstructed from the measured spectrum alone: no coordinates, no
/// labels, no graph-distance input and no locality assumption.
///
/// The audit removes all adjacency information, retains the eigenvalues, the multiplicities and the mode structure,
/// counts the isospectral adjacencies, tests whether the cycle is uniquely recoverable, measures the recovered bits
/// against G_115's ~491, compares the full spectrum with the multiplicities only and the eigenvalues only, and
/// reconstructs the adjacency from the spectral data alone.
///
/// The surviving result is T_003/T_004: the spectrum alone does NOT determine a general graph, but circulant (ring)
/// graphs are spectrally rigid and the cycle is in the maximally rigid class.
///
/// No new primitive, field, coordinate or locality assumption is introduced; every count is on the 96-cell ring; the
/// cubic substrate is forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_116_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_116_Tests(ITestOutputHelper output) : base(output) { }

    private static string N(double v) => v.ToString("E3", System.Globalization.CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 4) => v.ToString("F" + digits, System.Globalization.CultureInfo.InvariantCulture);

    private static StringBuilder Start(params string[] assumptions)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ASSUMPTIONS");
        foreach (var a in assumptions) sb.AppendLine("  - " + a);
        sb.AppendLine();
        return sb;
    }

    [Fact]
    public void Y_G_116_01_WhatEachSpectralDatumRetains()
    {
        PrintHeader("G_116 - tasks 1 and 2: eigenvalues, multiplicities and the mode structure");
        var sb = Start(
            "eigenvalues only: the 49 distinct values without multiplicities;",
            "multiplicities only: the pattern 1 + 2x47 + 1 without values;",
            "the full spectrum: 96 eigenvalues with multiplicities; the mode structure: the Fourier basis.");
        sb.Append(AdjacencyRecoveryAudit.OutputSpectralData());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = AdjacencyRecoveryAudit.SpectralData();
        Assert.Equal(4, rows.Length);
        Assert.Equal("NO", rows.Single(r => r.Data == "eigenvalues only").Determines);
        Assert.Equal("NO", rows.Single(r => r.Data == "multiplicities only").Determines);
        Assert.Equal("YES", rows.Single(r => r.Data.StartsWith("the full spectrum", StringComparison.Ordinal)).Determines);
        Assert.Equal("YES", rows.Single(r => r.Data.StartsWith("the mode structure", StringComparison.Ordinal)).Determines);
    }

    [Fact]
    public void Y_G_116_02_TheIsospectralCount()
    {
        PrintHeader("G_116 - tasks 3 and 4: how many adjacencies share the spectrum?");
        var sb = Start(
            "the cycle is in T_004's maximally rigid class (R = 1.0000, exhaustive n = 6);",
            "general graphs are not rigid (T_003: 4 isospectral pairs at n = 6);",
            "the circulant ring spectrum is bijective with the connection set via the IDFT.");
        sb.Append(AdjacencyRecoveryAudit.OutputIsospectral());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var counts = AdjacencyRecoveryAudit.IsospectralCounts();
        Assert.Equal(1, counts.CycleIsospectral);     // THE HEADLINE
        Assert.Equal(4, counts.GeneralPairs);
        Assert.Equal(0, AdjacencyRecoveryAudit.Isospectral()[0].Degenerate);
        Assert.Equal(60, AdjacencyRecoveryAudit.Isospectral()[0].GraphsChecked);
    }

    [Fact]
    public void Y_G_116_03_TheReconstruction()
    {
        PrintHeader("G_116 - task 7: reconstruct the adjacency from the spectrum alone");
        var residual = AdjacencyRecoveryAudit.ReconstructionResidual();
        var connection = AdjacencyRecoveryAudit.RecoveredConnectionSet();
        Output.WriteLine($"   reconstruction residual {N(residual)}");
        Output.WriteLine($"   recovered connection set {{{string.Join(",", connection)}}}");

        Assert.True(residual <= 1e-12);
        Assert.Equal(2, connection.Length);
        Assert.Contains(1, connection);
        Assert.Contains(-1, connection);
        // the reconstructed row has the diagonal -2 and the two neighbour 1s
        var row = AdjacencyRecoveryAudit.ReconstructRowFromSpectrum();
        Assert.Equal(-2.0, row[0], 9);
        Assert.Equal(1.0, row[1], 9);
        Assert.Equal(1.0, row[95], 9);
        Assert.All(Enumerable.Range(2, 93), j => Assert.Equal(0.0, row[j], 9));
    }

    [Fact]
    public void Y_G_116_04_TheRecoveredInformation()
    {
        PrintHeader("G_116 - task 5: recovered bits against the ~491 required");
        var info = AdjacencyRecoveryAudit.RecoveredInformation();
        Output.WriteLine("   " + info.Reading);

        Assert.InRange(info.RequiredBits, 480.0, 500.0);    // ~490.7
        Assert.InRange(info.GaugeBits, 7.0, 8.0);           // log2(192) = 7.585
        Assert.InRange(info.RecoveredBits, 475.0, 495.0);   // ~483.1
        Assert.InRange(info.LabelledFraction, 0.98, 0.99);  // ~0.9845
        Assert.Contains("1.0 of the unlabelled adjacency", info.Reading);
    }

    [Fact]
    public void Y_G_116_05_FullSpectrumVersusReducedData()
    {
        PrintHeader("G_116 - task 6: full spectrum, multiplicities only and eigenvalues only");
        var rows = AdjacencyRecoveryAudit.Comparison();
        foreach (var r in rows)
            Output.WriteLine($"   {r.Data,-58} residual {N(r.Residual)}  recovered {r.RecoveredBits} bits");

        Assert.Equal(4, rows.Length);
        Assert.True(rows[0].Residual <= 1e-12);      // full spectrum
        Assert.True(rows[1].Residual > 1e-3);        // eigenvalues only: close, not exact
        Assert.True(rows[2].Residual > 0.5);         // multiplicities only: no values
        Assert.True(rows[3].Residual <= 1e-12);      // mode structure
        Assert.Equal(0, rows[1].RecoveredBits);
        Assert.Equal(0, rows[2].RecoveredBits);
    }

    [Fact]
    public void Y_G_116_06_EigenvaluesOnlyCannotRunTheInverseDFT()
    {
        PrintHeader("G_116 - the 49 eigenvalues alone are not enough");
        // naive: treat the 49 distinct values as if they were the 96 modes with uniform multiplicity
        var distinct = Enumerable.Range(0, 49).Select(k => 2.0 * Math.Cos(2.0 * Math.PI * k / 96) - 2.0).ToArray();
        var row = new double[96];
        for (int j = 0; j < 96; j++)
        {
            double sum = 0.0;
            for (int k = 0; k < 49; k++) sum += distinct[k] * Math.Cos(2.0 * Math.PI * k * j / 96);
            row[j] = sum / 49.0;
        }
        double residual = row.Zip(AdjacencyRecoveryAudit.TrueLaplacianRow(), (a, b) => Math.Abs(a - b)).Max();
        Output.WriteLine($"   naive 49-value reconstruction residual {N(residual)}");
        Assert.True(residual > 1e-3);      // close but not exact: the multiplicities are missing
        Assert.True(residual < 0.5);
    }

    [Fact]
    public void Y_G_116_07_MultiplicitiesOnlyCarryNoValues()
    {
        PrintHeader("G_116 - the multiplicity pattern alone carries no eigenvalue values");
        // the cycle's multiplicities: 1 at k = 0 and k = 48, 2 for the other 47 modes
        int ones = 1 + 1;
        int doubles = 47;
        Assert.Equal(96, ones + 2 * doubles);
        // the pattern is compatible with many spectra: it fixes the mode count, not the values
        Assert.Equal(49, ones + doubles);
        Assert.Contains("not injective", AdjacencyRecoveryAudit.SpectralData()[1].Reading);
    }

    [Fact]
    public void Y_G_116_08_TheModeStructureDiagonalisesTheOperator()
    {
        PrintHeader("G_116 - the mode structure reconstructs exactly");
        // the Fourier mode v_k(i) = exp(2 pi i k i / N) is an eigenvector of the cycle Laplacian
        var l = FieldReconstructionAudit.LaplacianMatrix(96);
        int k = 5;
        var re = new double[96];
        var im = new double[96];
        for (int i = 0; i < 96; i++)
        {
            re[i] = Math.Cos(2.0 * Math.PI * k * i / 96);
            im[i] = Math.Sin(2.0 * Math.PI * k * i / 96);
        }
        var lre = FieldReconstructionAudit.Apply(l, re);
        var lim = FieldReconstructionAudit.Apply(l, im);
        double lambda = 2.0 * Math.Cos(2.0 * Math.PI * k / 96) - 2.0;
        double residual = lre.Select((v, i) => Math.Abs(v - lambda * re[i])).Max();
        double residualIm = lim.Select((v, i) => Math.Abs(v - lambda * im[i])).Max();
        Output.WriteLine($"   mode k = {k}: residual {N(residual)} (real), {N(residualIm)} (imag)");
        Assert.True(residual <= 1e-12 && residualIm <= 1e-12);
    }

    [Fact]
    public void Y_G_116_09_TheVerdictIsAdjacencyDerived()
    {
        PrintHeader("G_116 - the verdict");
        var sb = new StringBuilder();
        sb.AppendLine("   " + AdjacencyRecoveryAudit.VerdictText());
        sb.AppendLine();
        sb.AppendLine("   " + AdjacencyRecoveryAudit.WhereItStands());
        Output.WriteLine(sb.ToString());

        Assert.Equal("ADJACENCY DERIVED", AdjacencyRecoveryAudit.VerdictName());
        Assert.Contains("ADJACENCY DERIVED", AdjacencyRecoveryAudit.VerdictText());
        Assert.Contains("UNIQUELY DETERMINES", AdjacencyRecoveryAudit.VerdictText());
        Assert.Contains("T_003/T_004", AdjacencyRecoveryAudit.VerdictText());
        // the three counts behind the verdict
        Assert.Equal(1, AdjacencyRecoveryAudit.IsospectralCounts().CycleIsospectral);
        Assert.True(AdjacencyRecoveryAudit.ReconstructionResidual() <= 1e-12);
        Assert.Equal(2, AdjacencyRecoveryAudit.RecoveredConnectionSet().Length);
    }
}
