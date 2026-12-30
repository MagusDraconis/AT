using System.Numerics;

namespace Gflux.Core.Integrators;

/// <summary>
/// 1D Schrödinger chain on a uniform radial grid:
///   i hbar dpsi/dt = H psi,   H = -(hbar^2 / 2m) d^2/dr^2 + V(r),
/// discretised as  (H psi)_k = D (2 psi_k - psi_{k-1} - psi_{k+1}) + V_k psi_k,  D = hbar^2 / (2 m a^2),
/// with Dirichlet ends (psi = 0 at rMin and rMax). Time evolution is Crank–Nicolson:
///   (I + i dt H / 2hbar) psi^{n+1} = (I - i dt H / 2hbar) psi^n,
/// solved exactly with a complex tridiagonal (Thomas) sweep, so the norm is conserved to round-off.
/// </summary>
public sealed class QuantumChain1D
{
    public int N { get; }
    public double A { get; }
    public double RMin { get; }
    public double RMax { get; }
    public double Mass { get; }
    public double Hbar { get; }
    public double D { get; }
    public double[] R { get; }
    public double[] V { get; }
    public Complex[] Psi { get; }

    private readonly Complex[] _cp;
    private readonly Complex[] _dp;
    private readonly Complex[] _rhs;
    private readonly Complex[] _hpsi;

    public QuantumChain1D(double rMin, double rMax, int n, double mass, double hbar, Func<double, double> potential)
    {
        A = (rMax - rMin) / (n + 1);
        RMin = rMin;
        RMax = rMax;
        N = n;
        Mass = mass;
        Hbar = hbar;
        D = hbar * hbar / (2.0 * mass * A * A);
        R = new double[n];
        V = new double[n];
        for (int k = 0; k < n; k++)
        {
            R[k] = rMin + (k + 1) * A;
            V[k] = potential(R[k]);
        }
        Psi = new Complex[n];
        _cp = new Complex[n];
        _dp = new Complex[n];
        _rhs = new Complex[n];
        _hpsi = new Complex[n];
    }

    /// <summary>Normalised Gaussian wave packet: psi ~ exp(-(r-r0)^2/(4 sigma^2) + i p0 r / hbar).</summary>
    public void SetGaussian(double center, double sigma, double p0 = 0.0)
    {
        double norm = 0.0;
        for (int k = 0; k < N; k++)
        {
            double x = R[k] - center;
            double amp = Math.Exp(-0.5 * x * x / (sigma * sigma * 2.0));
            Psi[k] = new Complex(amp * Math.Cos(p0 * R[k] / Hbar), amp * Math.Sin(p0 * R[k] / Hbar));
            norm += amp * amp;
        }
        double s = 1.0 / Math.Sqrt(norm);
        for (int k = 0; k < N; k++) Psi[k] *= s;
    }

    public double Norm()
    {
        double s = 0.0;
        for (int k = 0; k < N; k++) s += Psi[k].Real * Psi[k].Real + Psi[k].Imaginary * Psi[k].Imaginary;
        return s;
    }

    public double MeanR()
    {
        double s = 0.0;
        for (int k = 0; k < N; k++) s += R[k] * (Psi[k].Real * Psi[k].Real + Psi[k].Imaginary * Psi[k].Imaginary);
        return s;
    }

    public double MeanR2()
    {
        double s = 0.0;
        for (int k = 0; k < N; k++) s += R[k] * R[k] * (Psi[k].Real * Psi[k].Real + Psi[k].Imaginary * Psi[k].Imaginary);
        return s;
    }

    /// <summary>&lt;p&gt; = hbar Im sum psi_k^* (psi_{k+1} - psi_{k-1}) / (2 a)  (centred difference).</summary>
    public double MeanP()
    {
        double s = 0.0;
        for (int k = 1; k < N - 1; k++)
        {
            double dr = Psi[k + 1].Real - Psi[k - 1].Real;
            double di = Psi[k + 1].Imaginary - Psi[k - 1].Imaginary;
            // Im(conj(psi_k) * d) = psi_k.re * d.im - psi_k.im * d.re
            s += Psi[k].Real * di - Psi[k].Imaginary * dr;
        }
        return Hbar * s / (2.0 * A);
    }

    public double MeanV()
    {
        double s = 0.0;
        for (int k = 0; k < N; k++) s += V[k] * (Psi[k].Real * Psi[k].Real + Psi[k].Imaginary * Psi[k].Imaginary);
        return s;
    }

    /// <summary>&lt;H&gt; = &lt;p^2/2m&gt; + &lt;V&gt; with the discrete kinetic operator D sum_k |psi_{k+1} - psi_k|^2.</summary>
    public double MeanEnergy()
    {
        double bond = 0.0;
        for (int k = 0; k < N - 1; k++)
        {
            Complex d = Psi[k] - Psi[k + 1];
            bond += d.Real * d.Real + d.Imaginary * d.Imaginary;
        }
        return D * bond + MeanV();
    }

    /// <summary>Overlap &lt;psi(0)|psi(t)&gt; (needs a stored copy of psi(0)).</summary>
    public Complex Overlap(Complex[] other)
    {
        Complex s = Complex.Zero;
        for (int k = 0; k < N; k++) s += Complex.Conjugate(Psi[k]) * other[k];
        return s;
    }

    /// <summary>One Crank–Nicolson step: (I + i dt H/(2 hbar)) psi^{n+1} = (I - i dt H/(2 hbar)) psi^n.</summary>
    public void Step(double dt)
    {
        double alpha = dt / (2.0 * Hbar);
        Complex off = new Complex(0.0, -alpha * D);      // sub/super diagonal of A

        for (int k = 0; k < N; k++)
        {
            Complex lo = k > 0 ? Psi[k - 1] : Complex.Zero;
            Complex hi = k < N - 1 ? Psi[k + 1] : Complex.Zero;
            Complex h = D * (2.0 * Psi[k] - lo - hi) + V[k] * Psi[k];
            _rhs[k] = Psi[k] - new Complex(0.0, alpha) * h;      // (I - i alpha H) psi
        }

        // Thomas sweep for the interior nodes (Dirichlet outside)
        for (int k = 0; k < N; k++)
        {
            double diagRe = 1.0;
            double diagIm = alpha * (2.0 * D + V[k]);
            Complex a = new Complex(diagRe, diagIm);
            if (k == 0)
            {
                _cp[k] = off / a;
                _dp[k] = _rhs[k] / a;
            }
            else
            {
                Complex m = a - off * _cp[k - 1];
                _cp[k] = k < N - 1 ? off / m : Complex.Zero;
                _dp[k] = (_rhs[k] - off * _dp[k - 1]) / m;
            }
        }
        Psi[N - 1] = _dp[N - 1];
        for (int k = N - 2; k >= 0; k--) Psi[k] = _dp[k] - _cp[k] * Psi[k + 1];
    }

    /// <summary>
    /// Lowest eigenvalue of a symmetric tridiagonal matrix (diag, off) by Sturm bisection; lo/hi must bracket
    /// the whole spectrum (e.g. Gershgorin bounds).
    /// </summary>
    public static double LowestEigenvalue(double[] diag, double[] off, double lo, double hi, int maxIterations = 400)
    {
        int CountBelow(double lambda)
        {
            int n = diag.Length, count = 0;
            double d = diag[0] - lambda;
            if (d < 0.0) count++;
            for (int i = 1; i < n; i++)
            {
                if (Math.Abs(d) < 1e-300) d = 1e-300;
                d = (diag[i] - lambda) - off[i - 1] * off[i - 1] / d;
                if (d < 0.0) count++;
            }
            return count;
        }
        for (int it = 0; it < maxIterations; it++)
        {
            double mid = 0.5 * (lo + hi);
            if (CountBelow(mid) == 0) lo = mid; else hi = mid;
            if (hi - lo <= 1e-15 * Math.Max(1.0, Math.Abs(hi))) break;
        }
        return 0.5 * (lo + hi);
    }

    /// <summary>Gershgorin bounds (lo, hi) for the tridiagonal (diag, off).</summary>
    public static (double Lo, double Hi) Gershgorin(double[] diag, double[] off)
    {
        double lo = double.MaxValue, hi = double.MinValue;
        for (int k = 0; k < diag.Length; k++)
        {
            double r = 0.0;
            if (k < off.Length) r += Math.Abs(off[k]);
            if (k > 0) r += Math.Abs(off[k - 1]);
            lo = Math.Min(lo, diag[k] - r);
            hi = Math.Max(hi, diag[k] + r);
        }
        return (lo, hi);
    }
}
