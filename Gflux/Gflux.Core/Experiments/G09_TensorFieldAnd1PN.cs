using Gflux.Core.Integrators;

namespace Gflux.Core.Experiments;

/// <summary>1PN two-body orbit diagnostics for one mass case and one initial condition.</summary>
public sealed record G09OrbitRow(string Case, string InitialCondition, double M1, double M2, double Separation,
    double PeriodMeasured, double PeriodKepler, double SemiMajorStart, double SemiMajorAfter1, double SemiMajorEnd,
    double DriftPerOrbit1, double DriftPerOrbitFinal, double ComDrift, double ComDriftMax,
    double Momentum0, double MomentumDrift, double Energy0, double EnergyChange, double EnergyRelative,
    double AngularMomentum0, double AngularMomentumChange, double AngularMomentumRelative,
    double TangentialOverRadial, int Orbits, int Steps);

/// <summary>Two-body 1PN perihelion precession for an eccentric orbit (relative motion, CM frame).</summary>
public sealed record G09PrecessionRow(double A, double Ecc, double M1, double M2,
    double MeasuredA, double MeasuredE, double PrecessionMeasured, double Precession1Pn,
    double RatioTo1Pn, double ExactGr, int Orbits, int Perilhelia);

/// <summary>Term ablation of the 1PN acceleration: which piece of the EIH equation does what.</summary>
public sealed record G09AblationRow(string Variant, double PrecessionPerOrbit, double Precession1Pn,
    double RatioTo1Pn, double MomentumViolation, double EnergyViolation);

/// <summary>Point of the v/c scaling sweep: 1PN EIH vs the G08 retarded-force models.</summary>
public sealed record G09ScalingRow(double Separation, double Epsilon, string Model,
    double TangentialOverRadial, double DriftPerOrbit1, double EnergyRelative);

public sealed class G09Result
{
    public G09OrbitRow[] Orbits = Array.Empty<G09OrbitRow>();
    public G09PrecessionRow[] Precession = Array.Empty<G09PrecessionRow>();
    public G09AblationRow[] Ablation = Array.Empty<G09AblationRow>();
    public G09ScalingRow[] Scaling = Array.Empty<G09ScalingRow>();
}

/// <summary>
/// G09_TensorFieldAnd1PN — the minimal energy-momentum / tensor (1PN) coupling for a self-consistent dynamic
/// two-body theory: the Einstein–Infeld–Hoffmann (EIH) 1PN equations of motion, derived from the 1PN metric
/// (g_00, g_0i, g_ij) — equivalently from the harmonic-coordinate 1PN Lagrangian
///   L = 1/2 m1 v1^2 + 1/2 m2 v2^2 + G m1 m2 / r
///     + (1/c^2)[ 1/8 m1 v1^4 + 1/8 m2 v2^4
///              + (G m1 m2 / (2r)) ( 3(v1^2 + v2^2) - 7 v1.v2 - (n.v1)(n.v2) )
///              - G^2 m1 m2 (m1 + m2) / (2 r^2) ].
/// The acceleration of body i (G = c = 1 in the code, c kept symbolically):
///   a_i = -G m_j/r^2 n_ij
///       + (G m_j/(c^2 r^2)) { n_ij[ -v_i^2 - 2 v_j^2 + 4(v_i.v_j) + (3/2)(n_ij.v_j)^2 + 5 G m_i/r + 4 G m_j/r ]
///                             + (v_i - v_j)(4 n_ij.v_i - 3 n_ij.v_j) }
/// with n_ij = (x_i - x_j)/r. The n_ij*[...] block is the "electric" (g_00, time-time + spatial curvature)
/// 1PN coupling; the (v_i - v_j)(4 n.v_i - 3 n.v_j) block is the gravitomagnetic (current-current, g_0i)
/// coupling; the 4 v_i.v_j and (n.v_j)^2 pieces are its current-current and convective parts.
///
/// The 1PN Noether charges of the Lagrangian are used as conservation diagnostics:
///   E   = sum v_i.p_i - L,   P = sum p_i,   J = sum x_i x p_i,   p_i = dL/dv_i (to O(1/c^2)).
/// </summary>
public static class G09_TensorFieldAnd1PN
{
    public const double G = 1.0;
    public const double C = 1.0;
    public const double SeparationDefault = 20.0;
    public const int OrbitsPerCase = 10;
    public const int StepsPerOrbit = 1000;
    public const double OrbitTol = 1e-10;

    [Flags]
    public enum EihTerms
    {
        Full = 0,
        DropVelocityDifference = 1,   // (v_i - v_j)(4 n.v_i - 3 n.v_j)      -- gravitomagnetic (g_0i) velocity term
        DropV1V2 = 2,                 // 4 (v_i . v_j)                       -- current-current part
        DropNvSq = 4,                 // (3/2)(n.v_j)^2                      -- convective part
        DropPotential = 8,            // 5 G m_i/r + 4 G m_j/r               -- 1PN potential (g_00) part
        Newtonian = 15,               // all 1PN terms off
    }

    // ------------------------------------------------------------------------------------------------
    // EIH acceleration and 1PN Noether charges
    // ------------------------------------------------------------------------------------------------

    /// <summary>EIH acceleration of body i due to body j (n = (x_i - x_j)/r).</summary>
    public static (double Ax, double Ay) EihSingle(double mi, double mj,
        double xi, double yi, double vix, double viy, double xj, double yj, double vjx, double vjy,
        EihTerms terms = EihTerms.Full)
    {
        double dx = xi - xj, dy = yi - yj;
        double r2 = dx * dx + dy * dy, r = Math.Sqrt(r2);
        double nx = dx / r, ny = dy / r;
        double vi2 = vix * vix + viy * viy, vj2 = vjx * vjx + vjy * vjy;
        double vij = vix * vjx + viy * vjy;
        double nvi = nx * vix + ny * viy, nvj = nx * vjx + ny * vjy;
        double aN = -G * mj / r2;
        double ax = aN * nx, ay = aN * ny;
        if (terms == EihTerms.Newtonian) return (ax, ay);

        double f = G * mj / (r2 * C * C);
        double termN = -vi2 - 2.0 * vj2;
        if ((terms & EihTerms.DropNvSq) == 0) termN += 1.5 * nvj * nvj;
        if ((terms & EihTerms.DropV1V2) == 0) termN += 4.0 * vij;
        if ((terms & EihTerms.DropPotential) == 0) termN += 5.0 * G * mi / r + 4.0 * G * mj / r;
        double vtc = (terms & EihTerms.DropVelocityDifference) == 0 ? 4.0 * nvi - 3.0 * nvj : 0.0;
        ax += f * (nx * termN + (vix - vjx) * vtc);
        ay += f * (ny * termN + (viy - vjy) * vtc);
        return (ax, ay);
    }

    /// <summary>State derivative for the 8-component state [x1,y1,vx1,vy1,x2,y2,vx2,vy2].</summary>
    public static void Accel(double m1, double m2, double[] s, double[] dy, EihTerms terms = EihTerms.Full)
    {
        var a1 = EihSingle(m1, m2, s[0], s[1], s[2], s[3], s[4], s[5], s[6], s[7], terms);
        var a2 = EihSingle(m2, m1, s[4], s[5], s[6], s[7], s[0], s[1], s[2], s[3], terms);
        dy[0] = s[2]; dy[1] = s[3]; dy[2] = a1.Ax; dy[3] = a1.Ay;
        dy[4] = s[6]; dy[5] = s[7]; dy[6] = a2.Ax; dy[7] = a2.Ay;
    }

    /// <summary>Canonical momenta p_i = dL/dv_i (to O(1/c^2)) for the 1PN Lagrangian.</summary>
    public static (double P1x, double P1y, double P2x, double P2y) Momenta(double m1, double m2, double[] s)
    {
        double v1x = s[2], v1y = s[3], v2x = s[6], v2y = s[7];
        double dx = s[0] - s[4], dy = s[1] - s[5];
        double r = Math.Sqrt(dx * dx + dy * dy);
        double nx = dx / r, ny = dy / r;
        double v1s = v1x * v1x + v1y * v1y, v2s = v2x * v2x + v2y * v2y;
        double nv1 = nx * v1x + ny * v1y, nv2 = nx * v2x + ny * v2y;
        double g = G * m1 * m2 / (2.0 * r);
        double inv = 1.0 / (C * C);
        double p1x = m1 * v1x + inv * (0.5 * m1 * v1s * v1x + g * (6.0 * v1x - 7.0 * v2x - nv2 * nx));
        double p1y = m1 * v1y + inv * (0.5 * m1 * v1s * v1y + g * (6.0 * v1y - 7.0 * v2y - nv2 * ny));
        double p2x = m2 * v2x + inv * (0.5 * m2 * v2s * v2x + g * (6.0 * v2x - 7.0 * v1x - nv1 * nx));
        double p2y = m2 * v2y + inv * (0.5 * m2 * v2s * v2y + g * (6.0 * v2y - 7.0 * v1y - nv1 * ny));
        return (p1x, p1y, p2x, p2y);
    }

    /// <summary>1PN total momentum P = p1 + p2.</summary>
    public static (double Px, double Py) Momentum(double m1, double m2, double[] s)
    {
        var (p1x, p1y, p2x, p2y) = Momenta(m1, m2, s);
        return (p1x + p2x, p1y + p2y);
    }

    /// <summary>1PN total energy E = sum v_i.p_i - L (harmonic-coordinate 1PN Lagrangian).</summary>
    public static double Energy(double m1, double m2, double[] s)
    {
        double v1x = s[2], v1y = s[3], v2x = s[6], v2y = s[7];
        double dx = s[0] - s[4], dy = s[1] - s[5];
        double r = Math.Sqrt(dx * dx + dy * dy);
        double nx = dx / r, ny = dy / r;
        double v1s = v1x * v1x + v1y * v1y, v2s = v2x * v2x + v2y * v2y;
        double v12 = v1x * v2x + v1y * v2y;
        double nv1 = nx * v1x + ny * v1y, nv2 = nx * v2x + ny * v2y;
        double en = 0.5 * m1 * v1s + 0.5 * m2 * v2s - G * m1 * m2 / r;
        double e1 = 0.375 * (m1 * v1s * v1s + m2 * v2s * v2s)
                    + G * m1 * m2 / (2.0 * r) * (3.0 * (v1s + v2s) - 7.0 * v12 - nv1 * nv2)
                    + G * G * m1 * m2 * (m1 + m2) / (2.0 * r * r);
        return en + e1 / (C * C);
    }

    /// <summary>1PN total angular momentum J = x1 x p1 + x2 x p2.</summary>
    public static double AngularMomentum(double m1, double m2, double[] s)
    {
        var (p1x, p1y, p2x, p2y) = Momenta(m1, m2, s);
        return s[0] * p1y - s[1] * p1x + s[4] * p2y - s[5] * p2x;
    }

    /// <summary>
    /// Velocities of the two bodies in the 1PN center-of-mass frame (total 1PN momentum P = 0) for a given
    /// relative position and relative velocity: v1 = (m2/M) v + delta, v2 = -(m1/M) v + delta, |delta| = O(1/c^2).
    /// </summary>
    public static void CmState(double m1, double m2, double rx, double ry, double vx, double vy,
        out double x1, out double y1, out double x2, out double y2,
        out double v1x, out double v1y, out double v2x, out double v2y)
    {
        double M = m1 + m2;
        x1 = m2 / M * rx; y1 = m2 / M * ry; x2 = -m1 / M * rx; y2 = -m1 / M * ry;
        v1x = m2 / M * vx; v1y = m2 / M * vy; v2x = -m1 / M * vx; v2y = -m1 / M * vy;
        for (int it = 0; it < 5; it++)
        {
            var s = new[] { x1, y1, v1x, v1y, x2, y2, v2x, v2y };
            var (px, py) = Momentum(m1, m2, s);
            v1x -= px / M; v1y -= py / M; v2x -= px / M; v2y -= py / M;
        }
    }

    /// <summary>Relative acceleration a1 - a2 for relative state (rx, ry, vx, vy) in the 1PN CM frame.</summary>
    public static (double Ax, double Ay) RelativeAccel(double m1, double m2, double rx, double ry, double vx, double vy,
        EihTerms terms = EihTerms.Full)
    {
        CmState(m1, m2, rx, ry, vx, vy, out double x1, out double y1, out double x2, out double y2,
            out double v1x, out double v1y, out double v2x, out double v2y);
        var a1 = EihSingle(m1, m2, x1, y1, v1x, v1y, x2, y2, v2x, v2y, terms);
        var a2 = EihSingle(m2, m1, x2, y2, v2x, v2y, x1, y1, v1x, v1y, terms);
        return (a1.Ax - a2.Ax, a1.Ay - a2.Ay);
    }

    /// <summary>Circular-orbit relative speed at separation d for the 1PN EIH equations (radial balance root).</summary>
    public static double CircularSpeed(double m1, double m2, double d)
    {
        double vN = Math.Sqrt(G * (m1 + m2) / d);
        double F(double v)
        {
            var (ax, _) = RelativeAccel(m1, m2, d, 0.0, 0.0, v);
            return ax + v * v / d;
        }
        double lo = 0.9 * vN, hi = 1.1 * vN;
        for (int it = 0; it < 100; it++)
        {
            double mid = 0.5 * (lo + hi);
            if (F(mid) > 0.0) hi = mid; else lo = mid;
        }
        return 0.5 * (lo + hi);
    }

    // ------------------------------------------------------------------------------------------------
    // Task 1a: two-body orbits (same configurations as G08), Newtonian IC and 1PN-circular IC
    // ------------------------------------------------------------------------------------------------

    private static G09OrbitRow RunOrbit(string caseName, double m1, double m2, double d, int orbits, string ic)
    {
        double mTot = m1 + m2;
        double omega = Math.Sqrt(G * mTot / (d * d * d));
        double period = 2.0 * Math.PI / omega;
        double dt = period / StepsPerOrbit;
        int totalSteps = orbits * StepsPerOrbit;
        var y = new double[8];
        if (ic == "newtonian_ic")
        {
            y[0] = m2 / mTot * d; y[1] = 0.0; y[2] = 0.0; y[3] = omega * m2 / mTot * d;
            y[4] = -m1 / mTot * d; y[5] = 0.0; y[6] = 0.0; y[7] = -omega * m1 / mTot * d;
        }
        else
        {
            double vc = CircularSpeed(m1, m2, d);
            CmState(m1, m2, d, 0.0, 0.0, vc, out double x1, out double y1, out double x2, out double y2,
                out double v1x, out double v1y, out double v2x, out double v2y);
            y[0] = x1; y[1] = y1; y[2] = v1x; y[3] = v1y;
            y[4] = x2; y[5] = y2; y[6] = v2x; y[7] = v2y;
        }

        double Energy(double[] s) => G09_TensorFieldAnd1PN.Energy(m1, m2, s);
        double AngMom(double[] s) => AngularMomentum(m1, m2, s);
        double SemiMajor(double[] s)
        {
            double dx = s[4] - s[0], dy = s[5] - s[1];
            double dist = Math.Sqrt(dx * dx + dy * dy);
            double vx = s[6] - s[2], vy = s[7] - s[3];
            return 1.0 / (2.0 / dist - (vx * vx + vy * vy) / (G * mTot));
        }

        double e0 = Energy(y), j0 = AngMom(y), a0 = SemiMajor(y);
        var (p0x, p0y) = Momentum(m1, m2, y);
        double p0 = Math.Sqrt(p0x * p0x + p0y * p0y);
        double comX0 = m1 * y[0] + m2 * y[4], comY0 = m1 * y[1] + m2 * y[5];

        void Deriv(double[] s, double[] dy) => Accel(m1, m2, s, dy, EihTerms.Full);

        var k1 = new double[8]; var k2 = new double[8]; var k3 = new double[8]; var k4 = new double[8];
        var yt = new double[8];
        double t = 0.0;
        double phiPrev = Math.Atan2(y[5] - y[1], y[4] - y[0]), phiUnwrapped = 0.0;
        double periodMeasured = double.NaN;
        double aAt1 = double.NaN;
        double tangSum = 0.0; int tangCount = 0;
        double comDriftMax = 0.0, pDriftMax = 0.0, eDriftMax = 0.0, jDriftMax = 0.0;

        for (int n = 0; n < totalSteps; n++)
        {
            Deriv(y, k1);
            for (int i = 0; i < 8; i++) yt[i] = y[i] + 0.5 * dt * k1[i];
            Deriv(yt, k2);
            for (int i = 0; i < 8; i++) yt[i] = y[i] + 0.5 * dt * k2[i];
            Deriv(yt, k3);
            for (int i = 0; i < 8; i++) yt[i] = y[i] + dt * k3[i];
            Deriv(yt, k4);
            for (int i = 0; i < 8; i++) y[i] += dt / 6.0 * (k1[i] + 2.0 * k2[i] + 2.0 * k3[i] + k4[i]);
            t += dt;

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
            if (double.IsNaN(aAt1) && t >= period - 1e-9) aAt1 = SemiMajor(y);

            double comX = m1 * y[0] + m2 * y[4], comY = m1 * y[1] + m2 * y[5];
            comDriftMax = Math.Max(comDriftMax, Math.Sqrt((comX - comX0) * (comX - comX0) + (comY - comY0) * (comY - comY0)));
            var (px, py) = Momentum(m1, m2, y);
            pDriftMax = Math.Max(pDriftMax, Math.Sqrt((px - p0x) * (px - p0x) + (py - p0y) * (py - p0y)));
            eDriftMax = Math.Max(eDriftMax, Math.Abs(Energy(y) - e0) / Math.Max(Math.Abs(e0), 1e-300));
            jDriftMax = Math.Max(jDriftMax, Math.Abs(AngMom(y) - j0) / Math.Max(Math.Abs(j0), 1e-300));

            if (t >= 0.05 * period && t <= 0.15 * period)
            {
                var a1 = EihSingle(m1, m2, y[0], y[1], y[2], y[3], y[4], y[5], y[6], y[7]);
                double fx = m1 * a1.Ax, fy = m1 * a1.Ay;
                double rx = y[4] - y[0], ry = y[5] - y[1];
                double rn = Math.Sqrt(rx * rx + ry * ry);
                rx /= rn; ry /= rn;
                double fRad = fx * rx + fy * ry;
                double fTan = fx * ry - fy * rx;
                if (Math.Abs(fRad) > 1e-300) { tangSum += fTan / fRad; tangCount++; }
            }
        }

        double aEnd = SemiMajor(y);
        double comDrift = Math.Sqrt(
            Math.Pow(m1 * y[0] + m2 * y[4] - comX0, 2) + Math.Pow(m1 * y[1] + m2 * y[5] - comY0, 2));

        return new G09OrbitRow(caseName, ic, m1, m2, d, periodMeasured, period, a0, aAt1, aEnd,
            aAt1 / a0 - 1.0, (aEnd - a0) / a0 / orbits, comDrift, comDriftMax,
            p0, pDriftMax, e0, Energy(y) - e0, eDriftMax, j0, AngMom(y) - j0, jDriftMax,
            tangCount > 0 ? tangSum / tangCount : 0.0, orbits, totalSteps);
    }

    // ------------------------------------------------------------------------------------------------
    // Task 1b: two-body perihelion precession (relative motion, CM frame, adaptive RK4)
    // ------------------------------------------------------------------------------------------------

    private sealed class EccentricOrbit
    {
        public List<double> Peris = new() { 0.0 };
        public List<double> PeriRadii = new();
        public List<double> ApoRadii = new();
    }

    /// <summary>Integrate an eccentric relative orbit from a pericenter state (rp, 0, 0, vp) and record turning points.</summary>
    private static EccentricOrbit IntegrateEccentric(double m1, double m2, double rp, double vp, int orbits,
        EihTerms terms = EihTerms.Full)
    {
        var y = new double[] { rp, 0.0, 0.0, vp };     // [rx, ry, vx, vy]
        void Field(double[] s, double[] dy)
        {
            var (ax, ay) = RelativeAccel(m1, m2, s[0], s[1], s[2], s[3], terms);
            dy[0] = s[2]; dy[1] = s[3]; dy[2] = ax; dy[3] = ay;
        }
        var o = new EccentricOrbit();
        o.PeriRadii.Add(rp);
        double h = Math.Min(0.05 * rp, 2.0);
        int steps = 0;
        const int maxSteps = 2_000_000;
        double phiU = 0.0;
        while (o.Peris.Count <= orbits && steps < maxSteps)
        {
            double vrPrev = y[0] * y[2] + y[1] * y[3];
            double rPrev = Math.Sqrt(y[0] * y[0] + y[1] * y[1]);
            double phiPrevStep = Math.Atan2(y[1], y[0]);
            double phiUPrev = phiU;
            if (!Rk4Vector.AdaptiveStep(Field, y, h, OrbitTol, out double hNext, 20.0 * rp)) { h = hNext; continue; }
            h = hNext;
            steps++;
            double vr = y[0] * y[2] + y[1] * y[3];
            double r = Math.Sqrt(y[0] * y[0] + y[1] * y[1]);
            double phiNow = Math.Atan2(y[1], y[0]);
            double dphi = phiNow - phiPrevStep;
            while (dphi <= -Math.PI) dphi += 2.0 * Math.PI;
            while (dphi > Math.PI) dphi -= 2.0 * Math.PI;
            phiU += dphi;
            if (vrPrev < 0.0 && vr >= 0.0)
            {
                double frac = -vrPrev / (vr - vrPrev);
                o.Peris.Add(phiUPrev + frac * dphi);
                o.PeriRadii.Add(rPrev + frac * (r - rPrev));
            }
            if (vrPrev > 0.0 && vr <= 0.0)
            {
                double frac = vrPrev / (vrPrev - vr);
                o.ApoRadii.Add(rPrev + frac * (r - rPrev));
            }
        }
        return o;
    }

    private static (double A, double E) Elements(EccentricOrbit o)
    {
        double rPeri = 0.0, rApo = 0.0;
        for (int i = 1; i < o.PeriRadii.Count; i++) rPeri += o.PeriRadii[i];
        rPeri /= (o.PeriRadii.Count - 1);
        for (int i = 0; i < o.ApoRadii.Count; i++) rApo += o.ApoRadii[i];
        rApo /= o.ApoRadii.Count;
        return (0.5 * (rPeri + rApo), (rApo - rPeri) / (rApo + rPeri));
    }

    /// <summary>
    /// Pericenter initial state (rp, vp) whose 1PN orbit has semimajor axis a and eccentricity e: the turning
    /// radii of the 1PN orbit define a = (r_p + r_a)/2, e = (r_a - r_p)/(r_a + r_p); (rp, vp) is solved by
    /// Newton iteration starting from the Newtonian Kepler state.
    /// </summary>
    private static (double Rp, double Vp) OnePnInitialCondition(double a, double ecc, double m1, double m2)
    {
        double M = m1 + m2;
        double rp = a * (1.0 - ecc);
        double vp = Math.Sqrt(G * M * (1.0 + ecc) / (a * (1.0 - ecc)));
        for (int it = 0; it < 12; it++)
        {
            var (a0, e0) = Elements(IntegrateEccentric(m1, m2, rp, vp, 1));
            if (Math.Abs(a0 - a) < 1e-10 && Math.Abs(e0 - ecc) < 1e-10) break;
            double h1 = 1e-5 * rp, h2 = 1e-6 * vp;
            var (a1, e1) = Elements(IntegrateEccentric(m1, m2, rp + h1, vp, 1));
            var (a2, e2) = Elements(IntegrateEccentric(m1, m2, rp, vp + h2, 1));
            double j11 = (a1 - a0) / h1, j12 = (a2 - a0) / h2;
            double j21 = (e1 - e0) / h1, j22 = (e2 - e0) / h2;
            double det = j11 * j22 - j12 * j21;
            if (Math.Abs(det) < 1e-300) break;
            double da = a0 - a, de = e0 - ecc;
            double drp = (j22 * da - j12 * de) / det;
            double dvp = (-j21 * da + j11 * de) / det;
            // damp to keep the trial orbit well-formed
            double scale = Math.Min(1.0, 0.25 * rp / Math.Max(Math.Abs(drp), 1e-300));
            scale = Math.Min(scale, 0.25 * vp / Math.Max(Math.Abs(dvp), 1e-300));
            rp -= scale * drp;
            vp -= scale * dvp;
        }
        return (rp, vp);
    }

    private static G09PrecessionRow RunPrecession(double a, double ecc, double m1, double m2, int orbits,
        EihTerms terms = EihTerms.Full)
    {
        double M = m1 + m2;
        var (rp, vp) = OnePnInitialCondition(a, ecc, m1, m2);
        var o = IntegrateEccentric(m1, m2, rp, vp, orbits, terms);
        double nOrb = o.Peris.Count - 1;
        double dPhi = (o.Peris[o.Peris.Count - 1] - o.Peris[0]) / nOrb - 2.0 * Math.PI;
        var (aM, eM) = Elements(o);
        double rs = 2.0 * G * M / (C * C);
        double p = aM * (1.0 - eM * eM);
        double phi1pn = 3.0 * Math.PI * rs / p;
        double exactGr = 2.0 * Math.PI * (1.0 / Math.Sqrt(1.0 - 3.0 * rs / p) - 1.0);
        return new G09PrecessionRow(a, ecc, m1, m2, aM, eM, dPhi, phi1pn,
            Math.Abs(phi1pn) > 0 ? dPhi / phi1pn : double.NaN, exactGr, orbits, o.Peris.Count - 1);
    }

    private static G09AblationRow RunAblation(string variant, EihTerms terms, double a, double ecc, int orbits)
    {
        var row = RunPrecession(a, ecc, 0.25, 0.25, orbits, terms);
        // Noether-charge violation along one eccentric orbit of the ASYMMETRIC pair (0.45/0.05), same
        // (a, e) and Newtonian IC: max |dP/dt| and max |dE/dt| of the 1PN charges (finite differences
        // of the charges along the ablated flow).
        double m1 = 0.45, m2 = 0.05;
        double M = m1 + m2;
        double rp = a * (1.0 - ecc);
        double vp = Math.Sqrt(G * M * (1.0 + ecc) / (a * (1.0 - ecc)));
        CmState(m1, m2, rp, 0.0, 0.0, vp, out double x1, out double y1, out double x2, out double y2,
            out double v1x, out double v1y, out double v2x, out double v2y);
        var y = new[] { x1, y1, v1x, v1y, x2, y2, v2x, v2y };
        double omega = Math.Sqrt(G * M / (a * a * a));
        double period = 2.0 * Math.PI / omega;
        double dt = period / StepsPerOrbit;
        double pViol = 0.0, eViol = 0.0;
        var k1 = new double[8]; var k2 = new double[8]; var k3 = new double[8]; var k4 = new double[8];
        var yt = new double[8];
        for (int n = 0; n < StepsPerOrbit; n++)
        {
            Accel(m1, m2, y, k1, terms);
            for (int i = 0; i < 8; i++) yt[i] = y[i] + 0.5 * dt * k1[i];
            Accel(m1, m2, yt, k2, terms);
            for (int i = 0; i < 8; i++) yt[i] = y[i] + 0.5 * dt * k2[i];
            Accel(m1, m2, yt, k3, terms);
            for (int i = 0; i < 8; i++) yt[i] = y[i] + dt * k3[i];
            Accel(m1, m2, yt, k4, terms);
            for (int i = 0; i < 8; i++) y[i] += dt / 6.0 * (k1[i] + 2.0 * k2[i] + 2.0 * k3[i] + k4[i]);
            if (n % 25 == 0)
            {
                double h = 1e-6;
                var dy = new double[8];
                Accel(m1, m2, y, dy, terms);
                var ys = new double[8];
                for (int i = 0; i < 8; i++) ys[i] = y[i] + h * dy[i];
                var p0 = Momentum(m1, m2, y);
                var p1 = Momentum(m1, m2, ys);
                pViol = Math.Max(pViol, Math.Sqrt((p1.Px - p0.Px) * (p1.Px - p0.Px) + (p1.Py - p0.Py) * (p1.Py - p0.Py)) / h);
                eViol = Math.Max(eViol, Math.Abs(Energy(m1, m2, ys) - Energy(m1, m2, y)) / h);
            }
        }
        return new G09AblationRow(variant, row.PrecessionMeasured, row.Precession1Pn, row.RatioTo1Pn, pViol, eViol);
    }

    // ------------------------------------------------------------------------------------------------
    // Entry point
    // ------------------------------------------------------------------------------------------------

    public static G09Result Run()
    {
        var result = new G09Result();

        // ---- Task 1a: two-body orbits, same configurations as G08 (d = 20 r_s, 10 orbits) ----
        var orbits = new List<G09OrbitRow>();
        foreach (var (name, m1, m2) in new[] { ("equal", 0.25, 0.25), ("asymmetric", 0.45, 0.05) })
            foreach (string ic in new[] { "newtonian_ic", "1pn_circular_ic" })
                orbits.Add(RunOrbit(name, m1, m2, SeparationDefault, OrbitsPerCase, ic));
        result.Orbits = orbits.ToArray();

        // ---- Task 1b: two-body perihelion precession, equal masses, e = 0.2 ----
        var prec = new List<G09PrecessionRow>();
        foreach (double a in new[] { 20.0, 50.0, 100.0 })
            prec.Add(RunPrecession(a, 0.2, 0.25, 0.25, 10));
        result.Precession = prec.ToArray();

        // ---- Task 2: term ablation (eccentric equal-mass orbit a = 20 r_s, e = 0.2, 1 orbit) ----
        result.Ablation = new[]
        {
            RunAblation("full_eih", EihTerms.Full, 20.0, 0.2, 10),
            RunAblation("drop_gravitomagnetic_velocity_difference", EihTerms.DropVelocityDifference, 20.0, 0.2, 10),
            RunAblation("drop_current_current_4v1v2", EihTerms.DropV1V2, 20.0, 0.2, 10),
            RunAblation("drop_convective_nv2sq", EihTerms.DropNvSq, 20.0, 0.2, 10),
            RunAblation("drop_1pn_potential", EihTerms.DropPotential, 20.0, 0.2, 10),
            RunAblation("newtonian_only", EihTerms.Newtonian, 20.0, 0.2, 10),
        };

        // ---- Task 2b: v/c scaling sweep (equal masses, 1 orbit) ----
        double[] separations = { 20.0, 40.0, 80.0, 160.0 };
        var scaling = new List<G09ScalingRow>();
        foreach (double d in separations)
        {
            double m1 = 0.25, m2 = 0.25;
            double eps = Math.Sqrt((m1 + m2) / d);
            var r = RunOrbit("equal", m1, m2, d, 1, "1pn_circular_ic");
            scaling.Add(new G09ScalingRow(d, eps, "eih_1pn_circular_ic", r.TangentialOverRadial, r.DriftPerOrbit1, r.EnergyRelative));
            var r2 = RunOrbit("equal", m1, m2, d, 1, "newtonian_ic");
            scaling.Add(new G09ScalingRow(d, eps, "eih_newtonian_ic", r2.TangentialOverRadial, r2.DriftPerOrbit1, r2.EnergyRelative));
        }
        var g08 = G08_AberrationCancellation.Run();
        foreach (var x in g08.Scaling)
            scaling.Add(new G09ScalingRow(x.Separation, x.Epsilon, "g08_" + x.Mode, x.TangentialOverRadial, x.DriftPerOrbit1, double.NaN));
        result.Scaling = scaling.ToArray();

        return result;
    }
}
