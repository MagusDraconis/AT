using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_123 - ENERGY FLUX AND DIRECTIONAL LIGHT-SPEED AUDIT.
///
/// Premises: G_104 scalar diffusion field; G_105 no gravitational backreaction; G_122 change not required;
/// A = (1/d) ln rho, K = exp(A), g00 = -K^2; the 96-cell ring (the cubic substrate only for the named vector sector,
/// which this audit does not enter).
///
/// The audit asks whether AT can derive a QUANTIZED RADIAL ENERGY FLUX that causes gravity and produces a physically
/// measurable directional light-speed asymmetry. It measures the existing flux candidates and their units, the
/// conservation laws and the energy balance, the reflection asymmetry and the emergence of a centre and direction, the
/// quantization of the flux, the coupling gain at fixed rho, the one-way and round-trip light-speed comparison, the
/// limit cases, and what removing each of the three assumptions costs. Prefer refutation; report measured evidence only.
///
/// Every count is on the 96-cell ring; the cubic substrate is forbidden and not named. A negative verdict is valid.
/// </summary>
public sealed class Y_G_123_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_123_Tests(ITestOutputHelper output) : base(output) { }

    private static string N(double v) => v.ToString("E3", System.Globalization.CultureInfo.InvariantCulture);
    private static string F(double v, int digits) => v.ToString("F" + digits, System.Globalization.CultureInfo.InvariantCulture);

    private static StringBuilder Start(params string[] assumptions)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ASSUMPTIONS");
        foreach (var a in assumptions) sb.AppendLine("  - " + a);
        sb.AppendLine();
        return sb;
    }

    [Fact]
    public void Y_G_123_01_TheFluxCandidatesAndTheirUnits()
    {
        PrintHeader("G_123 - task 1: the existing flux candidates and the dimensional table");
        var sb = Start(
            "the field is a scalar number per cell; no physical unit is attached to rho;",
            "the only conserved current is the density current of the continuity law (G_104);",
            "the link holonomy 2 pi / 96 is a phase quantum (FluxOriginAudit), not an energy flux.");
        sb.Append(EnergyFluxAudit.OutputCandidates());
        sb.AppendLine();
        sb.Append(EnergyFluxAudit.OutputDimensional());
        Output.WriteLine(sb.ToString());

        var candidates = EnergyFluxAudit.Candidates();
        Assert.Equal(6, candidates.Length);
        Assert.Equal("mass", candidates[0].Conserved);       // the density current is the conserved one
        Assert.Equal("NO", candidates[3].Conserved);          // the energy flux is NOT conserved
        Assert.Contains("NOT DERIVED", candidates[5].Reading); // no 0..1 fraction
        var dim = EnergyFluxAudit.Dimensional();
        Assert.Equal(6, dim.Length);
        Assert.Equal("BOUNDARY", dim[5].Derived);             // a physical energy flux needs h and tau, both boundary
        Assert.Contains("unbounded", dim[1].Reading);
    }

    [Fact]
    public void Y_G_123_02_ConservationAndRedistribution()
    {
        PrintHeader("G_123 - task 2: mass, continuity, energy and the net flux");
        Output.WriteLine(EnergyFluxAudit.OutputConservation());

        var rows = EnergyFluxAudit.Conservation();
        Assert.Equal(5, rows.Length);
        // mass and continuity hold to the rounding floor
        Assert.True(rows[0].Residual <= 1e-12);
        Assert.True(rows[1].Residual <= 1e-12);
        // the energy is NOT conserved: it decays 62.5 % per tick
        Assert.True(rows[2].Residual > 0.5);
        Assert.Equal(0.625, rows[2].Residual, 6);
        // the net directed flux vanishes identically
        Assert.True(rows[3].Residual <= 1e-15);
        // and mass does redistribute
        Assert.True(rows[4].Residual > 0.0);
    }

    [Fact]
    public void Y_G_123_03_NoCentreAndNoDirectionEmerge()
    {
        PrintHeader("G_123 - task 3: reflection asymmetry, a centre and an outward direction");
        Output.WriteLine(EnergyFluxAudit.OutputDirection());

        var rows = EnergyFluxAudit.Direction();
        Assert.Equal(4, rows.Length);
        Assert.True(Math.Abs(rows[0].Measure) <= 1e-12);      // sum J = 0
        Assert.True(rows[1].Measure <= 1e-12);               // the flux is odd about the bump's centre
        Assert.Equal(1.0, rows[2].Measure, 12);               // one reflection centre: the symmetric bump
        Assert.True(rows[3].Measure <= 1e-12);               // the law is reflection-covariant
        // and an asymmetric state has NO reflection centre
        Assert.Equal(0, EnergyFluxAudit.ReflectionCentres(EnergyFluxAudit.Asymmetric()));
        Assert.Equal(1, EnergyFluxAudit.ReflectionCentres(EnergyFluxAudit.Bump()));
    }

    [Fact]
    public void Y_G_123_04_NothingIsQuantized()
    {
        PrintHeader("G_123 - task 4: quantization of the flux");
        Output.WriteLine(EnergyFluxAudit.OutputQuantization());

        var rows = EnergyFluxAudit.Quantization();
        Assert.Equal(4, rows.Length);
        Assert.StartsWith("11 of 11", rows[0].Measure, StringComparison.Ordinal);
        Assert.StartsWith("101 of 101", rows[1].Measure, StringComparison.Ordinal);
        Assert.Contains("NOT quantized", rows[2].Reading);
        // the one quantum is the holonomy phase
        Assert.Equal(2.0 * Math.PI / 96.0, FluxOriginAudit.TheSubstrateQuantum(), 12);
        Assert.True(FluxOriginAudit.TheFluxIsQuantisedByCompactness());
        Assert.Contains("phase", rows[3].Reading);
    }

    [Fact]
    public void Y_G_123_05_TheGravityCouplingGainIsZero()
    {
        PrintHeader("G_123 - task 5: at fixed rho, does a flux variation move K, g00 or 1+z?");
        Output.WriteLine(EnergyFluxAudit.OutputCoupling());

        var rows = EnergyFluxAudit.Coupling();
        Assert.Equal(4, rows.Length);
        Assert.All(rows, r => Assert.Equal(0.0, r.Gain));
        Assert.Equal(0.0, EnergyFluxAudit.CouplingGain(), 12);
        // the readouts are pointwise in rho (d = 3)
        Assert.Equal(Math.Pow(1.5, 1.0 / 3.0), EnergyFluxAudit.Clock(1.5), 12);
        Assert.Equal(-Math.Pow(1.5, 2.0 / 3.0), EnergyFluxAudit.G00(1.5), 12);
        Assert.Equal(Math.Pow(1.5, 1.0 / 3.0), EnergyFluxAudit.OnePlusZ(1.5, 1.0), 12);
        Assert.Equal(Math.Pow(1.5, -1.0 / 3.0), EnergyFluxAudit.OnePlusZ(1.0, 1.5), 12);
        // the two flux candidates differ at the same configuration and nothing moves
        Assert.True(rows[3].AtRhoA > 1e-3);
    }

    [Fact]
    public void Y_G_123_06_OneWayIsCoordinateRoundTripIsSymmetric()
    {
        PrintHeader("G_123 - task 6: one-way versus round-trip light speed");
        Output.WriteLine(EnergyFluxAudit.OutputLightSpeed());

        var rows = EnergyFluxAudit.LightSpeed();
        Assert.Equal(4, rows.Length);
        // one-way forward equals backward in the isotropic conformal metric
        Assert.Equal(0.0, Math.Abs(rows[0].A - rows[0].B), 12);
        Assert.Equal("COORDINATE", rows[0].Class);
        // round trip = 2 / K and it is symmetric
        Assert.Equal(2.0 / EnergyFluxAudit.LightSpeed(1.5), rows[1].B, 12);
        Assert.Equal(0.0, rows[1].A, 12);
        Assert.Equal("PHYSICAL", rows[1].Class);
        // under a synchronization shift the one-way difference is 2 (slope 1), while the round trip is invariant
        Assert.Equal(2.0, Math.Abs(rows[2].A - rows[2].B), 12);
        Assert.Equal("COORDINATE", rows[2].Class);
        Assert.Equal(rows[1].B, rows[3].B, 12);
    }

    [Fact]
    public void Y_G_123_07_TheLimitCases()
    {
        PrintHeader("G_123 - task 7: zero flux, maximal flux, homogeneous rho, direction reversal");
        Output.WriteLine(EnergyFluxAudit.OutputLimits());

        var rows = EnergyFluxAudit.Limits();
        Assert.Equal(4, rows.Length);
        // zero flux (homogeneous) and direction reversal: everything is zero
        Assert.Equal(0.0, rows[0].ConservationResidual, 12);
        Assert.Equal(0.0, rows[0].GravityResidual, 12);
        Assert.Equal(0.0, rows[0].OpticalResidual, 12);
        Assert.True(rows[2].ConservationResidual <= 1e-12);
        Assert.True(rows[2].GravityResidual <= 1e-12);
        Assert.True(rows[2].OpticalResidual <= 1e-12);
        // maximal flux: mass is still conserved, and the gravity residual is the rho change, not a flux coupling
        Assert.True(rows[1].ConservationResidual <= 1e-12);
        Assert.True(rows[1].GravityResidual > 1e-3);
        Assert.Equal(0.0, rows[1].OpticalResidual, 12);
        // the energy decays in every case
        Assert.Equal(0.625, rows[3].ConservationResidual, 6);
    }

    [Fact]
    public void Y_G_123_08_RemovingTheAssumptionsCostsNothing()
    {
        PrintHeader("G_123 - task 8: remove flux, direction and quantization separately");
        Output.WriteLine(EnergyFluxAudit.OutputRemoval());

        var rows = EnergyFluxAudit.Removal();
        Assert.Equal(3, rows.Length);
        Assert.All(rows, r => Assert.Equal(0, r.LostObservables));
        Assert.Equal(0, EnergyFluxAudit.LostObservables());
        // and no observable in the inventory names a spectral object either (G_119/G_011)
        var (inventory, spectral, offenders) = FingerprintJustificationAudit.NoObservableIsSpectral();
        Assert.True(inventory >= 11);
        Assert.Equal(0, spectral);
        Assert.Empty(offenders);
    }

    [Fact]
    public void Y_G_123_09_TheVerdictIsFailure()
    {
        PrintHeader("G_123 - the classification and the verdict");
        Output.WriteLine(EnergyFluxAudit.OutputClassification());
        Output.WriteLine(EnergyFluxAudit.OutputVerdict());

        Assert.Equal("FAILURE", EnergyFluxAudit.VerdictName());
        Assert.Contains("FAILURE", EnergyFluxAudit.VerdictText());
        Assert.Contains("EVERY REQUIRED INGREDIENT IS EITHER CONTINUOUS, ZERO, ASSUMED OR COORDINATE",
            EnergyFluxAudit.VerdictText());
        // the classification counts
        var cls = EnergyFluxAudit.Classification();
        Assert.Equal(12, cls.Length);
        Assert.Equal(6, cls.Count(c => c.Class == "DERIVED"));
        Assert.Equal(3, cls.Count(c => c.Class == "ABSENT"));
        Assert.Equal(2, cls.Count(c => c.Class == "ASSUMED"));
        Assert.Equal(1, cls.Count(c => c.Class == "COORDINATE"));
        // the three measurements behind the verdict are live
        Assert.Equal(0.0, EnergyFluxAudit.CouplingGain(), 12);
        Assert.Equal(0, EnergyFluxAudit.LostObservables());
        Assert.True(EnergyFluxAudit.Conservation()[3].Residual <= 1e-15);
    }
}
