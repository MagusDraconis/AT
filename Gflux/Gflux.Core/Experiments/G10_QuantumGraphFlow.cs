using Gflux.Core.Discrete;
using Gflux.Core.Integrators;

namespace Gflux.Core.Experiments;

/// <summary>One sample of the Ehrenfest trajectory: quantum centroid vs the classical trajectory.</summary>
public sealed record G10EhrenfestRow(double Time, double MeanR, double ClassicalR, double PositionResidual,
    double Norm, double MeanP, double ClassicalP, double MomentumResidual, double EnergyDrift);

/// <summary>One COW interferometer run: measured phase difference vs the analytic COW phase.</summary>
public sealed record G10CowRow(double R1, double DeltaH, double Time, double PhaseMeasured, double PhaseCow,
    double Ratio, double OverlapModulus, double Gt2OverR);

/// <summary>One ground-state row: 3D shell graph (finite-volume or naive kinetic operator) or 1D chain.</summary>
public sealed record G10SpectrumRow(string Model, double CoreRadius, double InnerRadius, double Resolution,
    double GroundEnergy, double HydrogenEnergy, double PotentialAtInner, double RatioToHydrogen);

public sealed class G10Result
{
    public G10EhrenfestRow[] Ehrenfest = Array.Empty<G10EhrenfestRow>();
    public double EhrenfestPositionResidualMax, EhrenfestMomentumResidualMax, NormDriftMax, EnergyDriftMax;
    public double EhrenfestForceIdentityRatio;
    public G10CowRow[] Cow = Array.Empty<G10CowRow>();
    public double CowMaxRelativeError, CowDhLinearity, CowTLinearity, CowFarFieldRelativeError;
    public G10SpectrumRow[] Spectrum = Array.Empty<G10SpectrumRow>();
}

/// <summary>
/// G10_QuantumGraphFlow — the bridge from the Gflux discrete flow graph to quantum mechanics.
///
/// Hamiltonian: i hbar dpsi/dt = [ -(hbar^2/2m) Laplacian + V_eff(r) ] psi, with V_eff = m Phi = -(1/2) m v^2(r)
/// from the G03 discrete flow table (v^2 = 2 Phi = 1/r for GM = 1/2) and the G04 regularized uniform-sphere
/// core (v^2 = 3GM/r0 - GMr^2/r0^3 inside r0). Time evolution uses Crank–Nicolson on a uniform chain
/// (QuantumChain1D), exactly unitary.
///
/// Task 1a — Ehrenfest: a Gaussian packet (m = 500, sigma = 0.25, r0 = 20) on the chain r in [10, 30]
/// (a = 0.005, dt = 0.01, T = 20): the centroid &lt;r&gt;(t), &lt;p&gt;(t) follow the classical trajectory
/// r'' = (1/2) dv^2/dr = -GM/r^2; the discrete Ehrenfest identity d&lt;p&gt;/dt = -&lt;V'&gt; is checked at the end.
///
/// Task 1b — ground-state spectrum: (i) the 3D G01 Fibonacci-shell graph with the physically consistent
/// finite-volume kinetic operator (hbar^2/2m) L_s / V_k (V_k = N_k h_k^3 cell volume, symmetric in the
/// cell-volume inner product) — the Coulomb ground state converges to the hydrogen value
/// E_H = -m (GM m)^2 / (2 hbar^2) as the inner radius r0 -> 0 with NO UV divergence, and the G04 core r_c
/// shifts it by O(r_c / a_B); (ii) the 1D uniform chain — also -m (GM m)^2 / (2 hbar^2) (the 1D half-line
/// Coulomb problem is the s-wave hydrogen problem); (iii) the NAIVE kinetic operator (the unweighted graph
/// Laplacian L on the geometrically graded shell graph) — its kinetic scale at the innermost shell vanishes
/// as r0 -> 0 while V ~ -1/r0, so E0 diverges as -GMm/r0; a fixed G04 core radius r_c bounds the depth at
/// -3GMm/(2 r_c) and makes E0 finite.
///
/// Task 2 — COW: two Gaussian packets at heights r1 and r1 + dh in the flow potential, evolved for T, then
/// recombined (arm 2 shifted back by dh, an integer number of grid steps) and the fringe phase
/// dphi = arg &lt;psi_1(T) | shift_dh psi_2(T)&gt; compared with the COW benchmark dphi_COW = -m g dh T / hbar,
/// g = GM/r_ref^2; verified linear in dh and T, and the residual deviation follows g T^2 / r.
/// </summary>
public static class G10_QuantumGraphFlow
{
    public const double GM = 0.5;          // G M / c^2 = 0.5  (r_s = 1):  v^2(r) = 2 Phi = 1/r
    public const double Hbar = 1.0;
    public const double G04CoreFactor = 4.0;   // r0 = 4 M = 2 r_s (G04 convention: 2 GM = 1)

    private static readonly Lazy<double[]> Flow = new(() => G07_TwoBodyDynamics.FlowTable());

    /// <summary>v^2(r) from the G03 discrete flow table (r in its support [1, 1e6]); 2 GM / r to 4e-7.</summary>
    public static double FlowV2(double r)
    {
        var w = Flow.Value;
        if (r >= 1.0) return LogGridCubic.Evaluate(w, 1.0, 0.01, r).Value;
        return 2.0 * GM / r;
    }

    public static double FlowDV2(double r)
    {
        var w = Flow.Value;
        if (r >= 1.0) return LogGridCubic.Evaluate(w, 1.0, 0.01, r).DValueDr;
        return -2.0 * GM / (r * r);
    }

    /// <summary>Potential energy of the Gflat flow: V = m Phi = -(1/2) m v^2(r), with the G04 regularized core.</summary>
    public static double Potential(double r, double mass, double coreRadius = 0.0)
    {
        if (coreRadius > 0.0 && r < coreRadius)
        {
            double v2 = 3.0 * GM / coreRadius - GM * r * r / (coreRadius * coreRadius * coreRadius);
            return -0.5 * mass * v2;
        }
        return -0.5 * mass * (2.0 * GM / r);
    }

    // ------------------------------------------------------------------------------------------------
    // Task 1a — Ehrenfest
    // ------------------------------------------------------------------------------------------------

    public static (G10EhrenfestRow[] Rows, double PosResidualMax, double MomResidualMax, double NormDriftMax,
        double EnergyDriftMax, double ForceIdentityRatio) RunEhrenfest()
    {
        const double mass = 500.0, rMin = 10.0, rMax = 30.0, a = 0.005, r0 = 20.0, sigma = 0.25;
        const double dt = 0.01, T = 20.0;
        int n = (int)Math.Round((rMax - rMin) / a) - 1;
        double v2Ref = FlowV2(r0);
        var chain = new QuantumChain1D(rMin, rMax, n, mass, Hbar, r => -0.5 * mass * (FlowV2(r) - v2Ref));
        chain.SetGaussian(r0, sigma);
        double e0 = chain.MeanEnergy();
        int steps = (int)Math.Round(T / dt);
        int samples = 20;
        var rows = new List<G10EhrenfestRow>();
        double rc = r0, vc = 0.0;
        double posMax = 0.0, momMax = 0.0, normMax = 0.0, eMax = 0.0;
        rows.Add(new G10EhrenfestRow(0.0, chain.MeanR(), rc, chain.MeanR() - rc, chain.Norm(),
            chain.MeanP(), mass * vc, chain.MeanP() - mass * vc, chain.MeanEnergy() - e0));
        for (int s = 1; s <= steps; s++)
        {
            chain.Step(dt);
            double k1r = vc, k1v = 0.5 * FlowDV2(rc);
            double k2r = vc + 0.5 * dt * k1v, k2v = 0.5 * FlowDV2(rc + 0.5 * dt * k1r);
            double k3r = vc + 0.5 * dt * k2v, k3v = 0.5 * FlowDV2(rc + 0.5 * dt * k2r);
            double k4r = vc + dt * k3v, k4v = 0.5 * FlowDV2(rc + dt * k3r);
            rc += dt / 6.0 * (k1r + 2.0 * k2r + 2.0 * k3r + k4r);
            vc += dt / 6.0 * (k1v + 2.0 * k2v + 2.0 * k3v + k4v);
            double dr = chain.MeanR() - rc;
            double dp = chain.MeanP() - mass * vc;
            posMax = Math.Max(posMax, Math.Abs(dr));
            momMax = Math.Max(momMax, Math.Abs(dp));
            normMax = Math.Max(normMax, Math.Abs(chain.Norm() - 1.0));
            eMax = Math.Max(eMax, Math.Abs(chain.MeanEnergy() - e0));
            if (s % (steps / samples) == 0)
                rows.Add(new G10EhrenfestRow(s * dt, chain.MeanR(), rc, dr, chain.Norm(),
                    chain.MeanP(), mass * vc, dp, chain.MeanEnergy() - e0));
        }

        // discrete Ehrenfest identity at the final time: d<p>/dt = -<V'>_centred
        double pBefore = chain.MeanP();
        chain.Step(dt);
        double pDot = (chain.MeanP() - pBefore) / dt;
        double force = 0.0;
        for (int k = 0; k < n; k++)
        {
            double vm = k > 0 ? chain.V[k - 1] : chain.V[k];
            double vp = k < n - 1 ? chain.V[k + 1] : chain.V[k];
            force += -(vp - vm) / (2.0 * a) * (chain.Psi[k].Real * chain.Psi[k].Real + chain.Psi[k].Imaginary * chain.Psi[k].Imaginary);
        }
        double identityRatio = pDot / force;
        return (rows.ToArray(), posMax, momMax, normMax, eMax, identityRatio);
    }

    // ------------------------------------------------------------------------------------------------
    // Task 2 — COW interferometer
    // ------------------------------------------------------------------------------------------------

    private static G10CowRow RunCowPair(double r1, double rMin, double rMax, double deltaH, double T)
    {
        const double mass = 500.0, sigma = 0.25, a = 0.005, dt = 0.005;
        int n = (int)Math.Round((rMax - rMin) / a) - 1;
        double v2Ref = FlowV2(r1);
        Func<double, double> pot = r => -0.5 * mass * (FlowV2(r) - v2Ref);
        var c1 = new QuantumChain1D(rMin, rMax, n, mass, Hbar, pot);
        var c2 = new QuantumChain1D(rMin, rMax, n, mass, Hbar, pot);
        c1.SetGaussian(r1, sigma);
        c2.SetGaussian(r1 + deltaH, sigma);
        int steps = (int)Math.Round(T / dt);
        for (int s = 0; s < steps; s++) { c1.Step(dt); c2.Step(dt); }
        int sh = (int)Math.Round(deltaH / a);
        System.Numerics.Complex ov = System.Numerics.Complex.Zero;
        for (int k = 0; k + sh < n; k++) ov += System.Numerics.Complex.Conjugate(c1.Psi[k]) * c2.Psi[k + sh];
        double phi = Math.Atan2(ov.Imaginary, ov.Real);
        double rBar = r1 + deltaH / 2.0;
        double g = GM / (rBar * rBar);
        double cow = -mass * g * deltaH * T / Hbar;
        return new G10CowRow(r1, deltaH, T, phi, cow, phi / cow, ov.Magnitude, g * T * T / r1);
    }

    public static (G10CowRow[] Rows, double MaxRelErr, double DhLinearity, double TLinearity, double FarErr) RunCow()
    {
        var rows = new List<G10CowRow>();
        // dh sweep at r1 = 20, T = 8
        foreach (double dh in new[] { 0.05, 0.1, 0.2, 0.4 })
            rows.Add(RunCowPair(20.0, 14.0, 26.0, dh, 8.0));
        // T sweep at r1 = 20, dh = 0.2
        foreach (double T in new[] { 4.0, 16.0 })
            rows.Add(RunCowPair(20.0, 14.0, 26.0, 0.2, T));
        // far field: r1 = 60 (g 9x smaller), T = 8 and 16
        rows.Add(RunCowPair(60.0, 54.0, 66.0, 0.2, 8.0));
        rows.Add(RunCowPair(60.0, 54.0, 66.0, 0.2, 16.0));
        rows.Add(RunCowPair(60.0, 54.0, 66.0, 0.4, 8.0));

        G10CowRow R(double r1, double dh, double T) =>
            rows.First(x => Math.Abs(x.R1 - r1) < 1e-9 && Math.Abs(x.DeltaH - dh) < 1e-9 && Math.Abs(x.Time - T) < 1e-9);
        double maxRelErr = 0.0;
        foreach (var x in rows.Where(x => Math.Abs(x.R1 - 20.0) < 1e-9 && Math.Abs(x.Time - 8.0) < 1e-9))
            maxRelErr = Math.Max(maxRelErr, Math.Abs(x.Ratio - 1.0));
        // linearity in dh: the ratio phase/COW(midpoint g) is constant across dh (COW itself carries the
        // midpoint-g convention, so the ratio tests the linearity of the measured phase in dh)
        double dhLin = R(20.0, 0.4, 8.0).Ratio / R(20.0, 0.2, 8.0).Ratio - 1.0;
        // linearity in T: phase(8) / (2 phase(4)) - 1 at r1 = 20, dh = 0.2
        double tLin = R(20.0, 0.2, 8.0).PhaseMeasured / (2.0 * R(20.0, 0.2, 4.0).PhaseMeasured) - 1.0;
        double farErr = Math.Abs(R(60.0, 0.2, 8.0).Ratio - 1.0);
        return (rows.ToArray(), maxRelErr, dhLin, tLin, farErr);
    }

    // ------------------------------------------------------------------------------------------------
    // Task 1b — ground-state spectrum: 3D shell graph and 1D chain, regularized core vs singular
    // ------------------------------------------------------------------------------------------------

    private static double LowestEnergy(double[] diag, double[] off)
    {
        var (lo, hi) = QuantumChain1D.Gershgorin(diag, off);
        return QuantumChain1D.LowestEigenvalue(diag, off, lo, hi);
    }

    /// <summary>
    /// 3D G01 Fibonacci-shell graph ground state. finiteVolume = true: T = (hbar^2/2m) L / V_k with the
    /// cell volume V_k = N_k h_k^3 (the correct continuum limit); false: the naive unweighted operator
    /// (hbar^2/2m) L (kinetic scale vanishing as r0 -> 0).
    /// </summary>
    private static double ShellGraphGroundState(double rInner, double rMax, double ds, double mass,
        double coreRadius, bool finiteVolume, bool singular)
    {
        int K = (int)Math.Round(Math.Log(rMax / rInner) / ds);
        var g = FibonacciShellGraph.Build(K, ds, rInner);
        int n = K;      // node K is Dirichlet
        var diag = new double[n];
        var off = new double[n - 1];
        var vol = new double[n];
        for (int k = 0; k < n; k++)
        {
            double h = k < g.H.Length ? g.H[k] : g.H[^1];
            vol[k] = g.NodeCount[k] * h * h * h;
        }
        double kin = Hbar * Hbar / (2.0 * mass);
        for (int k = 0; k < n; k++)
        {
            double cLow = k > 0 ? g.Conductance[k - 1] : 0.0;
            double cHigh = g.Conductance[k];
            double r = g.R[k];
            double v = singular || coreRadius <= 0.0
                ? -GM * mass / r
                : Potential(r, mass, coreRadius);
            if (finiteVolume)
            {
                diag[k] = kin * (cLow + cHigh) / vol[k] + v;
                if (k < n - 1) off[k] = -kin * cHigh / Math.Sqrt(vol[k] * vol[k + 1]);
            }
            else
            {
                diag[k] = kin * (cLow + cHigh) + v;
                if (k < n - 1) off[k] = -kin * cHigh;
            }
        }
        return LowestEnergy(diag, off);
    }

    /// <summary>1D uniform chain ground state (3-point Laplacian, Dirichlet ends).</summary>
    private static double ChainGroundState(double rMin, double rMax, double a, double mass, double coreRadius, bool singular)
    {
        int n = (int)Math.Round((rMax - rMin) / a) - 1;
        var diag = new double[n];
        var off = new double[n - 1];
        double d = Hbar * Hbar / (2.0 * mass * a * a);
        for (int k = 0; k < n; k++)
        {
            double r = rMin + (k + 1) * a;
            double v = singular || coreRadius <= 0.0 ? -GM * mass / r : Potential(r, mass, coreRadius);
            diag[k] = 2.0 * d + v;
            if (k < n - 1) off[k] = -d;
        }
        return LowestEnergy(diag, off);
    }

    public static G10SpectrumRow[] RunSpectrum()
    {
        var rows = new List<G10SpectrumRow>();

        // --- 3D shell graph, finite-volume operator, mass m = 0.316 (Bohr radius a_B = 1/(GM m^2) = 20 r_s) ---
        double m3 = 0.31622776601683794;      // m^2 = 0.1
        double eH3 = -0.5 * m3 * (GM * m3) * (GM * m3);    // hydrogen ground state -m (GM m)^2/(2 hbar^2)
        foreach (double r0 in new[] { 1.0, 0.3, 0.1, 0.03, 0.01 })
        {
            double e = ShellGraphGroundState(r0, 400.0, 0.01, m3, 0.0, true, true);
            rows.Add(new G10SpectrumRow("3d_shell_finite_volume_singular", 0.0, r0, 0.01, e, eH3,
                -GM * m3 / r0, e / eH3));
        }
        foreach (double rc in new[] { 40.0, 20.0, 10.0, 5.0, 2.5 })
        {
            double r0 = rc / 50.0;
            double e = ShellGraphGroundState(r0, 400.0, 0.01, m3, rc, true, false);
            rows.Add(new G10SpectrumRow("3d_shell_finite_volume_g04_core", rc, r0, 0.01, e, eH3,
                Potential(0.0, m3, rc), e / eH3));
        }
        foreach (double ds in new[] { 0.02, 0.01, 0.005, 0.0025 })
        {
            double e = ShellGraphGroundState(0.01, 400.0, ds, m3, 0.0, true, true);
            rows.Add(new G10SpectrumRow("3d_shell_finite_volume_ds_refinement", 0.0, 0.01, ds, e, eH3,
                -GM * m3 / 0.01, e / eH3));
        }
        // --- 3D shell graph with the NAIVE unweighted Laplacian as kinetic operator ---
        foreach (double r0 in new[] { 1.0, 0.3, 0.1, 0.03, 0.01 })
        {
            double e = ShellGraphGroundState(r0, 400.0, 0.01, m3, 0.0, false, true);
            rows.Add(new G10SpectrumRow("3d_shell_naive_laplacian_singular", 0.0, r0, 0.01, e, eH3,
                -GM * m3 / r0, e / eH3));
        }
        foreach (double r0 in new[] { 0.3, 0.1, 0.03, 0.01, 0.003 })
        {
            double e = ShellGraphGroundState(r0, 400.0, 0.01, m3, 1.0, false, false);
            rows.Add(new G10SpectrumRow("3d_shell_naive_laplacian_g04_core_r1", 1.0, r0, 0.01, e, eH3,
                Potential(0.0, m3, 1.0), e / eH3));
        }

        // --- 1D uniform chain, mass m = 1 (E_H = -m (GM m)^2/(2 hbar^2) = -0.125), a = 0.005 ---
        double m1 = 1.0;
        double eH1 = -0.5 * m1 * (GM * m1) * (GM * m1);
        foreach (double rMin in new[] { 1.0, 0.5, 0.25, 0.1, 0.05, 0.025 })
        {
            double e = ChainGroundState(rMin, 20.0, 0.005, m1, 0.0, true);
            rows.Add(new G10SpectrumRow("1d_chain_singular", 0.0, rMin, 0.005, e, eH1, -GM * m1 / rMin, e / eH1));
        }
        foreach (double rc in new[] { 4.0, 2.0, 1.0, 0.5, 0.25 })
        {
            double e = ChainGroundState(0.005, 20.0, 0.005, m1, rc, false);
            rows.Add(new G10SpectrumRow("1d_chain_g04_core", rc, 0.005, 0.005, e, eH1, Potential(0.0, m1, rc), e / eH1));
        }
        return rows.ToArray();
    }

    // ------------------------------------------------------------------------------------------------
    // Entry point
    // ------------------------------------------------------------------------------------------------

    public static G10Result Run()
    {
        var result = new G10Result();
        var (eh, posMax, momMax, normMax, eMax, idRatio) = RunEhrenfest();
        result.Ehrenfest = eh;
        result.EhrenfestPositionResidualMax = posMax;
        result.EhrenfestMomentumResidualMax = momMax;
        result.NormDriftMax = normMax;
        result.EnergyDriftMax = eMax;
        result.EhrenfestForceIdentityRatio = idRatio;

        var (cow, maxRel, dhLin, tLin, farErr) = RunCow();
        result.Cow = cow;
        result.CowMaxRelativeError = maxRel;
        result.CowDhLinearity = dhLin;
        result.CowTLinearity = tLin;
        result.CowFarFieldRelativeError = farErr;

        result.Spectrum = RunSpectrum();
        return result;
    }
}
