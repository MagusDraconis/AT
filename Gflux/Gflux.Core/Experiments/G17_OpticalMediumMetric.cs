using System.Globalization;
using Gflux.Core.Benchmarks;
using Gflux.Core.Continuum;
using Gflux.Core.Integrators;

namespace Gflux.Core.Experiments;

public sealed record G17DeflectionRow(double B, double AlphaTimeDeficit, double AlphaIso, double AlphaSat001,
    double AlphaSat01, double AlphaSat05, double AlphaGr, double AlphaSoldner, double RatioIsoToGr,
    double RatioIsoToSoldner, double RatioTimeToSoldner, double RatioTimeToIso);

public sealed record G17ShapiroRow(double B, string Field, double OneWayExcess, double RoundTripExcess,
    double GrOneWayFormula, double GrRoundTripFormula, double RoundTripRatio, double RelativeResidual);

public sealed record G17PhotonSphereRow(string Field, double R0, double PhotonSphereRadius, double BCrit,
    double ShiftFromGr, double RelativeShift, double NAtCenter);

public sealed class G17Result
{
    public G17DeflectionRow[] Deflection = Array.Empty<G17DeflectionRow>();
    public G17ShapiroRow[] Shapiro = Array.Empty<G17ShapiroRow>();
    public G17PhotonSphereRow[] PhotonSphere = Array.Empty<G17PhotonSphereRow>();
    public double ShapiroR = 1e5;
    public double WeakFieldSlopeIso;      // (n_iso(1000)-1)/(r_s/1000) -> 1
    public double WeakFieldSlopeTime;     // (n_time(1000)-1)/(r_s/1000) -> 1/2
    public double PhotonSphereIso, BCritIso, PhotonSphereGrIso, BCritGr;
    public double BCritSat001, BCritSat01, BCritSat05;
    public double LatentHorizonPoleIso = G17_OpticalMediumMetric.Rs / 4.0;
}

/// <summary>
/// G17_OpticalMediumMetric — one scalar energy/information density field acts as an effective optical
/// medium with refractive index n(r), modifying both clock rate and spatial step length without curved
/// empty space. In isotropic Schwarzschild coordinates (r_s = 2M = 1):
///
///   n_iso(r) = (1 + r_s/(4r))^3 / (1 - r_s/(4r))   ~ 1 + r_s/r = 1 + 2GM/(r c^2).
///
/// Fermat's principle for a static isotropic medium is the geodesic problem of h_ij = n^2 delta_ij; the
/// orbit equation for u=1/r is
///     u'' + u = -n(r) r^2 dn/dr / b^2,        r = 1/u,
/// integrated by RK4 with the same scheme as the exact Schwarzschild tracer (Deflection).
///
/// Fields compared:
///   1. pure time deficit (G12): n_time(r) = 1/sqrt(1-r_s/r) ~ 1 + r_s/(2r)
///   2. exact isotropic optical medium n_iso(r)
///   3. saturated finite-capacity medium (r0 = 0.01, 0.1, 0.5 r_s):
///        x = r_s/(4r), q = (r0/r_s) x,
///        n_sat(r; r0) = (1+x)^3 / [ sqrt((1-x)^2 + q^2) (1 + q^2) ],
///      which is smooth, finite at r=0 (n(0)=1/[r0^2 sqrt(1+r0^2)]) and preserves the linear weak-field
///      coefficient n = 1 + r_s/r + O(r_s^2/r^2). The horizon pole at x=1 is replaced by a finite core.
///
/// Shapiro delay: one-way optical excess time relative to flat space along a straight ray at impact
/// parameter b from -r1 to +r2 (r1=r2=1e5 r_s): Delta t = int (n(r)-1) ds, round trip = 2 Delta t; compared
/// with the exact GR logarithmic formula (r_s/c) ln(4 r1 r2/b^2) one-way and 2r_s/c times that round-trip.
///
/// Photon sphere: extremum (minimum) of f(r)=r n(r) on the exterior branch; critical impact parameter
/// b_crit = min r n(r). For n_iso: r_ph=0.933013 r_s, b_crit=2.598076 r_s (matches exact GR).
/// </summary>
public static class G17_OpticalMediumMetric
{
    public const double Rs = 1.0;
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public const double R0Small = 0.01, R0Medium = 0.1, R0Large = 0.5;

    // ------------------------------------------------------------------------------------------------
    // Refractive indices and derivatives
    // ------------------------------------------------------------------------------------------------

    public static double NTime(double r) => 1.0 / Math.Sqrt(1.0 - Rs / r);

    public static double DNTime(double r)
    {
        double a = 1.0 - Rs / r;
        return -Rs / (2.0 * r * r * Math.Pow(a, 1.5));
    }

    public static double NIso(double r)
    {
        double x = Rs / (4.0 * r);
        return (1.0 + x) * (1.0 + x) * (1.0 + x) / (1.0 - x);
    }

    public static double DNIso(double r)
    {
        double x = Rs / (4.0 * r);
        double factor = 2.0 * (1.0 + x) * (1.0 + x) * (2.0 - x) / ((1.0 - x) * (1.0 - x));
        return factor * (-x / r);                       // dn/dx * dx/dr, dx/dr = -x/r
    }

    public static double NSat(double r, double r0)
    {
        double x = Rs / (4.0 * r);
        double q = r0 * x;
        return (1.0 + x) * (1.0 + x) * (1.0 + x)
            / (Math.Sqrt((1.0 - x) * (1.0 - x) + q * q) * (1.0 + q * q));
    }

    public static double DNSat(double r, double r0)
    {
        double x = Rs / (4.0 * r);
        double q = r0 * x;
        double n = NSat(r, r0);
        double dln = 3.0 / (1.0 + x)
            - (-(1.0 - x) + q * r0) / ((1.0 - x) * (1.0 - x) + q * q)
            - 2.0 * q * r0 / (1.0 + q * q);
        return n * dln * (-x / r);
    }

    // ------------------------------------------------------------------------------------------------
    // Light deflection from Fermat / optical geodesic equation
    // ------------------------------------------------------------------------------------------------

    public static (double Alpha, double PhiTotal, bool Ok) Deflect(Func<double, double> n, Func<double, double> dn,
        double b, double h = 1e-3, int maxSteps = 500_000)
    {
        (double U, double W) Field(double u, double w)
        {
            double r = u > 1e-12 ? 1.0 / u : 1e12;
            return (w, -u - n(r) * r * r * dn(r) / (b * b));
        }

        double uu = 0.0, ww = 1.0 / b, phi = 0.0;
        for (int i = 0; i < maxSteps; i++)
        {
            var (un, wn) = Rk4.Step(Field, uu, ww, h);
            if (i > 2 && un <= 0.0 && wn < 0.0)
            {
                double frac = uu / (uu - un);
                double phiEnd = phi + frac * h;
                return (phiEnd - Math.PI, phiEnd, true);
            }
            uu = un; ww = wn; phi += h;
        }
        return (double.NaN, phi, false);
    }

    // ------------------------------------------------------------------------------------------------
    // Shapiro delay: one-way integral along the straight ray at impact parameter b
    // ------------------------------------------------------------------------------------------------

    public static double ShapiroOneWay(Func<double, double> n, double b, double r1, double r2, int simpsonN = 20000)
    {
        // split at closest approach: x from -X1 to X2 with r(x)=sqrt(x^2+b^2)
        double X1 = Math.Sqrt(Math.Max(0.0, r1 * r1 - b * b));
        double X2 = Math.Sqrt(Math.Max(0.0, r2 * r2 - b * b));
        double IntegralSide(double X)
        {
            if (X <= 0.0) return 0.0;
            double uMax = Math.Asinh(X / b);
            double h = uMax / simpsonN;
            double f(double u)
            {
                double r = b * Math.Cosh(u);
                return (n(r) - 1.0) * b * Math.Cosh(u);
            }
            double sum = f(0.0) + f(uMax);
            for (int i = 1; i < simpsonN; i++) sum += (i % 2 == 1 ? 4.0 : 2.0) * f(i * h);
            return sum * h / 3.0;
        }
        return IntegralSide(X1) + IntegralSide(X2);
    }

    // ------------------------------------------------------------------------------------------------
    // Photon sphere: minimum of f(r) = r n(r) on the exterior branch
    // ------------------------------------------------------------------------------------------------

    private static (double R, double F) PhotonSphere(Func<double, double> n, double rLo, double rHi = 20.0)
    {
        // coarse log-spaced scan brackets the global minimum on the exterior branch
        const int samples = 20000;
        double logLo = Math.Log(rLo), logHi = Math.Log(rHi);
        double bestR = rLo, bestF = double.MaxValue;
        int bestI = 0;
        for (int i = 0; i <= samples; i++)
        {
            double r = Math.Exp(logLo + (logHi - logLo) * i / samples);
            double f = r * n(r);
            if (f < bestF) { bestF = f; bestR = r; bestI = i; }
        }
        double a = Math.Exp(logLo + (logHi - logLo) * Math.Max(0, bestI - 1) / samples);
        double c = Math.Exp(logLo + (logHi - logLo) * Math.Min(samples, bestI + 1) / samples);
        const double gr = 0.6180339887498949;
        double p = c - gr * (c - a), q = a + gr * (c - a);
        for (int it = 0; it < 100; it++)
        {
            if (p * n(p) < q * n(q)) { c = q; q = p; p = c - gr * (c - a); }
            else { a = p; p = q; q = a + gr * (c - a); }
        }
        double rBest = 0.5 * (a + c);
        return (rBest, rBest * n(rBest));
    }

    // ------------------------------------------------------------------------------------------------
    // Entry point
    // ------------------------------------------------------------------------------------------------

    public static G17Result Run()
    {
        var result = new G17Result();

        // weak-field slope check at r = 1000 r_s
        result.WeakFieldSlopeIso = (NIso(1000.0) - 1.0) / (Rs / 1000.0);
        result.WeakFieldSlopeTime = (NTime(1000.0) - 1.0) / (Rs / 1000.0);

        // Task 1a — light deflection
        var defl = new List<G17DeflectionRow>();
        foreach (double b in new[] { 1000.0, 100.0, 10.0 })
        {
            var time = Deflect(NTime, DNTime, b);
            var iso = Deflect(NIso, DNIso, b);
            var s1 = Deflect(r => NSat(r, R0Small), r => DNSat(r, R0Small), b);
            var s2 = Deflect(r => NSat(r, R0Medium), r => DNSat(r, R0Medium), b);
            var s3 = Deflect(r => NSat(r, R0Large), r => DNSat(r, R0Large), b);
            var gr = Deflection.Deflect(b);
            double soldner = OpticalMetric.SoldnerDeflection(b);
            defl.Add(new G17DeflectionRow(b, time.Alpha, iso.Alpha, s1.Alpha, s2.Alpha, s3.Alpha, gr.Alpha,
                soldner, iso.Alpha / gr.Alpha, iso.Alpha / soldner, time.Alpha / soldner, time.Alpha / iso.Alpha));
        }
        result.Deflection = defl.ToArray();

        // Task 1b — Shapiro delay
        result.ShapiroR = 1e5;
        var sh = new List<G17ShapiroRow>();
        foreach (double b in new[] { 1000.0, 100.0 })
        {
            double grOne = Rs * Math.Log(4.0 * result.ShapiroR * result.ShapiroR / (b * b));
            double grRound = 2.0 * grOne;                 // task formula (2 r_s/c) ln(4 r1 r2 / b^2)
            void Add(string field, Func<double, double> n)
            {
                double one = ShapiroOneWay(n, b, result.ShapiroR, result.ShapiroR);
                double round = 2.0 * one;
                double ratio = round / grRound;
                sh.Add(new G17ShapiroRow(b, field, one, round, grOne, grRound, ratio, ratio - 1.0));
            }
            Add("time_deficit", NTime);
            Add("iso", NIso);
            Add("sat_r0_0.01", r => NSat(r, R0Small));
            Add("sat_r0_0.1", r => NSat(r, R0Medium));
            Add("sat_r0_0.5", r => NSat(r, R0Large));
        }
        result.Shapiro = sh.ToArray();

        // Task 1c — photon sphere and critical impact parameter
        var psTime = PhotonSphere(NTime, 1.0 + 1e-6);
        var psIso = PhotonSphere(NIso, Rs / 4.0 + 1e-6);
        var psS1 = PhotonSphere(r => NSat(r, R0Small), Rs / 4.0 + 1e-6);
        var psS2 = PhotonSphere(r => NSat(r, R0Medium), Rs / 4.0 + 1e-6);
        var psS3 = PhotonSphere(r => NSat(r, R0Large), Rs / 4.0 + 1e-6);
        double bGr = 1.5 * Math.Sqrt(3.0);
        result.PhotonSphereIso = psIso.R; result.BCritIso = psIso.F;
        result.PhotonSphereGrIso = 0.9330127018922193; result.BCritGr = bGr;
        result.BCritSat001 = psS1.F; result.BCritSat01 = psS2.F; result.BCritSat05 = psS3.F;
        result.PhotonSphere = new[]
        {
            new G17PhotonSphereRow("isotropic_exact", 0.0, psIso.R, psIso.F, psIso.F - bGr, psIso.F / bGr - 1.0, NIso(Rs / 4.0 + 1e-9)),
            new G17PhotonSphereRow("time_deficit_g12", 0.0, psTime.R, psTime.F, psTime.F - bGr, psTime.F / bGr - 1.0, double.PositiveInfinity),
            new G17PhotonSphereRow("iso_sat_r0_0.01", R0Small, psS1.R, psS1.F, psS1.F - bGr, psS1.F / bGr - 1.0, NSat(1e-9, R0Small)),
            new G17PhotonSphereRow("iso_sat_r0_0.1", R0Medium, psS2.R, psS2.F, psS2.F - bGr, psS2.F / bGr - 1.0, NSat(1e-9, R0Medium)),
            new G17PhotonSphereRow("iso_sat_r0_0.5", R0Large, psS3.R, psS3.F, psS3.F - bGr, psS3.F / bGr - 1.0, NSat(1e-9, R0Large)),
        };
        return result;
    }
}
