using System.Globalization;
using Gflux.Core.Experiments;

namespace Gflux.Core.Experiments;

public sealed record G15ModelFit(string Model, int K, double H0, double OmegaM, double Gamma, double Chi2,
    int Dof, double Chi2Red, double Rms, double RmsHighZ, double MeanHighZResidual, double MaxAbsHighZResidual,
    double Aic, double Bic, double AgeGyr, double TolmanFactorZ1, double TolmanFactorZ2, string Note);

public sealed record G15ResidualRow(string Model, string Cid, double Z, double MuObs, double SigmaMu,
    double MuPred, double Residual, bool HighZ);

public sealed class G15Result
{
    public bool HasExternalData;
    public string DataDirectory = "";
    public int N, NUniqueCid, NHighZ;
    public double ZMin, ZMax, MedianSigmaMu;
    public PantheonSn[] Sample = Array.Empty<PantheonSn>();
    public G15ModelFit[] Fits = Array.Empty<G15ModelFit>();
    public G15ResidualRow[] Residuals = Array.Empty<G15ResidualRow>();
}

/// <summary>
/// G15_ExpandingTimeDeficit — hybrid hypothesis: accept spatial expansion a(t)=1/(1+z_exp) (so
/// d_A=d_c/(1+z) and Tolman (1+z)^-4 are preserved), but remove Lambda and attribute the apparent
/// late-time acceleration to a cumulative Gflux time-deficit / energy-profile field modifying the
/// apparent luminosity-distance / clock response by F(z)=1+gamma z/(1+z).
///
/// Four fits to the real ../Data/Pantheon+SH0ES.dat (1701 SNe Ia; 50-SN synthetic fallback):
///   1. flat LambdaCDM baseline [H0, Om]
///   2. matter-only expanding EdS (Om=1, Om_Lambda=0) [H0]
///   3. hybrid EdS + Gflux time-deficit [H0, gamma]:
///        d_c = 2(c/H0)(1 - 1/sqrt(1+z)),   d_L = d_c (1+z) [1 + gamma z/(1+z)]
///   4. hybrid flat LambdaCDM + residual time-deficit [H0, Om, gamma]:
///        d_L = (1+z)(c/H0) int_0^z dz'/sqrt(Om(1+z')^3+1-Om) * [1 + gamma z/(1+z)]
///
/// Also computes the cosmic age t0 (Gyr) and the Tolman surface-brightness factor F(z)^-2 relative to
/// (1+z)^-4 (since the expanding angular-diameter distance d_A=d_c/(1+z) is kept).
/// </summary>
public static class G15_ExpandingTimeDeficit
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public const double C = 299792.458;               // km/s
    public const double GyrPerH0 = 977.792221;        // Mpc/(km/s) in Gyr
    public const double HighZThreshold = 0.5;

    private static double ComovingIntegral(double z, double om) => G14_CosmologyNoExpansion.ComovingIntegral(z, om);
    private static (double X, double F) GoldenMin(Func<double, double> f, double lo, double hi, int iters = 70)
        => G14_CosmologyNoExpansion.GoldenMin(f, lo, hi, iters);
    private static (double H0, double Chi2, double[] Pred) FitH0(double[] D, double[] mu, double[] w)
        => G14_CosmologyNoExpansion.FitH0(D, mu, w);

    /// <summary>Cosmic age in Gyr: matter-only EdS (Om=1) analytic 2/(3 H0).</summary>
    public static double AgeEdsGyr(double h0) => (2.0 / 3.0) * GyrPerH0 / h0;

    /// <summary>Cosmic age in Gyr for flat LambdaCDM: (2/(3 H0 sqrt(OmL))) asinh(sqrt(OmL/Om)).</summary>
    public static double AgeLcdmGyr(double h0, double om)
    {
        double ol = 1.0 - om;
        double factor = 2.0 / (3.0 * Math.Sqrt(ol)) * Math.Asinh(Math.Sqrt(ol / om));
        return factor * GyrPerH0 / h0;
    }

    private static G15ModelFit MakeFit(string model, int k, double h0, double om, double gamma, double chi2,
        double[] pred, PantheonSn[] sample, double age, string note)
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
        double f1 = 1.0 + gamma * 1.0 / 2.0;      // z=1: z/(1+z)=1/2
        double f2 = 1.0 + gamma * 2.0 / 3.0;      // z=2: 2/3
        double tol1 = 1.0 / (f1 * f1);
        double tol2 = 1.0 / (f2 * f2);
        return new G15ModelFit(model, k, h0, om, gamma, chi2, dof, chi2 / dof, rms, rmsHi, meanHi, hiMax,
            aic, bic, age, tol1, tol2, note);
    }

    private static (G15ModelFit Fit, double[] Pred) FitModel(string model, PantheonSn[] sample)
    {
        int n = sample.Length;
        var z = sample.Select(s => s.Zhd).ToArray();
        var mu = sample.Select(s => s.MuObs).ToArray();
        var w = sample.Select(s => 1.0 / (s.SigmaMu * s.SigmaMu)).ToArray();

        double[] DLcdm(double om)
        {
            var D = new double[n];
            for (int i = 0; i < n; i++) D[i] = (1.0 + z[i]) * ComovingIntegral(z[i], om);
            return D;
        }
        double[] DEds()
        {
            var D = new double[n];
            for (int i = 0; i < n; i++)
                D[i] = (1.0 + z[i]) * 2.0 * (1.0 - 1.0 / Math.Sqrt(1.0 + z[i]));
            return D;
        }
        double[] ApplyGamma(double[] Dbase, double gamma)
        {
            var D = new double[n];
            for (int i = 0; i < n; i++) D[i] = Dbase[i] * (1.0 + gamma * z[i] / (1.0 + z[i]));
            return D;
        }

        if (model == "lcdm")
        {
            var (omBest, _) = GoldenMin(om => FitH0(DLcdm(om), mu, w).Chi2, 0.05, 0.95);
            var (h0, chi2, pred) = FitH0(DLcdm(omBest), mu, w);
            var fit = MakeFit(model, 2, h0, omBest, 0.0, chi2, pred, sample,
                AgeLcdmGyr(h0, omBest), "flat LambdaCDM baseline (Om_Lambda=1-Om)");
            return (fit, pred);
        }
        if (model == "eds")
        {
            var (h0, chi2, pred) = FitH0(DEds(), mu, w);
            var fit = MakeFit(model, 1, h0, 1.0, 0.0, chi2, pred, sample, AgeEdsGyr(h0),
                "matter-only EdS (Om=1, Om_Lambda=0), pure missing-acceleration deficit");
            return (fit, pred);
        }
        if (model == "eds_gflux")
        {
            double[]? bestP = null;
            double hBest = 0, gBest = 0;
            double chi2G(double gamma) => FitH0(ApplyGamma(DEds(), gamma), mu, w).Chi2;
            var (gOpt, _) = GoldenMin(chi2G, -2.0, 5.0);
            var D = ApplyGamma(DEds(), gOpt);
            var (h0, chi2, pred) = FitH0(D, mu, w);
            gBest = gOpt; hBest = h0; bestP = pred;
            var fit = MakeFit(model, 2, hBest, 1.0, gBest, chi2, bestP, sample, AgeEdsGyr(hBest),
                "hybrid EdS + Gflux time-deficit d_L=d_c(1+z)[1+gamma z/(1+z)]");
            return (fit, bestP);
        }
        // hybrid flat LCDM + residual time-deficit gamma
        {
            double[]? bestPred = null;
            double bestOm = 0, bestG = 0, bestChi2 = double.MaxValue;
            var DedsBase = DEds(); // not used here
            // Outer golden over Omega_m; inner golden over gamma
            double Chi2Outer(double om)
            {
                var Dbase = DLcdm(om);
                var (g, _) = GoldenMin(gamma => FitH0(ApplyGamma(Dbase, gamma), mu, w).Chi2, -1.0, 2.0);
                return FitH0(ApplyGamma(Dbase, g), mu, w).Chi2;
            }
            var (omOpt, _) = GoldenMin(Chi2Outer, 0.05, 0.95, 60);
            var DbaseBest = DLcdm(omOpt);
            double Chi2Inner(double gamma) => FitH0(ApplyGamma(DbaseBest, gamma), mu, w).Chi2;
            var (gOpt, _) = GoldenMin(Chi2Inner, -1.0, 2.0, 80);
            var Dfinal = ApplyGamma(DbaseBest, gOpt);
            var (h0, chi2, pred) = FitH0(Dfinal, mu, w);
            bestOm = omOpt; bestG = gOpt; bestChi2 = chi2; bestPred = pred;
            var fit = MakeFit(model, 3, h0, bestOm, bestG, bestChi2, bestPred, sample,
                AgeLcdmGyr(h0, bestOm), "hybrid flat LambdaCDM + residual time-deficit gamma");
            return (fit, bestPred);
        }
    }

    public static G15Result Run()
    {
        var result = new G15Result();
        string? dir = G14_CosmologyNoExpansion.FindDataDirectory();
        result.HasExternalData = dir is not null;
        result.DataDirectory = dir ?? "(missing: synthetic fallback)";

        List<PantheonSn> parsed = dir is not null
            ? G14_CosmologyNoExpansion.ParsePantheon(Path.Combine(dir, "Pantheon+SH0ES.dat"))
            : new List<PantheonSn>();
        if (parsed.Count == 0)
        {
            result.HasExternalData = false;
            result.DataDirectory = "(missing: synthetic fallback)";
            parsed = G14_CosmologyNoExpansion.BuildSyntheticSample();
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
        var fits = new List<G15ModelFit>();
        var residuals = new List<G15ResidualRow>();
        foreach (string model in new[] { "lcdm", "eds", "eds_gflux", "lcdm_gflux" })
        {
            var (fit, pred) = FitModel(model, sample);
            fits.Add(fit);
            for (int i = 0; i < sample.Length; i++)
                residuals.Add(new G15ResidualRow(model, sample[i].Cid, sample[i].Zhd, sample[i].MuObs,
                    sample[i].SigmaMu, pred[i], sample[i].MuObs - pred[i], sample[i].Zhd > HighZThreshold));
        }
        result.Fits = fits.ToArray();
        result.Residuals = residuals.ToArray();
        return result;
    }
}
