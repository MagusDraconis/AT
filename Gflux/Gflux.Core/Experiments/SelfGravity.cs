using Gflux.Core.Discrete;

namespace Gflux.Core.Experiments;

public readonly record struct SelfGravityOutcome(bool Converged, int Iterations, double Residual,
    double SourceMass, double FieldMass, double MassAmplification, double[] Phi);

/// <summary>
/// Shared non-linear self-gravity helpers (G02, G04): the field-energy source
///     b_field = lambda |grad Phi|^2 R_i h^2 / 2        (rho_field = lambda |grad Phi|^2 / (8 pi), G = c = 1)
/// and the Picard fixed-point solver on the axisymmetric mesh.
/// </summary>
public static class SelfGravity
{
    /// <summary>Cell-centred |grad Phi|^2 field-energy source  b_field = lambda |grad Phi|^2 R h^2 / 2.</summary>
    public static double[] FieldSource(AxisymmetricMesh mesh, double[] phi, double lambda)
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

    /// <summary>
    /// Single-monopole self-gravity: iterate  Phi = L^{-1}(b_matter + lambda |grad Phi|^2 R h^2 / 2)
    /// with the far-field Dirichlet data carrying the current total effective mass at z = 0.
    /// </summary>
    public static SelfGravityOutcome Solve(AxisymmetricMesh mesh, double[] matter, double lambda,
        double tolerance = 1e-8, int maxIterations = 300, double capFactor = 8.0)
    {
        int n = mesh.NodeCount;
        double m0 = 0.0;
        for (int k = 0; k < n; k++) m0 += matter[k];
        m0 *= 0.5;

        var phi = mesh.Solve(matter, mesh.AnalyticBoundary(new[] { (Z: 0.0, Mass: m0) })).Phi;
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
            double effective = m0 + fieldMass;
            amplification = effective / m0;
            if (!double.IsFinite(effective) || effective > capFactor * m0) { converged = false; break; }

            var bnd = mesh.AnalyticBoundary(new[] { (Z: 0.0, Mass: effective) });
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

        var bfFinal = FieldSource(mesh, phi, lambda);
        fieldMass = 0.0;
        for (int k = 0; k < n; k++) fieldMass += bfFinal[k];
        fieldMass *= 0.5;
        amplification = (m0 + fieldMass) / m0;

        return new SelfGravityOutcome(converged, iterations, rel, m0, fieldMass, amplification, phi);
    }

    /// <summary>
    /// Uniform-density sphere of radius <paramref name="coreRadius"/> and total mass <paramref name="mass"/>
    /// on the axisymmetric mesh: exact radial integral of the ring cross-section, midpoint quadrature in z.
    /// Returns the source vector b (b = 2 * mass in the cell).
    /// </summary>
    public static double[] UniformSphereSource(AxisymmetricMesh mesh, double coreRadius, double mass, int zSamples = 40)
    {
        double h = mesh.H;
        double rho = 3.0 * mass / (4.0 * Math.PI * coreRadius * coreRadius * coreRadius);
        var b = new double[mesh.NodeCount];
        for (int i = 0; i < mesh.NR; i++)
        {
            double ra = i * h, rb = (i + 1) * h;
            if (ra >= coreRadius) break;
            for (int j = 0; j < mesh.NZ; j++)
            {
                double za = mesh.Z[j] - 0.5 * h;
                double massCell = 0.0;
                for (int s = 0; s < zSamples; s++)
                {
                    double z = za + (s + 0.5) / zSamples * h;
                    double rs2 = coreRadius * coreRadius - z * z;
                    if (rs2 <= 0.0) continue;
                    double rc = Math.Min(rb, Math.Sqrt(rs2));
                    if (rc > ra) massCell += Math.PI * (rc * rc - ra * ra) * (h / zSamples);
                }
                b[mesh.Index(i, j)] += 2.0 * rho * massCell;
            }
        }
        return b;
    }
}
