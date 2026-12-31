using System.Globalization;

namespace Gflux.Core.Experiments;

public sealed record PantheonSn(string Cid, int Survey, double Zhd, double Zcmb, double MuObs, double SigmaMu,
    double MBcorr, double MBcorrErr, bool IsCalibrator, bool UsedInSh0esHf);

public sealed record G14ModelFit(string Model, int K, double H0, double OmegaM, double Beta, double Chi2,
    int Dof, double Chi2Red, double Rms, double RmsHighZ, double MeanHighZResidual, double MaxAbsHighZResidual,
    double Aic, double Bic, string TimeDilation, string Tolman, string Note);

public sealed record G14ResidualRow(string Model, string Cid, double Z, double MuObs, double SigmaMu,
    double MuPred, double Residual, bool HighZ);

public sealed class G14Result
{
    public bool HasExternalData;
    public string DataDirectory = "";
    public int N, NUniqueCid, NHighZ;
    public double ZMin, ZMax, MedianSigmaMu;
    public PantheonSn[] Sample = Array.Empty<PantheonSn>();
    public G14ModelFit[] Fits = Array.Empty<G14ModelFit>();
    public G14ResidualRow[] Residuals = Array.Empty<G14ResidualRow>();
}

/// <summary>
/// G14_CosmologyNoExpansion — the largest scale: Pantheon+SH0ES SNe Ia vs four cosmological models.
///
/// Task 1 — direct parser for ../Data/Pantheon+SH0ES.dat (1701 rows, 1543 unique CIDs): zHD (or zCMB),
///   MU_SH0ES (distance modulus, m_b_corr + 19.253 calibration) and MU_SH0ES_ERR_DIAG, with a deterministic
///   50-SN synthetic fallback when ../Data/ is absent.
///
/// Task 2 — four fits to the Hubble diagram (diagonal uncertainties, H0 fitted analytically for each shape):
///   1. flat LambdaCDM: d_L = (1+z)(c/H0) int_0^z dz'/sqrt(Om(1+z')^3+1-Om)   [H0, Om]
///   2. simple tired light: d_L = (c/H0) ln(1+z) sqrt(1+z)                  [H0]  (no time dilation)
///   3. static space + global clock drift: d_L = (c/H0) ln(1+z) (1+z)       [H0]  (preserves 1+z dilation)
///   4. Gflux overlapping energy-profile / optical-field response:
///        d_L = (c/H0) ln(1+z) (1+z) [1 + beta z/(1+z)]                    [H0, beta]
///      the cumulative decaying mass-energy/time-deficit field gives a smooth saturating optical/time-budget
///      dimming factor F(z)=1+beta z/(1+z) (linear at low z, saturating to 1+beta at high z).
///
/// Task 3 — the three classic expansion tests side by side: mu(z), SN light-curve time dilation
///   dt_obs=(1+z) dt_emit, and Tolman surface brightness I proportional to (1+z)^-4 (pure tired light -1;
///   static space with clock drift -2 because the angular-diameter distance stays Euclidean).
/// </summary>
public static class G14_CosmologyNoExpansion
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public const double C = 299792.458;          // km/s
    public const double HighZThreshold = 0.5;
    private const double Log4Pi = 0.0;           // placeholder (distance modulus uses 5 log10(d_L/Mpc) + 25)

    // ------------------------------------------------------------------------------------------------
    // Locate ../Data/Pantheon+SH0ES.dat
    // ------------------------------------------------------------------------------------------------

    public static string? FindDataDirectory()
    {
        var candidates = new List<string>();
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            candidates.Add(Path.Combine(dir.FullName, "Data"));
            candidates.Add(Path.GetFullPath(Path.Combine(dir.FullName, "..", "Data")));
            dir = dir.Parent;
        }
        candidates.Add(Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, "..", "Data")));
        foreach (var c in candidates.Distinct())
            if (File.Exists(Path.Combine(c, "Pantheon+SH0ES.dat")))
                return c;
        return null;
    }

    public static List<PantheonSn> ParsePantheon(string path)
    {
        var rows = new List<PantheonSn>();
        var lines = File.ReadAllLines(path);
        if (lines.Length == 0) return rows;
        var hdr = lines[0].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var index = new Dictionary<string, int>();
        for (int i = 0; i < hdr.Length; i++) index[hdr[i]] = i;
        int ic = index["CID"], isv = index["IDSURVEY"], izhd = index["zHD"], izcmb = index["zCMB"];
        int imu = index["MU_SH0ES"], ierr = index["MU_SH0ES_ERR_DIAG"];
        int imb = index["m_b_corr"], imberr = index["m_b_corr_err_DIAG"];
        int ical = index["IS_CALIBRATOR"], ihf = index["USED_IN_SH0ES_HF"];

        for (int li = 1; li < lines.Length; li++)
        {
            var p = lines[li].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (p.Length < hdr.Length) continue;
            if (!double.TryParse(p[izhd], NumberStyles.Float, Inv, out double zhd)) continue;
            if (!double.TryParse(p[imu], NumberStyles.Float, Inv, out double mu)) continue;
            if (!double.TryParse(p[ierr], NumberStyles.Float, Inv, out double sig)) continue;
            if (!double.TryParse(p[izcmb], NumberStyles.Float, Inv, out double zcmb)) zcmb = zhd;
            if (!double.TryParse(p[imb], NumberStyles.Float, Inv, out double mb)) mb = mu - 19.253;
            if (!double.TryParse(p[imberr], NumberStyles.Float, Inv, out double mbe)) mbe = sig;
            if (!int.TryParse(p[isv], NumberStyles.Integer, Inv, out int survey)) survey = 0;
            bool cal = p[ical] == "1";
            bool hf = p[ihf] == "1";
            // clean filter: physical redshift, finite positive distance-modulus uncertainty, valid mu
            if (!(zhd > 0.0) || !(zhd < 5.0) || !(sig > 0.0) || mu <= -9.0 || double.IsNaN(mu)) continue;
            rows.Add(new PantheonSn(p[ic], survey, zhd, zcmb, mu, sig, mb, mbe, cal, hf));
        }
        return rows;
    }

    // ------------------------------------------------------------------------------------------------
    // Built-in deterministic synthetic fallback (~50 SNe generated from fiducial flat LCDM)
    // ------------------------------------------------------------------------------------------------

    public static List<PantheonSn> BuildSyntheticSample()
    {
        var rows = new List<PantheonSn>();
        const double h0 = 70.0, om = 0.3, sigma = 0.15;
        for (int i = 0; i < 50; i++)
        {
            double z = 0.01 * Math.Pow(150.0, i / 49.0);      // 0.01 .. 1.5
            double dL = (1.0 + z) * (C / h0) * ComovingIntegral(z, om);
            double muTrue = 5.0 * Math.Log10(dL) + 25.0;
            double noise = 0.08 * Math.Sin(1.3 * i) + 0.05 * Math.Cos(2.7 * i);
            double mu = muTrue + noise;
            rows.Add(new PantheonSn($"SYN{i:00}", i, z, z, mu, sigma, mu - 19.253, sigma, false, false));
        }
        return rows;
    }

    // ------------------------------------------------------------------------------------------------
    // Cosmology fits
    // ------------------------------------------------------------------------------------------------

    public static double ComovingIntegral(double z, double om)
    {
        if (z <= 0.0) return 0.0;
        const int n = 64;
        double h = z / n;
        double f(double x) => 1.0 / Math.Sqrt(om * Math.Pow(1.0 + x, 3) + 1.0 - om);
        double sum = f(0.0) + f(z);
        for (int i = 1; i < n; i++) sum += (i % 2 == 1 ? 4.0 : 2.0) * f(i * h);
        return sum * h / 3.0;
    }

    public static (double X, double F) GoldenMin(Func<double, double> f, double lo, double hi, int iters = 90)
    {
        const double phi = 0.6180339887498949;
        double a = lo, b = hi;
        double c = b - phi * (b - a), d = a + phi * (b - a);
        double fc = f(c), fd = f(d);
        for (int i = 0; i < iters; i++)
        {
            if (fc < fd)
            {
                b = d; d = c; fd = fc;
                c = b - phi * (b - a); fc = f(c);
            }
            else
            {
                a = c; c = d; fc = fd;
                d = a + phi * (b - a); fd = f(d);
            }
        }
        double x = 0.5 * (a + b);
        return (x, f(x));
    }

    /// <summary>Fit H0 analytically for a given dimensionless distance shape D(z) = d_L/(c/H0).</summary>
    public static (double H0, double Chi2, double[] Pred) FitH0(double[] D, double[] mu, double[] w)
    {
        int n = D.Length;
        var pred = new double[n];
        double sum = 0.0, wsum = 0.0;
        for (int i = 0; i < n; i++)
        {
            double A = 5.0 * Math.Log10(C) + 25.0 + 5.0 * Math.Log10(D[i]);
            sum += w[i] * (mu[i] - A);
            wsum += w[i];
        }
        double mean = sum / wsum;                 // weighted mean(mu - A)
        double logH0 = -mean / 5.0;              // mu_pred = A - 5 log10 H0
        double H0 = Math.Pow(10.0, logH0);
        double chi2 = 0.0;
        for (int i = 0; i < n; i++)
        {
            double A = 5.0 * Math.Log10(C) + 25.0 + 5.0 * Math.Log10(D[i]);
            pred[i] = A - 5.0 * logH0;
            double r = mu[i] - pred[i];
            chi2 += w[i] * r * r;
        }
        return (H0, chi2, pred);
    }

    private static G14ModelFit MakeFit(string model, int k, double h0, double om, double beta, double chi2,
        double[] pred, PantheonSn[] sample, string timeDilation, string tolman, string note)
    {
        int n = sample.Length;
        int dof = n - k;
        double rmsSum = 0.0, hiSum = 0.0, hiResSum = 0.0, hiMax = 0.0;
        int hiN = 0;
        for (int i = 0; i < n; i++)
        {
            double r = sample[i].MuObs - pred[i];
            rmsSum += r * r;
            if (sample[i].Zhd > HighZThreshold)
            {
                hiN++;
                hiSum += r * r;
                hiResSum += r;
                hiMax = Math.Max(hiMax, Math.Abs(r));
            }
        }
        double rms = Math.Sqrt(rmsSum / n);
        double rmsHi = hiN > 0 ? Math.Sqrt(hiSum / hiN) : double.NaN;
        double meanHi = hiN > 0 ? hiResSum / hiN : double.NaN;
        double aic = chi2 + 2.0 * k;
        double bic = chi2 + k * Math.Log(n);
        return new G14ModelFit(model, k, h0, om, beta, chi2, dof, chi2 / dof, rms, rmsHi, meanHi, hiMax,
            aic, bic, timeDilation, tolman, note);
    }

    private static (G14ModelFit Fit, double[] Pred) FitModel(string model, PantheonSn[] sample)
    {
        int n = sample.Length;
        var z = sample.Select(s => s.Zhd).ToArray();
        var mu = sample.Select(s => s.MuObs).ToArray();
        var w = sample.Select(s => 1.0 / (s.SigmaMu * s.SigmaMu)).ToArray();

        if (model == "lcdm")
        {
            double chi2At(double om)
            {
                var D = new double[n];
                for (int i = 0; i < n; i++) D[i] = (1.0 + z[i]) * ComovingIntegral(z[i], om);
                return FitH0(D, mu, w).Chi2;
            }
            var (omBest, _) = GoldenMin(chi2At, 0.05, 0.95);
            var Dl = new double[n];
            for (int i = 0; i < n; i++) Dl[i] = (1.0 + z[i]) * ComovingIntegral(z[i], omBest);
            var (h0, chi2, pred) = FitH0(Dl, mu, w);
            var fit = MakeFit(model, 2, h0, omBest, 0.0, chi2, pred, sample,
                "yes: dt_obs=(1+z) dt_emit", "yes: I ~ (1+z)^-4 (d_A=d_c/(1+z))",
                "flat LambdaCDM, Omega_Lambda=1-Omega_m");
            return (fit, pred);
        }
        if (model == "tired_light")
        {
            var D = new double[n];
            for (int i = 0; i < n; i++) D[i] = Math.Log(1.0 + z[i]) * Math.Sqrt(1.0 + z[i]);
            var (h0, chi2, pred) = FitH0(D, mu, w);
            var fit = MakeFit(model, 1, h0, 0.0, 0.0, chi2, pred, sample,
                "NO: dt_obs=dt_emit (no (1+z))", "NO: I ~ (1+z)^-1",
                "static Euclidean, d_L=d_c sqrt(1+z), d_c=(c/H0)ln(1+z)");
            return (fit, pred);
        }
        if (model == "clock_drift")
        {
            var D = new double[n];
            for (int i = 0; i < n; i++) D[i] = Math.Log(1.0 + z[i]) * (1.0 + z[i]);
            var (h0, chi2, pred) = FitH0(D, mu, w);
            var fit = MakeFit(model, 1, h0, 0.0, 0.0, chi2, pred, sample,
                "yes: 1+z=alpha_now/alpha_emit", "NO: I ~ (1+z)^-2 (static d_A=d_c)",
                "static Euclidean, global clock-rate drift, d_L=d_c(1+z)");
            return (fit, pred);
        }
        // Gflux IR field / overlapping energy-profile optical response
        double chi2Beta(double beta)
        {
            var D = new double[n];
            for (int i = 0; i < n; i++)
                D[i] = Math.Log(1.0 + z[i]) * (1.0 + z[i]) * (1.0 + beta * z[i] / (1.0 + z[i]));
            return FitH0(D, mu, w).Chi2;
        }
        var (betaBest, _) = GoldenMin(chi2Beta, 0.0, 2.0);
        var Df = new double[n];
        for (int i = 0; i < n; i++)
            Df[i] = Math.Log(1.0 + z[i]) * (1.0 + z[i]) * (1.0 + betaBest * z[i] / (1.0 + z[i]));
        var (h0f, chi2f, predf) = FitH0(Df, mu, w);
        var fitf = MakeFit(model, 2, h0f, 0.0, betaBest, chi2f, predf, sample,
            "yes: inherits (1+z) clock drift", "NO: I ~ (1+z)^-2 / F(z)^2 (static d_A=d_c)",
            "overlapping energy-profile optical field F(z)=1+beta z/(1+z)");
        return (fitf, predf);
    }

    // ------------------------------------------------------------------------------------------------
    // Entry point
    // ------------------------------------------------------------------------------------------------

    public static G14Result Run()
    {
        var result = new G14Result();
        string? dir = FindDataDirectory();
        result.HasExternalData = dir is not null;
        result.DataDirectory = dir ?? "(missing: synthetic fallback)";

        List<PantheonSn> parsed = dir is not null
            ? ParsePantheon(Path.Combine(dir, "Pantheon+SH0ES.dat"))
            : new List<PantheonSn>();
        if (parsed.Count == 0)
        {
            result.HasExternalData = false;
            result.DataDirectory = "(missing: synthetic fallback)";
            parsed = BuildSyntheticSample();
        }
        result.Sample = parsed.ToArray();
        result.N = parsed.Count;
        result.NUniqueCid = parsed.Select(x => x.Cid).Distinct().Count();
        result.NHighZ = parsed.Count(x => x.Zhd > HighZThreshold);
        result.ZMin = parsed.Min(x => x.Zhd);
        result.ZMax = parsed.Max(x => x.Zhd);
        var sigs = parsed.Select(x => x.SigmaMu).OrderBy(x => x).ToArray();
        result.MedianSigmaMu = sigs.Length % 2 == 1 ? sigs[sigs.Length / 2]
            : 0.5 * (sigs[sigs.Length / 2 - 1] + sigs[sigs.Length / 2]);

        var sample = result.Sample;
        var fits = new List<G14ModelFit>();
        var residuals = new List<G14ResidualRow>();
        foreach (string model in new[] { "lcdm", "tired_light", "clock_drift", "ir_field" })
        {
            var (fit, pred) = FitModel(model, sample);
            fits.Add(fit);
            for (int i = 0; i < sample.Length; i++)
                residuals.Add(new G14ResidualRow(model, sample[i].Cid, sample[i].Zhd, sample[i].MuObs,
                    sample[i].SigmaMu, pred[i], sample[i].MuObs - pred[i], sample[i].Zhd > HighZThreshold));
        }
        result.Fits = fits.ToArray();
        result.Residuals = residuals.ToArray();
        return result;
    }
}
