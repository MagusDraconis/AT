using Gflux.Core.Continuum;      // Kerr.cs: verified benchmark values only (never used inside the flow stepper)

namespace Gflux.Core.Experiments;

/// <summary>One radius row of a vortex profile: flow components, frame dragging, vorticity, redshift.</summary>
public sealed record G06ProfileRow(string Profile, double Chi, double R, double Vr, double Vphi,
    double OmegaFlow, double OmegaKerr, double RatioOmega, double Vorticity, double DtauDt);

/// <summary>Horizon (v_r = c) and ergosphere (|v| = c) of the acoustic flow vs Kerr.</summary>
public sealed record G06ErgosphereRow(string Profile, double Chi, double HorizonRadius, double ErgosphereRadius,
    double KerrHorizon, double KerrErgosphereEquatorial);

/// <summary>Sagnac loop asymmetry  Delta t = t_retro - t_pro  of the acoustic flow vs Kerr's exact formula.</summary>
public sealed record G06SagnacRow(string Profile, double Chi, double R, double TPrograde, double TRetrograde,
    double DeltaT, double DeltaTKerr, double RelErr);

/// <summary>Prograde / retrograde equatorial photon spheres and critical impact parameters vs Kerr.</summary>
public sealed record G06PhotonRow(string Profile, double Chi, double BcPrograde, double RphPrograde,
    double BcRetrograde, double RphRetrograde, double KerrBcPrograde, double KerrRphPrograde,
    double KerrBcRetrograde, double KerrRphRetrograde);

public sealed class G06Result
{
    public G06ProfileRow[] Profiles = Array.Empty<G06ProfileRow>();
    public G06ErgosphereRow[] Ergosphere = Array.Empty<G06ErgosphereRow>();
    public G06SagnacRow[] Sagnac = Array.Empty<G06SagnacRow>();
    public G06PhotonRow[] Photons = Array.Empty<G06PhotonRow>();

    public double StaticBcPrograde, StaticRphPrograde;      // v_phi = 0 sanity check vs 2.598076 / 1.5
    public double VortexVorticityMax;                        // max |omega_z| of the irrotational vortex (0)
    public double KerrProfileVorticityAt2;                   // omega_z of the Kerr-matched flow at r = 2 r_s
    public double OmegaRatioAt10, OmegaRatioAt20;            // Omega_vortex / omega_Kerr at r = 10, 20 r_s (chi = 0.5)
}

/// <summary>
/// G06_SpinAndVortexFlow — rotating acoustic (draining bathtub) flow in the equatorial plane vs Kerr.
///
/// Equatorial flow  v(r) = -v_r(r) r-hat + v_phi(r) phi-hat  with  v_r^2 = 2GM/r = r_s/r  (r_s = 2M = 1,
/// M = 0.5; the G03/G04 radial flow). Two tangential profiles:
///   vortex  — irrotational vortex  v_phi = L / r  with the circulation L identified with the hole's
///             specific angular momentum a = chi M  (Gamma = 2 pi L);
///   kerr    — Kerr-matched frame dragging: the fluid angular velocity v_phi/r equals Kerr's shift
///             omega_Kerr(r) = 2 M a / [r^3 + a^2 (r + 2 M)]  ->  v_phi = r omega_Kerr.
/// Acoustic metric in polar (t, r, phi):  ds^2 = -(1 - v^2) dt^2 + 2 v_r dr dt - 2 v_phi r dphi dt
/// + dr^2 + r^2 dphi^2. Frame dragging: the ZAMO angular velocity of this metric is Omega = -g_tphi/g_phiphi
/// = v_phi / r. Ergosphere: |v| = c (g_tt = 0). Horizon: |v_r| = c.
///
/// Rays: null geodesics of that metric integrated as a Hamiltonian system with conserved E and p_phi = L,
/// affine parameter lambda and state (r, phi, t, P = p_r):
///   dr/dlambda  = E v_r + (1 - v_r^2) P - (v_r v_phi / r) L
///   dphi/dlambda = E v_phi/r - (v_r v_phi / r) P + (1 - v_phi^2) L / r^2
///   dt/dlambda  = E - v_r P - (v_phi / r) L
///   dP/dlambda  = -dH/dr,   H = (1/2) g^{mu nu} p_mu p_nu .
/// The null cone of this Hamiltonian is exactly the update rule  xdot = v + c n_hat  (c = 1).
/// Kerr reference values (Kerr.cs, units of M converted by M = 0.5) are used only for comparison.
/// </summary>
public static class G06_SpinAndVortexFlow
{
    public const double M = 0.5;            // r_s = 2M = 1
    public const double Rs = 1.0;
    public const double Ell = 0.0;          // equatorial plane
    public const double TwoPi = 2.0 * Math.PI;

    // ------------------------------------------------------------------------------------------------
    // flow profiles (no Kerr.cs call: only algebra)
    // ------------------------------------------------------------------------------------------------

    /// <summary>Radial inflow speed v_r = sqrt(1/r)  (v_r^2 = r_s / r, r_s = 1).</summary>
    public static Func<double, double> RadialSpeed() => r => Math.Sqrt(1.0 / r);

    /// <summary>Irrotational vortex: v_phi = L / r, L = a = chi M (constant circulation).</summary>
    public static Func<double, double> VortexTangential(double chi)
    {
        double a = chi * M;
        return r => a / r;
    }

    /// <summary>Kerr-matched: v_phi(r) = r * omega_Kerr(r) = 2 M a r / (r^3 + a^2 r + 2 M a^2).</summary>
    public static Func<double, double> KerrMatchedTangential(double chi)
    {
        double a = chi * M;
        return r => 2.0 * M * a * r / (r * r * r + a * a * r + 2.0 * M * a * a);
    }

    /// <summary>Kerr equatorial frame-dragging angular velocity  omega = 2 M a / [r^3 + a^2 (r + 2 M)].</summary>
    public static double KerrOmega(double r, double chi)
    {
        double a = chi * M;
        return 2.0 * M * a / (r * r * r + a * a * (r + 2.0 * M));
    }

    /// <summary>Vertical vorticity  omega_z = (1/r) d(r v_phi)/dr  of an axisymmetric flow (central difference).</summary>
    public static double Vorticity(Func<double, double> vphi, double r)
    {
        double h = 1e-6 * r;
        return ((r + h) * vphi(r + h) - (r - h) * vphi(r - h)) / (2.0 * h) / r;
    }

    // ------------------------------------------------------------------------------------------------
    // equatorial null geodesics of the acoustic metric (adaptive RK4, affine parameter)
    // ------------------------------------------------------------------------------------------------

    private static void Rk4Step(Action<double[], double[]> f, double[] y, double h, double[] yOut,
        double[] k1, double[] k2, double[] k3, double[] k4, double[] yt)
    {
        f(y, k1);
        for (int i = 0; i < 4; i++) yt[i] = y[i] + 0.5 * h * k1[i];
        f(yt, k2);
        for (int i = 0; i < 4; i++) yt[i] = y[i] + 0.5 * h * k2[i];
        f(yt, k3);
        for (int i = 0; i < 4; i++) yt[i] = y[i] + h * k3[i];
        f(yt, k4);
        for (int i = 0; i < 4; i++) yOut[i] = y[i] + h / 6.0 * (k1[i] + 2.0 * k2[i] + 2.0 * k3[i] + k4[i]);
    }

    /// <summary>
    /// Trace one equatorial null ray of the acoustic metric with impact parameter b = L/E (E = 1) from
    /// r0 inward. Status: "captured" (r < rStop), "escaped" (returns to r0), "none" / "timeout".
    /// </summary>
    public static (string Status, double RMin, double Phi, double T, int Steps) Trace(
        Func<double, double> vr, Func<double, double> vphi, double b,
        double r0 = 60.0, double rStop = 1.0005, double tol = 1e-9, int maxSteps = 200_000)
    {
        const double E = 1.0;
        double L = b;

        double H(double r, double P)
        {
            double v_r = vr(r), v_p = vphi(r);
            return 0.5 * (-E * E + 2.0 * E * L * v_p / r + (1.0 - v_p * v_p) * L * L / (r * r)
                          + 2.0 * E * v_r * P - 2.0 * v_r * v_p * P * L / r + (1.0 - v_r * v_r) * P * P);
        }
        double DHdr(double r, double P)
        {
            double h = 1e-6 * Math.Max(r, 1e-2);
            return (H(r + h, P) - H(r - h, P)) / (2.0 * h);
        }
        void Deriv(double[] y, double[] dy)
        {
            double r = y[0], P = y[3];
            double v_r = vr(r), v_p = vphi(r);
            dy[0] = E * v_r + (1.0 - v_r * v_r) * P - (v_r * v_p / r) * L;
            dy[1] = E * v_p / r - (v_r * v_p / r) * P + (1.0 - v_p * v_p) * L / (r * r);
            dy[2] = E - v_r * P - (v_p / r) * L;
            dy[3] = -DHdr(r, P);
        }

        double vr0 = vr(r0), vp0 = vphi(r0);
        double A = 1.0 - vr0 * vr0, B = 2.0 * (E * vr0 - vp0 * L / r0);
        double C = -E * E + 2.0 * E * L * vp0 / r0 + (1.0 - vp0 * vp0) * L * L / (r0 * r0);
        double disc = B * B - 4.0 * A * C;
        if (disc < 0.0) return ("none", r0, 0.0, 0.0, 0);

        var y = new double[] { r0, 0.0, 0.0, (-B - Math.Sqrt(disc)) / (2.0 * A) };
        var yBig = new double[4]; var yHalf = new double[4]; var yTwo = new double[4];
        var k1 = new double[4]; var k2 = new double[4]; var k3 = new double[4]; var k4 = new double[4];
        var yt = new double[4];

        double h = 0.01, rMin = r0;
        bool wentIn = false;
        for (int n = 0; n < maxSteps; n++)
        {
            Rk4Step(Deriv, y, h, yBig, k1, k2, k3, k4, yt);
            Rk4Step(Deriv, y, 0.5 * h, yHalf, k1, k2, k3, k4, yt);
            Rk4Step(Deriv, yHalf, 0.5 * h, yTwo, k1, k2, k3, k4, yt);
            double err = 0.0;
            for (int i = 0; i < 4; i++) err = Math.Max(err, Math.Abs(yTwo[i] - yBig[i]));
            err /= 15.0;

            if (err <= tol || h < 1e-9)
            {
                Array.Copy(yTwo, y, 4);
                double rn = y[0];
                if (rn < rMin) rMin = rn;
                if (rn < rStop) return ("captured", rMin, y[1], y[2], n);
                if (rn < r0 * 0.999) wentIn = true;
                if (wentIn && rn >= r0 * 0.999) return ("escaped", rMin, y[1], y[2], n);
                if (err < tol / 10.0) h = Math.Min(h * 1.5, 5.0);
            }
            else
            {
                h *= 0.5;
            }
        }
        return ("timeout", rMin, y[1], y[2], maxSteps);
    }

    /// <summary>Critical impact parameter: capture/escape boundary of the traced rays (bisection on |b|).</summary>
    public static double FindCriticalB(Func<double, double> vr, Func<double, double> vphi, double sign,
        double lo = 0.1, double hi = 10.0, int iterations = 50)
    {
        for (int i = 0; i < iterations; i++)
        {
            double mid = 0.5 * (lo + hi);
            var res = Trace(vr, vphi, sign * mid);
            if (res.Status == "captured") lo = mid; else hi = mid;
        }
        return 0.5 * (lo + hi);
    }

    /// <summary>Photon-sphere radius: turning radius of a grazing ray, extrapolated as r_min = r_ph + c sqrt(b-b_c).</summary>
    public static double PhotonSphereRadius(Func<double, double> vr, Func<double, double> vphi, double bc, double sign)
    {
        double[] deltas = { 1e-2, 1e-3, 1e-4, 1e-5 };
        double sx = 0, sy = 0, sxx = 0, sxy = 0;
        int n = 0;
        foreach (double d in deltas)
        {
            var res = Trace(vr, vphi, sign * bc * (1.0 + d));
            if (res.Status == "none") continue;
            double x = Math.Sqrt(d);
            sx += x; sy += res.RMin; sxx += x * x; sxy += x * res.RMin; n++;
        }
        if (n < 2) return double.NaN;
        double slope = (sxy - sx * sy / n) / (sxx - sx * sx / n);
        return sy / n - slope * sx / n;
    }

    // ------------------------------------------------------------------------------------------------
    // main run
    // ------------------------------------------------------------------------------------------------

    public static G06Result Run()
    {
        var result = new G06Result();
        double[] chis = { 0.0, 0.25, 0.5, 0.9 };
        double[] sampleRadii = { 1.01, 1.1, 1.5, 2.0, 3.0, 5.0, 10.0, 20.0, 50.0 };

        // ---- profiles, ergosphere, horizon ----
        var profileRows = new List<G06ProfileRow>();
        var ergoRows = new List<G06ErgosphereRow>();
        foreach (double chi in chis)
        {
            foreach (var (name, vphi) in new[]
            {
                ("vortex", VortexTangential(chi)),
                ("kerr_matched", KerrMatchedTangential(chi)),
            })
            {
                var vr = RadialSpeed();
                foreach (double r in sampleRadii)
                {
                    double v_r = vr(r), v_p = vphi(r);
                    double omega = v_p / r;
                    double omegaK = KerrOmega(r, chi);
                    double ratio = omegaK != 0 ? omega / omegaK : double.NaN;
                    double v2 = v_r * v_r + v_p * v_p;
                    profileRows.Add(new G06ProfileRow(name, chi, r, v_r, v_p, omega, omegaK, ratio,
                        Vorticity(vphi, r), Math.Sqrt(Math.Max(1.0 - v2, 0.0))));
                }

                // horizon: v_r = 1 ; ergosphere: v_r^2 + v_phi^2 = 1
                double rH = Bisect(r => vr(r) * vr(r) - 1.0, 1.0, 1.5);
                double rErg = Bisect(r => vr(r) * vr(r) + vphi(r) * vphi(r) - 1.0, 1.0, 3.0);
                double kerrHorizon = M * (1.0 + Math.Sqrt(1.0 - chi * chi));     // Kerr r_+ (r_s = 1 units)
                double kerrErg = 2.0 * M;                                        // Kerr equatorial ergosphere = r_s
                ergoRows.Add(new G06ErgosphereRow(name, chi, rH, rErg, kerrHorizon, kerrErg));
            }
        }
        result.Profiles = profileRows.ToArray();
        result.Ergosphere = ergoRows.ToArray();

        // ---- Sagnac loop: Delta t = t_retro - t_pro ----
        var sagnacRows = new List<G06SagnacRow>();
        double[] sagnacRadii = { 10.0, 5.0 };      // r / r_s  = 20 M, 10 M
        foreach (double chi in chis)
        {
            foreach (var (name, vphi) in new[]
            {
                ("vortex", VortexTangential(chi)),
                ("kerr_matched", KerrMatchedTangential(chi)),
            })
            {
                var vr = RadialSpeed();
                foreach (double r in sagnacRadii)
                {
                    double v_r = vr(r), v_p = vphi(r);
                    double root = Math.Sqrt(Math.Max(1.0 - v_r * v_r, 0.0));
                    double omegaPro = (v_p + root) / r;
                    double omegaRetro = Math.Abs((v_p - root) / r);
                    double tPro = TwoPi / omegaPro;
                    double tRetro = TwoPi / omegaRetro;
                    double deltaT = tRetro - tPro;
                    // Kerr exact: 8 pi M a / [r (1 - 2M/r)], evaluated through Kerr.cs in units of M
                    double rInM = r / M;
                    double aInM = chi;
                    double deltaKerr = M * Kerr.EquatorialLoop(rInM, aInM, 1.0).DeltaT;
                    double relErr = deltaKerr != 0.0 ? (deltaT - deltaKerr) / deltaKerr : 0.0;
                    sagnacRows.Add(new G06SagnacRow(name, chi, r, tPro, tRetro, deltaT, deltaKerr, relErr));
                }
            }
        }
        result.Sagnac = sagnacRows.ToArray();

        // ---- photon spheres / critical impact parameters (ray tracing) ----
        var photonRows = new List<G06PhotonRow>();
        foreach (double chi in new[] { 0.0, 0.5, 0.9 })
        {
            var kerr = Kerr.PhotonOrbits(chi, 1.0);              // units of M
            double kRphP = M * kerr.RPrograde, kRphM = M * kerr.RRetrograde;
            double kBcP = M * kerr.BPrograde, kBcM = M * kerr.BRetrograde;
            foreach (var (name, vphi) in new[]
            {
                ("vortex", VortexTangential(chi)),
                ("kerr_matched", KerrMatchedTangential(chi)),
            })
            {
                var vr = RadialSpeed();
                double bcP = FindCriticalB(vr, vphi, +1.0, chi == 0.0 ? 0.1 : 0.3, 8.0);
                double bcM = FindCriticalB(vr, vphi, -1.0, chi == 0.0 ? 0.1 : 0.3, 8.0);
                double rphP = PhotonSphereRadius(vr, vphi, bcP, +1.0);
                double rphM = PhotonSphereRadius(vr, vphi, bcM, -1.0);
                photonRows.Add(new G06PhotonRow(name, chi, bcP, rphP, -bcM, rphM, kBcP, kRphP, kBcM, kRphM));
                if (chi == 0.0 && name == "vortex")
                {
                    result.StaticBcPrograde = bcP;
                    result.StaticRphPrograde = rphP;
                }
            }
        }
        result.Photons = photonRows.ToArray();

        // ---- vorticity diagnostics ----
        var vortex05 = VortexTangential(0.5);
        double maxVort = 0.0;
        foreach (double r in new[] { 1.5, 2.0, 5.0, 10.0, 20.0 }) maxVort = Math.Max(maxVort, Math.Abs(Vorticity(vortex05, r)));
        result.VortexVorticityMax = maxVort;
        result.KerrProfileVorticityAt2 = Vorticity(KerrMatchedTangential(0.5), 2.0);
        result.OmegaRatioAt10 = (VortexTangential(0.5)(10.0) / 10.0) / KerrOmega(10.0, 0.5);
        result.OmegaRatioAt20 = (VortexTangential(0.5)(20.0) / 20.0) / KerrOmega(20.0, 0.5);

        return result;
    }

    private static double Bisect(Func<double, double> f, double lo, double hi)
    {
        double fLo = f(lo), fHi = f(hi);
        if (fLo == 0.0) return lo;
        for (int i = 0; i < 200; i++)
        {
            double mid = 0.5 * (lo + hi);
            double fm = f(mid);
            if (fLo * fm <= 0.0) { hi = mid; fHi = fm; } else { lo = mid; fLo = fm; }
        }
        return 0.5 * (lo + hi);
    }
}
