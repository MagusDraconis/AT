namespace Gflux.Core.Experiments;

/// <summary>One aberration-cancellation mode of the two-body orbit (d = 20 r_s, 10 orbits).</summary>
public sealed record G08ModeRow(string Case, string Mode, double M1, double M2, double Separation,
    double PeriodMeasured, double PeriodKepler, double SemiMajorStart, double SemiMajorAfter1, double SemiMajorEnd,
    double DriftPerOrbit1, double DriftPerOrbitFinal, double ComDrift, double Energy0, double EnergyChange,
    double AngularMomentumChange, double TangentialOverRadial, int Orbits, int Steps);

/// <summary>One point of the v/c scaling sweep (initial separation d, epsilon = v_rel / c).</summary>
public sealed record G08ScalingRow(double Separation, double Epsilon, string Mode,
    double TangentialOverRadial, double DriftPerOrbit1);

public sealed class G08Result
{
    public G08ModeRow[] Modes = Array.Empty<G08ModeRow>();
    public G08ScalingRow[] Scaling = Array.Empty<G08ScalingRow>();
    public double SlopeFtNaive, SlopeFtLinear, SlopeFtAccel;
    public double SlopeDrNaive, SlopeDrLinear, SlopeDrAccel;
}

/// <summary>
/// G08_AberrationCancellation — minimal velocity-dependent coupling that cancels the O(v/c) aberration
/// instability of the naive retarded two-body force (G07).
///
/// Two masses (M1, M2) on circular orbits of separation d under the linear superposition potential
/// (G = c = 1), RK4 with dt = T/1000, history of (x, y, v, a) stored at every step and pre-filled with
/// the exact circular orbit for t in [-d, 0] (no start-up transient). Four force-evaluation modes:
///   instantaneous           — force toward r_j(t);
///   retarded_naive          — force toward r_j(t_ret), t_ret = t - |r_i(t) - r_j(t_ret)| (fixed point);
///   retarded_linear_extrap  — r_ext = r_ret + v_ret * dt_ret          (1st-order extrapolation);
///   retarded_accel_extrap   — r_ext = r_ret + v_ret dt + (1/2) a_ret dt^2  (2nd-order extrapolation).
/// With the delay dt ~ d/c and omega*dt = v_rel/c = epsilon, the position error at the partner is
///   r(t-dt)             = r - v dt + (1/2) a dt^2 - (1/6) adot dt^3 + ...
///   r_ret + v_ret dt    = r      - (1/2) a dt^2 + (1/3) adot dt^3 + ...
///   r_ret + v_ret dt + a dt^2/2 = r - (1/6) adot dt^3 + ...
/// On a circular orbit the O(dt^2) residual is purely RADIAL (collinear with the separation), so it does not
/// produce a tangential force; the tangential residual is the O(dt^3) adot term (coefficient +1/3 for the
/// linear and -1/6 for the quadratic extrapolation).
/// </summary>
public static class G08_AberrationCancellation
{
    public const double SeparationDefault = 20.0;
    public const int OrbitsPerCase = 10;
    public const int StepsPerOrbit = 1000;

    public enum Mode { Instantaneous, RetardedNaive, RetardedLinear, RetardedAccel }

    private sealed class History
    {
        public int Count;
        public readonly double[][] Col = new double[13][];
        public History(int capacity)
        {
            for (int i = 0; i < 13; i++) Col[i] = new double[capacity];
        }
        public void Add(double t, double[] s, double m1, double m2)
        {
            double dx = s[4] - s[0], dy = s[5] - s[1];
            double d2 = dx * dx + dy * dy;
            double invD3 = 1.0 / (d2 * Math.Sqrt(d2));
            Col[0][Count] = t;
            Col[1][Count] = s[0]; Col[2][Count] = s[1]; Col[3][Count] = s[2]; Col[4][Count] = s[3];
            Col[5][Count] = m2 * dx * invD3; Col[6][Count] = m2 * dy * invD3;
            Col[7][Count] = s[4]; Col[8][Count] = s[5]; Col[9][Count] = s[6]; Col[10][Count] = s[7];
            Col[11][Count] = -m1 * dx * invD3; Col[12][Count] = -m1 * dy * invD3;
            Count++;
        }
        public double Interp(int col, double t)
        {
            int n = Count;
            if (n < 2 || t <= Col[0][0]) return Col[col][0];
            if (t >= Col[0][n - 1])
            {
                double w = (t - Col[0][n - 2]) / (Col[0][n - 1] - Col[0][n - 2]);
                return Col[col][n - 2] + w * (Col[col][n - 1] - Col[col][n - 2]);
            }
            int lo = 0, hi = n - 1;
            while (hi - lo > 1)
            {
                int mid = (lo + hi) / 2;
                if (Col[0][mid] <= t) lo = mid; else hi = mid;
            }
            double ww = (t - Col[0][lo]) / (Col[0][hi] - Col[0][lo]);
            return Col[col][lo] + ww * (Col[col][hi] - Col[col][lo]);
        }
    }

    /// <summary>Partner position used by the force law for body i (partnerBase = 1 for body 1, 7 for body 2).</summary>
    private static (double X, double Y) PartnerPosition(Mode mode, History h, int partnerBase,
        double xi, double yi, double t, double otherX, double otherY)
    {
        double tRet = t - Math.Sqrt((xi - otherX) * (xi - otherX) + (yi - otherY) * (yi - otherY));
        double dist = 0.0;
        for (int it = 0; it < 5; it++)
        {
            double px = h.Interp(partnerBase, tRet), py = h.Interp(partnerBase + 1, tRet);
            dist = Math.Sqrt((xi - px) * (xi - px) + (yi - py) * (yi - py));
            tRet = t - dist;
        }
        double xr = h.Interp(partnerBase, tRet), yr = h.Interp(partnerBase + 1, tRet);
        if (mode == Mode.RetardedNaive) return (xr, yr);
        double vx = h.Interp(partnerBase + 2, tRet), vy = h.Interp(partnerBase + 3, tRet);
        double xe = xr + vx * dist, ye = yr + vy * dist;
        if (mode == Mode.RetardedLinear) return (xe, ye);
        double ax = h.Interp(partnerBase + 4, tRet), ay = h.Interp(partnerBase + 5, tRet);
        return (xe + 0.5 * ax * dist * dist, ye + 0.5 * ay * dist * dist);
    }

    private static G08ModeRow RunOrbit(string caseName, double m1, double m2, double d, int orbits, Mode mode)
    {
        double mTot = m1 + m2;
        double omega = Math.Sqrt(mTot / (d * d * d));
        double period = 2.0 * Math.PI / omega;
        double dt = period / StepsPerOrbit;
        int totalSteps = orbits * StepsPerOrbit;

        var y = new double[8];
        y[0] = m2 / mTot * d; y[1] = 0.0; y[2] = 0.0; y[3] = omega * m2 / mTot * d;
        y[4] = -m1 / mTot * d; y[5] = 0.0; y[6] = 0.0; y[7] = -omega * m1 / mTot * d;

        int nPre = (int)Math.Ceiling((d + 5.0) / dt);
        var hist = new History(nPre + totalSteps + 2);
        var st = new double[8];
        for (int k = 0; k < nPre; k++)
        {
            double tt = -(nPre - k) * dt;
            double c = Math.Cos(omega * tt), s = Math.Sin(omega * tt);
            double r1 = m2 / mTot * d;
            st[0] = r1 * c; st[1] = r1 * s; st[2] = -omega * r1 * s; st[3] = omega * r1 * c;
            double r2 = -m1 / mTot * d;
            st[4] = r2 * c; st[5] = r2 * s; st[6] = -omega * r2 * s; st[7] = omega * r2 * c;
            hist.Add(tt, st, m1, m2);
        }
        int idx0 = hist.Count;
        hist.Add(0.0, y, m1, m2);

        double Energy(double[] s)
        {
            double dx = s[4] - s[0], dy = s[5] - s[1];
            double dist = Math.Sqrt(dx * dx + dy * dy);
            return 0.5 * m1 * (s[2] * s[2] + s[3] * s[3]) + 0.5 * m2 * (s[6] * s[6] + s[7] * s[7]) - m1 * m2 / dist;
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
            if (mode == Mode.Instantaneous) { DerivInst(s, dy); return; }
            var p2 = PartnerPosition(mode, hist, 7, s[0], s[1], tt, s[4], s[5]);
            var p1 = PartnerPosition(mode, hist, 1, s[4], s[5], tt, s[0], s[1]);
            double n1x = p2.X - s[0], n1y = p2.Y - s[1];
            double n2x = p1.X - s[4], n2y = p1.Y - s[5];
            double d1 = Math.Sqrt(n1x * n1x + n1y * n1y), d2 = Math.Sqrt(n2x * n2x + n2y * n2y);
            double i1 = 1.0 / (d1 * d1 * d1), i2 = 1.0 / (d2 * d2 * d2);
            dy[0] = s[2]; dy[1] = s[3]; dy[2] = m2 * n1x * i1; dy[3] = m2 * n1y * i1;
            dy[4] = s[6]; dy[5] = s[7]; dy[6] = m1 * n2x * i2; dy[7] = m1 * n2y * i2;
        }

        var k1 = new double[8]; var k2 = new double[8]; var k3 = new double[8]; var k4 = new double[8];
        var yt = new double[8];
        double t = 0.0;
        double phiPrev = Math.Atan2(y[5] - y[1], y[4] - y[0]), phiUnwrapped = 0.0;
        double periodMeasured = double.NaN;
        double aAt1 = double.NaN;
        double tangSum = 0.0; int tangCount = 0;

        for (int n = 0; n < totalSteps; n++)
        {
            DerivRet(t, y, k1);
            for (int i = 0; i < 8; i++) yt[i] = y[i] + 0.5 * dt * k1[i];
            DerivRet(t + 0.5 * dt, yt, k2);
            for (int i = 0; i < 8; i++) yt[i] = y[i] + 0.5 * dt * k2[i];
            DerivRet(t + 0.5 * dt, yt, k3);
            for (int i = 0; i < 8; i++) yt[i] = y[i] + dt * k3[i];
            DerivRet(t + dt, yt, k4);
            for (int i = 0; i < 8; i++) y[i] += dt / 6.0 * (k1[i] + 2.0 * k2[i] + 2.0 * k3[i] + k4[i]);
            t += dt;
            hist.Add(t, y, m1, m2);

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

            if (mode != Mode.Instantaneous && t >= 0.05 * period && t <= 0.15 * period)
            {
                var p2 = PartnerPosition(mode, hist, 7, y[0], y[1], t, y[4], y[5]);
                double fx = m2 * (p2.X - y[0]), fy = m2 * (p2.Y - y[1]);
                double rx = y[4] - y[0], ry = y[5] - y[1];
                double rn = Math.Sqrt(rx * rx + ry * ry);
                rx /= rn; ry /= rn;
                double fRad = fx * rx + fy * ry;
                double fTan = fx * ry - fy * rx;               // t-hat = (ry, -rx), along body 1's motion
                if (Math.Abs(fRad) > 1e-300) { tangSum += fTan / fRad; tangCount++; }
            }
        }

        double aEnd = SemiMajor(y);
        double comDrift = Math.Sqrt(
            Math.Pow(m1 * y[0] + m2 * y[4] - comX0, 2) + Math.Pow(m1 * y[1] + m2 * y[5] - comY0, 2));

        return new G08ModeRow(caseName, mode.ToString(), m1, m2, d, periodMeasured, period,
            a0, aAt1, aEnd, aAt1 / a0 - 1.0, (aEnd - a0) / a0 / orbits,
            comDrift, e0, Energy(y) - e0, AngMom(y) - l0,
            tangCount > 0 ? tangSum / tangCount : 0.0, orbits, totalSteps);
    }

    private static double LogSlope(double[] x, double[] y)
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

    public static G08Result Run()
    {
        var result = new G08Result();

        // ---- Task 1: four modes, d = 20 r_s, 10 orbits ----
        var rows = new List<G08ModeRow>();
        foreach (var (name, m1, m2) in new[] { ("equal", 0.25, 0.25), ("asymmetric", 0.45, 0.05) })
        {
            foreach (Mode mode in new[] { Mode.Instantaneous, Mode.RetardedNaive, Mode.RetardedLinear, Mode.RetardedAccel })
                rows.Add(RunOrbit(name, m1, m2, SeparationDefault, OrbitsPerCase, mode));
        }
        result.Modes = rows.ToArray();

        // ---- Task 2: v/c scaling sweep, equal masses, 1 orbit ----
        double[] separations = { 20.0, 40.0, 80.0, 160.0 };
        var scaling = new List<G08ScalingRow>();
        var eps = new double[separations.Length];
        var ftNaive = new double[separations.Length]; var ftLin = new double[separations.Length]; var ftAcc = new double[separations.Length];
        var drNaive = new double[separations.Length]; var drLin = new double[separations.Length]; var drAcc = new double[separations.Length];
        for (int i = 0; i < separations.Length; i++)
        {
            double d = separations[i];
            double m1 = 0.25, m2 = 0.25;
            eps[i] = Math.Sqrt((m1 + m2) / d);          // v_rel / c for the circular orbit
            foreach (Mode mode in new[] { Mode.RetardedNaive, Mode.RetardedLinear, Mode.RetardedAccel })
            {
                var r = RunOrbit("equal", m1, m2, d, 1, mode);
                scaling.Add(new G08ScalingRow(d, eps[i], mode.ToString(), r.TangentialOverRadial, r.DriftPerOrbit1));
                if (mode == Mode.RetardedNaive) { ftNaive[i] = r.TangentialOverRadial; drNaive[i] = r.DriftPerOrbit1; }
                else if (mode == Mode.RetardedLinear) { ftLin[i] = r.TangentialOverRadial; drLin[i] = r.DriftPerOrbit1; }
                else { ftAcc[i] = r.TangentialOverRadial; drAcc[i] = r.DriftPerOrbit1; }
            }
        }
        result.Scaling = scaling.ToArray();
        result.SlopeFtNaive = LogSlope(eps, ftNaive);
        result.SlopeFtLinear = LogSlope(eps, ftLin);
        result.SlopeFtAccel = LogSlope(eps, ftAcc);
        result.SlopeDrNaive = LogSlope(eps, drNaive);
        result.SlopeDrLinear = LogSlope(eps, drLin);
        result.SlopeDrAccel = LogSlope(eps, drAcc);
        return result;
    }
}
