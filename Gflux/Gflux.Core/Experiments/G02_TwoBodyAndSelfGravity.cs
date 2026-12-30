using Gflux.Core.Discrete;

namespace Gflux.Core.Experiments;

/// <summary>One linear two-body Poisson solve: saddle point, potential and residuals.</summary>
public sealed record G02SaddleRow(string Case, double M1, double M2, double D, double Ratio,
    double SaddleMeasured, double SaddleAnalytic, double SaddleRelError,
    double PotentialMeasured, double PotentialAnalytic, double PotentialRelError,
    double GradientAtAnalyticSaddle, int Iterations, double Residual);

/// <summary>One non-linear self-gravity run of the two-body problem (field energy as a source).</summary>
public sealed record G02TwoBodyNonlinearRow(double Lambda, double H, bool Converged, int Iterations, double Residual,
    double FieldMass, double MassAmplification, double SaddleLinear, double SaddleNonlinear, double SaddleShift,
    double PotentialLinear, double PotentialNonlinear, double PotentialRelShift);

/// <summary>One single-source self-gravity run: coupling / cutoff dependence, mass amplification, radial slope.</summary>
public sealed record G02SelfGravityRow(string Case, double H, double Lambda, double M, double DomainRadius,
    bool Converged, int Iterations, double Residual, double FieldMass, double MassAmplification,
    double PotentialLinear, double PotentialNonlinear, double PotentialRelShift,
    double SlopeLinear, double SlopeNonlinear);

public sealed class G02Result
{
    public G02SaddleRow EarthMoon = null!;
    public G02SaddleRow EqualMass = null!;
    public double SuperpositionResidual;
    public G02SaddleRow LinearH1 = null!;
    public G02TwoBodyNonlinearRow[] TwoBodyNonlinear = Array.Empty<G02TwoBodyNonlinearRow>();
    public G02SelfGravityRow[] SelfGravity = Array.Empty<G02SelfGravityRow>();
}

/// <summary>
/// G02_TwoBodyAndSelfGravity.
///
/// Linear part: two point masses on the axisymmetric finite-volume mesh (AxisymmetricMesh, WeightedGraph
/// Laplacian). With  Phi = M1/r1 + M2/r2  the zero-field saddle on the axis is at
///     z* = d / (1 + sqrt(M2/M1)),
/// and there Phi is strictly non-zero (Phi(z*) = M1/z* + M2/(d - z*)). The discrete Poisson solution is
/// compared with both.
///
/// Non-linear part: the field's own energy density  rho_field = lambda |grad Phi|^2 / (8 pi)  (G = c = 1;
/// lambda = 1 is the natural coefficient of the Newtonian field energy) is added to the source and the
/// Poisson equation is iterated to a fixed point:
///     (L Phi)_ij = b_matter + lambda |grad Phi|^2 R_i h^2 / 2.
/// The iteration uses the self-consistent far field: the Dirichlet data carry the current effective mass
/// (matter + field) split between the two centres in proportion to the matter masses.
/// </summary>
public static class G02_TwoBodyAndSelfGravity
{
    public const double TotalMass = 0.5;         // r_s = 2M = 1
    public const double Separation = 100.0;      // d / r_s
    public const double EarthMoonRatio = 81.0;   // M1 : M2

    public static G02Result Run()
    {
        var result = new G02Result();

        // ---------------- linear two-body solve, h = 0.5 ----------------
        double h = 0.5;
        double zMin = AxisymmetricMesh.AlignZMin(h, 0.0, -20.0);
        var mesh = AxisymmetricMesh.Build(h, 40.0, zMin, zMin + 280.0 * h);   // 80 x 280 cells

        double m1 = TotalMass * EarthMoonRatio / (EarthMoonRatio + 1.0);
        double m2 = TotalMass / (EarthMoonRatio + 1.0);
        result.EarthMoon = LinearSaddle(mesh, "earth_moon_81:1", m1, m2, Separation);
        result.EqualMass = LinearSaddle(mesh, "equal_mass_1:1", 0.25, 0.25, Separation);
        result.SuperpositionResidual = SuperpositionResidual(mesh, m1, m2, Separation);

        // ---------------- non-linear self-gravity, two-body, h = 1 ----------------
        double hNl = 1.0;
        double zMinNl = AxisymmetricMesh.AlignZMin(hNl, 0.0, -40.0);
        var meshNl = AxisymmetricMesh.Build(hNl, 40.0, zMinNl, zMinNl + 180.0 * hNl);
        result.LinearH1 = LinearSaddle(meshNl, "earth_moon_h1_linear", m1, m2, Separation);

        var rows = new List<G02TwoBodyNonlinearRow>();
        foreach (double lambda in new[] { 0.25, 0.5, 1.0 })
        {
            var nl = NonlinearTwoBody(meshNl, m1, m2, Separation, lambda);
            double potRel = nl.Potential / result.LinearH1.PotentialMeasured - 1.0;
            rows.Add(new G02TwoBodyNonlinearRow(lambda, hNl, nl.Converged, nl.Iterations, nl.Residual,
                nl.FieldMass, nl.MassAmplification, result.LinearH1.SaddleMeasured, nl.Saddle,
                nl.Saddle - result.LinearH1.SaddleMeasured, result.LinearH1.PotentialMeasured, nl.Potential, potRel));
        }
        result.TwoBodyNonlinear = rows.ToArray();

        // ---------------- single source: coupling / cutoff dependence (R = 20) ----------------
        var single = new List<G02SelfGravityRow>();
        (double H, double Lambda)[] sweep =
        {
            (1.0, 0.25), (0.5, 0.125), (1.0, 0.5), (0.5, 0.25),
            (1.0, 1.0), (0.5, 0.5), (0.5, 1.0), (1.0, 2.0), (0.5, 2.0), (1.0, 3.0),
        };
        foreach (var (hh, lambda) in sweep)
            single.Add(SingleSource(hh, lambda, TotalMass, 20.0));

        // ---------------- single source: radial slope, linear vs non-linear (R = 60, h = 1) ----------------
        single.Add(SingleSourceSlope(1.0, 1.0, TotalMass, 60.0));

        result.SelfGravity = single.ToArray();
        return result;
    }

    // ------------------------------------------------------------------------------------------------
    // linear two-body
    // ------------------------------------------------------------------------------------------------

    private static double[] MatterSource(AxisymmetricMesh mesh, double m1, double m2, double d)
    {
        var source = new double[mesh.NodeCount];
        source[mesh.AxisCell(0.0)] += 2.0 * m1;
        source[mesh.AxisCell(d)] += 2.0 * m2;
        return source;
    }

    private static G02SaddleRow LinearSaddle(AxisymmetricMesh mesh, string name, double m1, double m2, double d)
    {
        var sources = new[] { (Z: 0.0, Mass: m1), (Z: d, Mass: m2) };
        var source = MatterSource(mesh, m1, m2, d);
        var sol = mesh.Solve(source, mesh.AnalyticBoundary(sources));
        return MeasureSaddle(mesh, sol, name, m1, m2, d);
    }

    private static G02SaddleRow MeasureSaddle(AxisymmetricMesh mesh, AxisymmetricSolution sol, string name,
        double m1, double m2, double d)
    {
        var col = sol.AxisColumn();
        double h = mesh.H, start = mesh.Z[0];
        int nz = mesh.NZ;
        double zStar = double.NaN;
        for (int j = 1; j < nz - 2; j++)
        {
            double za = start + j * h, zb = start + (j + 1) * h;
            if (za <= 0.0 || zb >= d) continue;
            double ga = (col[j + 1] - col[j - 1]) / (2.0 * h);
            double gb = (col[j + 2] - col[j]) / (2.0 * h);
            if (ga <= 0.0 && gb >= 0.0 || ga >= 0.0 && gb <= 0.0)
            {
                if (Math.Abs(gb - ga) < 1e-300) continue;
                zStar = za - ga * h / (gb - ga);
                break;   // the first sign change between the two masses is the saddle
            }
        }

        double zAnalytic = d / (1.0 + Math.Sqrt(m2 / m1));
        double phiAnalytic = m1 / zAnalytic + m2 / (d - zAnalytic);
        var (phi, _) = LagrangeUniform.Interpolate(col, start, h, zAnalytic);
        double gradAnalytic = LagrangeUniform.Interpolate(col, start, h, zAnalytic).DValue;

        return new G02SaddleRow(name, m1, m2, d, m1 / m2, zStar, zAnalytic,
            Math.Abs(zStar - zAnalytic) / zAnalytic, phi, phiAnalytic,
            Math.Abs(phi - phiAnalytic) / phiAnalytic, gradAnalytic, sol.Iterations, sol.Residual);
    }

    /// <summary>Check that the discrete Poisson operator is exactly linear: Phi(M1 + M2) = Phi(M1) + Phi(M2).</summary>
    private static double SuperpositionResidual(AxisymmetricMesh mesh, double m1, double m2, double d)
    {
        var s1 = mesh.Solve(MatterSource(mesh, m1, 0.0, d), mesh.AnalyticBoundary(new[] { (0.0, m1), (0.0, 0.0) }));
        var s2 = mesh.Solve(MatterSource(mesh, 0.0, m2, d), mesh.AnalyticBoundary(new[] { (0.0, 0.0), (d, m2) }));
        var s12 = mesh.Solve(MatterSource(mesh, m1, m2, d), mesh.AnalyticBoundary(new[] { (0.0, m1), (d, m2) }));
        double maxDiff = 0.0, maxVal = 0.0;
        for (int k = 0; k < mesh.NodeCount; k++)
        {
            maxDiff = Math.Max(maxDiff, Math.Abs(s12.Phi[k] - (s1.Phi[k] + s2.Phi[k])));
            maxVal = Math.Max(maxVal, Math.Abs(s12.Phi[k]));
        }
        return maxDiff / maxVal;
    }

    // ------------------------------------------------------------------------------------------------
    // non-linear self-gravity
    // ------------------------------------------------------------------------------------------------

    private readonly record struct NonlinearOutcome(bool Converged, int Iterations, double Residual,
        double FieldMass, double MassAmplification, double[] Phi);

    /// <summary>Cell-centred |grad Phi|^2 field-energy source  b_field = lambda |grad Phi|^2 R h^2 / 2.</summary>
    private static double[] FieldSource(AxisymmetricMesh mesh, double[] phi, double lambda)
    {
        int nr = mesh.NR, nz = mesh.NZ;
        double h = mesh.H;
        var b = new double[nr * nz];
        for (int i = 0; i < nr; i++)
        {
            for (int j = 0; j < nz; j++)
            {
                int k = i * nz + j;
                double dR = i < nr - 1
                    ? (phi[(i + 1) * nz + j] - phi[k]) / h
                    : (phi[k] - phi[(i - 1) * nz + j]) / h;
                double dZ;
                if (j == 0) dZ = (phi[k + 1] - phi[k]) / h;
                else if (j == nz - 1) dZ = (phi[k] - phi[k - 1]) / h;
                else dZ = (phi[k + 1] - phi[k - 1]) / (2.0 * h);
                b[k] = lambda * (dR * dR + dZ * dZ) * mesh.R[i] * h * h * 0.5;
            }
        }
        return b;
    }

    private static NonlinearOutcome SolveNonlinear(AxisymmetricMesh mesh, (double Z, double Mass)[] sources,
        double lambda, double tolerance = 1e-8, int maxIterations = 150, double capFactor = 8.0)
    {
        int n = mesh.NodeCount;
        var matter = new double[n];
        double mSum = 0.0;
        foreach (var s in sources) { matter[mesh.AxisCell(s.Z)] += 2.0 * s.Mass; mSum += s.Mass; }
        var masses = sources.Select(s => s.Mass).ToArray();

        var phi = mesh.Solve(matter, mesh.AnalyticBoundary(sources, masses)).Phi;
        bool converged = false;
        int iterations = 0;
        double rel = double.NaN, fieldMass = 0.0, amplification = 1.0;

        for (int it = 1; it <= maxIterations; it++)
        {
            iterations = it;
            var bf = FieldSource(mesh, phi, lambda);
            fieldMass = 0.0;
            for (int k = 0; k < n; k++) fieldMass += bf[k];
            fieldMass *= 0.5;
            double effective = mSum + fieldMass;
            amplification = effective / mSum;
            if (!double.IsFinite(effective) || effective > capFactor * mSum) { converged = false; break; }

            var massesEff = new double[masses.Length];
            for (int m = 0; m < masses.Length; m++) massesEff[m] = masses[m] + fieldMass * masses[m] / mSum;
            var bnd = mesh.AnalyticBoundary(sources, massesEff);
            var total = new double[n];
            for (int k = 0; k < n; k++) total[k] = matter[k] + bf[k];
            var next = mesh.Solve(total, bnd).Phi;

            double maxDelta = 0.0, maxVal = 0.0;
            for (int k = 0; k < n; k++)
            {
                maxDelta = Math.Max(maxDelta, Math.Abs(next[k] - phi[k]));
                maxVal = Math.Max(maxVal, Math.Abs(next[k]));
            }
            rel = maxVal > 0 ? maxDelta / maxVal : 0.0;
            phi = next;
            if (rel < tolerance) { converged = true; break; }
        }

        // field mass of the final iterate
        var bfFinal = FieldSource(mesh, phi, lambda);
        fieldMass = 0.0;
        for (int k = 0; k < n; k++) fieldMass += bfFinal[k];
        fieldMass *= 0.5;
        amplification = (mSum + fieldMass) / mSum;

        return new NonlinearOutcome(converged, iterations, rel, fieldMass, amplification, phi);
    }

    private sealed record TwoBodyNonlinearOutcome(bool Converged, int Iterations, double Residual,
        double FieldMass, double MassAmplification, double Saddle, double Potential);

    private static TwoBodyNonlinearOutcome NonlinearTwoBody(AxisymmetricMesh mesh, double m1, double m2, double d,
        double lambda)
    {
        var sources = new[] { (Z: 0.0, Mass: m1), (Z: d, Mass: m2) };
        var nl = SolveNonlinear(mesh, sources, lambda);
        var sol = new AxisymmetricSolution { Mesh = mesh, Phi = nl.Phi };
        var row = MeasureSaddle(mesh, sol, "nonlinear", m1, m2, d);
        return new TwoBodyNonlinearOutcome(nl.Converged, nl.Iterations, nl.Residual, nl.FieldMass,
            nl.MassAmplification, row.SaddleMeasured, row.PotentialMeasured);
    }

    private static G02SelfGravityRow SingleSource(double h, double lambda, double mass, double rMax)
    {
        double zMin = AxisymmetricMesh.AlignZMin(h, 0.0, -rMax);
        var mesh = AxisymmetricMesh.Build(h, rMax, zMin, zMin + 2.0 * rMax);
        var sources = new[] { (Z: 0.0, Mass: mass) };
        var matter = new double[mesh.NodeCount];
        matter[mesh.AxisCell(0.0)] += 2.0 * mass;
        var linear = mesh.Solve(matter, mesh.AnalyticBoundary(sources));
        var nl = SolveNonlinear(mesh, sources, lambda);

        var colLin = linear.AxisColumn();
        var colNl = new double[mesh.NZ];
        for (int j = 0; j < mesh.NZ; j++) colNl[j] = nl.Phi[j];
        double zProbe = Math.Min(10.0, 0.4 * rMax);
        double pLin = LagrangeUniform.Interpolate(colLin, mesh.Z[0], mesh.H, zProbe).Value;
        double pNl = LagrangeUniform.Interpolate(colNl, mesh.Z[0], mesh.H, zProbe).Value;
        double sLin = FitSlope(mesh, colLin, 10.0, Math.Min(50.0, 0.8 * rMax));
        double sNl = FitSlope(mesh, colNl, 10.0, Math.Min(50.0, 0.8 * rMax));

        return new G02SelfGravityRow($"R{rMax:0}", h, lambda, mass, rMax, nl.Converged, nl.Iterations, nl.Residual,
            nl.FieldMass, nl.MassAmplification, pLin, pNl, pNl / pLin - 1.0, sLin, sNl);
    }

    private static G02SelfGravityRow SingleSourceSlope(double h, double lambda, double mass, double rMax)
        => SingleSource(h, lambda, mass, rMax);

    private static double FitSlope(AxisymmetricMesh mesh, double[] column, double r1, double r2)
    {
        double r0 = mesh.R[0];
        double sx = 0, sy = 0, sxy = 0, sxx = 0;
        int n = 0;
        for (int j = 0; j < mesh.NZ; j++)
        {
            double z = mesh.Z[j];
            if (z < r1 || z > r2) continue;
            double r = Math.Sqrt(r0 * r0 + z * z);
            if (column[j] <= 0) continue;
            double x = Math.Log(r), y = Math.Log(column[j]);
            sx += x; sy += y; sxy += x * y; sxx += x * x; n++;
        }
        if (n < 2) return double.NaN;
        double mx = sx / n, my = sy / n;
        return (sxy - n * mx * my) / (sxx - n * mx * mx);
    }
}
