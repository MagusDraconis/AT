namespace Gflux.Core.Integrators;

/// <summary>Result of a 1D radial time-domain wave run.</summary>
public sealed class WaveRunResult
{
    public double[] Time = Array.Empty<double>();
    /// <summary>The field psi(t) recorded at the observer grid point.</summary>
    public double[] Observed = Array.Empty<double>();
    public double[] EnergySeries = Array.Empty<double>();
    public double H, Dt, TMax;
    public int Steps;
    public int ObserverIndex;
    /// <summary>max |E - E0| / |E0| over the run (meaningful only for closed boundaries).</summary>
    public double EnergyDrift;
}

/// <summary>
/// 1D wave equation  d2psi/dt2 = d2psi/dx2 - V(x) psi  on a uniform x grid, explicit leapfrog
///     psi^{n+1} = 2 psi^n - psi^{n-1} + dt^2 [ (psi^n_{i+1} - 2 psi^n_i + psi^n_{i-1})/h^2 - V_i psi^n_i ].
/// Boundary conditions: first-order upwind absorbing (outgoing / ingoing) or Dirichlet.
/// </summary>
public static class RadialWave1D
{
    public static WaveRunResult Run(double[] potential, double h, double dt, double[] psi0, double[] psi1,
        int observerIndex, bool innerAbsorbing, double tMax, bool trackEnergy = true, bool outerAbsorbing = true)
    {
        int n = potential.Length;
        var psiPrev = (double[])psi0.Clone();
        var psi = (double[])psi1.Clone();
        var next = new double[n];
        int steps = (int)Math.Round(tMax / dt);

        var time = new double[steps + 1];
        var observed = new double[steps + 1];
        var energy = trackEnergy ? new double[steps + 1] : Array.Empty<double>();

        double c = dt / h;
        double c2 = c * c;
        double dt2 = dt * dt;
        double e0 = 0.0, eMax = 0.0;

        for (int s = 0; s <= steps; s++)
        {
            time[s] = s * dt;
            observed[s] = psi[observerIndex];
            if (trackEnergy)
            {
                double e = DiscreteEnergy(psiPrev, psi, potential, h, dt);
                energy[s] = e;
                if (s == 0) e0 = e;
                eMax = Math.Max(eMax, Math.Abs(e - e0));
            }
            if (s == steps) break;

            for (int i = 1; i < n - 1; i++)
                next[i] = 2.0 * psi[i] - psiPrev[i] + c2 * (psi[i + 1] - 2.0 * psi[i] + psi[i - 1]) - dt2 * potential[i] * psi[i];

            // inner boundary i = 0: upwind ingoing (wave moving toward decreasing x) or Dirichlet
            next[0] = innerAbsorbing ? psi[0] + c * (psi[1] - psi[0]) : 0.0;
            // outer boundary i = n - 1: upwind outgoing (increasing x) or Dirichlet
            next[n - 1] = outerAbsorbing ? psi[n - 1] - c * (psi[n - 1] - psi[n - 2]) : 0.0;

            (psiPrev, psi, next) = (psi, next, psiPrev);
        }

        return new WaveRunResult
        {
            Time = time, Observed = observed, EnergySeries = energy, H = h, Dt = dt, TMax = tMax,
            Steps = steps, ObserverIndex = observerIndex,
            EnergyDrift = e0 != 0.0 ? eMax / Math.Abs(e0) : 0.0,
        };
    }

    /// <summary>
    /// Discrete leapfrog energy  E^{n+1/2} = (1/2) ||psi^{n+1} - psi^n||^2/dt^2 - (1/2) &lt;psi^n, L psi^{n+1}&gt;
    /// with L psi = (psi_{i+1} - 2 psi_i + psi_{i-1})/h^2 - V_i psi_i. Conserved exactly for Dirichlet ends.
    /// </summary>
    public static double DiscreteEnergy(double[] psiPrev, double[] psiCur, double[] v, double h, double dt)
    {
        int n = v.Length;
        double e = 0.0;
        double invH2 = 1.0 / (h * h);
        for (int i = 1; i < n - 1; i++)
        {
            double u = (psiCur[i] - psiPrev[i]) / dt;
            double lap = (psiCur[i + 1] - 2.0 * psiCur[i] + psiCur[i - 1]) * invH2 - v[i] * psiCur[i];
            e += 0.5 * u * u - 0.5 * psiPrev[i] * lap;
        }
        return e;
    }

    /// <summary>
    /// Envelope of a signal via the analytic signal (Hilbert transform): zero-pad to a power of two,
    /// FFT, keep positive frequencies (doubled), inverse FFT, take the modulus.
    /// </summary>
    public static double[] HilbertEnvelope(double[] signal)
    {
        int m = signal.Length;
        int np = 1;
        while (np < m) np <<= 1;
        var re = new double[np];
        var im = new double[np];
        Array.Copy(signal, re, m);
        Fft(re, im, false);
        for (int k = 0; k < np; k++)
        {
            double f = (k == 0 || k == np / 2) ? 1.0 : (k < np / 2 ? 2.0 : 0.0);
            re[k] *= f;
            im[k] *= f;
        }
        Fft(re, im, true);
        var env = new double[m];
        for (int i = 0; i < m; i++) env[i] = Math.Sqrt(re[i] * re[i] + im[i] * im[i]);
        return env;
    }

    private static void Fft(double[] re, double[] im, bool inverse)
    {
        int n = re.Length;
        for (int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1) j ^= bit;
            j ^= bit;
            if (i < j)
            {
                (re[i], re[j]) = (re[j], re[i]);
                (im[i], im[j]) = (im[j], im[i]);
            }
        }
        for (int len = 2; len <= n; len <<= 1)
        {
            double ang = 2.0 * Math.PI / len * (inverse ? 1.0 : -1.0);
            double wRe = Math.Cos(ang), wIm = Math.Sin(ang);
            for (int i = 0; i < n; i += len)
            {
                double curRe = 1.0, curIm = 0.0;
                for (int j = 0; j < len / 2; j++)
                {
                    int a = i + j, b = i + j + len / 2;
                    double tRe = re[b] * curRe - im[b] * curIm;
                    double tIm = re[b] * curIm + im[b] * curRe;
                    re[b] = re[a] - tRe;
                    im[b] = im[a] - tIm;
                    re[a] += tRe;
                    im[a] += tIm;
                    double nRe = curRe * wRe - curIm * wIm;
                    curIm = curRe * wIm + curIm * wRe;
                    curRe = nRe;
                }
            }
        }
        if (inverse)
        {
            for (int i = 0; i < n; i++) { re[i] /= n; im[i] /= n; }
        }
    }
}
