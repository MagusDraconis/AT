using System.Globalization;

namespace Gflux.Core.Experiments;

public sealed record G21BulletRow(string Regime, double TauMyr, double PeakLeftX, double PeakRightX,
    double GasLeftX, double GasRightX, double GalaxyLeftX, double GalaxyRightX,
    double OffsetGasLeft, double OffsetGasRight, double OffsetGalaxyLeft, double OffsetGalaxyRight,
    double InfoOverBarLeft, double InfoOverBarRight, double MLensOverBarLeft, double MLensOverBarRight,
    string Note);

public sealed record G21SuperpositionRow(double Time, double ProbeI, double PhaseCausal, double PhaseInstant,
    double ProbeRhoInstant, double ProbeCrossTerm);

public sealed class G21Result
{
    // Task 1 — Bullet cluster with dynamical information field
    public double CollisionTimeMyr = G21_InformationFieldDynamics.CollisionTimeMyr;
    public double CrossingSpeedKpcPerMyr = G21_InformationFieldDynamics.CrossingSpeedKpcPerMyr;
    public double TauCausalMyr = G21_InformationFieldDynamics.TauCausalMyr;
    public double[] SlowTaus = G21_InformationFieldDynamics.SlowTaus;
    public G21BulletRow[] BulletRows = Array.Empty<G21BulletRow>();
    public double GasLeftX = G21_InformationFieldDynamics.GasLeftX;
    public double GasRightX = G21_InformationFieldDynamics.GasRightX;
    public double GalaxyLeftX = G21_InformationFieldDynamics.GalaxyLeftX;
    public double GalaxyRightX = G21_InformationFieldDynamics.GalaxyRightX;

    // Task 2 — microscopic two-branch superposition
    public double L = G21_InformationFieldDynamics.MicroL;
    public double C = G21_InformationFieldDynamics.MicroC;
    public double TShare = G21_InformationFieldDynamics.MicroTShare;
    public double TArrival = G21_InformationFieldDynamics.MicroTArrival;
    public double MicroSigma = G21_InformationFieldDynamics.MicroSigma;
    public double ProbeRhoInstant, ProbeCrossTerm, ProbeCrossFraction;
    public double ProbeCausalI_Before, ProbeCausalI_BeforeTShare, ProbeCausalI_AfterTShare;
    public double PhaseCausalBefore, PhaseCausalBeforeTShare, PhaseCausalAfterTShare;
    public double PhaseInstantBefore, PhaseInstantBeforeTShare, PhaseInstantAfterTShare;
    public double PhiInstantProbe;
    public double LinearityResidualCausal, InstantCrossIntegral;
    public G21SuperpositionRow[] Superposition = Array.Empty<G21SuperpositionRow>();
}

/// <summary>
/// G21_InformationFieldDynamics — promoting information I(x,t) to an independent dynamical field.
///
/// Task 1 — 1D Bullet Cluster collision (same Plummer geometry/profiles as G18 along y=0):
///   initial t=0 pre-collision alignment: main gas+galaxies at x=-100 kpc, bullet at x=+50 kpc;
///   collision reaches t_coll=150 Myr at main gas -200 / galaxies -400 and bullet gas +150 / galaxies +350
///   (galaxies move 300 kpc at 2.0 kpc/Myr, gas is slowed and moves 100 kpc at 0.667 kpc/Myr).
///   (1) causal c-propagation / fast relaxation tau=L/c=0.65 Myr (L=200 kpc, c=0.3066 kpc/Myr);
///   (2) slow relaxation tau dI/dt + I = rho_bar for tau=10,100,300 Myr;
///   (3) collisionless comoving information component: I(x,0)=5 rho_bar(x,0), advected rigidly with the
///       collisionless galaxy velocity (no ram-pressure drag), lensing source = rho_bar + I.
/// 1D relaxation is solved with implicit Euler on dx=1 kpc, dt=0.05 Myr; peaks by parabolic interpolation;
/// aperture mass ratios integrated over |x-x_gal|<500 kpc.
///
/// Task 2 — microscopic two-branch superposition on a 1D time-budget lattice (c=1, h=0.1, dt=0.05):
///   psi=(psi_A+psi_B)/sqrt(2), Gaussian branches at x_A=-L, x_B=+L (L=4, sigma=1.2), t_share=2L/c=8.
///   Model 1 instantaneous mean-field: alpha(x) couples immediately to total |psi(x)|^2 (includes
///   interference cross term Re(psi_A^* psi_B)); probe at x=0 sees the instantaneous 1D Poisson potential
///   Phi_inst = (1/2) int |x-x'| |psi(x')|^2 dx' from t=0.
///   Model 2 causal information field: d_t^2 I - c^2 d_x^2 I = s rho with zero initial conditions;
///   the probe at x=0 receives waves after L/c=4 and both branch contributions overlap by t_share=8.
///   The wave equation is linear in its source; the causal branch superposition residual is measured and
///   compared with the instantaneous interference cross term at the probe.
/// </summary>
public static class G21_InformationFieldDynamics
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public const double CollisionTimeMyr = 150.0;
    public const double CrossingSpeedKpcPerMyr = 2.0;       // 2000 km/s ~ 2.0 kpc/Myr
    public const double LScaleKpc = 200.0;
    public const double CKpcPerMyr = 306.6;                 // c = 306.6 kpc/Myr
    public static readonly double TauCausalMyr = LScaleKpc / CKpcPerMyr;  // 0.652 Myr
    public static readonly double[] SlowTaus = { 10.0, 100.0, 300.0 };
    public const double GasLeftX = -200.0, GasRightX = 150.0;
    public const double GalaxyLeftX = -400.0, GalaxyRightX = 350.0;

    // initial centres (t=0 pre-collision alignment)
    private const double InitMainX = -100.0, InitBulletX = 50.0;

    private static readonly (double M, double A, double X0, double X1)[] Gas =
    {
        (1.2e14, 150.0, InitMainX, GasLeftX),
        (6.0e13, 100.0, InitBulletX, GasRightX),
    };
    private static readonly (double M, double A, double X0, double X1)[] Galaxy =
    {
        (2.0e13, 120.0, InitMainX, GalaxyLeftX),
        (1.0e13, 90.0, InitBulletX, GalaxyRightX),
    };

    // ----- Task 1 helpers -----

    private static double Profile(double x, double m, double a, double xc)
    {
        double dx = x - xc, q = dx * dx + a * a;
        return m * a * a / (Math.PI * q * q);              // G18 Sigma(x, y=0)
    }

    private static double SourceBaryon(double x, double t)
    {
        double f = t / CollisionTimeMyr;
        double s = 0.0;
        foreach (var c in Gas) s += Profile(x, c.M, c.A, c.X0 + (c.X1 - c.X0) * f);
        foreach (var c in Galaxy) s += Profile(x, c.M, c.A, c.X0 + (c.X1 - c.X0) * f);
        return s;
    }

    private static double BaryonAtFinal(double x) => SourceBaryon(x, CollisionTimeMyr);

    private static double[] SampleSource(double t, double[] xs)
    {
        var a = new double[xs.Length];
        for (int i = 0; i < xs.Length; i++) a[i] = SourceBaryon(xs[i], t);
        return a;
    }

    private static double PeakX(double[] xs, double[] y, double lo, double hi)
    {
        int best = -1;
        double bestV = double.NegativeInfinity;
        for (int i = 0; i < xs.Length; i++)
            if (xs[i] >= lo && xs[i] <= hi && y[i] > bestV) { bestV = y[i]; best = i; }
        if (best <= 0 || best >= xs.Length - 1) return xs[best];
        // parabolic refinement through three points
        double x1 = xs[best - 1], x2 = xs[best], x3 = xs[best + 1];
        double y1 = y[best - 1], y2 = y[best], y3 = y[best + 1];
        double den = (x1 - x2) * (x1 - x3) * (x2 - x3);
        double A = (x3 * (y2 - y1) + x2 * (y1 - y3) + x1 * (y3 - y2)) / den;
        double B = (x3 * x3 * (y1 - y2) + x2 * x2 * (y3 - y1) + x1 * x1 * (y2 - y3)) / den;
        if (Math.Abs(A) < 1e-300) return x2;
        return -B / (2.0 * A);
    }

    private static double Integrate(double[] xs, double[] y, double cx, double radius)
    {
        double s = 0.0;
        for (int i = 0; i < xs.Length - 1; i++)
        {
            double xa = xs[i], xb = xs[i + 1];
            if (xa < cx - radius || xb > cx + radius) continue;
            s += 0.5 * (y[i] + y[i + 1]) * (xb - xa);
        }
        return s;
    }

    private static double[] Relax(double tau, double[] xs, double dt = 0.05)
    {
        int steps = (int)Math.Round(CollisionTimeMyr / dt);
        var I = SampleSource(0.0, xs);
        double w = dt / tau;
        for (int n = 1; n <= steps; n++)
        {
            double t = n * dt;
            for (int i = 0; i < xs.Length; i++)
            {
                double rho = SourceBaryon(xs[i], t);
                I[i] = (I[i] + w * rho) / (1.0 + w);
            }
        }
        return I;
    }

    private static double[] CollisionlessInfo(double[] xs)
    {
        // I(x,0)=5 * initial subcluster baryon profile, advected rigidly with the galaxy displacement
        var I = new double[xs.Length];
        void AddSubcluster(double mGas, double aGas, double mGal, double aGal, double x0, double xGalFinal)
        {
            double shift = xGalFinal - x0;
            for (int i = 0; i < xs.Length; i++)
            {
                double x = xs[i] - shift;
                double rho = Profile(x, mGas, aGas, x0) + Profile(x, mGal, aGal, x0);
                I[i] += 5.0 * rho;
            }
        }
        AddSubcluster(1.2e14, 150.0, 2.0e13, 120.0, InitMainX, GalaxyLeftX);
        AddSubcluster(6.0e13, 100.0, 1.0e13, 90.0, InitBulletX, GalaxyRightX);
        return I;
    }

    // ----- Task 2 helpers -----

    public const double MicroL = 4.0;
    public const double MicroC = 1.0;
    public const double MicroSigma = 1.2;
    public const double MicroTShare = 2.0 * MicroL / MicroC;
    public const double MicroTArrival = MicroL / MicroC;
    private const double MicroH = 0.1, MicroDt = 0.05, MicroT = 12.0;

    private static double[] WaveField(double[] source)
    {
        int nb = (int)Math.Round(36.0 / MicroH), n = nb + 1;
        var I = new double[n];
        var Ip = new double[n];
        var In = new double[n];
        int steps = (int)Math.Round(MicroT / MicroDt);
        for (int step = 0; step < steps; step++)
        {
            for (int i = 0; i < n; i++)
            {
                double lm = i > 0 ? I[i - 1] : 0.0;
                double rp = i < n - 1 ? I[i + 1] : 0.0;
                double d2 = (lm - 2.0 * I[i] + rp) / (MicroH * MicroH);
                In[i] = 2.0 * I[i] - Ip[i] + MicroDt * MicroDt * (MicroC * MicroC * d2 + source[i]);
            }
            for (int i = 0; i < n; i++) { Ip[i] = I[i]; I[i] = In[i]; }
        }
        return I;
    }

    private static (double[] Ts, double[] ProbeI) WaveProbe(double[] source)
    {
        int nb = (int)Math.Round(36.0 / MicroH), n = nb + 1;
        int mid = (int)Math.Round(18.0 / MicroH);
        var I = new double[n];
        var Ip = new double[n];
        var In = new double[n];
        int steps = (int)Math.Round(MicroT / MicroDt);
        var ts = new List<double>();
        var probe = new List<double>();
        for (int step = 0; step <= steps; step++)
        {
            if (step % 5 == 0) { ts.Add(step * MicroDt); probe.Add(I[mid]); }
            if (step == steps) break;
            for (int i = 0; i < n; i++)
            {
                double lm = i > 0 ? I[i - 1] : 0.0;
                double rp = i < n - 1 ? I[i + 1] : 0.0;
                double d2 = (lm - 2.0 * I[i] + rp) / (MicroH * MicroH);
                In[i] = 2.0 * I[i] - Ip[i] + MicroDt * MicroDt * (MicroC * MicroC * d2 + source[i]);
            }
            for (int i = 0; i < n; i++) { Ip[i] = I[i]; I[i] = In[i]; }
        }
        return (ts.ToArray(), probe.ToArray());
    }

    private static double Trapz(double[] t, double[] y, double tMax)
    {
        double s = 0.0;
        for (int i = 0; i < t.Length - 1; i++)
        {
            if (t[i] >= tMax) break;
            double t1 = t[i], t2 = Math.Min(t[i + 1], tMax);
            double f = (t2 - t1) / (t[i + 1] - t[i]);
            double y2 = y[i] + f * (y[i + 1] - y[i]);
            s += 0.5 * (y[i] + y2) * (t2 - t1);
        }
        return s;
    }

    public static G21Result Run()
    {
        var result = new G21Result();

        // ================= Task 1 — Bullet cluster =================
        int nGrid = 1601;
        var xs = new double[nGrid];
        for (int i = 0; i < nGrid; i++) xs[i] = -800.0 + i * 1.0;
        var barFinal = SampleSource(CollisionTimeMyr, xs);
        var Icol = CollisionlessInfo(xs);
        var lensCol = new double[nGrid];
        for (int i = 0; i < nGrid; i++) lensCol[i] = barFinal[i] + Icol[i];

        double barPeakL = PeakX(xs, barFinal, -700, -20), barPeakR = PeakX(xs, barFinal, 20, 700);
        double barIntL = Integrate(xs, barFinal, GalaxyLeftX, 500.0);
        double barIntR = Integrate(xs, barFinal, GalaxyRightX, 500.0);
        double colL = PeakX(xs, lensCol, -700, -20), colR = PeakX(xs, lensCol, 20, 700);
        double colIntL = Integrate(xs, lensCol, GalaxyLeftX, 500.0);
        double colIntR = Integrate(xs, lensCol, GalaxyRightX, 500.0);
        double icolIntL = Integrate(xs, Icol, GalaxyLeftX, 500.0);
        double icolIntR = Integrate(xs, Icol, GalaxyRightX, 500.0);

        var rows = new List<G21BulletRow>();
        void AddRelax(string name, double tau, string note)
        {
            var I = Relax(tau, xs);
            double pl = PeakX(xs, I, -700, -20), pr = PeakX(xs, I, 20, 700);
            double il = Integrate(xs, I, GalaxyLeftX, 500.0) / barIntL;
            double ir = Integrate(xs, I, GalaxyRightX, 500.0) / barIntR;
            rows.Add(new G21BulletRow(name, tau, pl, pr, GasLeftX, GasRightX, GalaxyLeftX, GalaxyRightX,
                pl - GasLeftX, pr - GasRightX, pl - GalaxyLeftX, pr - GalaxyRightX,
                il, ir, il, ir, note));
        }
        AddRelax("causal_c_tau_0.65", TauCausalMyr,
            "fast causal relaxation tau=L/c=0.65 Myr; information peak tracks slowed X-ray gas");
        foreach (double tau in SlowTaus)
            AddRelax($"slow_tau_{tau:0}", tau,
                $"damped relaxation tau dI/dt+I=rho_bar, tau={tau:0} Myr; inertial memory lag");
        rows.Add(new G21BulletRow("collisionless_comoving", 0.0, colL, colR,
            GasLeftX, GasRightX, GalaxyLeftX, GalaxyRightX,
            colL - GasLeftX, colR - GasRightX, colL - GalaxyLeftX, colR - GalaxyRightX,
            icolIntL / barIntL, icolIntR / barIntR,
            colIntL / barIntL, colIntR / barIntR,
            "I(x,0)=5 rho_bar, advected with collisionless galaxies; lensing = rho_bar + I"));
        result.BulletRows = rows.ToArray();

        // ================= Task 2 — microscopic superposition =================
        int nb = (int)Math.Round(36.0 / MicroH), nNodes = nb + 1;
        var xm = new double[nNodes];
        for (int i = 0; i < nNodes; i++) xm[i] = -18.0 + i * MicroH;
        int mid = (int)Math.Round(18.0 / MicroH);
        double[] Gauss(double center)
        {
            var g = new double[nNodes];
            double norm = 0.0;
            for (int i = 0; i < nNodes; i++)
            {
                double dx = xm[i] - center;
                g[i] = Math.Exp(-0.5 * dx * dx / (MicroSigma * MicroSigma));
                norm += g[i] * g[i] * MicroH;
            }
            double inv = 1.0 / Math.Sqrt(norm);
            for (int i = 0; i < nNodes; i++) g[i] *= inv;
            return g;
        }
        var a = Gauss(-MicroL);
        var b = Gauss(MicroL);
        var psi = new double[nNodes];
        for (int i = 0; i < nNodes; i++) psi[i] = (a[i] + b[i]) / Math.Sqrt(2.0);
        var rhoTotal = new double[nNodes];
        var rhoA = new double[nNodes];
        var rhoB = new double[nNodes];
        var rhoSum = new double[nNodes];
        for (int i = 0; i < nNodes; i++)
        {
            rhoTotal[i] = psi[i] * psi[i];
            rhoA[i] = 0.5 * a[i] * a[i];
            rhoB[i] = 0.5 * b[i] * b[i];
            rhoSum[i] = rhoA[i] + rhoB[i];
        }
        result.ProbeRhoInstant = rhoTotal[mid];
        result.ProbeCrossTerm = rhoTotal[mid] - rhoSum[mid];
        result.ProbeCrossFraction = result.ProbeCrossTerm / result.ProbeRhoInstant;
        result.InstantCrossIntegral = 0.0;
        for (int i = 0; i < nNodes; i++)
            result.InstantCrossIntegral += (rhoTotal[i] - rhoSum[i]) * MicroH;

        // instantaneous 1D Poisson potential at probe x=0: Phi=(1/2) int |x-x'| rho dx'
        double phiInst = 0.0;
        for (int i = 0; i < nNodes; i++) phiInst += 0.5 * Math.Abs(xm[i]) * rhoTotal[i] * MicroH;
        result.PhiInstantProbe = phiInst;

        // causal wave probe for total source
        var (ts, ip) = WaveProbe(rhoTotal);
        // linearity: wave with branch-sum source vs sum of separate branch waves
        var fieldSum = WaveField(rhoSum);
        var fieldA = WaveField(rhoA);
        var fieldB = WaveField(rhoB);
        double linRes = 0.0;
        for (int i = 0; i < nNodes; i++)
            linRes = Math.Max(linRes, Math.Abs(fieldSum[i] - (fieldA[i] + fieldB[i])));
        result.LinearityResidualCausal = linRes;

        double PhaseAt(double tMax) => Trapz(ts, ip, tMax);
        double IAt(double tTarget)
        {
            int k = (int)Math.Round(tTarget / (5 * MicroDt));
            return ip[Math.Clamp(k, 0, ip.Length - 1)];
        }
        result.ProbeCausalI_Before = IAt(2.0);
        result.ProbeCausalI_BeforeTShare = IAt(7.0);
        result.ProbeCausalI_AfterTShare = IAt(12.0);
        result.PhaseCausalBefore = PhaseAt(2.0);
        result.PhaseCausalBeforeTShare = PhaseAt(7.0);
        result.PhaseCausalAfterTShare = PhaseAt(12.0);
        result.PhaseInstantBefore = phiInst * 2.0;
        result.PhaseInstantBeforeTShare = phiInst * 7.0;
        result.PhaseInstantAfterTShare = phiInst * 12.0;

        var sup = new List<G21SuperpositionRow>();
        for (int i = 0; i < ts.Length; i++)
        {
            sup.Add(new G21SuperpositionRow(ts[i], ip[i], Trapz(ts, ip, ts[i]), phiInst * ts[i],
                rhoTotal[mid], rhoTotal[mid] - rhoSum[mid]));
        }
        result.Superposition = sup.ToArray();
        return result;
    }
}
