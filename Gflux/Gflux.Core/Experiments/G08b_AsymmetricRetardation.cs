namespace Gflux.Core.Experiments;

/// <summary>One-way signal delay along the separation of two masses, flat r/c vs the Gflux asymmetric c + v(r) flow.</summary>
public sealed record G08bDelayRow(string Case, double M1, double M2, double Separation, double CoreFactor,
    double FlatDelay, double Asym2To1, double Asym1To2, double Delta2To1, double Delta1To2,
    double Fraction2To1, double Fraction1To2);

/// <summary>One two-body orbit run: force mode x delay model x mass case.</summary>
public sealed record G08bModeRow(string Case, string Mode, string DelayModel, double M1, double M2, double Separation,
    double MeanDelay, double MeanDelayFraction, double MeanDelayPartner, double MeanDelayPartnerFraction,
    double PeriodMeasured, double PeriodKepler,
    double SemiMajorStart, double SemiMajorAfter1, double SemiMajorEnd, double DriftPerOrbit1, double DriftPerOrbitFinal,
    double ComDrift, double EnergyChange, double AngularMomentumChange, double TangentialOverRadial, int Orbits, int Steps);

/// <summary>One point of the v/c scaling sweep, flat vs asymmetric one-way delay.</summary>
public sealed record G08bScalingRow(double Separation, double Epsilon, string Mode, string DelayModel,
    double MeanDelayFraction, double TangentialOverRadial, double DriftPerOrbit1);

public sealed class G08bResult
{
    public G08bDelayRow[] Delays = Array.Empty<G08bDelayRow>();
    public G08bDelayRow[] CoreSensitivity = Array.Empty<G08bDelayRow>();
    public G08bModeRow[] Modes = Array.Empty<G08bModeRow>();
    public G08bScalingRow[] Scaling = Array.Empty<G08bScalingRow>();
    public double SlopeFtNaiveFlat, SlopeFtLinearFlat, SlopeFtAccelFlat;
    public double SlopeFtNaiveAsym, SlopeFtLinearAsym, SlopeFtAccelAsym;
    public double SlopeDrNaiveFlat, SlopeDrLinearFlat, SlopeDrAccelFlat;
    public double SlopeDrNaiveAsym, SlopeDrLinearAsym, SlopeDrAccelAsym;
    /// <summary>Log-log slope of the asymmetric delay fraction dt_asym/d against eps (equal masses).</summary>
    public double SlopeDelayFractionAsym;
}

/// <summary>
/// G08b_AsymmetricRetardation — replaces the flat signal delay dt = r/c of G08 with the one-way delay of the
/// Gflux river flow, dt = integral ds / (c + v_flow(r).s_hat), and re-runs the two-body aberration experiment.
///
/// The flow is the G04 regularized uniform-sphere core (v^2 = 3M/r0 - M r^2/r0^3 for r &lt; r0, v^2 = 2M/r for
/// r &gt;= r0, r0 = CoreFactor * M = 2 r_s, horizonless since r0 &gt; 1.5 r_s), superposed over both masses:
///   v_flow(r) = - sum_k v_k(|r - r_k|) r_hat_k.
/// The delay of the signal partner j -> receiver i is the straight-segment integral between the retarded
/// partner position and the receiver, with the flow sourced at the CURRENT positions of both masses.
/// Along a circular orbit the geometry is a rigid rotation of the static one, so the delay is constant; the
/// delay only varies once the orbit departs from circularity.
///
/// Everything else is identical to G08: masses (0.25, 0.25) and (0.45, 0.05), d = 20 r_s, G = c = 1,
/// RK4 with dt = T/1000, history pre-filled with the exact circular orbit so there is no start-up transient,
/// delay re-solved at every step (3 fixed-point iterations), force modes
///   retarded_naive  — force toward r_j(t_ret);
///   retarded_linear — toward r_j(t_ret) + v_j(t_ret) dt;
///   retarded_accel  — toward r_j(t_ret) + v_j(t_ret) dt + (1/2) a_j(t_ret) dt^2.
/// </summary>
public static class G08b_AsymmetricRetardation
{
    public const double SeparationDefault = 20.0;
    public const int OrbitsPerCase = 10;
    public const int StepsPerOrbit = 1000;
    public const double CoreFactor = 4.0;                 // r0 = 4M = 2 r_s (horizonless G04 core)
    public const int DelayQuadratureSamples = 128;        // orbit use; static table uses 2048
    public const int DelayTableSamples = 2048;
    public const int FixedPointIterations = 3;

    public enum Mode { RetardedNaive, RetardedLinear, RetardedAccel }
    public enum DelayModel { Flat, Asymmetric }

    /// <summary>G04 uniform-sphere core: v^2 = 2M/r outside r0, 3M/r0 - M r^2/r0^3 inside.</summary>
    public static double FlowV2(double mass, double r, double coreFactor = CoreFactor)
    {
        double r0 = coreFactor * mass;
        if (r >= r0) return 2.0 * mass / r;
        double r2 = r * r;
        return Math.Max(3.0 * mass / r0 - mass * r2 / (r0 * r0 * r0), 0.0);
    }

    public static double FlowSpeed(double mass, double r, double coreFactor = CoreFactor)
        => Math.Sqrt(FlowV2(mass, r, coreFactor));

    /// <summary>
    /// One-way signal delay integral ds / (1 + v_flow.s_hat) along the straight segment from (fromX, fromY) to
    /// the receiver (recvX, recvY), with the flow sourced at the current positions of receiver and partner.
    /// Midpoint rule; the integrand is smooth everywhere on the segment for the regularized core.
    /// </summary>
    public static double AsymmetricDelay(double receiverMass, double recvX, double recvY,
        double partnerMass, double partnerX, double partnerY, double fromX, double fromY,
        int samples = DelayQuadratureSamples, double coreFactor = CoreFactor)
    {
        double sx = recvX - fromX, sy = recvY - fromY;
        double d = Math.Sqrt(sx * sx + sy * sy);
        if (d <= 1e-300) return 0.0;
        double ux = sx / d, uy = sy / d;
        double h = d / samples;
        double sum = 0.0;
        for (int k = 0; k < samples; k++)
        {
            double s = (k + 0.5) * h;
            double x = fromX + s * ux, y = fromY + s * uy;
            double vdot = 0.0;
            double dx = x - recvX, dy = y - recvY;
            double rr = Math.Sqrt(dx * dx + dy * dy);
            if (rr > 1e-300) vdot -= FlowSpeed(receiverMass, rr, coreFactor) * (dx * ux + dy * uy) / rr;
            dx = x - partnerX; dy = y - partnerY;
            double rp = Math.Sqrt(dx * dx + dy * dy);
            if (rp > 1e-300) vdot -= FlowSpeed(partnerMass, rp, coreFactor) * (dx * ux + dy * uy) / rp;
            sum += 1.0 / (1.0 + vdot);
        }
        return sum * h;
    }

    /// <summary>Static two-mass delays in the circular configuration (body 1 at +m2/M d, body 2 at -m1/M d).</summary>
    public static G08bDelayRow StaticDelay(string caseName, double m1, double m2, double d,
        double coreFactor = CoreFactor, int samples = DelayTableSamples)
    {
        double mTot = m1 + m2;
        double x1 = m2 / mTot * d, x2 = -m1 / mTot * d;
        double d21 = AsymmetricDelay(m1, x1, 0.0, m2, x2, 0.0, x2, 0.0, samples, coreFactor);
        double d12 = AsymmetricDelay(m2, x2, 0.0, m1, x1, 0.0, x1, 0.0, samples, coreFactor);
        return new G08bDelayRow(caseName, m1, m2, d, coreFactor, d, d21, d12,
            d21 - d, d12 - d, d21 / d - 1.0, d12 / d - 1.0);
    }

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

    /// <summary>Self-consistent delay of the signal partner -> receiver: t_ret = t - delay(r_j(t_ret)).</summary>
    private static double SolveDelay(DelayModel model, History h, int recvBase, int partnerBase,
        double receiverMass, double partnerMass, double xi, double yi, double t, double otherX, double otherY)
    {
        double dx0 = xi - otherX, dy0 = yi - otherY;
        double dist = Math.Sqrt(dx0 * dx0 + dy0 * dy0);
        double tRet = t - dist;
        int iters = model == DelayModel.Flat ? 5 : FixedPointIterations;
        for (int it = 0; it < iters; it++)
        {
            double px = h.Interp(partnerBase, tRet), py = h.Interp(partnerBase + 1, tRet);
            dist = model == DelayModel.Flat
                ? Math.Sqrt((xi - px) * (xi - px) + (yi - py) * (yi - py))
                : AsymmetricDelayLocal(h, recvBase, partnerBase, receiverMass, partnerMass, xi, yi, px, py, tRet);
            tRet = t - dist;
        }
        return dist;
    }

    /// <summary>History interpolation with a monotone pointer (times must be non-decreasing).</summary>
    private static double InterpMono(History h, int col, double t, ref int lo)
    {
        int n = h.Count;
        if (t <= h.Col[0][0]) return h.Col[col][0];
        if (t >= h.Col[0][n - 1]) return h.Col[col][n - 1];
        if (lo > n - 2) lo = n - 2;
        while (lo < n - 2 && h.Col[0][lo + 1] < t) lo++;
        double w = (t - h.Col[0][lo]) / (h.Col[0][lo + 1] - h.Col[0][lo]);
        return h.Col[col][lo] + w * (h.Col[col][lo + 1] - h.Col[col][lo]);
    }

    /// <summary>
    /// Null-cone delay along the straight segment from the retarded source (fromX, fromY, at time tRet) to the
    /// receiver (recvX, recvY, at time t): ds/(1 + v_flow(x(s), t_s).s_hat) with the time t_s accumulated along
    /// the ray (t_s = tRet + int ds'/(c + v.s_hat)) and each mass's flow taken at its position at t_s.
    /// </summary>
    private static double AsymmetricDelayLocal(History h, int recvBase, int partnerBase,
        double receiverMass, double partnerMass, double recvX, double recvY, double fromX, double fromY,
        double tRet, int samples = DelayQuadratureSamples, double coreFactor = CoreFactor)
    {
        double sx = recvX - fromX, sy = recvY - fromY;
        double d = Math.Sqrt(sx * sx + sy * sy);
        if (d <= 1e-300) return 0.0;
        double ux = sx / d, uy = sy / d;
        double step = d / samples;
        double sum = 0.0, tAcc = 0.0;
        int lo = 0;
        for (int k = 0; k < samples; k++)
        {
            double s = (k + 0.5) * step;
            double x = fromX + s * ux, y = fromY + s * uy;
            double tk = tRet + tAcc;
            double rx = InterpMono(h, recvBase, tk, ref lo), ry = InterpMono(h, recvBase + 1, tk, ref lo);
            double px = InterpMono(h, partnerBase, tk, ref lo), py = InterpMono(h, partnerBase + 1, tk, ref lo);
            double vdot = 0.0;
            double dx = x - rx, dy = y - ry;
            double rr = Math.Sqrt(dx * dx + dy * dy);
            if (rr > 1e-300) vdot -= FlowSpeed(receiverMass, rr, coreFactor) * (dx * ux + dy * uy) / rr;
            dx = x - px; dy = y - py;
            double rp = Math.Sqrt(dx * dx + dy * dy);
            if (rp > 1e-300) vdot -= FlowSpeed(partnerMass, rp, coreFactor) * (dx * ux + dy * uy) / rp;
            double integrand = 1.0 / (1.0 + vdot);
            sum += integrand;
            tAcc += step * integrand;
        }
        return sum * step;
    }

    private static (double X, double Y) PartnerPosition(Mode mode, History h, int partnerBase,
        double xi, double yi, double t, double delay)
    {
        double tRet = t - delay;
        double xr = h.Interp(partnerBase, tRet), yr = h.Interp(partnerBase + 1, tRet);
        if (mode == Mode.RetardedNaive) return (xr, yr);
        double vx = h.Interp(partnerBase + 2, tRet), vy = h.Interp(partnerBase + 3, tRet);
        double xe = xr + vx * delay, ye = yr + vy * delay;
        if (mode == Mode.RetardedLinear) return (xe, ye);
        double ax = h.Interp(partnerBase + 4, tRet), ay = h.Interp(partnerBase + 5, tRet);
        return (xe + 0.5 * ax * delay * delay, ye + 0.5 * ay * delay * delay);
    }

    private static G08bModeRow RunOrbit(string caseName, double m1, double m2, double d, int orbits,
        Mode mode, DelayModel delayModel)
    {
        double mTot = m1 + m2;
        double omega = Math.Sqrt(mTot / (d * d * d));
        double period = 2.0 * Math.PI / omega;
        double dt = period / StepsPerOrbit;
        int totalSteps = orbits * StepsPerOrbit;

        var y = new double[8];
        y[0] = m2 / mTot * d; y[1] = 0.0; y[2] = 0.0; y[3] = omega * m2 / mTot * d;
        y[4] = -m1 / mTot * d; y[5] = 0.0; y[6] = 0.0; y[7] = -omega * m1 / mTot * d;

        // pre-fill covers the largest look-back of the asymmetric delay (1.6 d for the 0.45/0.05 pair)
        int nPre = (int)Math.Ceiling((2.0 * d + 5.0) / dt);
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

        double delay1 = 0.0, delay2 = 0.0;
        void ComputeDelays(double tt, double[] s)
        {
            delay1 = SolveDelay(delayModel, hist, 1, 7, m1, m2, s[0], s[1], tt, s[4], s[5]);
            delay2 = SolveDelay(delayModel, hist, 7, 1, m2, m1, s[4], s[5], tt, s[0], s[1]);
        }
        void DerivRet(double tt, double[] s, double[] dy)
        {
            var p2 = PartnerPosition(mode, hist, 7, s[0], s[1], tt, delay1);
            var p1 = PartnerPosition(mode, hist, 1, s[4], s[5], tt, delay2);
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
        double delaySum = 0.0, delaySum2 = 0.0; int delayCount = 0;

        for (int n = 0; n < totalSteps; n++)
        {
            ComputeDelays(t, y);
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

            if (t >= 0.05 * period && t <= 0.15 * period)
            {
                var p2 = PartnerPosition(mode, hist, 7, y[0], y[1], t, delay1);
                double fx = m2 * (p2.X - y[0]), fy = m2 * (p2.Y - y[1]);
                double rx = y[4] - y[0], ry = y[5] - y[1];
                double rn = Math.Sqrt(rx * rx + ry * ry);
                rx /= rn; ry /= rn;
                double fRad = fx * rx + fy * ry;
                double fTan = fx * ry - fy * rx;               // t-hat = (ry, -rx), along body 1's motion
                if (Math.Abs(fRad) > 1e-300) { tangSum += fTan / fRad; tangCount++; }
                delaySum += delay1; delaySum2 += delay2; delayCount++;
            }
        }

        double aEnd = SemiMajor(y);
        double comDrift = Math.Sqrt(
            Math.Pow(m1 * y[0] + m2 * y[4] - comX0, 2) + Math.Pow(m1 * y[1] + m2 * y[5] - comY0, 2));
        double meanDelay = delayCount > 0 ? delaySum / delayCount : 0.0;
        double meanDelay2 = delayCount > 0 ? delaySum2 / delayCount : 0.0;

        return new G08bModeRow(caseName, mode.ToString(), delayModel.ToString(), m1, m2, d,
            meanDelay, meanDelay / d, meanDelay2, meanDelay2 / d, periodMeasured, period,
            a0, aAt1, aEnd, aAt1 / a0 - 1.0, (aEnd - a0) / a0 / orbits,
            comDrift, Energy(y) - e0, AngMom(y) - l0,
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

    public static G08bResult Run()
    {
        var result = new G08bResult();

        // ---- Task 1: static one-way delay table (flat vs asymmetric), d = 20..160 r_s ----
        double[] separations = { 20.0, 40.0, 80.0, 160.0 };
        var delays = new List<G08bDelayRow>();
        foreach (var (name, m1, m2) in new[] { ("equal", 0.25, 0.25), ("asymmetric", 0.45, 0.05) })
            foreach (double d in separations)
                delays.Add(StaticDelay(name, m1, m2, d));
        result.Delays = delays.ToArray();

        // core-radius sensitivity at d = 20 r_s (r0 = 1.6 / 2.0 / 3.0 r_s)
        var sens = new List<G08bDelayRow>();
        foreach (var (name, m1, m2) in new[] { ("equal", 0.25, 0.25), ("asymmetric", 0.45, 0.05) })
            foreach (double cf in new[] { 3.2, 4.0, 6.0 })
                sens.Add(StaticDelay(name, m1, m2, SeparationDefault, cf));
        result.CoreSensitivity = sens.ToArray();

        // ---- Task 2a: two-body orbit, d = 20 r_s, 10 orbits, flat vs asymmetric delay ----
        var modes = new List<G08bModeRow>();
        foreach (var (name, m1, m2) in new[] { ("equal", 0.25, 0.25), ("asymmetric", 0.45, 0.05) })
            foreach (Mode mode in new[] { Mode.RetardedNaive, Mode.RetardedLinear, Mode.RetardedAccel })
                foreach (DelayModel dm in new[] { DelayModel.Flat, DelayModel.Asymmetric })
                    modes.Add(RunOrbit(name, m1, m2, SeparationDefault, OrbitsPerCase, mode, dm));
        result.Modes = modes.ToArray();

        // ---- Task 2b: v/c scaling sweep, equal masses, 1 orbit ----
        var scaling = new List<G08bScalingRow>();
        var eps = new double[separations.Length];
        var ftFlat = new Dictionary<string, double[]>();
        var ftAsym = new Dictionary<string, double[]>();
        var drFlat = new Dictionary<string, double[]>();
        var drAsym = new Dictionary<string, double[]>();
        var fracAsym = new double[separations.Length];
        foreach (Mode mode in new[] { Mode.RetardedNaive, Mode.RetardedLinear, Mode.RetardedAccel })
        {
            string key = mode.ToString();
            ftFlat[key] = new double[separations.Length]; ftAsym[key] = new double[separations.Length];
            drFlat[key] = new double[separations.Length]; drAsym[key] = new double[separations.Length];
        }
        for (int i = 0; i < separations.Length; i++)
        {
            double d = separations[i];
            double m1 = 0.25, m2 = 0.25;
            eps[i] = Math.Sqrt((m1 + m2) / d);
            foreach (Mode mode in new[] { Mode.RetardedNaive, Mode.RetardedLinear, Mode.RetardedAccel })
            {
                string key = mode.ToString();
                foreach (DelayModel dm in new[] { DelayModel.Flat, DelayModel.Asymmetric })
                {
                    var r = RunOrbit("equal", m1, m2, d, 1, mode, dm);
                    scaling.Add(new G08bScalingRow(d, eps[i], key, dm.ToString(),
                        r.MeanDelayFraction, r.TangentialOverRadial, r.DriftPerOrbit1));
                    if (dm == DelayModel.Flat)
                    {
                        ftFlat[key][i] = r.TangentialOverRadial; drFlat[key][i] = r.DriftPerOrbit1;
                    }
                    else
                    {
                        ftAsym[key][i] = r.TangentialOverRadial; drAsym[key][i] = r.DriftPerOrbit1;
                        if (mode == Mode.RetardedNaive) fracAsym[i] = r.MeanDelayFraction;
                    }
                }
            }
        }
        result.Scaling = scaling.ToArray();
        result.SlopeDelayFractionAsym = LogSlope(eps, fracAsym);
        result.SlopeFtNaiveFlat = LogSlope(eps, ftFlat["RetardedNaive"]);
        result.SlopeFtLinearFlat = LogSlope(eps, ftFlat["RetardedLinear"]);
        result.SlopeFtAccelFlat = LogSlope(eps, ftFlat["RetardedAccel"]);
        result.SlopeFtNaiveAsym = LogSlope(eps, ftAsym["RetardedNaive"]);
        result.SlopeFtLinearAsym = LogSlope(eps, ftAsym["RetardedLinear"]);
        result.SlopeFtAccelAsym = LogSlope(eps, ftAsym["RetardedAccel"]);
        result.SlopeDrNaiveFlat = LogSlope(eps, drFlat["RetardedNaive"]);
        result.SlopeDrLinearFlat = LogSlope(eps, drFlat["RetardedLinear"]);
        result.SlopeDrAccelFlat = LogSlope(eps, drFlat["RetardedAccel"]);
        result.SlopeDrNaiveAsym = LogSlope(eps, drAsym["RetardedNaive"]);
        result.SlopeDrLinearAsym = LogSlope(eps, drAsym["RetardedLinear"]);
        result.SlopeDrAccelAsym = LogSlope(eps, drAsym["RetardedAccel"]);
        return result;
    }
}
