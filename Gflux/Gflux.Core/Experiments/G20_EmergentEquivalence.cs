using System.Globalization;

namespace Gflux.Core.Experiments;

public sealed record G20RefinementRow(double H, double MuHMax, double AccelMu1, double AccelMu2, double AccelMu4,
    double PredAccel, double PredLogAccel, double PredNewton, double RatioMu1, double RatioMu2, double RatioMu4,
    double Eta12, double Eta14, double Eta24, double MaxEnergyDrift, double MaxChargeDrift);

public sealed record G20TrajectoryRow(double H, double Mu, double Time, double Centroid, double EnergyRelDrift,
    double ChargeRelDrift);

public sealed class G20Result
{
    public double Rs = G20_EmergentEquivalence.Rs;
    public double R0 = G20_EmergentEquivalence.R0;
    public double X0 = G20_EmergentEquivalence.X0;
    public double Sigma = G20_EmergentEquivalence.Sigma;
    public double T = G20_EmergentEquivalence.T;
    public double Cfl = G20_EmergentEquivalence.Cfl;
    public double Alpha0, AlphaPrime0, APred, APredLog, APredNewton;
    public G20RefinementRow[] Refinement = Array.Empty<G20RefinementRow>();
    public G20TrajectoryRow[] Trajectories = Array.Empty<G20TrajectoryRow>();
    public double FinestEta12, FinestEta14, FinestEta24;
    public double FinestRatioMu1, FinestRatioMu2, FinestRatioMu4;
    public double FinestEnergyDrift, FinestChargeDrift;
    public double Eta14ScalingExponent;                  // log(eta(0.5)/eta(0.25))/log 2
    public double MasslessK0, MasslessSpeed, MasslessAlpha, MasslessDisplacement, MasslessEnergyDrift;
    public double MasslessPredSpeed;
}

/// <summary>
/// G20_EmergentEquivalence — Weak Equivalence Principle on a discrete time-budget lattice, with no
/// classical force F=-m grad Phi inserted anywhere.
///
/// 1D chain with fixed spacing h and weak-field time-deficit gradient
///     alpha(x) = 1 - r_s / (2 (r0 + x)),   r_s = 1, r0 = 1000, x0 = 0
/// evolving purely by the local clock rate:
///     ddot psi_i = alpha_i^2 [ (psi_{i+1}-2 psi_i+psi_{i-1})/h^2 - mu^2 psi_i ].
/// Canonical momentum p = M psi_dot with M = 1/alpha^2; the continuous energy
///     E = 1/2 sum alpha_i^2 |p_i|^2 - 1/2 psi^dagger L psi
/// is conserved by the symplectic velocity-Verlet / leapfrog integrator.
///
/// Packets: positive-frequency rest-mass wave packets psi(x,0)=Gaussian(x-x0, sigma),
/// psi_dot(0) = -i mu alpha psi (p = -i mu psi / alpha), for mu=1, 2, 4, identical sigma=50,
/// propagated to T=100 with CFL=0.1. The centroid is the conserved-charge centroid
///     <x> = sum x_i Im(psi_i^* p_i) / sum Im(psi_i^* p_i)
/// and the free-fall acceleration is the t^2 coefficient of the trajectory (a = 2 c2).
/// The WKB/weak-field prediction is a_pred = -c^2 alpha alpha' (equivalent to -c^2 d ln alpha/dx
/// and -grad Phi at leading order: -4.9975e-7, -5.0025e-7, -5.0e-7 m/s^2 respectively at x0).
///
/// Eotvos parameter eta(mu_i,mu_j)=|a_i-a_j|/[0.5|a_i+a_j|] is measured for spacings h=1, h/2, h/4
/// (h=1, 0.5, 0.25, optionally 0.125) and converges toward zero as h -> 0.
/// A massless (mu=0) right-moving traveling wave packet (k0=0.2) propagates at speed ~alpha instead
/// of falling.
/// </summary>
public static class G20_EmergentEquivalence
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public const double Rs = 1.0;
    public const double R0 = 1000.0;
    public const double X0 = 0.0;
    public const double Sigma = 50.0;
    public const double T = 100.0;
    public const double Cfl = 0.1;
    public const double XMin = -250.0;
    public const double XMax = 700.0;
    public static readonly double[] HValues = { 1.0, 0.5, 0.25, 0.125 };
    public static readonly double[] Mus = { 1.0, 2.0, 4.0 };
    public const double MasslessK0 = 0.2;

    public static double Alpha(double x) => 1.0 - Rs / (2.0 * (R0 + x));
    public static double AlphaPrime(double x) => Rs / (2.0 * (R0 + x) * (R0 + x));

    private sealed record EvoOutcome(double Accel, double EnergyDriftMax, double ChargeDriftMax,
        double CentroidStart, double CentroidEnd, List<(double T, double X, double ER, double QR)> Samples);

    private static void ComputeL(double[] psiRe, double[] psiIm, double[] outRe, double[] outIm,
        double h, double mu)
    {
        int n = psiRe.Length;
        double invh2 = 1.0 / (h * h), mu2 = mu * mu;
        for (int i = 0; i < n; i++)
        {
            double lr = i > 0 ? psiRe[i - 1] : 0.0;
            double li = i > 0 ? psiIm[i - 1] : 0.0;
            double rr = i < n - 1 ? psiRe[i + 1] : 0.0;
            double ri = i < n - 1 ? psiIm[i + 1] : 0.0;
            outRe[i] = (rr - 2.0 * psiRe[i] + lr) * invh2 - mu2 * psiRe[i];
            outIm[i] = (ri - 2.0 * psiIm[i] + li) * invh2 - mu2 * psiIm[i];
        }
    }

    private static (double E, double Q) EnergyCharge(double[] psiRe, double[] psiIm, double[] pRe, double[] pIm,
        double[] lRe, double[] lIm, double[] a2)
    {
        int n = psiRe.Length;
        double kin = 0.0, pot = 0.0, q = 0.0;
        for (int i = 0; i < n; i++)
        {
            kin += 0.5 * a2[i] * (pRe[i] * pRe[i] + pIm[i] * pIm[i]);
            pot += -0.5 * (psiRe[i] * lRe[i] + psiIm[i] * lIm[i]);
            q += psiRe[i] * pIm[i] - psiIm[i] * pRe[i];
        }
        return (kin + pot, q);
    }

    private static EvoOutcome Evolve(double mu, double h, bool massless = false,
        double k0 = MasslessK0, double tEnd = T, int trajectorySamples = 60)
    {
        int nb = (int)Math.Round((XMax - XMin) / h);
        // interior nodes xmin+h..xmax-h
        int n = nb - 1;
        var xs = new double[n];
        var alpha = new double[n];
        var a2 = new double[n];
        for (int i = 0; i < n; i++)
        {
            xs[i] = XMin + (i + 1) * h;
            alpha[i] = Alpha(xs[i]);
            a2[i] = alpha[i] * alpha[i];
        }
        double maxAlpha = alpha.Max();
        double dt = Cfl * h / maxAlpha;
        int steps = (int)Math.Round(tEnd / dt);

        var psiRe = new double[n];
        var psiIm = new double[n];
        var pRe = new double[n];
        var pIm = new double[n];
        var lRe = new double[n];
        var lIm = new double[n];
        var norm2 = 0.0;
        for (int i = 0; i < n; i++)
        {
            double dx = xs[i] - X0;
            double env = Math.Exp(-0.5 * dx * dx / (Sigma * Sigma));
            if (massless)
            {
                psiRe[i] = env * Math.Cos(k0 * dx);
                psiIm[i] = env * Math.Sin(k0 * dx);
            }
            else
            {
                psiRe[i] = env;
                psiIm[i] = 0.0;
            }
            norm2 += env * env;
        }
        double invNorm = 1.0 / Math.Sqrt(norm2);
        for (int i = 0; i < n; i++) { psiRe[i] *= invNorm; psiIm[i] *= invNorm; }

        // initial psi_dot = -i mu alpha psi (massive, positive frequency) or -i alpha k0 psi (massless)
        for (int i = 0; i < n; i++)
        {
            double w = massless ? alpha[i] * k0 : mu * alpha[i];
            // v = -i w (R + i I) = w I - i w R
            double vRe = w * psiIm[i];
            double vIm = -w * psiRe[i];
            pRe[i] = vRe / a2[i];
            pIm[i] = vIm / a2[i];
        }
        ComputeL(psiRe, psiIm, lRe, lIm, h, mu);
        var (e0, q0) = EnergyCharge(psiRe, psiIm, pRe, pIm, lRe, lIm, a2);
        double eDrift = 0.0, qDrift = 0.0;

        double Centroid(double[] pr, double[] pi)
        {
            double sw = 0.0, sx = 0.0;
            for (int i = 0; i < n; i++)
            {
                double w = psiRe[i] * pi[i] - psiIm[i] * pr[i];
                sw += w;
                sx += xs[i] * w;
            }
            return sx / sw;
        }

        var samples = new List<(double T, double X, double ER, double QR)>();
        double x0c = Centroid(pRe, pIm);
        int stride = Math.Max(1, steps / trajectorySamples);
        double[] fitT = new double[trajectorySamples + 3];
        double[] fitX = new double[trajectorySamples + 3];
        int nFit = 0;
        void Record(int step)
        {
            double t = step * dt;
            var (e, q) = EnergyCharge(psiRe, psiIm, pRe, pIm, lRe, lIm, a2);
            double er = Math.Abs(e - e0) / Math.Abs(e0);
            double qr = Math.Abs(q - q0) / Math.Abs(q0);
            eDrift = Math.Max(eDrift, er);
            qDrift = Math.Max(qDrift, qr);
            double xc = Centroid(pRe, pIm);
            if (nFit < fitT.Length) { fitT[nFit] = t; fitX[nFit] = xc; nFit++; }
            if (step == 0 || step == steps || step % stride == 0)
                samples.Add((t, xc, er, qr));
        }
        Record(0);
        for (int step = 1; step <= steps; step++)
        {
            for (int i = 0; i < n; i++)
            {
                pRe[i] += 0.5 * dt * lRe[i];
                pIm[i] += 0.5 * dt * lIm[i];
            }
            for (int i = 0; i < n; i++)
            {
                psiRe[i] += dt * a2[i] * pRe[i];
                psiIm[i] += dt * a2[i] * pIm[i];
            }
            ComputeL(psiRe, psiIm, lRe, lIm, h, mu);
            for (int i = 0; i < n; i++)
            {
                pRe[i] += 0.5 * dt * lRe[i];
                pIm[i] += 0.5 * dt * lIm[i];
            }
            if (step % stride == 0 || step == steps) Record(step);
        }
        // least-squares quadratic fit X = c0 + c1 t + c2 t^2 over sampled trajectory points
        double s0 = nFit, st = 0, st2 = 0, st3 = 0, st4 = 0, sx = 0, sxt = 0, sxt2 = 0;
        for (int i = 0; i < nFit; i++)
        {
            double t = fitT[i], x = fitX[i];
            double t2 = t * t;
            s0 += 0; // already nFit
            st += t; st2 += t2; st3 += t2 * t; st4 += t2 * t2;
            sx += x; sxt += x * t; sxt2 += x * t2;
        }
        s0 = nFit;
        // Solve 3x3 normal equations for (c0,c1,c2)
        double[,] M =
        {
            { s0, st, st2 },
            { st, st2, st3 },
            { st2, st3, st4 }
        };
        double[] b = { sx, sxt, sxt2 };
        double det = M[0, 0] * (M[1, 1] * M[2, 2] - M[1, 2] * M[2, 1])
                   - M[0, 1] * (M[1, 0] * M[2, 2] - M[1, 2] * M[2, 0])
                   + M[0, 2] * (M[1, 0] * M[2, 1] - M[1, 1] * M[2, 0]);
        double c2 = (M[0, 0] * (M[1, 1] * b[2] - M[1, 2] * b[1])
                   - M[0, 1] * (M[1, 0] * b[2] - M[1, 2] * b[0])
                   + M[0, 2] * (M[1, 0] * b[1] - M[1, 1] * b[0])) / det;
        double accel = 2.0 * c2;
        return new EvoOutcome(accel, eDrift, qDrift, x0c, Centroid(pRe, pIm), samples);
    }

    public static G20Result Run()
    {
        var result = new G20Result
        {
            Alpha0 = Alpha(X0),
            AlphaPrime0 = AlphaPrime(X0)
        };
        result.APred = -result.Alpha0 * result.AlphaPrime0;
        result.APredLog = -result.AlphaPrime0 / result.Alpha0;
        result.APredNewton = -0.5 / ((R0 + X0) * (R0 + X0));

        var refinement = new List<G20RefinementRow>();
        var trajectories = new List<G20TrajectoryRow>();
        foreach (double h in HValues)
        {
            var outcomes = new List<EvoOutcome>();
            foreach (double mu in Mus)
            {
                var o = Evolve(mu, h);
                outcomes.Add(o);
                foreach (var s in o.Samples.Take(30))
                    trajectories.Add(new G20TrajectoryRow(h, mu, s.T, s.X, s.ER, s.QR));
            }
            double a1 = outcomes[0].Accel, a2 = outcomes[1].Accel, a4 = outcomes[2].Accel;
            double Eta(double ai, double aj) => Math.Abs(ai - aj) / (0.5 * Math.Abs(ai + aj));
            double eDrift = outcomes.Max(o => o.EnergyDriftMax);
            double qDrift = outcomes.Max(o => o.ChargeDriftMax);
            refinement.Add(new G20RefinementRow(h, 4.0 * h, a1, a2, a4,
                result.APred, result.APredLog, result.APredNewton,
                a1 / result.APred, a2 / result.APred, a4 / result.APred,
                Eta(a1, a2), Eta(a1, a4), Eta(a2, a4), eDrift, qDrift));
        }
        result.Refinement = refinement.ToArray();
        result.Trajectories = trajectories.ToArray();
        var finest = refinement[^1];
        result.FinestEta12 = finest.Eta12;
        result.FinestEta14 = finest.Eta14;
        result.FinestEta24 = finest.Eta24;
        result.FinestRatioMu1 = finest.RatioMu1;
        result.FinestRatioMu2 = finest.RatioMu2;
        result.FinestRatioMu4 = finest.RatioMu4;
        result.FinestEnergyDrift = refinement.Max(x => x.MaxEnergyDrift);
        result.FinestChargeDrift = refinement.Max(x => x.MaxChargeDrift);
        // convergence exponent of eta14 between h=0.5 and h=0.25
        var r05 = refinement.First(x => Math.Abs(x.H - 0.5) < 1e-9);
        var r025 = refinement.First(x => Math.Abs(x.H - 0.25) < 1e-9);
        result.Eta14ScalingExponent = Math.Log(r05.Eta14 / r025.Eta14) / Math.Log(2.0);

        // Massless traveling wave packet contrast (h=0.5)
        var massless = Evolve(0.0, 0.5, massless: true, k0: MasslessK0, tEnd: 30.0);
        result.MasslessK0 = MasslessK0;
        result.MasslessSpeed = (massless.CentroidEnd - massless.CentroidStart) / 30.0;
        result.MasslessAlpha = Alpha(X0);
        result.MasslessPredSpeed = result.MasslessAlpha * Math.Cos(MasslessK0 * 0.5 / 2.0);
        result.MasslessDisplacement = massless.CentroidEnd - massless.CentroidStart;
        result.MasslessEnergyDrift = massless.EnergyDriftMax;
        return result;
    }
}
