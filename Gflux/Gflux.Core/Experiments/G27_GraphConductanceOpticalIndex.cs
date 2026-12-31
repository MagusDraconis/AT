using System.Globalization;
using System.Numerics;

namespace Gflux.Core.Experiments;

public sealed record G27GraphIndexRow(double H, double RadiusOverR0, double U, double Alpha,
    double GijOverG0, double NAxis, double NDiagonal, double NFitAxis, double ResidualAxis,
    double AnisotropyFraction);

public sealed record G27FitRow(double H, double KFitAxis, double KFitDiagonal,
    double InterceptAxis, double FitResidualRms, double MaxAbsResidual,
    double KMinus2, double AnisotropyAtU1e3, double FitRatio);

public sealed record G27SaturationRow(string Kind, int S, double GcRatio, double XEff, double SEff,
    double CondRms, double SpeedRms, double BestX, double BestS, double BestRms, string Note);

public sealed class G27Result
{
    public double K0 = G27_GraphConductanceOpticalIndex.K0;
    public double[] HValues = G27_GraphConductanceOpticalIndex.HValues;
    public double[] Radii = G27_GraphConductanceOpticalIndex.Radii;
    public G27GraphIndexRow[] IndexRows = Array.Empty<G27GraphIndexRow>();
    public G27FitRow[] FitRows = Array.Empty<G27FitRow>();

    public double RuleQ1KFit, RuleQ2KFit, RuleQ4KFit;
    public double FinestKFit => FitRows.Length > 0 ? FitRows[^1].KFitAxis : double.NaN;
    public double FinestResidualRms => FitRows.Length > 0 ? FitRows[^1].FitResidualRms : double.NaN;
    public double FinestAnisotropy => FitRows.Length > 0 ? FitRows[^1].AnisotropyAtU1e3 : double.NaN;

    public G27SaturationRow[] SaturationRows = Array.Empty<G27SaturationRow>();
    public double BestSpeedFitX, BestSpeedFitS, BestSpeedFitRms;
    public double BestCondFitX, BestCondFitS, BestCondFitRms;
}

/// <summary>
/// G27_GraphConductanceOpticalIndex — derive the effective optical index n_eff(r) of a discrete
/// conductance graph and test whether a nonlinear conductance saturation reproduces the G26b cutoff.
///
/// Task 1 — minimal cubic lattice graph (spacing h) with local clock rate alpha_i = sqrt(1 - 2 U_i),
/// U_i = |Phi_i|/c^2 = (GM/c^2)/r_i. Edge conductance:
///   G_ij = G0 * (alpha_i alpha_j)^q,   q = 2 (two time-budget capacities per edge; q=1,4 controls).
/// Node capacity C=1; vacuum conductance G0=1/h^2 makes the vacuum wave speed c0=h sqrt(G0/C)=1.
/// The discrete graph wave operator C u_tt = sum_j G_ij (u_j-u_i) acts on a plane wave; its eigenvalue
/// is computed numerically by applying the six-neighbor graph Laplacian stencil:
///   omega^2 = -(1/C) Re[ sum_{±x,±y,±z} G (e^{i k_d h} - 1) ].
/// Measured phase speed v=omega/k, effective index n_eff=c0/v=k/omega; no formula 1+2|Phi|/c^2 is inserted.
/// Weak-field fit n_eff = intercept + k_fit U over r/(GM/c^2) = {1000,2000,5000,10000} (U=1e-4..1e-3),
/// h = {0.2,0.1,0.05}, k0=0.5 (fixed physical wavenumber). Axis vs body-diagonal propagation gives
/// the isotropy diagnostic; q=1,2,4 at the finest h shows that k_fit equals the free conductance
/// exponent q (so q=2 is a model input, not derived from graph topology).
///
/// Task 2 — saturating conductance rule G_ij -> G_ij * S_sat(x), x=|grad Phi|/a0 = a/a0,
///   S_sat(x) = [1 + (x/g_c)^s]^-1, s in {1,2,3}, g_c/a0 in {1,3,10,30}.
/// Two possible macroscopic responses are compared against G26b phi(x)=[1+(x/10)^3]^-1:
///   phi_cond = S_sat (normalized conductance / squared-speed response);
///   phi_speed = sqrt(S_sat) (the propagation-speed ratio actually seen by the graph Laplacian).
/// A deterministic 2D fit of phi_speed(x)=[1+(x/X)^s]^-1/2 to G26b gives (X_eff,s_eff) and RMS.
/// </summary>
public static class G27_GraphConductanceOpticalIndex
{
    public const double K0 = 0.5;
    public static readonly double[] HValues = { 0.2, 0.1, 0.05 };
    public static readonly double[] Radii = { 1000.0, 2000.0, 5000.0, 10000.0 };
    public const double UAnisotropyCheck = 1.0e-3;
    public static readonly int[] SaturationS = { 1, 2, 3 };
    public static readonly double[] GcRatios = { 1.0, 3.0, 10.0, 30.0 };

    // Apply six-neighbor graph Laplacian stencil numerically to a plane wave at one node.
    private static double GraphOmegaSq(double kx, double ky, double kz, double h, double G, double C)
    {
        var sum = Complex.Zero;
        var dirs = new[]
        {
            (kx, 0.0, 0.0), (-kx, 0.0, 0.0),
            (0.0, ky, 0.0), (0.0, -ky, 0.0),
            (0.0, 0.0, kz), (0.0, 0.0, -kz),
        };
        foreach (var (dx, dy, dz) in dirs)
        {
            double phase = (dx + dy + dz) * h;
            sum += G * (Complex.Exp(new Complex(0.0, phase)) - 1.0);
        }
        return -sum.Real / C;
    }

    private static double NEffAxis(double h, double k, double gOverG0)
    {
        double G0 = 1.0 / (h * h);
        double G = G0 * gOverG0;
        double om = Math.Sqrt(GraphOmegaSq(k, 0.0, 0.0, h, G, 1.0));
        return k / om; // c0 = 1
    }

    private static double NEffDiagonal(double h, double k, double gOverG0)
    {
        double kd = k / Math.Sqrt(3.0);
        double G0 = 1.0 / (h * h);
        double G = G0 * gOverG0;
        double om = Math.Sqrt(GraphOmegaSq(kd, kd, kd, h, G, 1.0));
        return k / om;
    }

    private static (double Slope, double Intercept, double Rms, double MaxAbs) LinearFit(double[] xs, double[] ys)
    {
        int n = xs.Length;
        double mx = xs.Average(), my = ys.Average();
        double sxx = 0.0, sxy = 0.0;
        for (int i = 0; i < n; i++)
        {
            sxx += (xs[i] - mx) * (xs[i] - mx);
            sxy += (xs[i] - mx) * (ys[i] - my);
        }
        double slope = sxy / sxx;
        double intercept = my - slope * mx;
        double ss = 0.0, maxAbs = 0.0;
        for (int i = 0; i < n; i++)
        {
            double r = ys[i] - (intercept + slope * xs[i]);
            ss += r * r;
            maxAbs = Math.Max(maxAbs, Math.Abs(r));
        }
        return (slope, intercept, Math.Sqrt(ss / n), maxAbs);
    }

    private static (double Slope, double Intercept, double Rms, double MaxAbs) FitRuleQ(int q, double h)
    {
        var us = new double[Radii.Length];
        var na = new double[Radii.Length];
        for (int i = 0; i < Radii.Length; i++)
        {
            double u = 1.0 / Radii[i];
            double alpha = Math.Sqrt(1.0 - 2.0 * u);
            double gOverG0 = Math.Pow(alpha * alpha, q); // (alpha_i alpha_j)^q with equal endpoints
            us[i] = u;
            na[i] = NEffAxis(h, K0, gOverG0);
        }
        return LinearFit(us, na);
    }

    private static double TargetPhi(double x) => 1.0 / (1.0 + Math.Pow(x / 10.0, 3.0));

    private static double[] MakeXGrid(int n = 241)
    {
        // log-spaced 0.1 .. 1e5
        double lo = Math.Log(0.1), hi = Math.Log(1.0e5);
        var xs = new double[n];
        for (int i = 0; i < n; i++)
            xs[i] = Math.Exp(lo + (hi - lo) * i / (n - 1));
        return xs;
    }

    private static double SpeedResponseRms(double X, double s, double[] grid)
    {
        double rms = 0.0;
        for (int i = 0; i < grid.Length; i++)
        {
            double model = 1.0 / Math.Sqrt(1.0 + Math.Pow(grid[i] / X, s));
            double r = model - TargetPhi(grid[i]);
            rms += r * r;
        }
        return Math.Sqrt(rms / grid.Length);
    }

    private static double CondResponseRms(double X, double s, double[] grid)
    {
        double rms = 0.0;
        for (int i = 0; i < grid.Length; i++)
        {
            double model = 1.0 / (1.0 + Math.Pow(grid[i] / X, s));
            double r = model - TargetPhi(grid[i]);
            rms += r * r;
        }
        return Math.Sqrt(rms / grid.Length);
    }

    private static (double X, double S, double Rms) FitResponse(double[] grid, bool speedShape)
    {
        double Eval(double lnX, double s)
        {
            double X = Math.Exp(lnX);
            if (speedShape) return SpeedResponseRms(X, s, grid);
            return CondResponseRms(X, s, grid);
        }
        // deterministic coarse 2D grid
        double bestLnX = Math.Log(10.0), bestS = 3.0, bestRms = double.MaxValue;
        for (int i = 0; i <= 80; i++)
        {
            double lnX = Math.Log(0.3) + (Math.Log(100.0) - Math.Log(0.3)) * i / 80.0;
            for (int j = 0; j <= 60; j++)
            {
                double s = 0.5 + (8.0 - 0.5) * j / 60.0;
                double r = Eval(lnX, s);
                if (r < bestRms) { bestRms = r; bestLnX = lnX; bestS = s; }
            }
        }
        // coordinate refinement with shrinking steps
        double stepLnX = 0.05, stepS = 0.1;
        for (int iter = 0; iter < 200; iter++)
        {
            bool improved = false;
            foreach (var dl in new[] { stepLnX, -stepLnX })
            {
                double r = Eval(bestLnX + dl, bestS);
                if (r < bestRms) { bestRms = r; bestLnX += dl; improved = true; }
            }
            foreach (var ds in new[] { stepS, -stepS })
            {
                double r = Eval(bestLnX, bestS + ds);
                if (r < bestRms) { bestRms = r; bestS += ds; improved = true; }
            }
            if (!improved)
            {
                stepLnX *= 0.5;
                stepS *= 0.5;
                if (stepLnX < 1e-8 && stepS < 1e-8) break;
            }
        }
        return (Math.Exp(bestLnX), bestS, bestRms);
    }

    public static G27Result Run()
    {
        var result = new G27Result();

        // ================= Task 1 =================
        var indexRows = new List<G27GraphIndexRow>();
        var fitRows = new List<G27FitRow>();
        foreach (double h in HValues)
        {
            var us = new double[Radii.Length];
            var nAxis = new double[Radii.Length];
            var nDiag = new double[Radii.Length];
            for (int i = 0; i < Radii.Length; i++)
            {
                double rOverR0 = Radii[i];
                double u = 1.0 / rOverR0;
                double alpha = Math.Sqrt(1.0 - 2.0 * u);
                double gOverG0 = Math.Pow(alpha * alpha, 2.0); // (alpha_i alpha_j)^2
                double na = NEffAxis(h, K0, gOverG0);
                double nd = NEffDiagonal(h, K0, gOverG0);
                us[i] = u; nAxis[i] = na; nDiag[i] = nd;
                indexRows.Add(new G27GraphIndexRow(h, rOverR0, u, alpha, gOverG0, na, nd,
                    double.NaN, double.NaN, Math.Abs(na - nd) / (0.5 * (na + nd))));
            }
            var fitA = LinearFit(us, nAxis);
            var fitD = LinearFit(us, nDiag);
            // refill residuals/nfit for this h
            for (int i = 0; i < Radii.Length; i++)
            {
                var row = indexRows[indexRows.Count - Radii.Length + i];
                double nfit = fitA.Intercept + fitA.Slope * us[i];
                indexRows[indexRows.Count - Radii.Length + i] = row with
                {
                    NFitAxis = nfit,
                    ResidualAxis = nAxis[i] - nfit,
                };
            }
            double uChk = UAnisotropyCheck;
            double alphaChk = Math.Sqrt(1.0 - 2.0 * uChk);
            double gChk = Math.Pow(alphaChk * alphaChk, 2.0);
            double naChk = NEffAxis(h, K0, gChk);
            double ndChk = NEffDiagonal(h, K0, gChk);
            double aniso = Math.Abs(naChk - ndChk) / (0.5 * (naChk + ndChk));
            fitRows.Add(new G27FitRow(h, fitA.Slope, fitD.Slope, fitA.Intercept,
                fitA.Rms, fitA.MaxAbs, fitA.Slope - 2.0, aniso,
                fitA.Slope / 2.0));
        }
        result.IndexRows = indexRows.ToArray();
        result.FitRows = fitRows.ToArray();

        // conductance exponent q controls: k_fit = q
        result.RuleQ1KFit = FitRuleQ(1, HValues[^1]).Slope;
        result.RuleQ2KFit = FitRuleQ(2, HValues[^1]).Slope;
        result.RuleQ4KFit = FitRuleQ(4, HValues[^1]).Slope;

        // ================= Task 2 =================
        var grid = MakeXGrid();
        var satRows = new List<G27SaturationRow>();
        foreach (int s in SaturationS)
        {
            foreach (double gc in GcRatios)
            {
                double condRms = 0.0, speedRms = 0.0;
                for (int i = 0; i < grid.Length; i++)
                {
                    double S = 1.0 / (1.0 + Math.Pow(grid[i] / gc, s));
                    double target = TargetPhi(grid[i]);
                    condRms += Math.Pow(S - target, 2);
                    speedRms += Math.Pow(Math.Sqrt(S) - target, 2);
                }
                condRms = Math.Sqrt(condRms / grid.Length);
                speedRms = Math.Sqrt(speedRms / grid.Length);
                satRows.Add(new G27SaturationRow("sweep", s, gc, gc, s,
                    condRms, speedRms, double.NaN, double.NaN, double.NaN,
                    "raw conductance S vs speed ratio sqrt(S) against G26b target [1+(x/10)^3]^-1"));
            }
        }
        var bestSpeed = FitResponse(grid, speedShape: true);
        var bestCond = FitResponse(grid, speedShape: false);
        result.BestSpeedFitX = bestSpeed.X; result.BestSpeedFitS = bestSpeed.S; result.BestSpeedFitRms = bestSpeed.Rms;
        result.BestCondFitX = bestCond.X; result.BestCondFitS = bestCond.S; result.BestCondFitRms = bestCond.Rms;
        satRows.Add(new G27SaturationRow("best_fit_speed", 0, double.NaN,
            bestSpeed.X, bestSpeed.S, double.NaN, bestSpeed.Rms,
            bestSpeed.X, bestSpeed.S, bestSpeed.Rms,
            "continuous best fit of graph propagation-speed response [1+(x/X)^s]^-1/2 to G26b cutoff"));
        satRows.Add(new G27SaturationRow("best_fit_cond", 0, double.NaN,
            bestCond.X, bestCond.S, bestCond.Rms, double.NaN,
            bestCond.X, bestCond.S, bestCond.Rms,
            "continuous best fit of conductance S=[1+(x/X)^s]^-1 to G26b cutoff"));
        result.SaturationRows = satRows.ToArray();
        return result;
    }
}
