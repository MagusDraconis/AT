using System.Globalization;

namespace Gflux.Core.Experiments;

public sealed record G25OutlierRow(int RegressionRank, int AbsoluteRank, string Galaxy, int NPoints,
    double VFlatKmS, double VMaxKmS, bool HasBulge,
    double Chi2G13, double Chi2P4, double Chi2G23, double DeltaChi2,
    double FracRmsG13, double FracRmsG23,
    double PInner, double POuter, double QSystem,
    double RWorstKpc, double ROuterKpc, double WorstPull, double WorstPointChi2Share,
    double MedianSigmaV, double MinSigmaV, double PhiInner, string CauseHint);

public sealed record G25TrimmedRow(string TrimKind, double TrimFraction, int NRemoved, int NRemaining,
    double MeanChi2G13, double MeanChi2P4, double MeanChi2G23, double MeanDelta,
    double MedianChi2G23, string Note);

public sealed record G25BucketRow(string BucketType, string Bucket, int N,
    double MedianChi2G13, double MeanChi2G13, double MedianChi2P4, double MeanChi2P4,
    double MedianChi2G23, double MeanChi2G23, double MedianDelta, double MeanDelta);

public sealed class G25Result
{
    public bool HasExternalData;
    public string DataDirectory = "";
    public int NGalaxies;
    public double MeanChi2G13, MeanChi2P4, MeanChi2G23;
    public double MedianChi2G13, MedianChi2P4, MedianChi2G23;
    public double G23MeanIncrease;
    public double TotalDeltaSum, Top15DeltaSum, PositiveDeltaSum, NegativeDeltaSum;
    public int PositiveDeltaCount, NegativeDeltaCount;
    public double Top15ShareOfPositiveDelta;
    public int Top15InnerScreeningCount, Top15InnerResidualCount, Top15OuterResidualCount;
    public int Top15TinyErrorCount;
    public G25OutlierRow[] TopRegressions = Array.Empty<G25OutlierRow>();
    public G25OutlierRow[] TopAbsolute = Array.Empty<G25OutlierRow>();
    public G25OutlierRow[] AllRows = Array.Empty<G25OutlierRow>();
    public G25TrimmedRow[] TrimmedRows = Array.Empty<G25TrimmedRow>();
    public G25BucketRow[] BucketRows = Array.Empty<G25BucketRow>();
}

/// <summary>
/// G25_SparcOutlierForensics — diagnose why the G24 dynamic-exponent model raised the SPARC mean
/// chi2/dof while improving the median.
///
/// Reuses exactly the G24 sample (171 SPARC galaxies with >=5 valid points), the G13 SPARC loader and
/// baryonic model, and the G24 point prediction (G24_SparcDynamicScreening.PredictPoint) for
/// G13 baseline, G22 sharp p=4,q=6 and G23 dynamic (rho_s=1e-18 kg/m^3).
///
/// Per-galaxy diagnostics:
///   delta chi2 = chi2_G23 - chi2_G13; worst point = largest normalized pull |Vobs-Vpred|/eVobs for G23;
///   r_worst = its radius, R_outer = outermost measured radius; bulge flag = any Vbul != 0;
///   Vflat from SPARC metadata (fallback Vmax); MedianSigmaV / MinSigmaV = median/min of eVobs;
///   PhiInner = G23 condensate fraction at the innermost valid radius.
/// Cause hint (deterministic flags, documented):
///   - tiny_error_bars: MedianSigmaV < 3 km/s OR (WorstPointChi2Share > 0.25 and MinSigmaV < 1 km/s)
///   - inner_core_screening: PInner >= 1.05 and PhiInner < 0.5 and r_worst <= 0.5 R_outer
///   - outer_disk: r_worst >= 0.7 R_outer
///   - mixed_mid_disk: otherwise
///
/// Trimmed means remove the top k = round(fraction*N) galaxies ranked by each model's chi2/dof and by
/// delta chi2 (worst first), fractions 1%, 3%, 5%, 10%.
/// Buckets: bulge vs bulge-less; p_inner >=1.5 / 1.05-1.5 / <1.05; q_system >=3.5 vs <3.5;
/// Vmax <100 / 100-180 / >=180 km/s.
/// </summary>
public static class G25_SparcOutlierForensics
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public const double AmbientOverTc = G24_SparcDynamicScreening.AmbientOverTc;
    public static readonly double[] TrimFractions = { 0.01, 0.03, 0.05, 0.10 };

    private static double Median(double[] x)
    {
        if (x.Length == 0) return double.NaN;
        var s = (double[])x.Clone();
        Array.Sort(s);
        int n = s.Length;
        return n % 2 == 1 ? s[n / 2] : 0.5 * (s[n / 2 - 1] + s[n / 2]);
    }

    private static double Mean(double[] x) => x.Length == 0 ? double.NaN : x.Average();

    private static double PhiAt(G24ModelPoint pt, double qSystem)
    {
        if (double.IsNaN(pt.Ratio)) return 0.0;
        return 1.0 / (1.0 + Math.Pow(pt.Ratio, pt.P)) * 1.0 / (1.0 + Math.Pow(AmbientOverTc, qSystem));
    }

    public static G25Result Run()
    {
        var result = new G25Result();
        var g24 = G24_SparcDynamicScreening.Run();
        result.HasExternalData = g24.HasExternalData;
        result.DataDirectory = g24.DataDirectory;

        Dictionary<string, List<SparcRotationPoint>> curves;
        var metaByName = new Dictionary<string, SparcGalaxy>();
        if (g24.HasExternalData)
        {
            string dir = g24.DataDirectory;
            var galaxies = G13_GalaxyRotationAndClusters.ParseSparcGalaxies(Path.Combine(dir, "SPARC_Lelli2016c.mrt"));
            curves = G13_GalaxyRotationAndClusters.ParseMassModels(Path.Combine(dir, "MassModels_Lelli2016c.mrt"));
            foreach (var g in galaxies) metaByName[g.Name] = g;
        }
        else
        {
            var (galaxies, curvesSyn) = G13_GalaxyRotationAndClusters.BuildSyntheticSample();
            curves = curvesSyn;
            foreach (var g in galaxies) metaByName[g.Name] = g;
        }

        var raw = new List<G25OutlierRow>();
        foreach (var row in g24.GalaxyRows)
        {
            if (!curves.TryGetValue(row.Galaxy, out var allPts)) continue;
            var valid = allPts.Where(p => p.eVobs > 0.0 && p.Vobs > 0.0).ToList();
            if (valid.Count < 5) continue;

            double maxR = valid.Max(p => p.Rkpc);
            double vmax = valid.Max(p => p.Vobs);
            metaByName.TryGetValue(row.Galaxy, out var meta);
            double vflat = meta is not null && meta.Vflat > 0.0 ? meta.Vflat : vmax;
            bool hasBulge = valid.Any(p => Math.Abs(p.Vbul) > 0.0);
            double qSystem = row.QSystem;

            double totalChi23 = 0.0;
            double worstPull = -1.0, rWorst = 0.0;
            var sigmas = new List<double>();
            double phiInner = 0.0;
            bool first = true;
            foreach (var p in valid)
            {
                double vb2 = G13_GalaxyRotationAndClusters.BaryonicV2(p.Vgas, p.Vdisk, p.Vbul);
                double rM = p.Rkpc * G13_GalaxyRotationAndClusters.Kpc;
                var pred = G24_SparcDynamicScreening.PredictPoint(vb2, rM, "g23", g24.SweetRhoS, qSystem);
                double pull = Math.Abs((p.Vobs - pred.VPred) / p.eVobs);
                totalChi23 += pull * pull;
                if (pull > worstPull) { worstPull = pull; rWorst = p.Rkpc; }
                sigmas.Add(p.eVobs);
                if (first) { phiInner = PhiAt(pred, qSystem); first = false; }
            }
            double worstShare = totalChi23 > 0.0 ? worstPull * worstPull / totalChi23 : 0.0;
            double medianSigma = Median(sigmas.ToArray());
            double minSigma = sigmas.Min();

            bool innerResidual = rWorst <= 0.5 * maxR;
            bool outerResidual = rWorst >= 0.7 * maxR;
            bool tinyErr = medianSigma < 3.0 || (worstShare > 0.25 && minSigma < 1.0);
            string hint;
            if (tinyErr) hint = "tiny_error_bars";
            else if (row.PInner >= 1.05 && phiInner < 0.5 && innerResidual) hint = "inner_core_screening";
            else if (outerResidual) hint = "outer_disk";
            else hint = "mixed_mid_disk";

            raw.Add(new G25OutlierRow(0, 0, row.Galaxy, row.NPoints, vflat, vmax, hasBulge,
                row.Chi2G13, row.Chi2P4, row.Chi2G23, row.Chi2G23 - row.Chi2G13,
                row.FracRmsG13, row.FracRmsG23,
                row.PInner, row.POuter, qSystem,
                rWorst, maxR, worstPull, worstShare, medianSigma, minSigma, phiInner, hint));
        }

        result.NGalaxies = raw.Count;
        var byDelta = raw.OrderByDescending(x => x.DeltaChi2).ThenByDescending(x => x.Chi2G23).ToList();
        var byAbs = raw.OrderByDescending(x => x.Chi2G23).ThenByDescending(x => x.DeltaChi2).ToList();
        var absRank = new Dictionary<string, int>();
        for (int i = 0; i < byAbs.Count; i++) absRank[byAbs[i].Galaxy] = i + 1;
        var ranked = new List<G25OutlierRow>();
        for (int i = 0; i < byDelta.Count; i++)
        {
            var x = byDelta[i];
            ranked.Add(x with { RegressionRank = i + 1, AbsoluteRank = absRank[x.Galaxy] });
        }
        result.AllRows = ranked.ToArray();
        var absRanked = ranked.OrderBy(x => x.AbsoluteRank).ToArray();
        result.TopAbsolute = absRanked.Take(15).ToArray();
        result.TopRegressions = ranked.Take(15).ToArray();

        double[] chi13 = ranked.Select(x => x.Chi2G13).ToArray();
        double[] chi4 = ranked.Select(x => x.Chi2P4).ToArray();
        double[] chi23 = ranked.Select(x => x.Chi2G23).ToArray();
        result.MeanChi2G13 = Mean(chi13); result.MeanChi2P4 = Mean(chi4); result.MeanChi2G23 = Mean(chi23);
        result.MedianChi2G13 = Median(chi13); result.MedianChi2P4 = Median(chi4); result.MedianChi2G23 = Median(chi23);
        result.G23MeanIncrease = result.MeanChi2G23 - result.MeanChi2G13;
        result.TotalDeltaSum = ranked.Sum(x => x.DeltaChi2);
        result.Top15DeltaSum = result.TopRegressions.Sum(x => x.DeltaChi2);
        result.PositiveDeltaSum = ranked.Where(x => x.DeltaChi2 > 0).Sum(x => x.DeltaChi2);
        result.NegativeDeltaSum = ranked.Where(x => x.DeltaChi2 < 0).Sum(x => x.DeltaChi2);
        result.PositiveDeltaCount = ranked.Count(x => x.DeltaChi2 > 0);
        result.NegativeDeltaCount = ranked.Count(x => x.DeltaChi2 < 0);
        result.Top15ShareOfPositiveDelta = result.PositiveDeltaSum != 0.0
            ? result.Top15DeltaSum / result.PositiveDeltaSum : 0.0;
        result.Top15InnerScreeningCount = result.TopRegressions.Count(x =>
            x.PInner >= 1.05 && x.PhiInner < 0.5 && x.RWorstKpc <= 0.5 * x.ROuterKpc);
        result.Top15InnerResidualCount = result.TopRegressions.Count(x => x.RWorstKpc <= 0.5 * x.ROuterKpc);
        result.Top15OuterResidualCount = result.TopRegressions.Count(x => x.RWorstKpc >= 0.7 * x.ROuterKpc);
        result.Top15TinyErrorCount = result.TopRegressions.Count(x => x.CauseHint == "tiny_error_bars");

        // ---- trimmed means ----
        var trimmed = new List<G25TrimmedRow>();
        (string Kind, Func<G25OutlierRow, double> Key)[] trimKinds =
        {
            ("by_chi2_G13", x => x.Chi2G13),
            ("by_chi2_P4", x => x.Chi2P4),
            ("by_chi2_G23", x => x.Chi2G23),
            ("by_delta_chi2", x => x.DeltaChi2),
        };
        foreach (var tk in trimKinds)
        {
            foreach (double frac in TrimFractions)
            {
                int k = (int)Math.Round(frac * ranked.Count, MidpointRounding.AwayFromZero);
                var removed = new HashSet<string>(ranked.OrderByDescending(tk.Key).Take(k).Select(x => x.Galaxy));
                var keep = ranked.Where(x => !removed.Contains(x.Galaxy)).ToArray();
                double m13 = Mean(keep.Select(x => x.Chi2G13).ToArray());
                double m4 = Mean(keep.Select(x => x.Chi2P4).ToArray());
                double m23 = Mean(keep.Select(x => x.Chi2G23).ToArray());
                double med23 = Median(keep.Select(x => x.Chi2G23).ToArray());
                trimmed.Add(new G25TrimmedRow(tk.Kind, frac, k, keep.Length, m13, m4, m23, m23 - m13, med23,
                    $"remove top {k} galaxies ranked by {tk.Kind}"));
            }
        }
        result.TrimmedRows = trimmed.ToArray();

        // ---- bucket summaries ----
        var buckets = new List<G25BucketRow>();
        void AddBucket(string type, string name, Func<G25OutlierRow, bool> selector)
        {
            var sub = ranked.Where(selector).ToArray();
            if (sub.Length == 0) return;
            double[] c13 = sub.Select(x => x.Chi2G13).ToArray();
            double[] c4 = sub.Select(x => x.Chi2P4).ToArray();
            double[] c23 = sub.Select(x => x.Chi2G23).ToArray();
            double[] dl = sub.Select(x => x.DeltaChi2).ToArray();
            buckets.Add(new G25BucketRow(type, name, sub.Length,
                Median(c13), Mean(c13), Median(c4), Mean(c4), Median(c23), Mean(c23), Median(dl), Mean(dl)));
        }
        AddBucket("bulge", "bulge", x => x.HasBulge);
        AddBucket("bulge", "bulge-less", x => !x.HasBulge);
        AddBucket("p_inner", "p_inner>=1.5", x => x.PInner >= 1.5);
        AddBucket("p_inner", "1.05<=p_inner<1.5", x => x.PInner >= 1.05 && x.PInner < 1.5);
        AddBucket("p_inner", "p_inner<1.05", x => x.PInner < 1.05);
        AddBucket("q_system", "q_system>=3.5", x => x.QSystem >= 3.5);
        AddBucket("q_system", "q_system<3.5", x => x.QSystem < 3.5);
        AddBucket("vmax", "vmax<100", x => x.VMaxKmS < 100.0);
        AddBucket("vmax", "100<=vmax<180", x => x.VMaxKmS >= 100.0 && x.VMaxKmS < 180.0);
        AddBucket("vmax", "vmax>=180", x => x.VMaxKmS >= 180.0);
        result.BucketRows = buckets.ToArray();
        return result;
    }
}
