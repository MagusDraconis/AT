using System.Text;

namespace EmergentGravity;

/// <summary>The local coupling closure tested in the flux walk.</summary>
public enum FluxClosure
{
    /// <summary>Unbiased random hopping: pure conservation / diffusion (Fick).</summary>
    Diffusion,
    /// <summary>Constant outward hopping bias: constant drift speed.</summary>
    ConstantSpeed,
    /// <summary>Constant shell density: v proportional to the flux density (v ~ 1/r^2).</summary>
    ConstantDensity,
    /// <summary>Kinetic energy = potential: v^2 = 2 Phi(r), Phi summed from the same conserved flux.</summary>
    Energy,
}

/// <summary>A measured steady-state row: radius, density, flux density, effective flow speed.</summary>
public sealed record WalkShellRow(int R, double Density, double FluxDensity, double VEff);

/// <summary>The steady state of the flux walk (or of the deterministic radial transport).</summary>
public sealed class WalkProfile
{
    public string Rule = "";
    public int RMax;
    public double[] R = Array.Empty<double>();
    public double[] Density = Array.Empty<double>();
    public double[] FluxDensity = Array.Empty<double>();
    public double[] VEff = Array.Empty<double>();
    public double MaxFluxResidual;
    public int Injected;
    public int Absorbed;
}

/// <summary>
/// Phase 2, test 1: a discrete 3D conserved-flux random walk on the cubic lattice.
///
/// RULE.  A central source injects 1 quantum per step at one of the six neighbours of the origin
/// (Q = 1 quantum per step; integers, never negative).  Every quantum performs one biased nearest-neighbour
/// hop per step: with r_hat the outward radial unit vector and d(r) the local drift (0 <= d <= 1/3),
///     p(hop to +-x) = 1/6 +- (d/2) r_hat_x ,  same for y, z
/// so the mean displacement per step is d r_hat.  Quanta that reach r >= RMax are absorbed (the sink).
/// The flux through every shell is measured: in steady state it must equal Q (conservation).
///
/// EFFECTIVE SPEED.  v_eff(R) = J(R) / rho(R) with J = net outward flux per unit area per step and
/// rho = number per unit volume.  The test asks whether the log-log slope of v_eff^2 vs r is m = 1.
///
/// WHAT EACH CLOSURE GIVES (steady state, continuum limit; D = 1/6 is the cubic-walk diffusivity):
///   J = rho u - D rho'  and  4 pi r^2 J = Q.
///   Diffusion (u = 0):                rho ~ 1/r        -> v_eff = J/rho ~ 1/r     -> m = 2
///   Constant speed (u = d0):          rho ~ 1/r^2      -> v_eff = u = d0          -> m = 0
///   Constant density (u = c/r^2):     rho = const      -> v_eff = u ~ 1/r^2       -> m = 4
///   Energy (u = sqrt(2 Phi), Phi~1/r):rho ~ r^{-3/2}   -> v_eff ~ r^{-1/2}        -> m = 1
/// Only the energy closure gives m = 1 - and it is an ADDITIONAL local rule (kinetic energy = potential
/// drop), not a consequence of conservation.
/// </summary>
public static class FluxWalk
{
    /// <summary>Diffusion coefficient of the unbiased 6-neighbour cubic random walk (per step, lattice units).</summary>
    public const double Diffusivity = 1.0 / 6.0;

    /// <summary>Largest drift a 6-neighbour bias can carry without a negative probability: d_max = 1/3.</summary>
    public const double MaxDrift = 1.0 / 3.0;

    /// <summary>
    /// The potential from the same conserved flux: the flux density on shell R is g(R) = 1/R^2 (up to the
    /// constant Q/4pi), and Phi(R) = sum_{R' >= R} g(R') is the discrete potential it generates.
    /// The discrete sum differs from the integral by O(1/R^2) - it is the lattice Green's function, not 1/r.
    /// </summary>
    public static double PhiDirect(double r, int terms = 20000)
    {
        double s = 0.0;
        for (int k = 0; k < terms; k++)
        {
            double rr = r + k;
            s += 1.0 / (rr * rr);
        }
        return s + 1.0 / (r + terms);
    }

    private const double TableLo = 0.5, TableHi = 200.0, TableStep = 0.01;
    private static readonly double[] PhiTable = BuildPhiTable();

    private static double[] BuildPhiTable()
    {
        int n = (int)((TableHi - TableLo) / TableStep) + 1;
        var t = new double[n];
        for (int i = 0; i < n; i++) t[i] = PhiDirect(TableLo + i * TableStep, 4000);
        return t;
    }

    /// <summary>Cached Phi(r): table interpolation below 200, Euler-Maclaurin asymptotics above.</summary>
    public static double Phi(double r)
    {
        if (r > TableHi) return 1.0 / r + 0.5 / (r * r) + 1.0 / (6.0 * r * r * r);
        if (r <= TableLo) return PhiTable[0];
        double x = (r - TableLo) / TableStep;
        int i = (int)x;
        if (i >= PhiTable.Length - 1) return PhiTable[^1];
        double f = x - i;
        return PhiTable[i] * (1 - f) + PhiTable[i + 1] * f;
    }

    /// <summary>Normalised potential shape: Phi(r)/Phi(1) (1 at r = 1, ~ 1/r far away).</summary>
    public static double PhiNormalised(double r) => Phi(r) / Phi(1.0);

    /// <summary>The local drift d(r) (mean radial displacement per step) for each closure.</summary>
    public static double Drift(FluxClosure closure, double r) => closure switch
    {
        FluxClosure.Diffusion => 0.0,
        FluxClosure.ConstantSpeed => MaxDrift,
        FluxClosure.ConstantDensity => Math.Min(MaxDrift, 12.0 / (r * r)),
        FluxClosure.Energy => Math.Min(MaxDrift, MaxDrift * Math.Sqrt(PhiNormalised(r))),
        _ => 0.0,
    };

    public static string NameOf(FluxClosure closure) => closure switch
    {
        FluxClosure.Diffusion => "diffusion (unbiased hopping, conservation only)",
        FluxClosure.ConstantSpeed => "constant speed (constant bias)",
        FluxClosure.ConstantDensity => "constant density (v ~ 1/r^2)",
        FluxClosure.Energy => "energy conservation (v^2 = 2 Phi, discrete flux potential)",
        _ => closure.ToString(),
    };

    // ---------------------------------------------------------------------------------------------------
    // The 3D Monte Carlo walk.
    // ---------------------------------------------------------------------------------------------------

    private struct Rng
    {
        private ulong _s;
        public Rng(ulong seed) { _s = seed == 0 ? 88172645463325252UL : seed; }
        public ulong Next() { _s ^= _s << 13; _s ^= _s >> 7; _s ^= _s << 17; return _s; }
        public double NextDouble() => (Next() >> 11) * (1.0 / 9007199254740992.0);
    }

    public static WalkProfile RunWalk(FluxClosure closure, int rMax, int burnIn, int measureSteps, ulong seed = 1234567)
    {
        int capacity = 1024;
        var xs = new int[capacity];
        var ys = new int[capacity];
        var zs = new int[capacity];
        int n = 0;
        var rng = new Rng(seed);
        var countSum = new double[rMax + 2];
        var up = new double[rMax + 2];   // up[B]: outward crossings of the boundary at radius B
        var dn = new double[rMax + 2];
        int injected = 0, absorbed = 0;

        int totalSteps = burnIn + measureSteps;
        for (int t = 0; t < totalSteps; t++)
        {
            // ---- source: one 1-quantum at a random neighbour of the origin ----
            if (n == capacity)
            {
                capacity *= 2;
                Array.Resize(ref xs, capacity);
                Array.Resize(ref ys, capacity);
                Array.Resize(ref zs, capacity);
            }
            switch ((int)(rng.Next() % 6))
            {
                case 0: xs[n] = 1; ys[n] = 0; zs[n] = 0; break;
                case 1: xs[n] = -1; ys[n] = 0; zs[n] = 0; break;
                case 2: xs[n] = 0; ys[n] = 1; zs[n] = 0; break;
                case 3: xs[n] = 0; ys[n] = -1; zs[n] = 0; break;
                case 4: xs[n] = 0; ys[n] = 0; zs[n] = 1; break;
                default: xs[n] = 0; ys[n] = 0; zs[n] = -1; break;
            }
            n++;
            injected++;

            bool measure = t >= burnIn;

            // ---- one biased hop for every quantum ----
            for (int i = 0; i < n; i++)
            {
                int x = xs[i], y = ys[i], z = zs[i];
                double r2 = (double)x * x + (double)y * y + (double)z * z;
                double r = Math.Sqrt(r2);
                double d = r > 1e-9 ? Drift(closure, r) : 0.0;
                double invr = r > 1e-9 ? 1.0 / r : 0.0;
                double px = 0.5 * d * x * invr;
                double py = 0.5 * d * y * invr;
                double pz = 0.5 * d * z * invr;
                double u = rng.NextDouble();
                int nx = x, ny = y, nz = z;
                if (u < 1.0 / 6.0 + px) nx = x + 1;
                else if (u < 1.0 / 3.0) nx = x - 1;
                else if (u < 0.5 + py) ny = y + 1;
                else if (u < 2.0 / 3.0) ny = y - 1;
                else if (u < 5.0 / 6.0 + pz) nz = z + 1;
                else nz = z - 1;

                double nr2 = (double)nx * nx + (double)ny * ny + (double)nz * nz;
                double nr = Math.Sqrt(nr2);
                if (nr >= rMax)
                {
                    absorbed++;
                    n--;
                    xs[i] = xs[n]; ys[i] = ys[n]; zs[i] = zs[n];
                    i--;
                    continue;
                }
                if (measure)
                {
                    int oldShell = (int)r;       // shell [R, R+1)
                    int newShell = (int)nr;
                    if (newShell == oldShell + 1) up[newShell] += 1.0;
                    else if (newShell == oldShell - 1) dn[oldShell] += 1.0;
                    if (newShell >= 1 && newShell <= rMax) countSum[newShell] += 1.0;
                }
                xs[i] = nx; ys[i] = ny; zs[i] = nz;
            }
        }

        // ---- post-processing: density, flux, v_eff on the shell boundaries ----
        var profile = new WalkProfile { Rule = NameOf(closure), RMax = rMax, Injected = injected, Absorbed = absorbed };
        var rhos = new double[rMax + 2];
        for (int s = 1; s <= rMax; s++)
        {
            double vShell = (4.0 / 3.0) * Math.PI * (Math.Pow(s + 1, 3) - Math.Pow(s, 3));
            rhos[s] = countSum[s] / measureSteps / vShell;
        }
        int nB = rMax - 2;
        var rr = new double[nB];
        var dens = new double[nB];
        var flux = new double[nB];
        var veff = new double[nB];
        double maxResidual = 0.0;
        for (int b = 0; b < nB; b++)
        {
            int B = b + 2;                        // boundary radius (integer, between shells B-1 and B)
            double netFlux = (up[B] - dn[B]) / measureSteps;
            double area = 4.0 * Math.PI * B * B;
            double j = netFlux / area;
            double rhoAtB = 0.5 * (rhos[B - 1] + rhos[B]);
            double v = rhoAtB > 0 ? j / rhoAtB : 0.0;
            rr[b] = B; dens[b] = rhoAtB; flux[b] = j; veff[b] = v;
            maxResidual = Math.Max(maxResidual, Math.Abs(netFlux - 1.0));   // Q = 1 quantum per step
        }
        profile.R = rr; profile.Density = dens; profile.FluxDensity = flux; profile.VEff = veff;
        profile.MaxFluxResidual = maxResidual;
        return profile;
    }

    // ---------------------------------------------------------------------------------------------------
    // The deterministic radial transport (continuum limit of the same walk on integer shells).
    //   A(R+1/2) [ u (rho_R + rho_{R+1})/2 - D (rho_{R+1} - rho_R) ] = Q = 1
    // ---------------------------------------------------------------------------------------------------

    public static WalkProfile SolveRadial(FluxClosure closure, int rMax)
    {
        var rho = new double[rMax + 2];
        rho[rMax] = 0.0;
        for (int R = rMax - 1; R >= 1; R--)
        {
            double rmid = R + 0.5;
            double area = 4.0 * Math.PI * rmid * rmid;
            double u = Drift(closure, rmid);
            rho[R] = (1.0 / area - rho[R + 1] * (u / 2.0 - Diffusivity)) / (u / 2.0 + Diffusivity);
        }
        int nB = rMax - 3;
        var prof = new WalkProfile { Rule = NameOf(closure), RMax = rMax };
        var rr = new double[nB]; var dens = new double[nB]; var flux = new double[nB]; var veff = new double[nB];
        for (int b = 0; b < nB; b++)
        {
            int B = b + 2;
            double rmid = B;
            double area = 4.0 * Math.PI * rmid * rmid;
            double j = 1.0 / area;
            double rhoFace = 0.5 * (rho[B - 1] + rho[B]);
            double v = rhoFace > 0 ? j / rhoFace : 0.0;
            rr[b] = rmid; dens[b] = rhoFace; flux[b] = j; veff[b] = v;
        }
        prof.R = rr; prof.Density = dens; prof.FluxDensity = flux; prof.VEff = veff;
        return prof;
    }

    // ---------------------------------------------------------------------------------------------------
    // Fits.
    // ---------------------------------------------------------------------------------------------------

    /// <summary>Fitted exponent m in v_eff^2 ~ r^{-m} over a radius window, and the log-log slope of rho.</summary>
    public static (double MExponent, double DensitySlope, double VEfSlope) Fit(WalkProfile p, double lo, double hi)
    {
        var rs = new List<double>(); var v2 = new List<double>(); var rho = new List<double>();
        for (int i = 0; i < p.R.Length; i++)
        {
            if (p.R[i] < lo || p.R[i] > hi || p.VEff[i] <= 0 || p.Density[i] <= 0) continue;
            rs.Add(p.R[i]); v2.Add(p.VEff[i] * p.VEff[i]); rho.Add(p.Density[i]);
        }
        double sV2 = FlowModel.LogLogSlope(rs, v2);
        double sRho = FlowModel.LogLogSlope(rs, rho);
        return (-sV2, sRho, 0.5 * sV2);
    }

    public static string Output(WalkProfile p, double lo, double hi)
    {
        var (m, sRho, sV) = Fit(p, lo, hi);
        var sb = new StringBuilder();
        sb.AppendLine($"   rule: {p.Rule}   Rmax = {p.RMax}");
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        string S(double v, string fmt) => v.ToString(fmt, inv);
        sb.AppendLine($"   conservation: max |Phi_net(R) - Q| over the shells = {S(p.MaxFluxResidual, "E3")}");
        sb.AppendLine($"   window r in [{S(lo, "F1")}, {S(hi, "F1")}]:  slope log v_eff = {S(sV, "F5")}  ->  m = {S(m, "F4")}   (slope log rho = {S(sRho, "F4")})");
        sb.AppendLine("   R      rho(R)       J(R)          v_eff(R)");
        foreach (var r in p.R)
        {
            if (r < 2 || r > Math.Min(p.RMax - 2, 14)) continue;
            int i = Array.IndexOf(p.R, r);
            sb.AppendLine($"   {S(r, "F0"),3}   {S(p.Density[i], "E3"),-11} {S(p.FluxDensity[i], "E3"),-13} {S(p.VEff[i], "E4"),-11}");
        }
        return sb.ToString();
    }
}
