using Gflux.Core.Integrators;

namespace Gflux.Core.Experiments;

/// <summary>One time-domain configuration: ringdown peak, echo peak, delay, amplitude ratio and residuals.</summary>
public sealed record G05EchoRow(string Case, double CoreRadius, int Ell, string InnerBoundary,
    bool EchoDetected, double MainPeakTime, double MainPeakEnvelope,
    double PreEchoDeviation, double EchoPeakTime, double EchoDelay, double AnalyticRoundTrip,
    double DelayRelError, double EchoAmplitudeRatio, double TailEnvelopeAt80, double GrTailEnvelopeAt80,
    int Steps, double EnergyDrift);

/// <summary>Horizonless regular core (r0 = 2 r_s): prompt reflected pulse through the regular centre.</summary>
public sealed record G05HorizonlessRow(int Ell, double GrMainTime, double GrMainAmp, double CoreMainTime,
    double CoreMainAmp, double AmplitudeRatio, double CoreTailAt120, double GrTailAt120, double TortoiseToCentre);

public sealed class G05Result
{
    public double H, Dt, TMax, Sigma, RInit, RObs, XInit, XObs;
    public int Subsample = 4;

    public double[] Time = Array.Empty<double>();
    public double[] PsiGrL2 = Array.Empty<double>();
    public double[] PsiMirror1001 = Array.Empty<double>();
    public double[] PsiMirror105 = Array.Empty<double>();
    public double[] PsiMirror120 = Array.Empty<double>();
    public double[] PsiMirror150 = Array.Empty<double>();
    public double[] PsiAsIs1001 = Array.Empty<double>();
    public double[] PsiHorizonlessL2 = Array.Empty<double>();
    public double[] PsiGrL0 = Array.Empty<double>();
    public double[] PsiMirror1001L0 = Array.Empty<double>();
    public double[] PsiHorizonlessL0 = Array.Empty<double>();

    public G05EchoRow[] Rows = Array.Empty<G05EchoRow>();
    public G05HorizonlessRow[] Horizonless = Array.Empty<G05HorizonlessRow>();

    public double MainPeakTimeGrL2, MainPeakAmpGrL2;
    public double LogSlopeMeasured, LogSlopeAnalytic = -2.0;
    public double TortoiseDiffMeasured, TortoiseDiffAnalytic;
    public double StabilityDrift;
    public int StabilitySteps;
}

/// <summary>
/// G05_HorizonEchoes — time-domain scalar waves on the G04 effective backgrounds.
///
/// Background: the flow v(r) (c = 1) defines the static metric ds^2 = -(1-v^2)dt^2 + dr^2/(1-v^2) + r^2 dOmega^2
/// (the diagonal form of the GP acoustic metric), tortoise coordinate dr_* = dr/(1-v^2) and the
/// Regge-Wheeler-type potential  V_l(r) = (1-v^2) [ l(l+1)/r^2 + (d/dr)(1-v^2)/r ].
/// Exterior of every core (r >= r_0): v^2 = 1/r (the G04 profile), so V_l is the Schwarzschild potential and
/// r_*(r) = r + ln(r - 1) (r_s = 1). Inside the uniform-density G04 core: v^2 = 3M/r_0 - M r^2/r_0^3.
///
/// Models:
///   GrHorizon       — Schwarzschild, purely ingoing at the horizon (upwind absorbing inner boundary);
///   ReflectingCore  — core boundary r = r_0 is a mirror (Dirichlet) : the echo cavity model;
///   AsIsCore        — the G04 core as it is: for r_0 < 1.5 r_s the core contains a horizon at
///                     r_h = r_0 sqrt(3 - 2 r_0) (v = c there), ingoing boundary; the core-interior potential
///                     between r_h and r_0 is included;
///   HorizonlessCore — r_0 = 2 r_s: v^2 < 1 everywhere, regular centre r = 0 (Dirichlet psi = 0), full interior.
///
/// The wave equation psi_tt = psi_xx - V psi is integrated with the leapfrog scheme on a uniform x = r_* grid
/// (h = 0.05, dt = 0.02), a Gaussian pulse sigma = 1 launched at r_init = 8 r_s moving inward, psi(t)
/// recorded at r_obs = 30 r_s. Echo diagnostics use the difference D(t) = psi_core(t) - psi_GR(t) and its
/// Hilbert envelope; the cavity round trip is 2 int_{r_0}^{r_ph} dr/(1-v^2) = 2 [x(1.5) - x(r_0)].
/// </summary>
public static class G05_HorizonEchoes
{
    public const double Rs = 1.0;
    public const double H = 0.05;
    public const double Dt = 0.02;
    public const double TMax = 200.0;
    public const double Sigma = 1.0;
    public const double RInit = 8.0;
    public const double RObs = 30.0;
    public const double XMax = 100.0;
    public const double GrXMin = -60.0;
    public const double PhotonSphere = 1.5;
    public const double HorizonlessRadius = 2.0;
    public const double EchoThreshold = 0.15;
    /// <summary>Echo search window end: before the first reflection from the outer x = 100 boundary returns (~166).</summary>
    public const double EchoWindow = 120.0;

    private enum EchoModel { GrHorizon, ReflectingCore, AsIsCore, HorizonlessCore }

    // ------------------------------------------------------------------------------------------------
    // geometry helpers
    // ------------------------------------------------------------------------------------------------

    /// <summary>Exterior Schwarzschild tortoise coordinate x = r + ln(r - 1) (r_s = 1).</summary>
    public static double XOfR(double r) => r + Math.Log(r - 1.0);

    /// <summary>Inverse of XOfR by Newton iteration on delta = r - 1.</summary>
    public static double ROfX(double x)
    {
        if (x < -5.0) return 1.0 + Math.Exp(x - 1.0);
        if (x < 2.0)
        {
            double d = Math.Exp(x - 1.0);
            for (int i = 0; i < 60; i++)
            {
                double f = 1.0 + d + Math.Log(d) - x;
                d -= f / (1.0 + 1.0 / d);
            }
            return 1.0 + d;
        }
        double lo = 1.0, hi = x + 10.0;
        for (int i = 0; i < 100; i++)
        {
            double mid = 0.5 * (lo + hi);
            if (mid + Math.Log(mid - 1.0) < x) lo = mid; else hi = mid;
        }
        return 0.5 * (lo + hi);
    }

    /// <summary>Schwarzschild Regge-Wheeler potential V_l = (1-1/r)[l(l+1)/r^2 + 1/r^3].</summary>
    public static double ExteriorPotential(double r, int ell)
        => (1.0 - 1.0 / r) * (ell * (ell + 1) / (r * r) + 1.0 / (r * r * r));

    private static double Atanh(double y) => 0.5 * Math.Log((1.0 + y) / (1.0 - y));

    // ------------------------------------------------------------------------------------------------
    // solver setup for one case
    // ------------------------------------------------------------------------------------------------

    private sealed record CaseRun(double[] Time, double[] Obs, double[] Env, double EnergyDrift, int Steps, double XObs);

    private static CaseRun Solve(EchoModel model, double r0, int ell, bool closed = false)
    {
        // x grid increasing with index: index 0 = inner boundary (horizon / centre / mirror), n-1 = outer boundary
        double xMin, xMax;
        bool innerAbsorbing;
        switch (model)
        {
            case EchoModel.HorizonlessCore:
                {
                    double xc = HorizonlessRadius - Math.PI;
                    int m = (int)Math.Round((XMax - xc) / H);
                    xMin = xc;
                    xMax = xc + m * H;
                    innerAbsorbing = false;
                    break;
                }
            case EchoModel.ReflectingCore:
                {
                    double xr = XOfR(r0);
                    int m = (int)Math.Floor((XMax - xr) / H);
                    xMin = XMax - m * H;              // >= x(r0): the mirror stays outside the core
                    xMax = XMax;
                    innerAbsorbing = false;
                    break;
                }
            default:
                {
                    int m = (int)Math.Ceiling((XMax - GrXMin) / H);
                    xMin = XMax - m * H;
                    xMax = XMax;
                    innerAbsorbing = model == EchoModel.GrHorizon || model == EchoModel.AsIsCore;
                    break;
                }
        }
        int n = (int)Math.Round((xMax - xMin) / H) + 1;
        var x = new double[n];
        for (int i = 0; i < n; i++) x[i] = xMin + i * H;
        double xr0 = XOfR(r0);

        var v = new double[n];
        for (int i = 0; i < n; i++)
        {
            double xi = x[i];
            if (model == EchoModel.HorizonlessCore && xi < HorizonlessRadius)
            {
                double r = HorizonlessRadius * Math.Tan((xi - HorizonlessRadius + Math.PI) / 4.0);
                double f = 0.25 + r * r / 16.0;
                v[i] = f * (ell * (ell + 1) / (r * r) + 0.125);
            }
            else if (model == EchoModel.AsIsCore && xi < xr0)
            {
                double b = 0.5 / (r0 * r0 * r0);
                double r;
                if (r0 < 1.5)
                {
                    double rh = r0 * Math.Sqrt(3.0 - 2.0 * r0);
                    double arg = Atanh(rh / r0) + b * rh * (xr0 - xi);
                    r = rh / Math.Tanh(arg);
                }
                else
                {
                    r = 1.0 / (1.0 / r0 + b * (xr0 - xi));
                }
                double f = 1.0 - 1.5 / r0 + 0.5 * r * r / (r0 * r0 * r0);
                double fp = r / (r0 * r0 * r0);
                v[i] = f * (ell * (ell + 1) / (r * r) + fp / r);
            }
            else
            {
                v[i] = ExteriorPotential(ROfX(xi), ell);
            }
        }

        double xInit = XOfR(RInit);
        var psi0 = new double[n];
        var psi1 = new double[n];
        for (int i = 0; i < n; i++)
        {
            psi0[i] = Math.Exp(-0.5 * Math.Pow((x[i] - xInit) / Sigma, 2));
            psi1[i] = Math.Exp(-0.5 * Math.Pow((x[i] - xInit + Dt) / Sigma, 2));
        }
        int iObs = (int)Math.Round((XOfR(RObs) - xMin) / H);
        double xObsGrid = xMin + iObs * H;

        var run = RadialWave1D.Run(v, H, Dt, psi0, psi1, iObs, closed ? false : innerAbsorbing, TMax, true, !closed);
        return new CaseRun(run.Time, run.Observed, RadialWave1D.HilbertEnvelope(run.Observed), run.EnergyDrift, run.Steps, xObsGrid);
    }

    private static (double T, double A) Peak(double[] time, double[] env, double t0, double t1)
    {
        int i0 = Math.Max(0, (int)Math.Round(t0 / Dt));
        int i1 = Math.Min(env.Length - 1, (int)Math.Round(t1 / Dt));
        int best = i0;
        for (int i = i0; i <= i1; i++) if (env[i] > env[best]) best = i;
        return (time[best], env[best]);
    }

    private static double ValueAt(double[] time, double[] y, double t)
    {
        int i = (int)Math.Round(t / Dt);
        if (i < 0) i = 0;
        if (i >= y.Length) i = y.Length - 1;
        return y[i];
    }

    // ------------------------------------------------------------------------------------------------
    // main run
    // ------------------------------------------------------------------------------------------------

    public static G05Result Run()
    {
        var res = new G05Result
        {
            H = H, Dt = Dt, TMax = TMax, Sigma = Sigma, RInit = RInit, RObs = RObs,
            XInit = XOfR(RInit), XObs = XOfR(RObs),
        };

        // ---- baseline ----
        var gr2 = Solve(EchoModel.GrHorizon, 1.0, 2);
        res.Time = gr2.Time;
        res.PsiGrL2 = gr2.Obs;
        var mainGr = Peak(gr2.Time, gr2.Env, 0.0, 60.0);
        res.MainPeakTimeGrL2 = mainGr.T;
        res.MainPeakAmpGrL2 = mainGr.A;

        var rows = new List<G05EchoRow>();

        // ---- reflecting core (echo cavity) ----
        double[] mirrorRadii = { 1.001, 1.05, 1.2, 1.5 };
        var mirrorPeaks = new List<(double R0, double TEcho)>();
        foreach (double r0 in mirrorRadii)
        {
            var run = Solve(EchoModel.ReflectingCore, r0, 2);
            var diff = new double[run.Obs.Length];
            for (int i = 0; i < diff.Length; i++) diff[i] = run.Obs[i] - gr2.Obs[i];
            var envD = RadialWave1D.HilbertEnvelope(diff);
            var pk = Peak(run.Time, envD, mainGr.T, EchoWindow);
            double pre = 0.0;
            int preEnd = Math.Max(1, (int)Math.Round((pk.T - 8.0) / Dt));
            for (int i = 0; i <= preEnd && i < diff.Length; i++) pre = Math.Max(pre, Math.Abs(diff[i]));

            double analytic = 2.0 * (XOfR(PhotonSphere) - XOfR(r0));
            double delay = pk.T - mainGr.T;
            double ratio = pk.A / mainGr.A;
            rows.Add(new G05EchoRow("reflecting_core", r0, 2, "Dirichlet", ratio > EchoThreshold,
                mainGr.T, mainGr.A, pre, pk.T, delay, analytic,
                analytic > 0 ? Math.Abs(delay - analytic) / analytic : 0.0, ratio,
                ValueAt(run.Time, envD, 80.0), ValueAt(gr2.Time, gr2.Env, 80.0), run.Steps, run.EnergyDrift));
            mirrorPeaks.Add((r0, pk.T));

            if (Math.Abs(r0 - 1.001) < 1e-9) res.PsiMirror1001 = run.Obs;
            else if (Math.Abs(r0 - 1.05) < 1e-9) res.PsiMirror105 = run.Obs;
            else if (Math.Abs(r0 - 1.2) < 1e-9) res.PsiMirror120 = run.Obs;
            else if (Math.Abs(r0 - 1.5) < 1e-9) res.PsiMirror150 = run.Obs;
        }

        // ---- G04 core as it is (horizon inside the core for r0 < 1.5) ----
        foreach (double r0 in mirrorRadii)
        {
            var run = Solve(EchoModel.AsIsCore, r0, 2);
            var diff = new double[run.Obs.Length];
            for (int i = 0; i < diff.Length; i++) diff[i] = run.Obs[i] - gr2.Obs[i];
            var envD = RadialWave1D.HilbertEnvelope(diff);
            var pk = Peak(run.Time, envD, mainGr.T, EchoWindow);
            double pre = 0.0;
            int preEnd = Math.Max(1, (int)Math.Round((pk.T - 8.0) / Dt));
            for (int i = 0; i <= preEnd && i < diff.Length; i++) pre = Math.Max(pre, Math.Abs(diff[i]));
            double analytic = 2.0 * (XOfR(PhotonSphere) - XOfR(r0));
            double ratio = pk.A / mainGr.A;
            rows.Add(new G05EchoRow("G04_core_as_is", r0, 2, "ingoing horizon (inside core)", ratio > EchoThreshold,
                mainGr.T, mainGr.A, pre, pk.T, pk.T - mainGr.T, analytic,
                analytic > 0 ? Math.Abs(pk.T - mainGr.T - analytic) / analytic : 0.0, ratio,
                ValueAt(run.Time, envD, 80.0), ValueAt(gr2.Time, gr2.Env, 80.0), run.Steps, run.EnergyDrift));
            if (Math.Abs(r0 - 1.001) < 1e-9) res.PsiAsIs1001 = run.Obs;
        }

        // ---- tortoise / log-divergence checks on the reflecting-core peaks ----
        // slope of t_echo against x(r0) = r0 + ln(r0 - 1) : analytic -2
        int np = mirrorPeaks.Count;
        double mx = 0, my = 0;
        for (int i = 0; i < np; i++) { mx += XOfR(mirrorPeaks[i].R0); my += mirrorPeaks[i].TEcho; }
        mx /= np; my /= np;
        double sxy = 0, sxx = 0;
        for (int i = 0; i < np; i++)
        {
            double dx = XOfR(mirrorPeaks[i].R0) - mx, dy = mirrorPeaks[i].TEcho - my;
            sxy += dx * dy; sxx += dx * dx;
        }
        res.LogSlopeMeasured = sxy / sxx;
        res.TortoiseDiffMeasured = mirrorPeaks[0].TEcho - mirrorPeaks[1].TEcho;
        res.TortoiseDiffAnalytic = 2.0 * (XOfR(mirrorPeaks[1].R0) - XOfR(mirrorPeaks[0].R0));

        // ---- horizonless regular core r0 = 2 r_s ----
        var hloss = new List<G05HorizonlessRow>();
        foreach (int ell in new[] { 2, 0 })
        {
            var gr = ell == 2 ? gr2 : Solve(EchoModel.GrHorizon, 1.0, 0);
            var core = Solve(EchoModel.HorizonlessCore, HorizonlessRadius, ell);
            var mainGrE = Peak(gr.Time, gr.Env, 0.0, 120.0);
            var mainCore = Peak(core.Time, core.Env, 0.0, 120.0);
            double tortoiseToCentre = HorizonlessRadius - (HorizonlessRadius - Math.PI);   // x(2) - x(0) = pi
            hloss.Add(new G05HorizonlessRow(ell, mainGrE.T, mainGrE.A, mainCore.T, mainCore.A,
                mainCore.A / mainGrE.A, ValueAt(core.Time, core.Env, 120.0), ValueAt(gr.Time, gr.Env, 120.0),
                tortoiseToCentre));
            if (ell == 2) { res.PsiHorizonlessL2 = core.Obs; }
            else { res.PsiGrL0 = gr.Obs; res.PsiHorizonlessL0 = core.Obs; }
            if (ell == 0)
            {
                var m0 = Solve(EchoModel.ReflectingCore, 1.001, 0);
                res.PsiMirror1001L0 = m0.Obs;
                // record the ell=0 reflecting-core echo as an extra row
                var diff0 = new double[m0.Obs.Length];
                for (int i = 0; i < diff0.Length; i++) diff0[i] = m0.Obs[i] - gr.Obs[i];
                var env0 = RadialWave1D.HilbertEnvelope(diff0);
                var pk0 = Peak(m0.Time, env0, mainGrE.T, EchoWindow);
                double analytic0 = 2.0 * (XOfR(PhotonSphere) - XOfR(1.001));
                double ratio0 = pk0.A / mainGrE.A;
                rows.Add(new G05EchoRow("reflecting_core", 1.001, 0, "Dirichlet", ratio0 > EchoThreshold,
                    mainGrE.T, mainGrE.A, 0.0, pk0.T, pk0.T - mainGrE.T, analytic0,
                    Math.Abs(pk0.T - mainGrE.T - analytic0) / analytic0, ratio0,
                    ValueAt(m0.Time, env0, 80.0), ValueAt(gr.Time, gr.Env, 80.0), m0.Steps, m0.EnergyDrift));
            }
        }
        res.Horizonless = hloss.ToArray();
        res.Rows = rows.ToArray();

        // ---- numerical stability / energy conservation: closed cavity (Dirichlet at both ends) ----
        var closed = Solve(EchoModel.GrHorizon, 1.0, 2, closed: true);
        res.StabilityDrift = closed.EnergyDrift;
        res.StabilitySteps = closed.Steps;

        return res;
    }
}
