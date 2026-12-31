using System.Globalization;

namespace Gflux.Core.Experiments;

public sealed record BaoDataPoint(double Z, string Observable, double Value, double Sigma, string Source);

public sealed record G19ModelFit(string Model, double H0, double OmegaM, double Gamma, double Beta,
    double Chi2Fixed, int DofFixed, double Chi2FixedRed, double FreeRd, double Chi2Free, int DofFree,
    double Chi2FreeRed, double Fap05, double Fap15, double Fap23, double FapRel05, double FapRel15,
    double FapRel23, string Note);

public sealed record G19ResidualRow(string Model, double Z, string Observable, double Value, double Sigma,
    double PredFixed, double FracResidualFixed, double PredFree, double FracResidualFree, double PullFree);

public sealed class G19Result
{
    public BaoDataPoint[] Data = Array.Empty<BaoDataPoint>();
    public G19ModelFit[] Models = Array.Empty<G19ModelFit>();
    public G19ResidualRow[] Residuals = Array.Empty<G19ResidualRow>();
    public double StandardRd = G19_BAOSoundHorizon.RdStandard;
    public double BestBaoGammaDhF, BestBaoGammaDhDivF;
    public double BestBaoChi2DhF, BestBaoChi2DhDivF;
}

/// <summary>
/// G19_BAOSoundHorizon — cosmic ruler (BAO) test of the G14/G15 models.
///
/// Self-contained representative SDSS/BOSS/eBOSS/DESI-era BAO table (15 measurements over z=0.15..2.33:
/// D_V/r_d at z=0.15, and D_M/r_d, D_H/r_d at z=0.38, 0.51, 0.61, 0.70, 0.85, 1.48, 2.33).
/// Standard ruler r_d=147.09 Mpc; each model is evaluated both with fixed r_d and with a free-fitted
/// ruler scale (distinguishing a simple H0/r_d rescaling from a redshift-shape mismatch).
///
/// Models (parameters taken from the G15/G14 Pantheon+ fits):
///   1. flat LambdaCDM: H0=72.974, Om=0.3508  (D_M, D_H from E(z), r_d fixed/free)
///   2. matter-only EdS: H0=67.466, Om=1, Om_L=0
///   3. hybrid EdS + Gflux time-deficit: H0=73.158, gamma=+0.5468; spatial EdS ruler D_M=d_c,
///      D_H=c/H_EdS; plus a variant D_H -> D_H [1+gamma z/(1+z)] testing whether a clock-rate rescaling
///      of the radial ruler helps the fit or breaks the Alcock-Paczynski ratio F_AP=D_M/D_H.
///   4. static Gflux IR optical field: H0=72.720, beta=0.193; static d_c=(c/H0)ln(1+z),
///      D_M=d_c, D_H=d d_c/dz=(c/H0)/(1+z).
/// </summary>
public static class G19_BAOSoundHorizon
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public const double C = 299792.458;                  // km/s
    public const double RdStandard = 147.09;             // Mpc

    public static readonly BaoDataPoint[] BaoData =
    {
        new(0.15, "DV", 4.47, 0.17, "SDSS-MGS (representative)"),
        new(0.38, "DM", 10.27, 0.15, "BOSS DR12 (representative)"),
        new(0.38, "DH", 24.89, 0.54, "BOSS DR12 (representative)"),
        new(0.51, "DM", 13.38, 0.18, "BOSS DR12 (representative)"),
        new(0.51, "DH", 22.43, 0.44, "BOSS DR12 (representative)"),
        new(0.61, "DM", 15.45, 0.20, "BOSS DR12 (representative)"),
        new(0.61, "DH", 20.66, 0.41, "BOSS DR12 (representative)"),
        new(0.70, "DM", 17.86, 0.33, "eBOSS LRG (representative)"),
        new(0.70, "DH", 19.33, 0.53, "eBOSS LRG (representative)"),
        new(0.85, "DM", 21.00, 0.60, "eBOSS ELG (representative)"),
        new(0.85, "DH", 17.50, 0.60, "eBOSS ELG (representative)"),
        new(1.48, "DM", 30.69, 0.80, "eBOSS QSO (representative)"),
        new(1.48, "DH", 13.26, 0.55, "eBOSS QSO (representative)"),
        new(2.33, "DM", 37.60, 1.10, "eBOSS Ly-alpha (representative)"),
        new(2.33, "DH", 8.93, 0.28, "eBOSS Ly-alpha (representative)"),
    };

    private enum ModelKind { Lcdm, HybridDhRescaled, Static }

    private static (double H0, double Om, double Gamma, ModelKind Kind) Params(string model) => model switch
    {
        "lcdm" => (72.97429897629262, 0.3508187203704897, 0.0, ModelKind.Lcdm),
        "eds" => (67.46614209084812, 1.0, 0.0, ModelKind.Lcdm),
        "hybrid_eds_gflux" => (73.1581305475141, 1.0, 0.5468351992496603, ModelKind.Lcdm),
        "hybrid_eds_gflux_dhF" => (73.1581305475141, 1.0, 0.5468351992496603, ModelKind.HybridDhRescaled),
        "static_ir_field" => (72.7199, 0.0, 0.0, ModelKind.Static),
        _ => throw new ArgumentException(model),
    };

    /// <summary>D_M, D_H in Mpc at redshift z for the model.</summary>
    public static (double Dm, double Dh) Distances(string model, double z)
    {
        var (h0, om, gamma, kind) = Params(model);
        if (kind == ModelKind.Static)
        {
            double dc = C / h0 * Math.Log(1.0 + z);
            return (dc, C / h0 / (1.0 + z));
        }
        if (om >= 1.0 - 1e-12)
        {
            double dc = 2.0 * (C / h0) * (1.0 - 1.0 / Math.Sqrt(1.0 + z));
            double dh = C / h0 / Math.Pow(1.0 + z, 1.5);
            if (kind == ModelKind.HybridDhRescaled) dh *= 1.0 + gamma * z / (1.0 + z);
            return (dc, dh);
        }
        double integral = G14_CosmologyNoExpansion.ComovingIntegral(z, om);
        double dm = (C / h0) * integral;
        double e = Math.Sqrt(om * Math.Pow(1.0 + z, 3) + 1.0 - om);
        double dhL = C / (h0 * e);
        return (dm, dhL);
    }

    public static double Distance(string model, double z, string observable)
    {
        var (dm, dh) = Distances(model, z);
        return observable switch
        {
            "DM" => dm,
            "DH" => dh,
            "DV" => Math.Cbrt(z * dm * dm * dh),
            _ => throw new ArgumentException(observable),
        };
    }

    public static double Fap(string model, double z)
    {
        var (dm, dh) = Distances(model, z);
        return dm / dh;
    }

    private static (double Chi2, double[] Pred) Chi2AtRd(string model, double rd, bool free)
    {
        var data = BaoData;
        var pred = new double[data.Length];
        double chi2 = 0.0;
        for (int i = 0; i < data.Length; i++)
        {
            double d = Distance(model, data[i].Z, data[i].Observable);
            pred[i] = d / rd;
            double r = (data[i].Value - pred[i]) / data[i].Sigma;
            chi2 += r * r;
        }
        return (chi2, pred);
    }

    private static (double Rd, double Chi2, double[] Pred) FitFreeRd(string model)
    {
        var data = BaoData;
        double num = 0.0, den = 0.0;
        for (int i = 0; i < data.Length; i++)
        {
            double d = Distance(model, data[i].Z, data[i].Observable);
            double w = 1.0 / (data[i].Sigma * data[i].Sigma);
            num += w * data[i].Value * d;
            den += w * d * d;
        }
        double rd = den / num;
        var (chi2, pred) = Chi2AtRd(model, rd, true);
        return (rd, chi2, pred);
    }

    private static G19ModelFit MakeFit(string model, string note, double fapL05, double fapL15, double fapL23)
    {
        var (h0, om, gamma, _) = Params(model);
        var (chi2Fixed, predFixed) = Chi2AtRd(model, RdStandard, false);
        var (rdFree, chi2Free, predFree) = FitFreeRd(model);
        int n = BaoData.Length;
        double f05 = Fap(model, 0.5), f15 = Fap(model, 1.5), f23 = Fap(model, 2.3);
        return new G19ModelFit(model, h0, om, gamma, model == "static_ir_field" ? 0.192989 : 0.0,
            chi2Fixed, n, chi2Fixed / n, rdFree, chi2Free, n - 1, chi2Free / (n - 1),
            f05, f15, f23, f05 / fapL05 - 1.0, f15 / fapL15 - 1.0, f23 / fapL23 - 1.0, note);
    }

    public static G19Result Run()
    {
        var result = new G19Result { Data = BaoData };
        double fL05 = Fap("lcdm", 0.5), fL15 = Fap("lcdm", 1.5), fL23 = Fap("lcdm", 2.3);

        var models = new[]
        {
            MakeFit("lcdm", "flat LambdaCDM baseline (G15 best-fit H0, Omega_m)", fL05, fL15, fL23),
            MakeFit("eds", "matter-only EdS baseline (Omega_m=1, Omega_Lambda=0)", fL05, fL15, fL23),
            MakeFit("hybrid_eds_gflux", "hybrid EdS + Gflux time-deficit (G15 gamma=+0.5468), EdS spatial ruler", fL05, fL15, fL23),
            MakeFit("hybrid_eds_gflux_dhF", "hybrid EdS + Gflux with radial clock-rate rescaling D_H -> D_H[1+gamma z/(1+z)]", fL05, fL15, fL23),
            MakeFit("static_ir_field", "static Gflux IR optical field (G14 best-fit H0, beta), static comoving ruler", fL05, fL15, fL23),
        };
        result.Models = models;

        var resid = new List<G19ResidualRow>();
        foreach (var m in models)
        {
            var (_, predFixed) = Chi2AtRd(m.Model, RdStandard, false);
            var (rdFree, _, predFree) = FitFreeRd(m.Model);
            for (int i = 0; i < BaoData.Length; i++)
            {
                var d = BaoData[i];
                resid.Add(new G19ResidualRow(m.Model, d.Z, d.Observable, d.Value, d.Sigma,
                    predFixed[i], (d.Value - predFixed[i]) / d.Value,
                    predFree[i], (d.Value - predFree[i]) / d.Value,
                    (d.Value - predFree[i]) / d.Sigma));
            }
        }
        result.Residuals = resid.ToArray();

        // Fit gamma for the D_H-rescaled hybrid variants while keeping free r_d (shape-only test)
        double BestChi2DhF(double gamma)
        {
            // model with gamma as variable: scale DH by 1+gamma z/(1+z), EdS geometry H0=73.158
            const double h0 = 73.1581305475141;
            double num = 0.0, den = 0.0;
            double[] D = new double[BaoData.Length];
            for (int i = 0; i < BaoData.Length; i++)
            {
                double z = BaoData[i].Z;
                double dc = 2.0 * (C / h0) * (1.0 - 1.0 / Math.Sqrt(1.0 + z));
                double dh = C / h0 / Math.Pow(1.0 + z, 1.5) * (1.0 + gamma * z / (1.0 + z));
                D[i] = BaoData[i].Observable switch { "DM" => dc, "DH" => dh, _ => Math.Cbrt(z * dc * dc * dh) };
                double w = 1.0 / (BaoData[i].Sigma * BaoData[i].Sigma);
                num += w * BaoData[i].Value * D[i]; den += w * D[i] * D[i];
            }
            double rd = den / num, chi2 = 0.0;
            for (int i = 0; i < BaoData.Length; i++)
            {
                double r = (BaoData[i].Value - D[i] / rd) / BaoData[i].Sigma;
                chi2 += r * r;
            }
            return chi2;
        }
        double BestChi2DhDivF(double gamma)
        {
            const double h0 = 73.1581305475141;
            double num = 0.0, den = 0.0;
            double[] D = new double[BaoData.Length];
            for (int i = 0; i < BaoData.Length; i++)
            {
                double z = BaoData[i].Z;
                double dc = 2.0 * (C / h0) * (1.0 - 1.0 / Math.Sqrt(1.0 + z));
                double dh = C / h0 / Math.Pow(1.0 + z, 1.5) / (1.0 + gamma * z / (1.0 + z));
                D[i] = BaoData[i].Observable switch { "DM" => dc, "DH" => dh, _ => Math.Cbrt(z * dc * dc * dh) };
                double w = 1.0 / (BaoData[i].Sigma * BaoData[i].Sigma);
                num += w * BaoData[i].Value * D[i]; den += w * D[i] * D[i];
            }
            double rd = den / num, chi2 = 0.0;
            for (int i = 0; i < BaoData.Length; i++)
            {
                double r = (BaoData[i].Value - D[i] / rd) / BaoData[i].Sigma;
                chi2 += r * r;
            }
            return chi2;
        }
        var g1 = G14_CosmologyNoExpansion.GoldenMin(BestChi2DhF, -3.0, 3.0);
        var g2 = G14_CosmologyNoExpansion.GoldenMin(BestChi2DhDivF, -3.0, 3.0);
        result.BestBaoGammaDhF = g1.X; result.BestBaoChi2DhF = g1.F;
        result.BestBaoGammaDhDivF = g2.X; result.BestBaoChi2DhDivF = g2.F;
        return result;
    }
}
