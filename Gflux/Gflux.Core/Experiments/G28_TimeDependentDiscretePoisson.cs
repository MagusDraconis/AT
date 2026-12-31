using System.Numerics;

namespace Gflux.Core.Experiments;

public sealed record G28StaticRow(double H, int Nodes, double DomainR, double Gamma, double TotalTime,
    double RelL2VsAnalytic, double MaxAbsVsDirect, double RelaxResidual, double UAtR1);

public sealed record G28CausalRow(string Direction, double H, double Dt, double Radius, double ArrivalTime,
    double FrontSpeed, double PeakAmplitude, double Threshold);

public sealed record G28MovingRow(double VOverC, double VKmS, double Gamma, double LagLength,
    double LagOverSigma, double PeakU, double LagOverSourceWidth);

public sealed class G28Result
{
    public double GammaRelax = G28_TimeDependentDiscretePoisson.GammaRelax;
    public double RelaxTime = G28_TimeDependentDiscretePoisson.RelaxTime;
    public double RadialDomainR = G28_TimeDependentDiscretePoisson.RadialDomainR;
    public double[] StaticH = G28_TimeDependentDiscretePoisson.StaticH;

    public G28StaticRow[] StaticRows = Array.Empty<G28StaticRow>();
    public double CausalCH = G28_TimeDependentDiscretePoisson.CausalH;
    public double CausalDt = G28_TimeDependentDiscretePoisson.CausalDt;
    public G28CausalRow[] CausalRows = Array.Empty<G28CausalRow>();
    public double AxisMeanSpeed, DiagonalMeanSpeed, AnisotropyFraction;

    public double[] MovingVelocities = G28_TimeDependentDiscretePoisson.MovingVelocities;
    public double[] MovingGammas = G28_TimeDependentDiscretePoisson.MovingGammas;
    public double SourceSigma = G28_TimeDependentDiscretePoisson.SourceSigma;
    public G28MovingRow[] MovingRows = Array.Empty<G28MovingRow>();
}

/// <summary>
/// G28_TimeDependentDiscretePoisson — time-dependent discrete wave / relaxed-Poisson field equation
/// (dimensionless U=|Phi|/c^2, c0=1, GM/c^2=1):
///     U_tt + gamma U_t - lap_h U = (4 pi G/c^2) rho.
///
/// Task 1a — static limit in a spherically symmetric finite-volume radial chain (the spherical reduction
/// of the 3D cubic Laplacian): cell centres r_i=(i+1/2)h, volumes V_i, face areas A_{i+1/2}, source mass
/// in cell 0 (integral 4 pi), outer asymptotic gauge U + R U' = 0 (fixes additive constant without inserting
/// the amplitude). Damped explicit leapfrog (gamma=0.1, c0 dt/h=0.25, T=200) relaxes to the static discrete
/// Poisson solution; compare with direct tridiagonal solve and analytic U=1/r on r in [1,10].
///
/// Task 1b — causal wave front in a 3D cubic lattice (51^3 nodes, h=0.2, dt=0.1, CFL=0.5 <= 1/sqrt(3)):
/// homogeneous wave U_tt = lap_h U + S with point source switched on at t=0 at the origin. Arrival time
/// measured as first crossing of 0.5*max|U| at axis targets (2h*5,2h*8,2h*10) and diagonal targets
/// (j,j,j, j=6,9,12); front speed v=r/t_arr. Axis vs diagonal gives the lattice anisotropy.
///
/// Task 2 — moving source retardation on a periodic 1D chain (N=512, L=40, h=0.078125, source Gaussian
/// sigma=0.8, zero-mean source) for v/c in {1e-3,1e-2,1e-1}, gamma in {0,0.5,1.0}. The steady retarded
/// profile in the comoving frame satisfies the discrete Fourier-space equation
///     [(1-v^2) (4/h^2) sin^2(kh/2) - i gamma v sin(kh)/h] U_k = S_k,
/// with zero k=0 mode; peak offset relative to source centre gives the retarded lag.
/// </summary>
public static class G28_TimeDependentDiscretePoisson
{
    public const double GammaRelax = 0.1;
    public const double RelaxTime = 200.0;
    public const double RadialDomainR = 20.0;
    public static readonly double[] StaticH = { 0.4, 0.2, 0.1 };

    public const double CausalH = 0.2;
    public const double CausalDt = 0.1;
    public const int CausalN = 51;
    public const double CausalT = 5.5;
    public static readonly double[] CausalAxisRadii = { 2.0, 3.0, 4.0 };
    public static readonly int[] CausalAxisIndices = { 10, 15, 20 };
    public static readonly int[] CausalDiagIndices = { 6, 9, 12 };

    public static readonly double[] MovingVelocities = { 1.0e-3, 1.0e-2, 1.0e-1 };
    public static readonly double[] MovingGammas = { 0.0, 0.5, 1.0 };
    public const double SourceSigma = 0.8;
    public const double MovingL = 40.0;
    public const int MovingN = 512;

    // ---------------- Task 1a: radial finite-volume static relaxation ----------------
    private static double[] SolveTridiagonal(double[] lower, double[] diag, double[] upper, double[] rhs)
    {
        int n = diag.Length;
        var c = new double[n];
        var d = new double[n];
        c[0] = upper[0] / diag[0];
        d[0] = rhs[0] / diag[0];
        for (int i = 1; i < n; i++)
        {
            double m = diag[i] - lower[i] * c[i - 1];
            c[i] = i < n - 1 ? upper[i] / m : 0.0;
            d[i] = (rhs[i] - lower[i] * d[i - 1]) / m;
        }
        var x = new double[n];
        x[n - 1] = d[n - 1];
        for (int i = n - 2; i >= 0; i--) x[i] = d[i] - c[i] * x[i + 1];
        return x;
    }

    private static G28StaticRow RunRadialStatic(double h)
    {
        int N = (int)Math.Round(RadialDomainR / h);
        double R = N * h;
        var r = new double[N];
        var aOut = new double[N];
        var aIn = new double[N];
        var vol = new double[N];
        double areaUnit = 4.0 * Math.PI;
        for (int i = 0; i < N; i++)
        {
            r[i] = (i + 0.5) * h;
            aOut[i] = areaUnit * Math.Pow((i + 1.0) * h, 2.0);
            aIn[i] = i == 0 ? 0.0 : areaUnit * Math.Pow(i * h, 2.0);
            double rp = r[i] + 0.5 * h, rm = r[i] - 0.5 * h;
            vol[i] = areaUnit / 3.0 * (rp * rp * rp - rm * rm * rm);
        }
        // direct static tridiagonal with gauge row at last node
        var lower = new double[N];
        var diag = new double[N];
        var upper = new double[N];
        var rhs = new double[N];
        for (int i = 0; i < N; i++)
        {
            if (i == 0)
            {
                diag[i] = aOut[i] / h;
                upper[i] = -aOut[i] / h;
                rhs[i] = 4.0 * Math.PI;
            }
            else if (i == N - 1)
            {
                diag[i] = 1.0 + R / h;
                lower[i] = -R / h;
                rhs[i] = 0.0;
            }
            else
            {
                diag[i] = (aOut[i] + aIn[i]) / h;
                upper[i] = -aOut[i] / h;
                lower[i] = -aIn[i] / h;
            }
        }
        var uStat = SolveTridiagonal(lower, diag, upper, rhs);

        // damped explicit leapfrog relaxation
        double dt = 0.25 * h;
        int steps = (int)Math.Ceiling(RelaxTime / dt);
        var u = new double[N];
        var um = new double[N];
        var un = new double[N];
        var src = new double[N];
        src[0] = 4.0 * Math.PI / vol[0];
        double gaugeAlpha = (R / h) / (1.0 + R / h);
        double a = 1.0 / (dt * dt) + GammaRelax / (2.0 * dt);
        double b = 2.0 / (dt * dt);
        double c = 1.0 / (dt * dt) - GammaRelax / (2.0 * dt);
        for (int step = 0; step < steps; step++)
        {
            for (int i = 0; i < N - 1; i++)
            {
                double up = u[i + 1];
                double u0 = u[i];
                double umn = i > 0 ? u[i - 1] : 0.0;
                double lap = (aOut[i] * (up - u0) / h - aIn[i] * (u0 - umn) / h) / vol[i];
                un[i] = (b * u0 - c * um[i] + lap + src[i]) / a;
            }
            un[N - 1] = gaugeAlpha * un[N - 2];
            var tmp = um; um = u; u = un; un = tmp;
        }
        // relative L2 error vs 1/r on r in [1,10]
        double num = 0.0, den = 0.0, maxDiff = 0.0;
        for (int i = 0; i < N; i++)
        {
            if (r[i] >= 1.0 && r[i] <= 10.0)
            {
                double exact = 1.0 / r[i];
                num += Math.Pow(u[i] - exact, 2);
                den += exact * exact;
                maxDiff = Math.Max(maxDiff, Math.Abs(u[i] - uStat[i]));
            }
        }
        double relL2 = Math.Sqrt(num / den);
        // relaxation residual max |lap+S| over evolving rows 0..N-2
        double res = 0.0;
        for (int i = 0; i < N - 1; i++)
        {
            double up = u[i + 1];
            double umn = i > 0 ? u[i - 1] : 0.0;
            double lap = (aOut[i] * (up - u[i]) / h - aIn[i] * (u[i] - umn) / h) / vol[i];
            res = Math.Max(res, Math.Abs(lap + src[i]));
        }
        res /= src[0]; // normalized relaxation residual relative to max source term
        int i1 = (int)Math.Round(1.0 / h - 0.5);
        i1 = Math.Clamp(i1, 0, N - 1);
        return new G28StaticRow(h, N, R, GammaRelax, steps * dt, relL2, maxDiff, res, u[i1]);
    }

    // ---------------- Task 1b: 3D cubic causal front ----------------
    private static G28CausalRow[] RunCausalFront(out double axisMean, out double diagMean)
    {
        int n = CausalN;
        int half = n / 2;
        double h = CausalH, dt = CausalDt;
        int total = n * n * n;
        var u = new double[total];
        var um = new double[total];
        var un = new double[total];
        double source = 4.0 * Math.PI / (h * h * h);
        int center = (half * n + half) * n + half;
        int steps = (int)Math.Round(CausalT / dt);

        var targets = new List<(string Dir, double R, int Index)>();
        foreach (int i in CausalAxisIndices)
        {
            int idx = ((half + i) * n + half) * n + half;
            targets.Add(("axis", i * h, idx));
        }
        foreach (int j in CausalDiagIndices)
        {
            int idx = ((half + j) * n + (half + j)) * n + (half + j);
            targets.Add(("diag", Math.Sqrt(3.0) * j * h, idx));
        }
        var series = targets.Select(_ => new List<double>()).ToArray();

        double invH2 = 1.0 / (h * h);
        for (int step = 1; step <= steps; step++)
        {
            // zero Dirichlet boundaries; interior update
            for (int k = 1; k < n - 1; k++)
            {
                int zOff = k * n * n;
                for (int j = 1; j < n - 1; j++)
                {
                    int yOff = j * n;
                    for (int i = 1; i < n - 1; i++)
                    {
                        int idx = zOff + yOff + i;
                        double lap = (u[idx + 1] + u[idx - 1] + u[idx + n] + u[idx - n] + u[idx + n * n] + u[idx - n * n] - 6.0 * u[idx]) * invH2;
                        double s = idx == center ? source : 0.0;
                        un[idx] = 2.0 * u[idx] - um[idx] + dt * dt * (lap + s);
                    }
                }
            }
            var tmp = um; um = u; u = un; un = tmp;
            for (int t = 0; t < targets.Count; t++) series[t].Add(u[targets[t].Index]);
        }

        var rows = new List<G28CausalRow>();
        var speedsByDir = new Dictionary<string, List<double>>()
        {
            ["axis"] = new(),
            ["diag"] = new(),
        };
        for (int t = 0; t < targets.Count; t++)
        {
            var (dir, radius, _) = targets[t];
            var vals = series[t];
            double peak = vals.Max(v => Math.Abs(v));
            double threshold = 0.5 * peak;
            int hit = -1;
            for (int s = 0; s < vals.Count; s++)
                if (Math.Abs(vals[s]) >= threshold) { hit = s; break; }
            double arrival = (hit + 1) * dt;
            double speed = arrival > 0.0 ? radius / arrival : double.NaN;
            speedsByDir[dir].Add(speed);
            rows.Add(new G28CausalRow(dir, h, dt, radius, arrival, speed, peak, threshold));
        }
        axisMean = speedsByDir["axis"].Average();
        diagMean = speedsByDir["diag"].Average();
        return rows.ToArray();
    }

    // ---------------- Task 2: steady moving-source retardation (periodic 1D DFT) ----------------
    private static G28MovingRow[] RunMovingSource()
    {
        int N = MovingN;
        double L = MovingL;
        double h = L / N;
        var s = new double[N];
        double mean = 0.0;
        for (int i = 0; i < N; i++)
        {
            double x = i * h;
            double d = x - L * Math.Round(x / L);
            s[i] = Math.Exp(-0.5 * d * d / (SourceSigma * SourceSigma));
            mean += s[i];
        }
        mean /= N;
        for (int i = 0; i < N; i++) s[i] -= mean;
        var sk = new Complex[N];
        for (int m = 0; m < N; m++)
        {
            double k = 2.0 * Math.PI * m / L;
            Complex sum = Complex.Zero;
            for (int i = 0; i < N; i++)
                sum += s[i] * Complex.Exp(new Complex(0.0, -k * i * h));
            sk[m] = sum / N;
        }
        sk[0] = 0.0;

        var rows = new List<G28MovingRow>();
        foreach (double v in MovingVelocities)
        {
            foreach (double gamma in MovingGammas)
            {
                var uk = new Complex[N];
                for (int m = 0; m < N; m++)
                {
                    if (m == 0) { uk[m] = 0.0; continue; }
                    double k = 2.0 * Math.PI * m / L;
                    double sinHalf = Math.Sin(k * h / 2.0);
                    double sinFull = Math.Sin(k * h);
                    double real = (1.0 - v * v) * (4.0 / (h * h)) * sinHalf * sinHalf;
                    double imag = -gamma * v * sinFull / h;
                    var den = new Complex(real, imag);
                    uk[m] = den.Magnitude > 1e-30 ? sk[m] / den : Complex.Zero;
                }
                var u = new double[N];
                double peak = double.NegativeInfinity;
                int best = 0;
                for (int i = 0; i < N; i++)
                {
                    double x = i * h;
                    Complex sum = Complex.Zero;
                    for (int m = 0; m < N; m++)
                    {
                        double k = 2.0 * Math.PI * m / L;
                        sum += uk[m] * Complex.Exp(new Complex(0.0, k * x));
                    }
                    u[i] = sum.Real;
                    if (u[i] > peak) { peak = u[i]; best = i; }
                }
                // parabolic refinement around best
                int i0 = (best - 1 + N) % N, i2 = (best + 1) % N;
                double dx = h;
                double y0 = u[i0], y1 = u[best], y2 = u[i2];
                double denom = y0 - 2.0 * y1 + y2;
                double xPeak = best * h;
                if (Math.Abs(denom) > 1e-300)
                    xPeak += (y0 - y2) / (2.0 * denom) * dx;
                // wrap to [-L/2, L/2)
                double lag = xPeak - L * Math.Round(xPeak / L);
                double vKmS = v * G13_GalaxyRotationAndClusters.C / 1000.0;
                rows.Add(new G28MovingRow(v, vKmS, gamma, lag, lag / SourceSigma, peak,
                    lag / (2.0 * SourceSigma)));
            }
        }
        return rows.ToArray();
    }

    public static G28Result Run()
    {
        var result = new G28Result();
        result.StaticRows = StaticH.Select(RunRadialStatic).ToArray();

        var causal = RunCausalFront(out double axisMean, out double diagMean);
        result.CausalRows = causal;
        result.AxisMeanSpeed = axisMean;
        result.DiagonalMeanSpeed = diagMean;
        result.AnisotropyFraction = 0.5 * (axisMean + diagMean) > 0
            ? Math.Abs(axisMean - diagMean) / (0.5 * (axisMean + diagMean))
            : 0.0;

        result.MovingRows = RunMovingSource();
        return result;
    }
}
