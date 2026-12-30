using Gflux.Core.Discrete;

namespace Gflux.Core.Experiments;

/// <summary>Cut capacity of the shell graph at a horizon radius r_h.</summary>
public sealed record G11CutRow(string Lattice, double Rh, double EdgeCount, double ConductanceSum, double NodesInside, double ShellsInside);

/// <summary>Discrete entanglement entropy across the horizon cut (Gaussian vacuum, correlation matrix).</summary>
public sealed record G11EntropyRow(string Lattice, double Rh, double CutChannels, double RadialEntropy, double CapacityEntropy);

/// <summary>Schrödinger–Newton ground state (SCF soliton) at one mass / grid.</summary>
public sealed record G11SolitonRow(double Mass, double GridA, double Energy, double ChemicalPotential, double Kinetic,
    double Potential, double Virial, double R90, double R50, double ScaleLength, double R90OverL, double EnergyOverScale,
    double PhiAtCenter, double PsiAtCenter, int Iterations);

/// <summary>One sample of the coupled Schrödinger–Newton time evolution.</summary>
public sealed record G11EvolutionRow(double Time, double Norm, double Energy, double Kinetic, double Potential,
    double R90, double ChemicalPotential);

public sealed class G11Result
{
    public G11CutRow[] Cuts = Array.Empty<G11CutRow>();
    public double GradedEdgeSlope, GradedConductanceSlope, GradedVolumeSlope;
    public double UniformEdgeSlope, UniformConductanceSlope, UniformVolumeSlope;
    public G11EntropyRow[] Entropy = Array.Empty<G11EntropyRow>();
    public double EntropyGradedSlope, EntropyUniformSlope;
    public G11SolitonRow[] Solitons = Array.Empty<G11SolitonRow>();
    public double R90ScalingSlope, EnergyScalingSlope, ChemicalPotentialScalingSlope;
    public G11EvolutionRow[] Evolution = Array.Empty<G11EvolutionRow>();
    public double NormDriftMax, EnergyDriftMax, EnergyDriftRelative, EnergyDriftRelativeHalfDt;
    public double R90Min, R90Max, R90Ground;
    public double VirialResidual;
}

/// <summary>
/// G11_HorizonEntropyAndBackreaction — area-law entropy across the horizon and semiclassical
/// (Schrödinger–Newton) backreaction on the Gflux graph.
///
/// Task 1 — horizon cut capacity and entanglement entropy on the G01 Fibonacci-shell graph
/// (r_k = r0 exp(k ds), N_k = round(4 pi r_k^2/h_k^2), c_{k+1/2} = N_{k+1/2} h_k) at r_h in {1,2,4,8}:
///   * the graded G01 graph (h_k = r_k(e^{ds}-1) proportional to r_k): the number of cut edges is constant
///     (N_cut = 4 pi/ds^2, slope 0) and the cut conductance c = 4 pi r_h/ds scales as r_h^1 (slope 1);
///   * a uniform-spacing Fibonacci-shell graph (fixed Planck-like spacing h): N_cut = 4 pi r_h^2/h^2 and
///     c = 4 pi r_h^2/h (slope 2), interior node count 4 pi r_h^3/(3 h^3) (slope 3) — area vs volume;
///   * the discrete entanglement entropy of a free-scalar Gaussian (vacuum) state across the cut computed
///     from the correlation matrix (Srednicki/Bombelli: symplectic eigenvalues of the restricted
///     Q = <q q>, P = <p p>) for the radial (s-wave) chain, and the mode-counting capacity entropy
///     N_cut * s_1.
///
/// Task 2 — semiclassical backreaction (3D radial Schrödinger–Newton, finite-volume shell grid):
///   i hbar dpsi/dt = [-(hbar^2/2m) Laplacian + m Phi] psi,   Laplacian Phi = 4 pi G m |psi|^2,
///   v^2 = -2 Phi  (the Gflux Poisson/flow relation with the quantum density as source).
///   The self-gravitating ground state (boson-star-like soliton) is obtained by imaginary-time
///   (normalised gradient-flow) SCF; it is finite and regular at r = 0 without any hard core cutoff.
///   Time evolution uses Strang splitting (potential phase / Crank–Nicolson kinetic / corrected potential
///   phase from the updated density); norm, energy E = <T> + (1/2)<V_self> and the soliton radius are
///   monitored. Scaling with the mass: R ~ hbar^2/(G m^3), E ~ G^2 m^5/hbar^2.
/// </summary>
public static class G11_HorizonEntropyAndBackreaction
{
    public const double GM = 0.5;      // Gflux convention: G M = 1/2 (r_s = 2GM = 1)

    // ------------------------------------------------------------------------------------------------
    // Task 1 — cut capacity and entropy
    // ------------------------------------------------------------------------------------------------

    /// <summary>Uniform-spacing Fibonacci-shell graph: shells r_k = (k+1/2) h, N_k = 4 pi r_k^2/h^2, c = N_{k+1/2} h.</summary>
    public sealed class UniformShellGraph
    {
        public int Shells;
        public double H, RMax;
        public double[] R, NodeCount, InterfaceCount, Conductance;
        public UniformShellGraph(int shells, double h)
        {
            Shells = shells; H = h; RMax = shells * h;
            R = new double[shells + 1];
            NodeCount = new double[shells + 1];
            InterfaceCount = new double[shells];
            Conductance = new double[shells];
            for (int k = 0; k <= shells; k++)
            {
                R[k] = (k + 0.5) * h;
                NodeCount[k] = 4.0 * Math.PI * R[k] * R[k] / (h * h);
            }
            for (int k = 0; k < shells; k++)
            {
                double rMid = (k + 1) * h;
                InterfaceCount[k] = 4.0 * Math.PI * rMid * rMid / (h * h);
                Conductance[k] = InterfaceCount[k] * h;
            }
        }
    }

    public static G11CutRow[] RunCuts(out double gradedN, out double gradedC, out double gradedV,
        out double uniformN, out double uniformC, out double uniformV)
    {
        var rows = new List<G11CutRow>();
        double[] rhValues = { 1.0, 2.0, 4.0, 8.0 };

        var graded = FibonacciShellGraph.Build(1400, 0.01, 1.0);
        foreach (double rh in rhValues)
        {
            int k = 0;
            while (k < graded.Shells - 1 && 0.5 * (graded.R[k] + graded.R[k + 1]) < rh) k++;
            double inside = 0.0;
            for (int j = 0; j <= k; j++) if (graded.R[j] <= rh + 1e-12) inside += graded.NodeCount[j];
            rows.Add(new G11CutRow("g01_graded_ds0.01", rh, graded.InterfaceCount[k], graded.Conductance[k], inside, k + 1));
        }

        var uniform = new UniformShellGraph(240, 0.05);
        foreach (double rh in rhValues)
        {
            int k = 0;
            while (k < uniform.Shells - 1 && (k + 1) * uniform.H < rh) k++;
            double inside = 0.0;
            for (int j = 0; j <= k; j++) inside += uniform.NodeCount[j];
            rows.Add(new G11CutRow("uniform_h0.05", rh, uniform.InterfaceCount[k], uniform.Conductance[k], inside, k + 1));
        }

        double[] rhArr = rhValues;
        double[] gN = rows.Where(x => x.Lattice.StartsWith("g01")).Select(x => x.EdgeCount).ToArray();
        double[] gC = rows.Where(x => x.Lattice.StartsWith("g01")).Select(x => x.ConductanceSum).ToArray();
        double[] gV = rows.Where(x => x.Lattice.StartsWith("g01")).Select(x => x.NodesInside).ToArray();
        double[] uN = rows.Where(x => x.Lattice.StartsWith("uniform")).Select(x => x.EdgeCount).ToArray();
        double[] uC = rows.Where(x => x.Lattice.StartsWith("uniform")).Select(x => x.ConductanceSum).ToArray();
        double[] uV = rows.Where(x => x.Lattice.StartsWith("uniform")).Select(x => x.NodesInside).ToArray();
        gradedN = Slope(rhArr, gN); gradedC = Slope(rhArr, gC); gradedV = Slope(rhArr, gV);
        uniformN = Slope(rhArr, uN); uniformC = Slope(rhArr, uC); uniformV = Slope(rhArr, uV);
        return rows.ToArray();
    }

    private static double Slope(double[] x, double[] y)
    {
        int n = x.Length;
        double sx = 0, sy = 0, sxx = 0, sxy = 0;
        for (int i = 0; i < n; i++)
        {
            double lx = Math.Log(x[i]), ly = Math.Log(Math.Abs(y[i]));
            sx += lx; sy += ly; sxx += lx * lx; sxy += lx * ly;
        }
        double mx = sx / n, my = sy / n;
        return (sxy - n * mx * my) / (sxx - n * mx * mx);
    }

    // ---- dense symmetric eigen (cyclic Jacobi) for the correlation-matrix entropy ----

    private static (double[] W, double[,] V) JacobiEigen(double[,] a)
    {
        int n = a.GetLength(0);
        var m = (double[,])a.Clone();
        var v = new double[n, n];
        for (int i = 0; i < n; i++) v[i, i] = 1.0;
        double trace = 0.0;
        for (int i = 0; i < n; i++) trace += Math.Abs(a[i, i]);
        double offLimit = 1e-24 * trace * trace;
        for (int sweep = 0; sweep < 100; sweep++)
        {
            double off = 0.0;
            for (int i = 0; i < n; i++)
                for (int j = i + 1; j < n; j++) off += m[i, j] * m[i, j];
            if (off < offLimit) break;
            for (int p = 0; p < n - 1; p++)
                for (int q = p + 1; q < n; q++)
                {
                    double apq = m[p, q];
                    if (Math.Abs(apq) < 1e-300) continue;
                    double app = m[p, p], aqq = m[q, q];
                    double theta = 0.5 * Math.Atan2(2.0 * apq, aqq - app);
                    double c = Math.Cos(theta), s = Math.Sin(theta);
                    if (Math.Abs(s) < 1e-300) continue;
                    for (int k = 0; k < n; k++)
                    {
                        double mkp = m[k, p], mkq = m[k, q];
                        m[k, p] = c * mkp - s * mkq;
                        m[k, q] = s * mkp + c * mkq;
                    }
                    for (int k = 0; k < n; k++)
                    {
                        double mpk = m[p, k], mqk = m[q, k];
                        m[p, k] = c * mpk - s * mqk;
                        m[q, k] = s * mpk + c * mqk;
                    }
                    for (int k = 0; k < n; k++)
                    {
                        double vkp = v[k, p], vkq = v[k, q];
                        v[k, p] = c * vkp - s * vkq;
                        v[k, q] = s * vkp + c * vkq;
                    }
                }
        }
        var w = new double[n];
        for (int i = 0; i < n; i++) w[i] = m[i, i];
        return (w, v);
    }

    private static double[,] PowerFunction(double[,] a, Func<double, double> f)
    {
        var (w, v) = JacobiEigen(a);
        int n = w.Length;
        var result = new double[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
            {
                double s = 0.0;
                for (int k = 0; k < n; k++) s += v[i, k] * f(w[k]) * v[j, k];
                result[i, j] = s;
            }
        return result;
    }

    /// <summary>
    /// Gaussian (vacuum) entanglement entropy across the cut of the radial shell chain: a free scalar with
    /// mass mu on the shell graph (symmetric operator K = V^{-1/2} L V^{-1/2} + mu^2), ground-state
    /// correlators Q = (1/2) K^{-1/2}, P = (1/2) K^{1/2}; region A = the shells inside r_h; entropy
    /// S = sum_k [(nu_k + 1/2) ln(nu_k + 1/2) - (nu_k - 1/2) ln(nu_k - 1/2)], nu_k^2 = eig(Q_A^{1/2} P_A Q_A^{1/2}).
    /// </summary>
    /// <summary>
    /// Gaussian (vacuum) entanglement entropy across the cut of the radial shell chain: a free scalar with
    /// mass mu on the shell graph (symmetric operator K = V^{-1/2} L V^{-1/2} + mu^2), ground-state
    /// correlators Q = (1/2) K^{-1/2}, P = (1/2) K^{1/2}; region A = the first `cut` shells; entropy
    /// S = sum_k [(nu_k + 1/2) ln(nu_k + 1/2) - (nu_k - 1/2) ln(nu_k - 1/2)], nu_k^2 = eig(Q_A P_A).
    /// </summary>
    private static double BlockEntropy(double[,] qFull, double[,] pFull, int cut)
    {
        var qA = new double[cut, cut];
        var pA = new double[cut, cut];
        for (int i = 0; i < cut; i++)
            for (int j = 0; j < cut; j++) { qA[i, j] = qFull[i, j]; pA[i, j] = pFull[i, j]; }
        var qHalf = PowerFunction(qA, w => Math.Sqrt(Math.Max(w, 0.0)));
        var tmp = new double[cut, cut];
        for (int i = 0; i < cut; i++)
            for (int j = 0; j < cut; j++)
            {
                double s = 0.0;
                for (int k = 0; k < cut; k++) s += qHalf[i, k] * pA[k, j];
                tmp[i, j] = s;
            }
        var m = new double[cut, cut];
        for (int i = 0; i < cut; i++)
            for (int j = 0; j < cut; j++)
            {
                double s = 0.0;
                for (int k = 0; k < cut; k++) s += tmp[i, k] * qHalf[k, j];
                m[i, j] = s;
            }
        for (int i = 0; i < cut; i++)
            for (int j = i + 1; j < cut; j++)
            {
                double avg = 0.5 * (m[i, j] + m[j, i]);
                m[i, j] = avg; m[j, i] = avg;
            }
        var (nu2, _) = JacobiEigen(m);
        double entropy = 0.0;
        foreach (double e in nu2)
        {
            double nu = Math.Sqrt(Math.Max(e, 0.25));
            if (nu < 0.5) nu = 0.5;
            double a = nu + 0.5, b = nu - 0.5;
            entropy += a * Math.Log(a) - (b > 0 ? b * Math.Log(b) : 0.0);
        }
        return entropy;
    }

    private static (double[,] Q, double[,] P) VacuumCorrelators(double[] vol, double[] cond, double mu, int n)
    {
        var kMat = new double[n, n];
        for (int k = 0; k < n; k++)
        {
            double cLow = k > 0 ? cond[k - 1] : 0.0;
            double cHigh = k < n - 1 ? cond[k] : 0.0;
            kMat[k, k] = (cLow + cHigh) / vol[k] + mu * mu;
            if (k < n - 1)
            {
                double off = -cond[k] / Math.Sqrt(vol[k] * vol[k + 1]);
                kMat[k, k + 1] = off;
                kMat[k + 1, k] = off;
            }
        }
        var q = PowerFunction(kMat, w => 0.5 / Math.Sqrt(Math.Max(w, 1e-300)));
        var p = PowerFunction(kMat, w => 0.5 * Math.Sqrt(Math.Max(w, 0.0)));
        return (q, p);
    }
    public static G11EntropyRow[] RunEntropy(out double gradedSlope, out double uniformSlope)
    {
        var rows = new List<G11EntropyRow>();
        double[] rhValues = { 1.0, 2.0, 4.0, 8.0 };

        // graded G01 shell graph: shells from r = 1 up to r = 30 (ds = 0.02 -> 170 shells)
        {
            double r0 = 1.0, ds = 0.025;
            int K = (int)Math.Round(Math.Log(30.0 / r0) / ds);
            var g = FibonacciShellGraph.Build(K, ds, r0);
            int n = K;
            var vol = new double[n]; var h = new double[n]; var cond = new double[n];
            for (int k = 0; k < n; k++) { h[k] = g.H[k]; vol[k] = g.NodeCount[k] * h[k] * h[k] * h[k]; cond[k] = g.Conductance[k]; }
            double mu = 1.0;
            var (q, p) = VacuumCorrelators(vol, cond, mu, n);
            foreach (double rh in rhValues)
            {
                int cut = 0;
                for (int k = 0; k < n; k++)
                {
                    double rMid = 0.5 * (g.R[k] + g.R[k + 1]);
                    if (rMid < rh) cut = k + 1;
                }
                if (cut < 2) cut = 2;
                if (cut > n - 2) cut = n - 2;
                double s = BlockEntropy(q, p, cut);
                double channels = g.InterfaceCount[Math.Min(cut, n - 1)];
                rows.Add(new G11EntropyRow("g01_graded_ds0.025", rh, channels, s, channels * s));
            }
        }
        // uniform-spacing shell graph (h = 0.05): shells from 0.025 to 6 (120 shells)
        {
            double h = 0.1;
            var u = new UniformShellGraph(100, h);
            int n = 100;
            var vol = new double[n]; var cond = new double[n];
            for (int k = 0; k < n; k++) { vol[k] = u.NodeCount[k] * h * h * h; cond[k] = u.Conductance[k]; }
            double mu = 1.5;
            var (q, p) = VacuumCorrelators(vol, cond, mu, n);
            foreach (double rh in rhValues)
            {
                int cut = (int)Math.Round(rh / h);
                if (cut < 2) cut = 2;
                if (cut > n - 2) cut = n - 2;
                double s = BlockEntropy(q, p, cut);
                double channels = 4.0 * Math.PI * rh * rh / (h * h);
                rows.Add(new G11EntropyRow("uniform_h0.1", rh, channels, s, channels * s));
            }
        }

        double[] rh2 = rhValues;
        gradedSlope = Slope(rh2, rows.Where(x => x.Lattice.StartsWith("g01")).Select(x => x.CapacityEntropy).ToArray());
        uniformSlope = Slope(rh2, rows.Where(x => x.Lattice == "uniform_h0.1").Select(x => x.CapacityEntropy).ToArray());
        return rows.ToArray();
    }
    // ------------------------------------------------------------------------------------------------
    // Task 2 — Schrödinger–Newton (3D radial, finite-volume shell grid)
    // ------------------------------------------------------------------------------------------------

    public sealed class SnGrid
    {
        public int N;
        public double A, Hbar, Mass, G;
        public double[] R, Vol, Cond, Psi, Phi;

        public SnGrid(int n, double a, double hbar, double mass, double g)
        {
            N = n; A = a; Hbar = hbar; Mass = mass; G = g;
            R = new double[n + 1]; Vol = new double[n + 1]; Cond = new double[n + 1];
            Psi = new double[n + 1]; Phi = new double[n + 1];
            double rPrev = 0.0;
            for (int i = 1; i <= n; i++)
            {
                R[i] = (i - 0.5) * a;
                double rHi = i * a;
                Vol[i] = 4.0 / 3.0 * Math.PI * (rHi * rHi * rHi - rPrev * rPrev * rPrev);
                rPrev = rHi;
            }
            for (int i = 1; i < n; i++) Cond[i] = 4.0 * Math.PI * (i * a) * (i * a) / a;
        }

        public double KineticScale => Hbar * Hbar / (2.0 * Mass);

        public double Norm()
        {
            double s = 0.0;
            for (int i = 1; i <= N; i++) s += Vol[i] * Psi[i] * Psi[i];
            return s;
        }

        public void Normalize()
        {
            double s = 0.0;
            for (int i = 1; i <= N; i++) s += Vol[i] * Psi[i] * Psi[i];
            s = 1.0 / Math.Sqrt(s);
            for (int i = 1; i <= N; i++) Psi[i] *= s;
        }

        /// <summary>Poisson by the shell theorem: Phi(r) = -G m [ M(r)/r + 4 pi int_r^R psi^2 r' dr' ].</summary>
        public void SolvePoisson()
        {
            var mEnc = new double[N + 1];
            double acc = 0.0;
            for (int i = 1; i <= N; i++)
            {
                acc += 4.0 * Math.PI * R[i] * R[i] * A * Psi[i] * Psi[i];
                mEnc[i] = acc;
            }
            double tail = 0.0;
            for (int i = N; i >= 1; i--)
            {
                tail += 4.0 * Math.PI * Psi[i] * Psi[i] * R[i] * A;
                Phi[i] = -G * Mass * (mEnc[i] / R[i] + tail);
            }
        }

        public double Kinetic()
        {
            double k = KineticScale, t = 0.0;
            for (int i = 1; i < N; i++)
            {
                double d = Psi[i] - Psi[i + 1];
                t += k * Cond[i] * d * d;
            }
            return t;
        }

        public double SelfPotential()
        {
            double s = 0.0;
            for (int i = 1; i <= N; i++) s += Vol[i] * Psi[i] * Psi[i] * Mass * Phi[i];
            return s;
        }

        public double Energy()
        {
            SolvePoisson();
            return Kinetic() + 0.5 * SelfPotential();
        }

        public double R90()
        {
            double cum = 0.0;
            for (int i = 1; i <= N; i++)
            {
                cum += Vol[i] * Psi[i] * Psi[i];
                if (cum >= 0.9) return R[i];
            }
            return R[N];
        }

        public double R50()
        {
            double cum = 0.0;
            for (int i = 1; i <= N; i++)
            {
                cum += Vol[i] * Psi[i] * Psi[i];
                if (cum >= 0.5) return R[i];
            }
            return R[N];
        }

        /// <summary>Normalised gradient flow (imaginary time): (1 + dtau (H - mu)) phi' = phi, then normalise.</summary>
        public void ImaginaryTimeStep(double dtau)
        {
            int n = N;
            var phi = new double[n];
            for (int i = 1; i <= n; i++) phi[i - 1] = Math.Sqrt(Vol[i]) * Psi[i];
            double mu = Kinetic() + SelfPotential();
            double k = KineticScale;
            var cp = new double[n]; var dp = new double[n];
            for (int i = 1; i <= n; i++)
            {
                double cLow = i > 1 ? Cond[i - 1] : 0.0;
                double cHi = i < n ? Cond[i] : 0.0;
                double diag = 1.0 + dtau * (k * (cLow + cHi) / Vol[i] + Mass * Phi[i] - mu);
                double off = i < n ? -dtau * k * Cond[i] / Math.Sqrt(Vol[i] * Vol[i + 1]) : 0.0;
                double sub = i > 1 ? -dtau * k * Cond[i - 1] / Math.Sqrt(Vol[i - 1] * Vol[i]) : 0.0;
                if (i == 1) { cp[0] = off / diag; dp[0] = phi[0] / diag; }
                else
                {
                    double den = diag - sub * cp[i - 2];
                    cp[i - 1] = i < n ? off / den : 0.0;
                    dp[i - 1] = (phi[i - 1] - sub * dp[i - 2]) / den;
                }
            }
            phi[n - 1] = dp[n - 1];
            for (int i = n - 2; i >= 0; i--) phi[i] = dp[i] - cp[i] * phi[i + 1];
            for (int i = 1; i <= n; i++) Psi[i] = phi[i - 1] / Math.Sqrt(Vol[i]);
            Normalize();
        }

        /// <summary>SCF ground state: imaginary-time gradient flow with the Poisson potential refreshed each step.</summary>
        public int SolveGroundState(double dtau, int maxIterations = 60000, double tolerance = 1e-14)
        {
            double prev = double.NaN;
            int it = 0;
            for (; it < maxIterations; it++)
            {
                SolvePoisson();
                ImaginaryTimeStep(dtau);
                SolvePoisson();
                double e = Kinetic() + 0.5 * SelfPotential();
                if (!double.IsNaN(prev) && Math.Abs(e - prev) < tolerance) { prev = e; break; }
                prev = e;
            }
            SolvePoisson();
            return it;
        }

        public void SetGaussian(double sigma)
        {
            for (int i = 1; i <= N; i++) Psi[i] = Math.Exp(-R[i] * R[i] / (2.0 * sigma * sigma));
            Normalize();
        }
        public void SetFrom(SnGrid other, double scale)
        {
            for (int i = 1; i <= N; i++) Psi[i] = other.Psi[i];
            if (scale != 1.0) { for (int i = 1; i <= N; i++) Psi[i] = other.Interp(other.R[i] / scale); }
            Normalize();
        }
        private double Interp(double r)
        {
            double x = r / A + 0.5;
            int i = (int)Math.Floor(x);
            if (i < 1) return Psi[1];
            if (i >= N) return 0.0;
            double w = x - i;
            return Psi[i] * (1.0 - w) + Psi[i + 1] * w;
        }

    }

    /// <summary>Complex-state Schrödinger–Newton grid with Strang splitting (used for the time evolution).</summary>
    public sealed class SnEvolver
    {
        public SnGrid Grid;
        public System.Numerics.Complex[] Psi;
        private readonly System.Numerics.Complex[] _cp;
        private readonly System.Numerics.Complex[] _dp;
        private readonly System.Numerics.Complex[] _rhs;

        public SnEvolver(SnGrid grid)
        {
            Grid = grid;
            Psi = new System.Numerics.Complex[grid.N + 1];
            _cp = new System.Numerics.Complex[grid.N];
            _dp = new System.Numerics.Complex[grid.N];
            _rhs = new System.Numerics.Complex[grid.N];
        }

        public void SetFromReal()
        {
            for (int i = 1; i <= Grid.N; i++) Psi[i] = new System.Numerics.Complex(Grid.Psi[i], 0.0);
        }
        public void SetReal()
        {
            for (int i = 1; i <= Grid.N; i++) Grid.Psi[i] = Psi[i].Real;
        }

        public double Norm()
        {
            double s = 0.0;
            for (int i = 1; i <= Grid.N; i++) s += Grid.Vol[i] * (Psi[i].Real * Psi[i].Real + Psi[i].Imaginary * Psi[i].Imaginary);
            return s;
        }

        public double Density(int i) => Psi[i].Real * Psi[i].Real + Psi[i].Imaginary * Psi[i].Imaginary;

        public void SolvePoissonComplex()
        {
            int N = Grid.N;
            var mEnc = new double[N + 1];
            double acc = 0.0;
            for (int i = 1; i <= N; i++)
            {
                acc += 4.0 * Math.PI * Grid.R[i] * Grid.R[i] * Grid.A * Density(i);
                mEnc[i] = acc;
            }
            double tail = 0.0;
            for (int i = N; i >= 1; i--)
            {
                tail += 4.0 * Math.PI * Density(i) * Grid.R[i] * Grid.A;
                Grid.Phi[i] = -Grid.G * Grid.Mass * (mEnc[i] / Grid.R[i] + tail);
            }
        }

        public double Kinetic()
        {
            double k = Grid.KineticScale, t = 0.0;
            for (int i = 1; i < Grid.N; i++)
            {
                System.Numerics.Complex d = Psi[i] - Psi[i + 1];
                t += k * Grid.Cond[i] * (d.Real * d.Real + d.Imaginary * d.Imaginary);
            }
            return t;
        }

        public double SelfPotential()
        {
            double s = 0.0;
            for (int i = 1; i <= Grid.N; i++) s += Grid.Vol[i] * Density(i) * Grid.Mass * Grid.Phi[i];
            return s;
        }

        public double Energy() => Kinetic() + 0.5 * SelfPotential();

        public double R90()
        {
            double cum = 0.0;
            for (int i = 1; i <= Grid.N; i++)
            {
                cum += Grid.Vol[i] * Density(i);
                if (cum >= 0.9) return Grid.R[i];
            }
            return Grid.R[Grid.N];
        }

        /// <summary>
        /// Symmetric Strang step with the potential frozen at psi^n: e^{-iV dt/2} e^{-iT dt} e^{-iV dt/2}
        /// (V = m Phi[psi^n], refreshed at the start of each step).
        /// </summary>
        public void StepStrang(double dt)
        {
            SolvePoissonComplex();
            PhaseStep(dt * 0.5, Grid.Phi);
            KineticCn(dt);
            PhaseStep(dt * 0.5, Grid.Phi);
        }

        private void PhaseStep(double dt, double[] phi)
        {
            for (int i = 1; i <= Grid.N; i++)
            {
                double ang = -Grid.Mass * phi[i] * dt / Grid.Hbar;
                Psi[i] *= new System.Numerics.Complex(Math.Cos(ang), Math.Sin(ang));
            }
        }

        private void KineticCn(double dt)
        {
            int n = Grid.N;
            double alpha = dt / (2.0 * Grid.Hbar);
            double k = Grid.KineticScale;
            // phi = sqrt(V) psi
            var phi = new System.Numerics.Complex[n];
            for (int i = 1; i <= n; i++) phi[i - 1] = Math.Sqrt(Grid.Vol[i]) * Psi[i];
            for (int i = 1; i <= n; i++)
            {
                double cLow = i > 1 ? Grid.Cond[i - 1] : 0.0;
                double cHi = i < n ? Grid.Cond[i] : 0.0;
                System.Numerics.Complex h = k * ((cLow + cHi) / Grid.Vol[i] * phi[i - 1]
                    - (i > 1 ? cLow / Math.Sqrt(Grid.Vol[i - 1] * Grid.Vol[i]) * phi[i - 2] : System.Numerics.Complex.Zero)
                    - (i < n ? cHi / Math.Sqrt(Grid.Vol[i] * Grid.Vol[i + 1]) * phi[i] : System.Numerics.Complex.Zero));
                _rhs[i - 1] = phi[i - 1] - new System.Numerics.Complex(0.0, alpha) * h;
            }
            for (int i = 1; i <= n; i++)
            {
                double cLow = i > 1 ? Grid.Cond[i - 1] : 0.0;
                double cHi = i < n ? Grid.Cond[i] : 0.0;
                System.Numerics.Complex diag = new System.Numerics.Complex(1.0, alpha * k * (cLow + cHi) / Grid.Vol[i]);
                System.Numerics.Complex sub = i > 1 ? new System.Numerics.Complex(0.0, -alpha * k * Grid.Cond[i - 1] / Math.Sqrt(Grid.Vol[i - 1] * Grid.Vol[i])) : System.Numerics.Complex.Zero;
                System.Numerics.Complex off = i < n ? new System.Numerics.Complex(0.0, -alpha * k * Grid.Cond[i] / Math.Sqrt(Grid.Vol[i] * Grid.Vol[i + 1])) : System.Numerics.Complex.Zero;
                if (i == 1) { _cp[0] = off / diag; _dp[0] = _rhs[0] / diag; }
                else
                {
                    System.Numerics.Complex den = diag - sub * _cp[i - 2];
                    _cp[i - 1] = i < n ? off / den : System.Numerics.Complex.Zero;
                    _dp[i - 1] = (_rhs[i - 1] - sub * _dp[i - 2]) / den;
                }
            }
            phi[n - 1] = _dp[n - 1];
            for (int i = n - 2; i >= 0; i--) phi[i] = _dp[i] - _cp[i] * phi[i + 1];
            for (int i = 1; i <= n; i++) Psi[i] = phi[i - 1] / Math.Sqrt(Grid.Vol[i]);
        }
    }

    public static G11SolitonRow SolveSoliton(double mass, double a, double rMax, out double virialResidual)
    {
        double hbar = 1.0, g = 1.0;
        int n = (int)Math.Round(rMax / a);
        var grid = new SnGrid(n, a, hbar, mass, g);
        double L = hbar * hbar / (g * mass * mass * mass);
        grid.SetGaussian(L);
        double dtau = 0.005 * mass * L * L / hbar;
        int it = grid.SolveGroundState(dtau, 40000, 1e-11);
        grid.SolvePoisson();
        double T = grid.Kinetic(), V = grid.SelfPotential();
        double E = T + 0.5 * V, mu = T + V;
        double virial = 2.0 * T + 0.5 * V;
        double scaleEnergy = g * g * mass * mass * mass * mass * mass / (hbar * hbar);
        virialResidual = virial;
        return new G11SolitonRow(mass, a, E, mu, T, V, virial, grid.R90(), grid.R50(), L,
            grid.R90() / L, E / scaleEnergy, grid.Phi[1], Math.Abs(grid.Psi[1] + grid.Psi[2]) * 0.5, it);
    }

    public static G11Result Run()
    {
        var result = new G11Result();
        var cuts = RunCuts(out double gN, out double gC, out double gV, out double uN, out double uC, out double uV);
        result.Cuts = cuts;
        result.GradedEdgeSlope = gN; result.GradedConductanceSlope = gC; result.GradedVolumeSlope = gV;
        result.UniformEdgeSlope = uN; result.UniformConductanceSlope = uC; result.UniformVolumeSlope = uV;

        var ent = RunEntropy(out double ge, out double ue);
        result.Entropy = ent;
        result.EntropyGradedSlope = ge; result.EntropyUniformSlope = ue;

        // soliton scaling: m = 0.5, 1, 2 (L = hbar^2/(G m^3) = 8, 1, 0.125)
        var sol = new List<G11SolitonRow>();
        double virialRef = 0.0;
        foreach (var (m, a, rMax) in new[] { (0.5, 0.1, 150.0), (1.0, 0.02, 30.0), (2.0, 0.004, 5.0) })
        {
            var row = SolveSoliton(m, a, rMax, out double virial);
            sol.Add(row);
            if (Math.Abs(m - 1.0) < 1e-12) virialRef = virial;
        }
        result.Solitons = sol.ToArray();
        result.VirialResidual = Math.Abs(virialRef);
        double[] ms = sol.Select(x => x.Mass).ToArray();
        result.R90ScalingSlope = Slope(ms.Select(x => Math.Pow(x, -3.0)).ToArray(), sol.Select(x => x.R90).ToArray());
        result.EnergyScalingSlope = Slope(ms, sol.Select(x => Math.Abs(x.Energy)).ToArray());
        result.ChemicalPotentialScalingSlope = Slope(ms, sol.Select(x => -x.ChemicalPotential).ToArray());

        // time evolution at m = 1: ground state + a 5% breathing perturbation
        {
            double a = 0.02, rMax = 30.0, mass = 1.0, hbar = 1.0;
            int n = (int)Math.Round(rMax / a);
            var grid = new SnGrid(n, a, hbar, mass, 1.0);
            grid.SetGaussian(1.0);
            grid.SolveGroundState(0.005, 40000, 1e-11);
            grid.SolvePoisson();
            double r90Ground = grid.R90();
            result.R90Ground = r90Ground;
            // breathing perturbation: radial rescale 1.05 (normalised)
            var scaled = new SnGrid(n, a, hbar, mass, 1.0);
            for (int i = 1; i <= n; i++)
            {
                double rSrc = scaled.R[i] / 1.05;
                double x = rSrc / a + 0.5;
                int j = (int)Math.Floor(x);
                double w = x - j;
                scaled.Psi[i] = j >= 1 && j < n ? grid.Psi[j] * (1 - w) + grid.Psi[j + 1] * w : (j < 1 ? grid.Psi[1] : 0.0);
            }
            scaled.Normalize();

            var ev = new SnEvolver(scaled);
            ev.SetFromReal();
            ev.SolvePoissonComplex();
            double e0 = ev.Energy();
            double dt = 0.01, T = 40.0;
            int steps = (int)Math.Round(T / dt);
            var rows = new List<G11EvolutionRow>();
            double normMax = 0.0, eMax = 0.0, rMin = double.MaxValue, rMaxSeen = 0.0;
            rows.Add(new G11EvolutionRow(0.0, ev.Norm(), e0, ev.Kinetic(), ev.SelfPotential(), ev.R90(), 0.0));
            for (int s = 1; s <= steps; s++)
            {
                ev.StepStrang(dt);
                double norm = ev.Norm();
                normMax = Math.Max(normMax, Math.Abs(norm - 1.0));
                double e = ev.Energy();
                eMax = Math.Max(eMax, Math.Abs(e - e0));
                double r90 = ev.R90();
                rMin = Math.Min(rMin, r90);
                rMaxSeen = Math.Max(rMaxSeen, r90);
                if (s % (steps / 20) == 0)
                {
                    ev.SolvePoissonComplex();
                    double muNow = ev.Kinetic() + ev.SelfPotential();
                    rows.Add(new G11EvolutionRow(s * dt, norm, e, ev.Kinetic(), ev.SelfPotential(), r90, muNow));
                }
            }
            result.Evolution = rows.ToArray();
            result.NormDriftMax = normMax;
            result.EnergyDriftMax = eMax;
            result.EnergyDriftRelative = eMax / Math.Abs(e0);
            result.R90Min = rMin;
            result.R90Max = rMaxSeen;

            // dt refinement: the same run with dt/2 (O(dt^2) energy drift check)
            var ev2 = new SnEvolver(scaled);
            ev2.SetFromReal();
            ev2.SolvePoissonComplex();
            double e02 = ev2.Energy();
            double dt2 = dt * 0.5;
            int steps2 = (int)Math.Round(T / dt2);
            double eMax2 = 0.0;
            for (int s = 1; s <= steps2; s++)
            {
                ev2.StepStrang(dt2);
                eMax2 = Math.Max(eMax2, Math.Abs(ev2.Energy() - e02));
            }
            result.EnergyDriftRelativeHalfDt = eMax2 / Math.Abs(e02);
        }
        return result;
    }
}
