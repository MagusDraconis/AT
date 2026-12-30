using Gflux.Core.Discrete;
using Gflux.Core.Integrators;

namespace Gflux.Core.Experiments;

/// <summary>Perihelion precession per orbit for one model and one (a, e) pair.</summary>
public sealed record G07PrecessionRow(double A, double Ecc, string Model, double P, double SpecificL, double Energy,
    double PrecessionPerOrbit, double WeakEinstein, double RatioToWeak, double RelativeToExactGr,
    double EnergyDrift, int Perilhelia);

/// <summary>Two-body orbit diagnostics: instantaneous superposition vs naive retarded force.</summary>
public sealed record G07TwoBodyRow(string Case, string Mode, double M1, double M2, double Separation,
    double PeriodMeasured, double PeriodKepler, double ComDrift, double Energy0, double EnergyChange,
    double AngularMomentumChange, double SemiMajorStart, double SemiMajorEnd, double SemiMajorRelDriftPerOrbit,
    double TangentialOverRadial, int Orbits, int Steps);

public sealed class G07Result
{
    public G07PrecessionRow[] Precession = Array.Empty<G07PrecessionRow>();
    public G07TwoBodyRow[] TwoBody = Array.Empty<G07TwoBodyRow>();
    public double WeakFieldCheck;      // flow precession ratio to 3 pi r_s/[a(1-e^2)] at the largest a
}

/// <summary>
/// G07_TwoBodyDynamics.
///
/// Task 1 — perihelion precession of a massive test particle (m &lt;&lt; M, r_s = 2GM/c^2 = 1, GM = 0.5) in an
/// eccentric bound orbit (turning points r_p = a(1-e), r_a = a(1+e)) for three equations of motion:
///   newtonian        — r'' = -GM/r^2 + L^2/r^3 (closed ellipse, zero precession);
///   acoustic_flow    — timelike geodesic of the G04 flow metric, f(r) = 1 - v^2(r) with v^2 = W(r) from the
///                      G03 dynamical integration (never Schwarzschild.cs): (dr/dtau)^2 = E^2 - f(1 + L^2/r^2),
///                      dphi/dtau = L/r^2, dp_r/dtau = -(1/2) d/dr[f(1 + L^2/r^2)];
///   schwarzschild    — the exact same system with the closed-form f(r) = 1 - r_s/r (analytic benchmark).
/// E and L are fixed by the turning points: L^2 = [f(r_a)-f(r_p)]/[f(r_p)/r_p^2 - f(r_a)/r_a^2],
/// E^2 = f(r_p)(1 + L^2/r_p^2). Precession = (phi_peri,last - phi_peri,first)/N_orbits - 2 pi, perihelion
/// passages located by linear interpolation of the p_r = dr/dtau zero crossings.
///
/// Task 2 — two comparable masses orbiting their centre of mass under the linear superposition potential of
/// G02 (Newtonian pair force  a_i = sum_j m_j (r_j - r_i)/|r_j - r_i|^3, G = 1):
///   instantaneous — force toward the current position (Kepler III, COM, E, L conservation over 10 orbits);
///   retarded      — force toward the retarded position r_j(t - |r_i - r_j(t_ret)| / c), c = 1, solved by
///                   fixed-point iteration on the stored trajectory (no aberration cancellation).
/// The retarded force is not conservative: the tangential component feeds energy and angular momentum into the
/// orbit (outspiral).
/// </summary>
public static class G07_TwoBodyDynamics
{
    public const double Gm = 0.5;            // GM/c^2, r_s = 2GM/c^2 = 1
    public const double OrbitTol = 1e-10;
    public const int OrbitsPerCase = 10;
    public const double Separation = 20.0;

    // ------------------------------------------------------------------------------------------------
    // Task 1: perihelion precession
    // ------------------------------------------------------------------------------------------------

    private enum MetricKind { Newtonian, AcousticFlow, Schwarzschild }

    private readonly record struct OrbitOutcome(double DeltaPhi, double L, double E, double EnergyDrift, int Perilhelia);

    /// <summary>v^2(r) and dv^2/dr of the G03 dynamical flow (graph Laplacian Poisson + dW/dr = 2 dPhi/dr).</summary>
    public static double[] FlowTable()
    {
        var graph = FibonacciShellGraph.Build(1400, 0.01, 1.0);
        var sol = DiscretePoisson.SolveFibonacciShells(graph, G01_DiscreteLaplacianClosure.SourceCharge);
        return G03_KineticEnergyClosure.IntegrateFlow(sol, graph, 0.0);
    }

    private static (double F, double DF) MetricF(MetricKind kind, double[] w, double r) => kind switch
    {
        MetricKind.Schwarzschild => (1.0 - 1.0 / r, 1.0 / (r * r)),
        MetricKind.AcousticFlow => FlowF(w, r),
        _ => (0.0, 0.0),
    };

    private static (double F, double DF) FlowF(double[] w, double r)
    {
        var (v2, dv2) = LogGridCubic.Evaluate(w, 1.0, 0.01, r);
        return (1.0 - v2, -dv2);
    }

    private static OrbitOutcome OrbitPrecession(MetricKind kind, double[] w, double a, double e, int orbits)
    {
        double rp = a * (1.0 - e), ra = a * (1.0 + e);
        bool relativistic = kind != MetricKind.Newtonian;

        double l2, energy;
        if (relativistic)
        {
            var (fRp, _) = MetricF(kind, w, rp);
            var (fRa, _) = MetricF(kind, w, ra);
            l2 = (fRa - fRp) / (fRp / (rp * rp) - fRa / (ra * ra));
            energy = Math.Sqrt(fRp * (1.0 + l2 / (rp * rp)));
        }
        else
        {
            l2 = Gm * a * (1.0 - e * e);
            energy = -Gm / (2.0 * a);
        }
        double L = Math.Sqrt(l2);

        double Veff(double r)
        {
            if (kind == MetricKind.Newtonian) return l2 / (2.0 * r * r) - Gm / r;
            var (f, _) = MetricF(kind, w, r);
            return f * (1.0 + l2 / (r * r));
        }
        double DVeff(double r)
        {
            if (kind == MetricKind.Newtonian) return -l2 / (r * r * r) + Gm / (r * r);
            var (f, df) = MetricF(kind, w, r);
            return df * (1.0 + l2 / (r * r)) - 2.0 * f * l2 / (r * r * r);
        }
        double EnergyValue(double[] yy)
            => kind == MetricKind.Newtonian
                ? 0.5 * yy[1] * yy[1] + Veff(yy[0])
                : Math.Sqrt(Math.Max(yy[1] * yy[1] + Veff(yy[0]), 0.0));

        void Field(double[] yy, double[] dy)
        {
            double r = yy[0];
            dy[0] = yy[1];
            dy[1] = kind == MetricKind.Newtonian ? -DVeff(r) : -0.5 * DVeff(r);
            dy[2] = L / (r * r);
        }

        var y = new double[] { rp, 0.0, 0.0 };
        double e0 = EnergyValue(y);
        double drift = 0.0;
        var peris = new List<double> { 0.0 };
        double h = Math.Min(0.05 * a, 2.0);
        int steps = 0;
        const int maxSteps = 5_000_000;

        while (peris.Count <= orbits && steps < maxSteps)
        {
            double prevPr = y[1], prevPhi = y[2];
            if (!Rk4Vector.AdaptiveStep(Field, y, h, OrbitTol, out double hNext, 20.0 * a)) { h = hNext; continue; }
            h = hNext;
            steps++;
            double eNow = EnergyValue(y);
            drift = Math.Max(drift, Math.Abs(eNow - e0) / Math.Max(Math.Abs(e0), 1e-12));
            if (prevPr < 0.0 && y[1] >= 0.0)
            {
                double frac = -prevPr / (y[1] - prevPr);
                peris.Add(prevPhi + frac * (y[2] - prevPhi));
            }
        }

        double deltaPhi = (peris[peris.Count - 1] - peris[0]) / (peris.Count - 1) - 2.0 * Math.PI;
        return new OrbitOutcome(deltaPhi, L, energy, drift, peris.Count);
    }

    // ------------------------------------------------------------------------------------------------
    // Task 2: two-body orbits, instantaneous vs naive retarded force
    // ------------------------------------------------------------------------------------------------

    private static G07TwoBodyRow TwoBody(string name, double m1, double m2, double d, int orbits, bool retarded)
    {
        double mTot = m1 + m2;
        double omega = Math.Sqrt(mTot / (d * d * d));
        double periodKepler = 2.0 * Math.PI / omega;
        const int stepsPerOrbit = 1000;
        double dt = periodKepler / stepsPerOrbit;
        int totalSteps = orbits * stepsPerOrbit;

        var y = new double[8];
        y[0] = m2 / mTot * d; y[1] = 0.0; y[2] = 0.0; y[3] = omega * m2 / mTot * d;
        y[4] = -m1 / mTot * d; y[5] = 0.0; y[6] = 0.0; y[7] = -omega * m1 / mTot * d;

        var histT = new List<double> { 0.0 };
        var histX1 = new List<(double X, double Y)> { (y[0], y[1]) };
        var histX2 = new List<(double X, double Y)> { (y[4], y[5]) };

        double Energy(double[] s)
        {
            double dx = s[4] - s[0], dy = s[5] - s[1];
            double dist = Math.Sqrt(dx * dx + dy * dy);
            double v1 = s[2] * s[2] + s[3] * s[3], v2 = s[6] * s[6] + s[7] * s[7];
            return 0.5 * m1 * v1 + 0.5 * m2 * v2 - m1 * m2 / dist;
        }
        double AngMom(double[] s)
            => m1 * (s[0] * s[3] - s[1] * s[2]) + m2 * (s[4] * s[7] - s[5] * s[6]);
        double SemiMajor(double[] s)
        {
            double dx = s[4] - s[0], dy = s[5] - s[1];
            double dist = Math.Sqrt(dx * dx + dy * dy);
            double vx = s[6] - s[2], vy = s[7] - s[3];
            return 1.0 / (2.0 / dist - (vx * vx + vy * vy) / mTot);
        }

        double e0 = Energy(y), l0 = AngMom(y), a0 = SemiMajor(y);
        double comX0 = m1 * y[0] + m2 * y[4], comY0 = m1 * y[1] + m2 * y[5];

        void DerivInst(double[] s, double[] dy)
        {
            double dx = s[4] - s[0], dyy = s[5] - s[1];
            double d2 = dx * dx + dyy * dyy;
            double invD3 = 1.0 / (d2 * Math.Sqrt(d2));
            dy[0] = s[2]; dy[1] = s[3]; dy[2] = m2 * dx * invD3; dy[3] = m2 * dyy * invD3;
            dy[4] = s[6]; dy[5] = s[7]; dy[6] = -m1 * dx * invD3; dy[7] = -m1 * dyy * invD3;
        }
        void DerivRet(double tt, double[] s, double[] dy)
        {
            var p2 = RetardedPosition(histT, histX2, s[0], s[1], tt, s[4], s[5]);
            var p1 = RetardedPosition(histT, histX1, s[4], s[5], tt, s[0], s[1]);
            double n1x = p2.X - s[0], n1y = p2.Y - s[1];
            double n2x = p1.X - s[4], n2y = p1.Y - s[5];
            double d1 = Math.Sqrt(n1x * n1x + n1y * n1y), d2 = Math.Sqrt(n2x * n2x + n2y * n2y);
            double inv1 = 1.0 / (d1 * d1 * d1), inv2 = 1.0 / (d2 * d2 * d2);
            dy[0] = s[2]; dy[1] = s[3]; dy[2] = m2 * n1x * inv1; dy[3] = m2 * n1y * inv1;
            dy[4] = s[6]; dy[5] = s[7]; dy[6] = m1 * n2x * inv2; dy[7] = m1 * n2y * inv2;
        }

        var k1 = new double[8]; var k2 = new double[8]; var k3 = new double[8]; var k4 = new double[8];
        var yt = new double[8];
        double t = 0.0;
        double phiUnwrapped = 0.0, phiPrev = Math.Atan2(y[5] - y[1], y[4] - y[0]);
        double periodMeasured = double.NaN;
        double tangSum = 0.0;
        int tangCount = 0;

        for (int n = 0; n < totalSteps; n++)
        {
            if (!retarded)
            {
                DerivInst(y, k1);
                for (int i = 0; i < 8; i++) yt[i] = y[i] + 0.5 * dt * k1[i];
                DerivInst(yt, k2);
                for (int i = 0; i < 8; i++) yt[i] = y[i] + 0.5 * dt * k2[i];
                DerivInst(yt, k3);
                for (int i = 0; i < 8; i++) yt[i] = y[i] + dt * k3[i];
                DerivInst(yt, k4);
            }
            else
            {
                DerivRet(t, y, k1);
                for (int i = 0; i < 8; i++) yt[i] = y[i] + 0.5 * dt * k1[i];
                DerivRet(t + 0.5 * dt, yt, k2);
                for (int i = 0; i < 8; i++) yt[i] = y[i] + 0.5 * dt * k2[i];
                DerivRet(t + 0.5 * dt, yt, k3);
                for (int i = 0; i < 8; i++) yt[i] = y[i] + dt * k3[i];
                DerivRet(t + dt, yt, k4);
            }
            for (int i = 0; i < 8; i++) y[i] += dt / 6.0 * (k1[i] + 2.0 * k2[i] + 2.0 * k3[i] + k4[i]);
            t += dt;

            histT.Add(t);
            histX1.Add((y[0], y[1]));
            histX2.Add((y[4], y[5]));

            double ang = Math.Atan2(y[5] - y[1], y[4] - y[0]);
            double dAng = ang - phiPrev;
            while (dAng <= -Math.PI) dAng += 2.0 * Math.PI;
            while (dAng > Math.PI) dAng -= 2.0 * Math.PI;
            double phiPrevU = phiUnwrapped;
            phiUnwrapped += dAng;
            phiPrev = ang;
            if (double.IsNaN(periodMeasured) && phiUnwrapped >= 2.0 * Math.PI && phiUnwrapped > phiPrevU)
            {
                double frac = (2.0 * Math.PI - phiPrevU) / (phiUnwrapped - phiPrevU);
                periodMeasured = t - dt + frac * dt;
            }

            if (retarded && t >= 0.1 * periodKepler && t <= 1.1 * periodKepler)
            {
                var p2 = RetardedPosition(histT, histX2, y[0], y[1], t, y[4], y[5]);
                double fx = m2 * (p2.X - y[0]), fy = m2 * (p2.Y - y[1]);
                double rx = y[4] - y[0], ry = y[5] - y[1];
                double rn = Math.Sqrt(rx * rx + ry * ry);
                rx /= rn; ry /= rn;
                double fRad = fx * rx + fy * ry;
                // tangent oriented along body 1's motion (counter-clockwise orbit): t-hat = (ry, -rx)
                double fTan = fx * ry - fy * rx;
                if (Math.Abs(fRad) > 1e-300) { tangSum += fTan / fRad; tangCount++; }
            }
        }

        double dE = Energy(y) - e0;
        double dL = AngMom(y) - l0;
        double aEnd = SemiMajor(y);
        double comDrift = Math.Sqrt(
            Math.Pow(m1 * y[0] + m2 * y[4] - comX0, 2) + Math.Pow(m1 * y[1] + m2 * y[5] - comY0, 2));

        return new G07TwoBodyRow(name, retarded ? "retarded" : "instantaneous", m1, m2, d,
            periodMeasured, periodKepler, comDrift, e0, dE, dL, a0, aEnd,
            (aEnd - a0) / a0 / orbits, tangCount > 0 ? tangSum / tangCount : 0.0, orbits, totalSteps);
    }

    private static (double X, double Y) RetardedPosition(List<double> ht, List<(double X, double Y)> hp,
        double xi, double yi, double t, double otherX, double otherY)
    {
        double tret = t - Math.Sqrt((xi - otherX) * (xi - otherX) + (yi - otherY) * (yi - otherY));
        for (int it = 0; it < 4; it++)
        {
            var (px, py) = InterpolateHistory(ht, hp, tret);
            double dist = Math.Sqrt((xi - px) * (xi - px) + (yi - py) * (yi - py));
            tret = t - dist;
        }
        return InterpolateHistory(ht, hp, tret);
    }

    private static (double X, double Y) InterpolateHistory(List<double> ht, List<(double X, double Y)> hp, double t)
    {
        int n = ht.Count;
        if (n < 2 || t <= ht[0]) return hp[0];
        if (t >= ht[n - 1])
        {
            double w = (t - ht[n - 2]) / (ht[n - 1] - ht[n - 2]);
            return (hp[n - 2].X + w * (hp[n - 1].X - hp[n - 2].X), hp[n - 2].Y + w * (hp[n - 1].Y - hp[n - 2].Y));
        }
        int lo = 0, hi = n - 1;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) / 2;
            if (ht[mid] <= t) lo = mid; else hi = mid;
        }
        double ww = (t - ht[lo]) / (ht[hi] - ht[lo]);
        return (hp[lo].X + ww * (hp[hi].X - hp[lo].X), hp[lo].Y + ww * (hp[hi].Y - hp[lo].Y));
    }

    // ------------------------------------------------------------------------------------------------
    // main run
    // ------------------------------------------------------------------------------------------------

    public static G07Result Run()
    {
        var result = new G07Result();
        var w = FlowTable();

        double[] semiMajors = { 20.0, 50.0, 100.0 };
        double[] eccs = { 0.2, 0.5 };
        var rows = new List<G07PrecessionRow>();
        foreach (double e in eccs)
        {
            foreach (double a in semiMajors)
            {
                double weak = 3.0 * Math.PI / (a * (1.0 - e * e));
                var gr = OrbitPrecession(MetricKind.Schwarzschild, w, a, e, OrbitsPerCase);
                var flow = OrbitPrecession(MetricKind.AcousticFlow, w, a, e, OrbitsPerCase);
                var newton = OrbitPrecession(MetricKind.Newtonian, w, a, e, OrbitsPerCase);

                rows.Add(new G07PrecessionRow(a, e, "newtonian", a * (1.0 - e * e), newton.L, newton.E,
                    newton.DeltaPhi, weak, newton.DeltaPhi / weak,
                    (newton.DeltaPhi - gr.DeltaPhi) / gr.DeltaPhi, newton.EnergyDrift, newton.Perilhelia));
                rows.Add(new G07PrecessionRow(a, e, "acoustic_flow", a * (1.0 - e * e), flow.L, flow.E,
                    flow.DeltaPhi, weak, flow.DeltaPhi / weak,
                    (flow.DeltaPhi - gr.DeltaPhi) / gr.DeltaPhi, flow.EnergyDrift, flow.Perilhelia));
                rows.Add(new G07PrecessionRow(a, e, "schwarzschild_exact", a * (1.0 - e * e), gr.L, gr.E,
                    gr.DeltaPhi, weak, gr.DeltaPhi / weak, 0.0, gr.EnergyDrift, gr.Perilhelia));

                if (Math.Abs(a - 100.0) < 1e-9 && Math.Abs(e - 0.2) < 1e-9) result.WeakFieldCheck = flow.DeltaPhi / weak;
            }
        }
        result.Precession = rows.ToArray();

        var two = new List<G07TwoBodyRow>();
        foreach (var (name, m1, m2) in new[] { ("equal", 0.25, 0.25), ("asymmetric", 0.45, 0.05) })
        {
            two.Add(TwoBody(name, m1, m2, Separation, OrbitsPerCase, retarded: false));
            two.Add(TwoBody(name, m1, m2, Separation, OrbitsPerCase, retarded: true));
        }
        result.TwoBody = two.ToArray();
        return result;
    }
}
