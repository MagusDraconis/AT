using System.Numerics;
using Gflux.Core.Benchmarks;
using Gflux.Core.Continuum;
using Gflux.Core.Integrators;

namespace Gflux.Core.Experiments;

/// <summary>One weak-field free-fall row: coordinate acceleration of a slow particle at rest, from the proper-time EL equation.</summary>
public sealed record G12FreeFallRow(double R0, double Alpha, double AccelMetric, double AccelNewtonian,
    double RatioToNewtonian, double RelError);

/// <summary>One variational row: acceleration extracted by maximizing the proper-time functional over a fixed-endpoint trial path.</summary>
public sealed record G12VariationalRow(double R0, double Delta, double Alpha, double AccelVariational,
    double AccelEulerLagrange, double RatioToEulerLagrange, double RatioVariationalToNewtonian);

/// <summary>One null-ray deflection row: pure time-deficit (flat space, n = 1/alpha) vs full Schwarzschild.</summary>
public sealed record G12DeflectionRow(double B, double AlphaTimeDeficit, double AlphaSchwarzschild,
    double AlphaSoldner, double RatioTimeToSoldner, double RatioGrToSoldner, double RatioTimeToGr);

/// <summary>One 1PN perihelion-precession row: pure time-deficit metric vs full Schwarzschild (same alpha(r)).</summary>
public sealed record G12PrecessionRow(string Model, double A, double Ecc, double SpecificL, double Energy,
    double PrecessionPerOrbit, double WeakEinstein, double RatioToWeak, double EnergyDrift, int Perilhelia);

/// <summary>One COW time-budget row: exact alpha(r) = sqrt(1 - r_s/r) vs the weak-field linear potential m Phi.</summary>
public sealed record G12CowRow(string Model, double R1, double DeltaH, double Time, double PhaseMeasured,
    double PhaseCow, double Ratio, double AlphaMid, double RatioAlphaCorrected, double OverlapModulus,
    double Gt2OverR);

/// <summary>Ehrenfest summary for one time-budget Hamiltonian.</summary>
public sealed record G12EhrenfestRow(string Model, double MaxPositionResidual, double MaxMomentumResidual,
    double NormDriftMax, double EnergyDriftMax, double ForceIdentityRatio, double AccelRatioToNewtonian);

public sealed class G12Result
{
    public G12FreeFallRow[] FreeFall = Array.Empty<G12FreeFallRow>();
    public G12VariationalRow[] Variational = Array.Empty<G12VariationalRow>();
    public G12DeflectionRow[] Deflection = Array.Empty<G12DeflectionRow>();
    public G12PrecessionRow[] Precession = Array.Empty<G12PrecessionRow>();
    public double DeflectionRatioFar;              // time-deficit / Schwarzschild at the largest b
    public double PrecessionFraction;              // time-deficit / Schwarzschild (a = 50, e = 0.2)
    public double PrecessionFractionAnalytic = 2.0 / 3.0;
    public G12EhrenfestRow[] Ehrenfest = Array.Empty<G12EhrenfestRow>();
    public G12CowRow[] Cow = Array.Empty<G12CowRow>();
    public double CowWeakMaxRelativeError, CowWeakFarFieldError, CowWeakDhLinearity, CowWeakTLinearity;
    public double CowExactMaxRelativeError, CowExactFarFieldError;
    public double CowExactAlphaCorrectedMaxError, CowExactAlphaCorrectedFarFieldError;
}

/// <summary>
/// G12_TimeDeficitGeometry — "concentrated energy takes a fraction away from the local time budget".
///
/// Every node starts with unit proper-time rate alpha_0 = 1; a mass creates a local deficit
/// delta_alpha(r) = 1 - alpha(r) with alpha(r) = sqrt(1 - r_s/r) (G = c = 1, r_s = 1, GM = 1/2).
/// The milestone measures exactly what gravity emerges from this clock rate alone and where spatial
/// stretching is required:
///
/// Task 1a — radial free fall: a slow particle maximizes proper time integral alpha(r) sqrt(1 - v^2) dt.
///   Its Euler-Lagrange equation is dv/dt = -(1 - v^2) alpha'/alpha; at rest a = -alpha'/alpha, which tends
///   to the Newtonian -GM/r^2 as r -> infinity (ratio to Newtonian = 1/alpha). Verified both from the EL
///   equation and by maximizing the discretized proper-time functional over a fixed-endpoint trial path
///   r(t) = r0 + (c/2)(t^2 - delta^2).
///
/// Task 1b — light bending (Fermat): in the pure time-deficit metric ds^2 = -alpha^2 dt^2 + dr^2 + r^2 dOmega^2
///   the optical index is n = 1/alpha and the null orbit equation is
///       u'' + u = r_s / [2 b^2 (1 - r_s u)^2],     u = 1/r,  b = impact parameter.
///   The weak-field limit gives the Soldner deflection r_s/b = 2GM/(b c^2) — exactly 1x Newtonian — while full
///   Schwarzschild (stretched space, dr^2/alpha^2) gives 2 r_s/b = 4GM/(b c^2). The ratio time-deficit/GR
///   tends to 1/2: the second factor of 2 is spatial curvature.
///
/// Task 1c — perihelion precession: timelike geodesics of both metrics with the *same* alpha(r) and the same
///   turning-point (E, L). The orbit equation is integrated with RK4 and pericentre passages are located by
///   dr/dtau zero crossings. Pure time-deficit gives ~2/3 of the full Schwarzschild advance 3 pi r_s/[a(1-e^2)]
///   = 6 pi GM/[a(1-e^2)]: the PPN combination (2 + 2 gamma - beta)/3 with beta = gamma = 0 (alpha^2 = 1 + 2 Phi,
///   no spatial curvature); the remaining ~1/3 is spatial stretching.
///
/// Task 2 — quantum time-budget phase: two Gaussian packets on the uniform QuantumChain1D grid evolve under
///   H = -(hbar^2/2m) d^2/dr^2 + m c^2 (alpha(r) - 1)   (exact time budget)
///   and the weak-field linear version m Phi = -m GM/r (alpha - 1 ~ Phi/c^2). The recombined overlap phase is
///   compared with the COW benchmark dphi = -m g dh T / hbar and Ehrenfest's identity d<p>/dt = -<V'>.
///   The linear weak-field Hamiltonian reproduces G10's COW ratio to 0.2 %; the exact alpha(r) carries the
///   O(GM/(r c^2)) nonlinear clock correction (ratio = 1/alpha(mid) to ~0.2 %), which vanishes far away.
/// </summary>
public static class G12_TimeDeficitGeometry
{
    public const double Rs = 1.0;          // Schwarzschild radius (r_s = 2 GM / c^2 = 1)
    public const double Gm = Rs / 2.0;     // GM / c^2 = 0.5
    public const double C = 1.0;
    public const double Hbar = 1.0;

    /// <summary>Remaining proper-time budget alpha(r) = sqrt(1 - r_s/r).</summary>
    public static double Alpha(double r) => Math.Sqrt(1.0 - Rs / r);

    /// <summary>d alpha / dr = r_s / (2 r^2 alpha(r)).</summary>
    public static double AlphaPrime(double r) => Rs / (2.0 * r * r * Alpha(r));

    /// <summary>Local time deficit 1 - alpha(r) &gt; 0 outside the horizon.</summary>
    public static double TimeDeficit(double r) => 1.0 - Alpha(r);

    /// <summary>Newtonian acceleration -GM/r^2 (negative: inward).</summary>
    public static double NewtonianAccel(double r) => -Gm / (r * r);

    // ------------------------------------------------------------------------------------------------
    // Task 1a — radial free fall and the proper-time variational principle
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Radial Euler-Lagrange acceleration of L = alpha(r) sqrt(1 - v^2):
    ///     dv/dt = -(1 - v^2) alpha'/alpha.
    /// </summary>
    public static double RadialAccel(double r, double v)
        => -(1.0 - v * v) * AlphaPrime(r) / Alpha(r);

    /// <summary>
    /// Derivative of the discretized proper-time action with respect to the trial-path acceleration c:
    ///     r(t) = r0 + (c/2)(t^2 - delta^2),   v(t) = c t,
    /// fixed endpoints r(+-delta) = r0, integrated over [-delta, delta] with composite Simpson.
    /// </summary>
    private static double ProperTimeActionDerivative(double c, double r0, double delta, int n = 2000)
    {
        double h = 2.0 * delta / n;
        double sum = 0.0;
        for (int i = 0; i <= n; i++)
        {
            double t = -delta + i * h;
            double weight = (i == 0 || i == n) ? 1.0 : (i % 2 == 1 ? 4.0 : 2.0);
            double r = r0 + 0.5 * c * (t * t - delta * delta);
            double v = c * t;
            double sq = Math.Sqrt(1.0 - v * v);
            double ap = AlphaPrime(r);
            double a = Alpha(r);
            double dLdc = 0.5 * (t * t - delta * delta) * ap * sq - a * v * t / sq;
            sum += weight * dLdc;
        }
        return sum * h / 3.0;
    }

    /// <summary>
    /// Maximize the proper-time functional over the fixed-endpoint family (root of dS/dc = 0 by bisection;
    /// dS/dc is decreasing in c and the root lies between the Newtonian value and 0).
    /// </summary>
    private static double VariationalAccel(double r0, double delta = 1.0)
    {
        double lo = 2.0 * NewtonianAccel(r0);   // more negative than the root (dS/dc > 0)
        double hi = 0.0;                        // dS/dc < 0
        for (int it = 0; it < 100; it++)
        {
            double mid = 0.5 * (lo + hi);
            if (ProperTimeActionDerivative(mid, r0, delta) > 0.0) lo = mid; else hi = mid;
            if (hi - lo <= 1e-14 * Math.Max(1e-12, Math.Abs(mid))) break;
        }
        return 0.5 * (lo + hi);
    }

    public static (G12FreeFallRow[] FreeFall, G12VariationalRow[] Variational) RunFreeFall()
    {
        var free = new List<G12FreeFallRow>();
        foreach (double r0 in new[] { 20.0, 50.0, 100.0, 200.0, 1000.0, 10000.0 })
        {
            double a = Alpha(r0);
            double accel = RadialAccel(r0, 0.0);
            double accelN = NewtonianAccel(r0);
            free.Add(new G12FreeFallRow(r0, a, accel, accelN, accel / accelN, Math.Abs(accel / accelN - 1.0)));
        }

        var varRows = new List<G12VariationalRow>();
        const double delta = 1.0;
        foreach (double r0 in new[] { 20.0, 50.0, 100.0, 200.0, 1000.0 })
        {
            double c = VariationalAccel(r0, delta);
            double rApex = r0 - 0.5 * c * delta * delta;
            double a = Alpha(rApex);
            double aEl = RadialAccel(rApex, 0.0);
            varRows.Add(new G12VariationalRow(r0, delta, a, c, aEl, c / aEl, c / NewtonianAccel(rApex)));
        }
        return (free.ToArray(), varRows.ToArray());
    }

    // ------------------------------------------------------------------------------------------------
    // Task 1b — null rays in the pure time-deficit metric
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Null ray in the pure time-deficit metric ds^2 = -alpha^2 dt^2 + dr^2 + r^2 dOmega^2.
    /// Fermat n = 1/alpha gives the optical orbit equation (u = 1/r, b = impact parameter)
    ///     u'' + u = r_s / [2 b^2 (1 - r_s u)^2].
    /// Same escape/capture logic and RK4 step as the Schwarzschild tracer (Deflection).
    /// </summary>
    public static (double Alpha, double PhiTotal, double RMin, bool Captured) DeflectTimeDeficit(
        double b, double h = 1e-3, int maxSteps = 20_000_000)
    {
        double bCrit = 1.5 * Math.Sqrt(3.0);
        if (b <= bCrit) return (double.NaN, double.NaN, 1.5, true);

        (double U, double W) Field(double u, double w)
        {
            double denom = 1.0 - Rs * u;
            return (w, -u + 0.5 * Rs / (b * b * denom * denom));
        }

        double uu = 0.0, ww = 1.0 / b, phi = 0.0, uMax = 0.0;
        for (int i = 0; i < maxSteps; i++)
        {
            var (un, wn) = Rk4.Step(Field, uu, ww, h);
            if (un > uMax) uMax = un;
            if (i > 2 && un <= 0.0 && wn < 0.0)
            {
                double frac = uu / (uu - un);
                double phiEnd = phi + frac * h;
                return (phiEnd - Math.PI, phiEnd, 1.0 / uMax, false);
            }
            if (un >= 2.0 / (3.0 * Rs) && wn > 0.0)
                return (double.NaN, phi + h, 1.5, true);
            uu = un; ww = wn; phi += h;
        }
        return (double.NaN, phi, 1.0 / uMax, true);
    }

    public static G12DeflectionRow[] RunDeflection()
    {
        var rows = new List<G12DeflectionRow>();
        foreach (double b in new[] { 10.0, 20.0, 50.0, 100.0, 200.0, 1000.0 })
        {
            var td = DeflectTimeDeficit(b);
            var gr = Deflection.Deflect(b);
            double soldner = OpticalMetric.SoldnerDeflection(b);
            rows.Add(new G12DeflectionRow(b, td.Alpha, gr.Alpha, soldner,
                td.Alpha / soldner, gr.Alpha / soldner, td.Alpha / gr.Alpha));
        }
        return rows.ToArray();
    }

    // ------------------------------------------------------------------------------------------------
    // Task 1c — perihelion precession in the two metrics (same alpha(r), same E and L)
    // ------------------------------------------------------------------------------------------------

    private enum MetricKind { TimeDeficit, Schwarzschild }

    private static double MetricA(double r) => 1.0 - Rs / r;   // alpha^2(r)

    private static (double X, double Y) TurningPointEL(double rp, double ra)
    {
        double ap = MetricA(rp), aa = MetricA(ra);
        double invRp2 = 1.0 / (rp * rp), invRa2 = 1.0 / (ra * ra);
        double det = (1.0 / aa) * invRp2 - (1.0 / ap) * invRa2;
        double X = (invRp2 - invRa2) / det;
        double Y = (1.0 / ap - 1.0 / aa) / det;
        return (X, Y);
    }

    /// <summary>Radial force F(r) such that r'' = F'/2 and F = (dr/dtau)^2 + const (per unit mass).</summary>
    private static double RadialF(MetricKind kind, double r, double X, double Y)
    {
        double a = MetricA(r);
        if (kind == MetricKind.Schwarzschild)
            return X - a * (1.0 + Y / (r * r));
        return X / a - 1.0 - Y / (r * r);
    }

    private static double RadialDF(MetricKind kind, double r, double X, double Y)
    {
        double a = MetricA(r);
        double da = Rs / (r * r);              // d(1 - r_s/r)/dr
        if (kind == MetricKind.Schwarzschild)
            return -da * (1.0 + Y / (r * r)) + 2.0 * a * Y / (r * r * r);
        // d(1/a)/dr = -da / a^2
        return -X * da / (a * a) + 2.0 * Y / (r * r * r);
    }

    private static G12PrecessionRow RunPrecessionCase(MetricKind kind, double a, double e, int orbits = 10)
    {
        double rp = a * (1.0 - e), ra = a * (1.0 + e);
        var (X, Y) = TurningPointEL(rp, ra);
        double L = Math.Sqrt(Y);
        double E = Math.Sqrt(X);

        void Field(double[] y, double[] dy)
        {
            double r = y[0];
            dy[0] = y[1];
            dy[1] = 0.5 * RadialDF(kind, r, X, Y);
            dy[2] = L / (r * r);
        }

        double E2(double r, double pr)
        {
            double aM = MetricA(r);
            if (kind == MetricKind.Schwarzschild)
                return pr * pr + aM * (1.0 + Y / (r * r));
            return aM * (1.0 + Y / (r * r) + pr * pr);
        }

        var y = new double[] { rp, 0.0, 0.0 };
        double drift = 0.0;
        var peris = new List<double> { 0.0 };
        double h = Math.Min(0.05 * a, 2.0);
        int steps = 0;
        const int maxSteps = 5_000_000;

        while (peris.Count <= orbits && steps < maxSteps)
        {
            double prevPr = y[1], prevPhi = y[2];
            if (!Rk4Vector.AdaptiveStep(Field, y, h, 1e-10, out double hNext, 20.0 * a)) { h = hNext; continue; }
            h = hNext;
            steps++;
            double eNow = E2(y[0], y[1]);
            drift = Math.Max(drift, Math.Abs(eNow - X) / Math.Max(X, 1e-12));
            if (prevPr < 0.0 && y[1] >= 0.0)
            {
                double frac = -prevPr / (y[1] - prevPr);
                peris.Add(prevPhi + frac * (y[2] - prevPhi));
            }
        }

        double deltaPhi = (peris[peris.Count - 1] - peris[0]) / (peris.Count - 1) - 2.0 * Math.PI;
        double weak = 3.0 * Math.PI * Rs / (a * (1.0 - e * e));   // = 6 pi GM/[a(1-e^2)]
        string model = kind == MetricKind.Schwarzschild ? "schwarzschild_full" : "time_deficit_flat";
        return new G12PrecessionRow(model, a, e, L, E, deltaPhi, weak, deltaPhi / weak, drift, peris.Count);
    }

    public static G12PrecessionRow[] RunPrecession()
    {
        var rows = new List<G12PrecessionRow>();
        foreach (double a in new[] { 20.0, 50.0, 100.0 })
        {
            rows.Add(RunPrecessionCase(MetricKind.TimeDeficit, a, 0.2));
            rows.Add(RunPrecessionCase(MetricKind.Schwarzschild, a, 0.2));
        }
        return rows.ToArray();
    }

    // ------------------------------------------------------------------------------------------------
    // Task 2 — time-budget quantum phase on QuantumChain1D (COW) and Ehrenfest
    // ------------------------------------------------------------------------------------------------

    private static G12CowRow RunCowPair(string model, double r1, double rMin, double rMax, double deltaH, double T)
    {
        const double mass = 500.0, sigma = 0.25, a = 0.005, dt = 0.005;
        int n = (int)Math.Round((rMax - rMin) / a) - 1;
        double aRef = Alpha(r1);
        Func<double, double> pot = model == "time_budget_exact"
            ? r => mass * (Alpha(r) - aRef)
            : r => -mass * Gm * (1.0 / r - 1.0 / r1);      // m(Phi - Phi(r1)), Phi = -GM/r

        var c1 = new QuantumChain1D(rMin, rMax, n, mass, Hbar, pot);
        var c2 = new QuantumChain1D(rMin, rMax, n, mass, Hbar, pot);
        c1.SetGaussian(r1, sigma);
        c2.SetGaussian(r1 + deltaH, sigma);
        int steps = (int)Math.Round(T / dt);
        for (int s = 0; s < steps; s++) { c1.Step(dt); c2.Step(dt); }

        int sh = (int)Math.Round(deltaH / a);
        Complex ov = Complex.Zero;
        for (int k = 0; k + sh < n; k++) ov += Complex.Conjugate(c1.Psi[k]) * c2.Psi[k + sh];
        double phi = Math.Atan2(ov.Imaginary, ov.Real);
        double rBar = r1 + deltaH / 2.0;
        double g = Gm / (rBar * rBar);
        double cow = -mass * g * deltaH * T / Hbar;
        double alphaMid = Alpha(rBar);
        return new G12CowRow(model, r1, deltaH, T, phi, cow, phi / cow, alphaMid,
            (phi / cow) * alphaMid, ov.Magnitude, g * T * T / r1);
    }

    public static G12CowRow[] RunCow()
    {
        var rows = new List<G12CowRow>();
        foreach (string model in new[] { "time_budget_exact", "time_budget_weak" })
        {
            foreach (double dh in new[] { 0.05, 0.1, 0.2, 0.4 })
                rows.Add(RunCowPair(model, 20.0, 14.0, 26.0, dh, 8.0));
            foreach (double T in new[] { 4.0, 16.0 })
                rows.Add(RunCowPair(model, 20.0, 14.0, 26.0, 0.2, T));
            rows.Add(RunCowPair(model, 60.0, 54.0, 66.0, 0.2, 8.0));
            rows.Add(RunCowPair(model, 60.0, 54.0, 66.0, 0.2, 16.0));
            rows.Add(RunCowPair(model, 60.0, 54.0, 66.0, 0.4, 8.0));
        }
        return rows.ToArray();
    }

    private static G12EhrenfestRow RunEhrenfest(string model)
    {
        const double mass = 500.0, rMin = 10.0, rMax = 30.0, a = 0.005, r0 = 20.0, sigma = 0.25;
        const double dt = 0.01, T = 20.0;
        int n = (int)Math.Round((rMax - rMin) / a) - 1;
        double aRef = Alpha(r0);
        Func<double, double> pot = model == "time_budget_exact"
            ? r => mass * (Alpha(r) - aRef)
            : r => -mass * Gm * (1.0 / r - 1.0 / r0);

        Func<double, double> dvdr = model == "time_budget_exact"
            ? r => mass * AlphaPrime(r)                   // V = m(alpha - 1) -> dV/dr = m alpha'
            : r => mass * Gm / (r * r);                     // d/dr [-m GM/r] = +m GM/r^2

        Func<double, double> accel = r => -dvdr(r) / mass;

        var chain = new QuantumChain1D(rMin, rMax, n, mass, Hbar, pot);
        chain.SetGaussian(r0, sigma);
        double e0 = chain.MeanEnergy();
        int steps = (int)Math.Round(T / dt);
        double rc = r0, vc = 0.0;
        double posMax = 0.0, momMax = 0.0, normMax = 0.0, eMax = 0.0;
        for (int s = 1; s <= steps; s++)
        {
            chain.Step(dt);
            double k1r = vc, k1v = accel(rc);
            double k2r = vc + 0.5 * dt * k1v, k2v = accel(rc + 0.5 * dt * k1r);
            double k3r = vc + 0.5 * dt * k2v, k3v = accel(rc + 0.5 * dt * k2r);
            double k4r = vc + dt * k3v, k4v = accel(rc + dt * k3r);
            rc += dt / 6.0 * (k1r + 2.0 * k2r + 2.0 * k3r + k4r);
            vc += dt / 6.0 * (k1v + 2.0 * k2v + 2.0 * k3v + k4v);
            posMax = Math.Max(posMax, Math.Abs(chain.MeanR() - rc));
            momMax = Math.Max(momMax, Math.Abs(chain.MeanP() - mass * vc));
            normMax = Math.Max(normMax, Math.Abs(chain.Norm() - 1.0));
            eMax = Math.Max(eMax, Math.Abs(chain.MeanEnergy() - e0));
        }

        double pBefore = chain.MeanP();
        chain.Step(dt);
        double pDot = (chain.MeanP() - pBefore) / dt;
        double force = 0.0;
        for (int k = 0; k < n; k++)
        {
            double vm = k > 0 ? chain.V[k - 1] : chain.V[k];
            double vp = k < n - 1 ? chain.V[k + 1] : chain.V[k];
            double psi2 = chain.Psi[k].Real * chain.Psi[k].Real + chain.Psi[k].Imaginary * chain.Psi[k].Imaginary;
            force += -(vp - vm) / (2.0 * a) * psi2;
        }
        double identityRatio = pDot / force;
        double accelRatio = accel(r0) / NewtonianAccel(r0);
        return new G12EhrenfestRow(model, posMax, momMax, normMax, eMax, identityRatio, accelRatio);
    }

    public static G12EhrenfestRow[] RunEhrenfestAll()
        => new[] { RunEhrenfest("time_budget_exact"), RunEhrenfest("time_budget_weak") };

    // ------------------------------------------------------------------------------------------------
    // Entry point
    // ------------------------------------------------------------------------------------------------

    public static G12Result Run()
    {
        var result = new G12Result();

        var (free, vari) = RunFreeFall();
        result.FreeFall = free;
        result.Variational = vari;

        result.Deflection = RunDeflection();
        result.DeflectionRatioFar = result.Deflection[^1].RatioTimeToGr;

        result.Precession = RunPrecession();
        var td50 = result.Precession.First(x => x.Model == "time_deficit_flat" && Math.Abs(x.A - 50.0) < 1e-9);
        var gr50 = result.Precession.First(x => x.Model == "schwarzschild_full" && Math.Abs(x.A - 50.0) < 1e-9);
        result.PrecessionFraction = td50.PrecessionPerOrbit / gr50.PrecessionPerOrbit;

        result.Ehrenfest = RunEhrenfestAll();

        result.Cow = RunCow();
        G12CowRow CowRow(string model, double r1, double dh, double T) =>
            result.Cow.First(x => x.Model == model && Math.Abs(x.R1 - r1) < 1e-9
                && Math.Abs(x.DeltaH - dh) < 1e-9 && Math.Abs(x.Time - T) < 1e-9);

        // weak-field linear Hamiltonian (should reproduce G10 to ~0.2 %)
        double weakMax = 0.0, exactMax = 0.0;
        foreach (var x in result.Cow.Where(x => Math.Abs(x.R1 - 20.0) < 1e-9 && Math.Abs(x.Time - 8.0) < 1e-9))
        {
            if (x.Model == "time_budget_weak") weakMax = Math.Max(weakMax, Math.Abs(x.Ratio - 1.0));
            else exactMax = Math.Max(exactMax, Math.Abs(x.Ratio - 1.0));
        }
        result.CowWeakMaxRelativeError = weakMax;
        result.CowExactMaxRelativeError = exactMax;
        result.CowWeakFarFieldError = Math.Abs(CowRow("time_budget_weak", 60.0, 0.2, 8.0).Ratio - 1.0);
        result.CowExactFarFieldError = Math.Abs(CowRow("time_budget_exact", 60.0, 0.2, 8.0).Ratio - 1.0);
        result.CowWeakDhLinearity = CowRow("time_budget_weak", 20.0, 0.4, 8.0).Ratio
            / CowRow("time_budget_weak", 20.0, 0.2, 8.0).Ratio - 1.0;
        result.CowWeakTLinearity = CowRow("time_budget_weak", 20.0, 0.2, 8.0).PhaseMeasured
            / (2.0 * CowRow("time_budget_weak", 20.0, 0.2, 4.0).PhaseMeasured) - 1.0;

        // exact alpha(r): the ratio equals 1/alpha(mid) to the same ~0.2 % COW residual
        double exactCorrMax = 0.0;
        foreach (var x in result.Cow.Where(x => x.Model == "time_budget_exact"
                     && Math.Abs(x.R1 - 20.0) < 1e-9 && Math.Abs(x.Time - 8.0) < 1e-9))
            exactCorrMax = Math.Max(exactCorrMax, Math.Abs(x.RatioAlphaCorrected - 1.0));
        result.CowExactAlphaCorrectedMaxError = exactCorrMax;
        result.CowExactAlphaCorrectedFarFieldError =
            Math.Abs(CowRow("time_budget_exact", 60.0, 0.2, 8.0).RatioAlphaCorrected - 1.0);
        return result;
    }
}
