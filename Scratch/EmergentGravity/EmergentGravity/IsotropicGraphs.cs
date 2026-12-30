using System.Text;

namespace EmergentGravity;

/// <summary>One shell row of a point set: count, ratio to the shell volume, cone anisotropy.</summary>
public sealed record GraphShellRow(int R, int Points, double VolumeShell, double Ratio);

/// <summary>Comparison of one point set against the cubic baseline.</summary>
public sealed record GraphCompareRow(string Graph, double MeanRatio, double SdRatio, double MinRatio, double MaxRatio,
    double ConeAnisotropy, double ShotNoise, double SystematicAnisotropy, double ShellSlope, double AccelerationSlope,
    string Reading);

/// <summary>
/// Phase 2, test 2: replace the cubic lattice by isotropic point sets and measure the shell counts,
/// the cone anisotropy and the radial slope.
///
///   - CUBIC lattice (baseline, T03): integer points with shell R = floor(|x|).
///   - FIBONACCI spherical shells: on each shell [R, R+1) place round(sigma * V_shell(R)) points on the
///     sphere of radius R + 0.5 using the golden-angle Fibonacci spiral (z_j = 1 - 2(j+1/2)/N,
///     phi_j = 2 pi j / golden).
///   - POISSON point process: uniform random points in the ball (a random geometric graph).
///
/// ANISOTROPY.  The sphere is partitioned into 14 cones (6 axis directions and 8 cube diagonals).  The cone
/// solid-angle fractions are CALIBRATED on a dense Fibonacci sphere, so an isotropic set has equal expected
/// fractions.  For each shell the anisotropy is the RMS relative deviation of the 14 cone fractions from those
/// expected values.  The shot-noise level is the same quantity predicted for a Poisson sample of the same N(R).
/// </summary>
public static class IsotropicGraphs
{
    private static readonly (double X, double Y, double Z)[] Dirs =
    {
        (1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1),
        (1, 1, 1), (1, 1, -1), (1, -1, 1), (1, -1, -1),
        (-1, 1, 1), (-1, 1, -1), (-1, -1, 1), (-1, -1, -1),
    };

    private static readonly double[] DirNorms = Dirs.Select(d => Math.Sqrt(d.X * d.X + d.Y * d.Y + d.Z * d.Z)).ToArray();

    public static int ConeOf(double x, double y, double z)
    {
        double n = Math.Sqrt(x * x + y * y + z * z);
        if (n <= 0) return -1;
        double best = -2.0; int bi = -1;
        for (int i = 0; i < Dirs.Length; i++)
        {
            double cos = (Dirs[i].X * x + Dirs[i].Y * y + Dirs[i].Z * z) / (n * DirNorms[i]);
            if (cos > best) { best = cos; bi = i; }
        }
        return bi;
    }

    private static double[]? _coneFractions;

    /// <summary>Cone solid-angle fractions, calibrated on a dense Fibonacci sphere (2 million points).</summary>
    public static double[] ConeFractions()
    {
        if (_coneFractions is not null) return _coneFractions;
        int m = 2_000_000;
        var cnt = new int[Dirs.Length];
        double phi = (1.0 + Math.Sqrt(5.0)) / 2.0;
        for (int i = 0; i < m; i++)
        {
            double z = 1.0 - 2.0 * (i + 0.5) / m;
            double r = Math.Sqrt(Math.Max(0.0, 1.0 - z * z));
            double ph = 2.0 * Math.PI * i / phi;
            cnt[ConeOf(r * Math.Cos(ph), r * Math.Sin(ph), z)]++;
        }
        _coneFractions = cnt.Select(c => (double)c / m).ToArray();
        return _coneFractions;
    }

    // ---------------------------------------------------------------------------------------------------
    // The three point sets.
    // ---------------------------------------------------------------------------------------------------

    public static double ShellVolume(int R)
        => (4.0 / 3.0) * Math.PI * (Math.Pow(R + 1, 3) - Math.Pow(R, 3));

    public static List<(double X, double Y, double Z)> CubicBall(int rMax)
    {
        var pts = new List<(double, double, double)>();
        int m = rMax;
        for (int x = -m; x <= m; x++)
            for (int y = -m; y <= m; y++)
                for (int z = -m; z <= m; z++)
                {
                    int r2 = x * x + y * y + z * z;
                    if (r2 == 0) continue;
                    int r = (int)Math.Floor(Math.Sqrt(r2));
                    if (r >= 1 && r <= rMax - 1) pts.Add((x, y, z));
                }
        return pts;
    }

    public static List<(double X, double Y, double Z)> FibonacciShells(int rMax, double sigma = 1.0)
    {
        var pts = new List<(double, double, double)>();
        double phi = (1.0 + Math.Sqrt(5.0)) / 2.0;
        for (int R = 1; R <= rMax - 1; R++)
        {
            int n = Math.Max(8, (int)Math.Round(sigma * ShellVolume(R)));
            double rad = R + 0.5;
            for (int j = 0; j < n; j++)
            {
                double z = 1.0 - 2.0 * (j + 0.5) / n;
                double rr = Math.Sqrt(Math.Max(0.0, 1.0 - z * z));
                double ph = 2.0 * Math.PI * j / phi;
                pts.Add((rad * rr * Math.Cos(ph), rad * rr * Math.Sin(ph), rad * z));
            }
        }
        return pts;
    }

    public static List<(double X, double Y, double Z)> PoissonBall(int rMax, int count, ulong seed = 987654321)
    {
        var pts = new List<(double, double, double)>(count);
        ulong s = seed;
        double next()
        {
            s ^= s << 13; s ^= s >> 7; s ^= s << 17;
            return (s >> 11) * (1.0 / 9007199254740992.0);
        }
        int made = 0;
        while (made < count)
        {
            double x = (2.0 * next() - 1.0) * rMax;
            double y = (2.0 * next() - 1.0) * rMax;
            double z = (2.0 * next() - 1.0) * rMax;
            double r2 = x * x + y * y + z * z;
            if (r2 > rMax * rMax || r2 <= 0) continue;
            pts.Add((x, y, z));
            made++;
        }
        return pts;
    }

    // ---------------------------------------------------------------------------------------------------
    // Analysis.
    // ---------------------------------------------------------------------------------------------------

    public static GraphCompareRow Analyse(string name, List<(double X, double Y, double Z)> pts, int rMax, int lo, int hi)
    {
        var n = new int[rMax + 2];
        var cones = new int[rMax + 2][];
        for (int R = 0; R <= rMax + 1; R++) cones[R] = new int[Dirs.Length];
        foreach (var p in pts)
        {
            double r = Math.Sqrt(p.X * p.X + p.Y * p.Y + p.Z * p.Z);
            int R = (int)Math.Floor(r);
            if (R < 1 || R > rMax) continue;
            n[R]++;
            int c = ConeOf(p.X, p.Y, p.Z);
            if (c >= 0) cones[R][c]++;
        }

        var ratios = new List<double>();
        var rs = new List<double>();
        var counts = new List<double>();
        var aniso = new List<double>();
        double shotSq = 0.0; int shotShells = 0;
        var devSum = new double[Dirs.Length]; int devShells = 0;
        var p0 = ConeFractions();

        for (int R = lo; R <= hi; R++)
        {
            if (n[R] <= 0) continue;
            double vShell = ShellVolume(R);
            ratios.Add(n[R] / vShell);
            rs.Add(R + 0.5);
            counts.Add(n[R]);

            if (n[R] >= 40)
            {
                double tot = n[R];
                double chi = 0.0;
                for (int c = 0; c < Dirs.Length; c++)
                {
                    double f = cones[R][c] / tot;
                    double rel = (f - p0[c]) / p0[c];
                    chi += rel * rel;
                    devSum[c] += rel;
                    shotSq += (1.0 - p0[c]) / (p0[c] * tot);
                }
                aniso.Add(Math.Sqrt(chi / Dirs.Length));
                devShells++;
                shotShells++;
            }
        }

        double meanRatio = ratios.Average();
        double sdRatio = Math.Sqrt(ratios.Select(v => (v - meanRatio) * (v - meanRatio)).Average());
        double coneAniso = aniso.Count > 0 ? aniso.Average() : 0.0;
        double shot = shotShells > 0 ? Math.Sqrt(shotSq / (shotShells * Dirs.Length)) : 0.0;
        double systematic = 0.0;
        if (devShells > 0)
        {
            double s2 = 0.0;
            for (int c = 0; c < Dirs.Length; c++) { double mean = devSum[c] / devShells; s2 += mean * mean; }
            systematic = Math.Sqrt(s2 / Dirs.Length);
        }
        double shellSlope = FlowModel.LogLogSlope(rs, counts);
        return new GraphCompareRow(name, meanRatio, sdRatio, ratios.Min(), ratios.Max(), coneAniso, shot,
            systematic, shellSlope, -shellSlope,
            $"{name}: ripple sd {sdRatio:P2}, cone anisotropy {coneAniso:P2} (shot-noise level {shot:P2}, systematic {systematic:P2}), shell slope {shellSlope:F5}");
    }

    public static string Output(GraphCompareRow r)
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        string P(double v) => (100.0 * v).ToString("F2", inv) + "%";
        string F(double v, int d) => v.ToString("F" + d, inv);
        return $"   {r.Graph,-28} ratio mean {F(r.MeanRatio, 4)} sd {P(r.SdRatio)} [{F(r.MinRatio, 3)}, {F(r.MaxRatio, 3)}]  " +
               $"cone aniso {P(r.ConeAnisotropy)}  shot {P(r.ShotNoise)}  systematic {P(r.SystematicAnisotropy)}  " +
               $"shell slope {F(r.ShellSlope, 5)}  accel slope {F(r.AccelerationSlope, 5)}";
    }
}
