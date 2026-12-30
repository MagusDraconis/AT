namespace EmergentGravity;

/// <summary>
/// The radial flow of the Gullstrand–Painlevé (GP) "river" model, rebuilt from a conserved radial flux.
///
/// Units: geometric, r_s = 2GM/c^2 = 1 (length in r_s) and c = 1 (time in r_s/c).
/// The metric is   ds^2 = -c^2 dt^2 + (dr + v(r) dt)^2 + r^2 dOmega^2,
/// with v(r) = sqrt(2GM/r) = c sqrt(r_s / r) flowing INWARD (the "river").
///
/// The derivation chain implemented here (nothing is taken from Newton's law directly):
///   1. a conserved radial flux of non-negative quanta:  Q = flux through every sphere = 4 pi G M = 2 pi r_s c^2
///   2. flux density on a sphere of radius r:            g(r) = Q / (4 pi r^2)
///   3. potential by integrating the flux:               Phi(r) = integral_r^infinity g(r') dr'
///   4. river speed from energy conservation:            v(r) = sqrt(2 Phi(r))     (escape-speed identification)
///   5. acceleration from the ADVECTION of the flow:     a(r) = du/dt,  u = -v,  dr/dt = u
/// Step 4 is the identification that encodes the physics; steps 2,3,5 are numeric and do not assume 1/r^2.
/// </summary>
public static class FlowModel
{
    /// <summary>c = 1 (geometric units).</summary>
    public const double C = 1.0;

    /// <summary>Schwarzschild radius r_s = 2GM/c^2 = 1 (length unit).</summary>
    public const double Rs = 1.0;

    /// <summary>GM/c^2 = r_s / 2.</summary>
    public const double Gm = Rs / 2.0;

    /// <summary>Total flux charge through any sphere: Q = 4 pi G M = 2 pi r_s.</summary>
    public static double FluxCharge => 2.0 * Math.PI * Rs;

    /// <summary>Flux density (magnitude of the field) on a sphere: g(r) = Q / (4 pi r^2).</summary>
    public static double FluxDensity(double r) => FluxCharge / (4.0 * Math.PI * r * r);

    // --------------------------------------------------------------------------------------------------
    // The radial grid and the flow profile built from the flux.
    // --------------------------------------------------------------------------------------------------

    public sealed record Profile(double[] LogR, double[] R, double[] Phi, double[] V, double RMax);

    /// <summary>
    /// Build the radial profile on a log-spaced grid. The potential is the numerical integral of the flux
    /// density from r to the outer edge plus the remaining tail; the river speed is sqrt(2 Phi).
    /// </summary>
    public static Profile BuildProfile(int n = 8001, double rMin = 1.0001, double rMax = 1e8)
    {
        var logR = new double[n];
        var r = new double[n];
        double u0 = Math.Log(rMin), u1 = Math.Log(rMax), du = (u1 - u0) / (n - 1);
        for (int i = 0; i < n; i++) { logR[i] = u0 + i * du; r[i] = Math.Exp(logR[i]); }

        // integrand in u = ln r:  g(r) dr = g(r) r du
        var h = new double[n];
        for (int i = 0; i < n; i++) h[i] = FluxDensity(r[i]) * r[i];

        var phi = new double[n];
        // the tail beyond rMax: integral of Q/(4 pi r^2) dr from rMax to infinity = Q/(4 pi rMax)
        double tail = FluxCharge / (4.0 * Math.PI * rMax);
        phi[n - 1] = tail;
        for (int i = n - 2; i >= 0; i--) phi[i] = phi[i + 1] + 0.5 * (h[i] + h[i + 1]) * du;

        var v = new double[n];
        for (int i = 0; i < n; i++) v[i] = Math.Sqrt(Math.Max(0.0, 2.0 * phi[i]));
        return new Profile(logR, r, phi, v, rMax);
    }

    public static readonly Profile DefaultProfile = BuildProfile();

    /// <summary>
    /// Interpolate Phi at radius r on the log grid with cubic Lagrange interpolation.
    /// (Linear interpolation is only C0: its slope is piecewise constant, which biases the advection
    /// derivative by du/2 ~ 1e-3; the cubic makes the slope continuous and accurate to O(du^3).)
    /// </summary>
    public static double PhiAt(double r, Profile? profile = null)
    {
        var p = profile ?? DefaultProfile;
        double u = Math.Log(Math.Clamp(r, p.R[0], p.R[^1]));
        double t = (u - p.LogR[0]) / (p.LogR[^1] - p.LogR[0]) * (p.R.Length - 1);
        int i = (int)Math.Floor(t);
        i = Math.Clamp(i, 1, p.R.Length - 3);
        double s = t - i;
        double p0 = p.Phi[i - 1], p1 = p.Phi[i], p2 = p.Phi[i + 1], p3 = p.Phi[i + 2];
        double l0 = -s * (s - 1) * (s - 2) / 6.0;
        double l1 = (s + 1) * (s - 1) * (s - 2) / 2.0;
        double l2 = -(s + 1) * s * (s - 2) / 2.0;
        double l3 = (s + 1) * s * (s - 1) / 6.0;
        return l0 * p0 + l1 * p1 + l2 * p2 + l3 * p3;
    }

    /// <summary>The river speed v(r) = sqrt(2 Phi(r)) from the integrated flux profile.</summary>
    public static double VAt(double r, Profile? profile = null) => Math.Sqrt(Math.Max(0.0, 2.0 * PhiAt(r, profile)));

    /// <summary>The river radial velocity (inward): u(r) = -v(r).</summary>
    public static double UAt(double r, Profile? profile = null) => -VAt(r, profile);

    // --------------------------------------------------------------------------------------------------
    // The acceleration from ADVECTION: a = du/dt along a river parcel (no analytic derivative used).
    // --------------------------------------------------------------------------------------------------

    /// <summary>
    /// a(r) = du/dt measured by advecting a river parcel: r' = r + u(r) dt, a = (u(r') - u(r)) / dt.
    /// For u = -v(r) this is -dv/dt = v dv/dr = -GM/r^2 (an output, not an input).
    /// </summary>
    public static double Acceleration(double r, Profile? profile = null)
    {
        var p = profile ?? DefaultProfile;
        double u = UAt(r, p);
        double dt = 1e-4 * r / Math.Abs(u);            // a displacement of 1e-4 r
        double rNext = r + u * dt;
        double uNext = UAt(rNext, p);
        return (uNext - u) / dt;
    }

    /// <summary>The analytic Schwarzschild/GR value a_GR(r) = -GM/r^2, for comparison only.</summary>
    public static double AccelerationGr(double r) => -Gm / (r * r);

    /// <summary>Ordinary least-squares slope of log(y) vs log(x).</summary>
    public static double LogLogSlope(IReadOnlyList<double> x, IReadOnlyList<double> y)
    {
        int n = x.Count;
        double mx = 0, my = 0;
        for (int i = 0; i < n; i++) { mx += Math.Log(x[i]); my += Math.Log(y[i]); }
        mx /= n; my /= n;
        double sxy = 0, sxx = 0;
        for (int i = 0; i < n; i++)
        {
            double dx = Math.Log(x[i]) - mx, dy = Math.Log(y[i]) - my;
            sxy += dx * dy; sxx += dx * dx;
        }
        return sxy / sxx;
    }

    // --------------------------------------------------------------------------------------------------
    // One-way propagation speeds and the exact round-trip condition.
    // --------------------------------------------------------------------------------------------------

    public sealed record OneWayRow(
        double R, double V,
        double CoordInward, double CoordOutward,      // dr/dt in GP time:  c + v and c - v
        double LocalInward, double LocalOutward,      // proper distance / static proper time: c/(1-u) and c/(1+u)
        double RoundTripProperSpeed, double Residual, // 2 dl / dtau, and |speed - c|
        double CoordRoundTrip, double ProperRoundTrip);

    /// <summary>
    /// At radius r: the one-way speeds (coordinate c +- v, and local static-frame c/(1 -+ u)) and the
    /// round-trip speed over a small proper interval. The round trip is 2 dl / dtau and must equal c exactly.
    /// </summary>
    public static OneWayRow Speeds(double r, double fraction = 1e-6)
    {
        double v = Math.Sqrt(Rs / r);            // = sqrt(r_s/r) ; at r = r_s it is 1
        double u = v;                            // u = v/c in units c = 1
        double coordIn = C + v, coordOut = C - v;
        double localIn = 1.0 / (1.0 - u), localOut = 1.0 / (1.0 + u);

        double dr = fraction * r;
        // proper radial distance for the small interval
        double dl = dr / Math.Sqrt(1.0 - u * u);
        // coordinate time for the outward and inward legs in GP time
        double dtOut = dr / coordOut;
        double dtIn = dr / coordIn;
        // static-observer proper time: dtau = sqrt(1 - u^2) dt
        double dtau = Math.Sqrt(1.0 - u * u) * (dtOut + dtIn);
        double roundTripSpeed = 2.0 * dl / dtau;
        return new OneWayRow(r, v, coordIn, coordOut, localIn, localOut, roundTripSpeed,
            Math.Abs(roundTripSpeed - C), dtOut + dtIn, dtau);
    }

    // --------------------------------------------------------------------------------------------------
    // The discrete 1/0 flux on a cubic lattice: shells of integer points, quanta spread over the cells.
    // --------------------------------------------------------------------------------------------------

    public sealed record LatticeRow(int R, int Cells, double AreaRatio, double Acceleration, double AccelerationExact);

    /// <summary>
    /// Count the lattice points of the 3D cubic lattice whose radius lies in [R, R+1).
    /// This is the discrete shell "area": N(R) ~ 4 pi R^2 with a cubic-symmetry ripple.
    /// </summary>
    public static int[] LatticeShellCounts(int rMax)
    {
        var counts = new int[rMax + 2];
        int m = rMax + 1;
        int m2 = m * m;
        for (int x = -m; x <= m; x++)
        {
            for (int y = -m; y <= m; y++)
            {
                int r2max = m2 - x * x - y * y;
                if (r2max < 0) continue;
                int zmax = (int)Math.Sqrt(r2max);
                while ((zmax + 1) * (zmax + 1) <= r2max) zmax++;
                while (zmax * zmax > r2max) zmax--;
                for (int z = -zmax; z <= zmax; z++)
                {
                    int r2 = x * x + y * y + z * z;
                    if (r2 <= 0) continue;
                    int r = (int)Math.Sqrt(r2);
                    while ((r + 1) * (r + 1) <= r2) r++;
                    while (r * r > r2) r--;
                    if (r <= rMax) counts[r]++;
                }
            }
        }
        return counts;
    }

    /// <summary>
    /// The binary-flux acceleration profile on the lattice: each cell of shell R receives Q/N(R) quanta,
    /// and the acceleration is proportional to that per-cell flux. Q is normalized so the far field matches
    /// the continuum: a(R) = -Q / N(R) * ... = -GM * (N(R)/(4 pi R^2))^{-1} / R^2.
    /// </summary>
    public static LatticeRow[] LatticeProfile(int rMax = 60)
    {
        var n = LatticeShellCounts(rMax);
        var rows = new List<LatticeRow>();
        for (int r = 2; r <= rMax; r++)
        {
            double ratio = n[r] / (4.0 * Math.PI * r * r);
            // per-cell flux relative to the continuum: fewer cells -> more flux per cell
            double acc = -Gm / (r * r) / ratio;
            rows.Add(new LatticeRow(r, n[r], ratio, acc, -Gm / (r * r)));
        }
        return rows.ToArray();
    }
}
