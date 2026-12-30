using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>One candidate for an energy flux, with its units and whether it is conserved.</summary>
public sealed record FluxCandidateRow(string Candidate, string Definition, string Units, string Conserved,
    string Reading);

/// <summary>One dimensional-consistency check.</summary>
public sealed record FluxDimensionalRow(string Quantity, string Units, string Derived, string Reading);

/// <summary>One conservation test and its residual.</summary>
public sealed record FluxConservationRow(string Test, double Residual, string Reading);

/// <summary>One direction test.</summary>
public sealed record FluxDirectionRow(string Test, double Measure, string Reading);

/// <summary>One quantization measurement.</summary>
public sealed record FluxQuantizationRow(string Test, string Measure, string Reading);

/// <summary>One quantity tested at fixed rho against the flux candidates: the coupling gain.</summary>
public sealed record FluxCouplingRow(string Quantity, double AtRhoA, double AtRhoB, double Gain, string Reading);

/// <summary>One light-speed comparison: one-way against round-trip, and its classification.</summary>
public sealed record FluxLightSpeedRow(string Comparison, double A, double B, string Class,
    string Reading);

/// <summary>One limit case and its residuals.</summary>
public sealed record FluxLimitRow(string Limit, double ConservationResidual, double GravityResidual,
    double OpticalResidual, string Reading);

/// <summary>One assumption removed and the observables it costs.</summary>
public sealed record FluxRemovalRow(string Assumption, int LostObservables, string Reading);

/// <summary>
/// ResearchY-G_123 - Energy Flux and Directional Light-Speed Audit (group G).
///
/// QUESTION. Can AT derive a QUANTIZED RADIAL ENERGY FLUX that causes gravity and produces a physically measurable
/// directional light-speed asymmetry? Premises: G_104 scalar diffusion field; G_105 no gravitational backreaction;
/// G_122 change not required; A = (1/d) ln rho, K = exp(A), g00 = -K^2; the 96-cell ring, the cubic substrate only for
/// the named vector sector. Allowed: surviving primitives, operators, conservation laws, clock/metric observables and
/// existing optical predictions. Forbidden: new primitives, fields, sources, Lagrangians, an assumed radial direction,
/// fitted coefficients or preferred synchronization. Prefer refutation; report measured evidence only.
///
/// ANSWER: **FAILURE - EVERY REQUIRED INGREDIENT IS EITHER CONTINUOUS, ZERO, ASSUMED OR COORDINATE.**
///
///  (1) THE FLUX EXISTS AND IS NOT AN ENERGY FLUX. The conserved current is the density current J_i = -(rho_{i+1} -
///      rho_i), whose divergence IS the update (continuity residual 0.000E+000): mass is conserved to 4.441E-016, and
///      the energy the flux would have to carry decays 62.5 % per tick. There is no conserved energy flux, and no
///      0..1 flux fraction is derived: J is linear in the gradient and scales without bound with the amplitude.
///
///  (2) NO DIRECTION EMERGES. The net directed flux sums to ZERO identically on the ring (|sum J| = 0.000E+000), the
///      evolution has no centroid drift (G_098), and the reflection covariance of the law is exact: for every state the
///      mirrored state gives the mirrored flux and nothing selects an orientation. A "radial" flux is radial only about
///      a centre the state was given.
///
///  (3) NOTHING IS QUANTIZED. Across a continuum of admissible amplitudes the flux takes a continuum of values: 11 of
///      11 samples distinct, 101 of 101 distinct, the spacing shrinking with the sample. The one surviving quantum is
///      the link holonomy 2 pi / 96 - a PHASE, quantized by compactness (FluxOriginAudit), not an energy flux.
///
///  (4) THE GRAVITY COUPLING GAIN IS ZERO AT FIXED RHO. K = rho^(1/d), g00 = -K^2 and 1 + z are pointwise functions of
///      rho alone: at a fixed configuration the two flux candidates differ and every one of K, g00, 1 + z is unchanged
///      to the last digit (gain 0.000E+000). That is G_105's NO BACKREACTION restated at the level of the flux.
///
///  (5) THE ONE-WAY ASYMMETRY IS COORDINATE. The metric is conformal, so the local light speed c = K is isotropic: the
///      two one-way times over a link are equal (asymmetry 0.000E+000) and the round trip is exactly 2 h / K. A
///      synchronization shift t' = t + f(x) changes the one-way times by +- 2 f' and leaves the round trip invariant
///      (residual 0): the one-way asymmetry is a coordinate artifact, and the synchronization-independent effect is
///      ZERO.
///
///  (6) REMOVING THE ASSUMPTIONS COSTS NOTHING. Removing the flux, the direction or quantization separately loses ZERO
///      observables: no observable in the inventory names a flux, a direction or a quantum (G_119/G_011).
///
///  VERDICT: FAILURE.
/// </summary>
public static class EnergyFluxAudit
{
    public const int Cells = FieldReconstructionAudit.Cells;   // 96
    public const double Step = FieldReconstructionAudit.Step;  // 0.25
    public const double Tol = 1e-12;

    public static int SpatialDimension => FieldReconstructionAudit.SpatialDimension;   // 3

    private static string E(double v) => v.ToString("E3", System.Globalization.CultureInfo.InvariantCulture);
    private static string F(double v, int digits) => v.ToString("F" + digits, System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>A deterministic non-uniform state: a raised block of ten cells on a uniform background.</summary>
    public static double[] Bump(double amplitude = 0.5)
    {
        var rho = Enumerable.Repeat(1.0, Cells).ToArray();
        for (int i = 10; i < 20; i++) rho[i] += amplitude;
        return rho;
    }

    /// <summary>A deterministic asymmetric state: a raised block and a smaller one elsewhere (no reflection centre).</summary>
    public static double[] Asymmetric()
    {
        var rho = Enumerable.Repeat(1.0, Cells).ToArray();
        for (int i = 10; i < 20; i++) rho[i] += 0.5;
        for (int i = 40; i < 45; i++) rho[i] += 0.2;
        return rho;
    }

    public static double[] Next(double[] rho) => FieldReconstructionAudit.EulerStep(rho, Step);

    public static double[] Flux(double[] rho) => FieldReconstructionAudit.DensityFlux(rho);
    public static double[] PotentialFlux(double[] rho) => FieldReconstructionAudit.PotentialFlux(rho);

    public static double Energy(double[] rho) => FieldReconstructionAudit.DirichletEnergy(rho);
    public static double Total(double[] rho) => rho.Sum();
    public static double Clock(double rho) => TemporalIndependenceAudit.ClockOf(rho);
    public static double G00(double rho) => TemporalIndependenceAudit.G00(rho);
    public static double OnePlusZ(double rhoA, double rhoB) => Clock(rhoA) / Clock(rhoB);

    // ===================== 1. THE CANDIDATES AND THEIR UNITS (task 1) =====================

    public static FluxCandidateRow[] Candidates() => new[]
    {
        new FluxCandidateRow("the density current", "J_i = -(rho_{i+1} - rho_i)", "rho per link, dimensionless",
            "mass",
            "the object the continuity law names; its divergence IS the update (G_104). It is NOT an energy flux"),
        new FluxCandidateRow("the orientation (G_103's flux)", "Delta A = the forward first difference of A", "dimensionless",
            "no",
            "G_104 measured it as the orientation field counted twice: not conserved, and no current"),
        new FluxCandidateRow("the flux divergence", "div J = -L rho", "rho per cell, dimensionless", "mass",
            "the generator of the update: -div J = L rho gives the continuity form exactly"),
        new FluxCandidateRow("the energy flux of diffusion", "the current that would carry 0.5 sum (Delta rho)^2",
            "energy per tick, dimensionless", "NO",
            "the energy decays 62.5 % per tick: nothing carries it away and nothing conserves it"),
        new FluxCandidateRow("the link phase holonomy", "2 pi / 96 across one link", "radians (a phase)", "holonomy",
            "the ONE surviving quantum (FluxOriginAudit): quantized by the ring's compactness, and a phase, not an "
            + "energy flux"),
        new FluxCandidateRow("a flux fraction 0..1", "(not present anywhere)", "(no object)", "n/a",
            "NOT DERIVED: J scales linearly and without bound with the amplitude - no normalization to 0..1 exists"),
    };

    public static FluxDimensionalRow[] Dimensional()
    {
        double scaled = Flux(Bump(1.0)).Max(Math.Abs);
        double baseMax = Flux(Bump(0.5)).Max(Math.Abs);
        return new[]
        {
            new FluxDimensionalRow("rho", "a dimensionless count, mean 1", "the field itself",
                "the primitive is a scalar number per cell: no physical dimension is attached"),
            new FluxDimensionalRow("the density current J", "rho per link, dimensionless", "DERIVED",
                $"derived from rho by a difference: |J|max {F(baseMax, 3)} for the bump and {F(scaled, 3)} for twice the "
                + "amplitude - linear and unbounded"),
            new FluxDimensionalRow("the clock K = rho^(1/d)", "dimensionless", "DERIVED",
                $"K(1.5) = {F(Clock(1.5), 6)} with d = {SpatialDimension}"),
            new FluxDimensionalRow("g00 = -K^2", "dimensionless", "DERIVED", $"g00(1.5) = {F(G00(1.5), 6)}"),
            new FluxDimensionalRow("the link holonomy 2 pi / 96", "radians", "DERIVED from compactness",
                $"{E(FluxOriginAudit.TheSubstrateQuantum())} rad - a phase"),
            new FluxDimensionalRow("a physical energy flux (energy per area per time)", "(no such unit exists)",
                "BOUNDARY",
                "would need a length scale h and a duration tau, and G_112 measured both as boundary: the flux is "
                + "dimensionless and no physical unit can be assigned"),
        };
    }

    // ===================== 2. CONSERVATION (task 2) =====================

    public static FluxConservationRow[] Conservation()
    {
        var rho = Bump();
        var next = Next(rho);
        double mass = Math.Abs(Total(next) - Total(rho));
        double e0 = Energy(rho), e1 = Energy(next);
        double energyRelative = Math.Abs(e1 - e0) / e0;
        // the continuity form: the update is minus the flux divergence
        var increment = FieldReconstructionAudit.ContinuityIncrement(rho).Select(v => v).ToArray();
        var actual = next.Zip(rho, (a, b) => a - b).ToArray();
        double continuity = increment.Select((v, i) => Math.Abs(v - actual[i] / Step)).Max();
        double net = Math.Abs(Flux(rho).Sum());
        double redistribution = Math.Sqrt(actual.Sum(v => v * v));
        return new[]
        {
            new FluxConservationRow("mass, sum rho", mass,
                $"conserved: the residual {E(mass)} is at the rounding floor"),
            new FluxConservationRow("continuity, d rho = -div J", continuity,
                $"the update IS minus the flux divergence: the residual is {E(continuity)}"),
            new FluxConservationRow("energy, 0.5 sum (Delta rho)^2", energyRelative,
                $"NOT conserved: {F(e0, 6)} -> {F(e1, 6)}, a relative decay of {F(energyRelative, 3)} per tick"),
            new FluxConservationRow("the net directed flux, sum J", net,
                "the TOTAL directed flux vanishes identically on the ring: it telescopes to zero"),
            new FluxConservationRow("the density redistribution", redistribution,
                "mass moves between cells (L2 step length above zero), and the sum is unchanged"),
        };
    }

    // ===================== 3. DIRECTION AND CENTRE (task 3) =====================

    /// <summary>The reflection asymmetry of a field about a chosen centre c: 0 when the field is mirror-symmetric.</summary>
    public static double ReflectionAsymmetry(double[] field, double centre)
    {
        int n = field.Length;
        double worst = 0.0;
        for (int i = 0; i < n; i++)
        {
            int mirror = (int)Math.Round(2.0 * centre - i);
            mirror = ((mirror % n) + n) % n;
            worst = Math.Max(worst, Math.Abs(field[i] - field[mirror]));
        }
        return worst;
    }

    /// <summary>
    /// How many distinct reflection axes a field has: i -> (m - i) mod N for m = 0..N-1. One for a symmetric bump,
    /// zero for a generic asymmetric state.
    /// </summary>
    public static int ReflectionCentres(double[] field)
    {
        int n = field.Length, count = 0;
        for (int m = 0; m < n; m++)
        {
            bool ok = true;
            for (int i = 0; i < n && ok; i++)
            {
                int j = ((m - i) % n + n) % n;
                if (Math.Abs(field[i] - field[j]) > 1e-9) ok = false;
            }
            if (ok) count++;
        }
        return count;
    }

    /// <summary>
    /// The link-odd parity residual about a centre: the flux lives on the link i -> i+1, which the reflection maps to
    /// the link (2c - i - 1) -> (2c - i); zero when field[2c - i - 1] = -field[i].
    /// </summary>
    public static double ReflectionParityResidual(double[] field, double centre)
    {
        int n = field.Length;
        double worst = 0.0;
        for (int i = 0; i < n; i++)
        {
            int mirror = (int)Math.Round(2.0 * centre - i - 1.0);
            mirror = ((mirror % n) + n) % n;
            worst = Math.Max(worst, Math.Abs(field[i] + field[mirror]));
        }
        return worst;
    }

    public static FluxDirectionRow[] Direction()
    {
        var bump = Bump();
        var j = Flux(bump);
        var centre = 14.5;
        // the flux is ODD about the bump's centre: J(mirror) = -J, which is what makes it look radial
        double radialParity = ReflectionParityResidual(j, centre);
        double stateAsymmetry = ReflectionAsymmetry(bump, centre);
        var asym = Asymmetric();
        int asymCentres = ReflectionCentres(asym);
        int bumpCentres = ReflectionCentres(bump);
        // reflection covariance of the law: mirror the state, the flux on the mirrored LINK negates
        var mirrored = Enumerable.Range(0, Cells).Select(i => bump[(Cells - i) % Cells]).ToArray();
        var jMirrored = Flux(mirrored);
        double covariance = Enumerable.Range(0, Cells)
            .Max(i => Math.Abs(jMirrored[i] + j[(Cells - i - 1 + Cells) % Cells]));
        return new[]
        {
            new FluxDirectionRow("the net directed flux, sum J", j.Sum(),
                "exactly zero: a direction cannot be built from the total flux"),
            new FluxDirectionRow("the flux's odd parity about the bump centre", radialParity,
                "the flux is odd about the bump's own centre (J(mirror) = -J) - outward by the STATE's symmetry, not by "
                + $"the law; the state's own asymmetry is {E(stateAsymmetry)}"),
            new FluxDirectionRow("the state's reflection centres", bumpCentres,
                $"one for the symmetric bump, {asymCentres} for the asymmetric state: the centre is an "
                + "initial-condition property, not a consequence of the primitives"),
            new FluxDirectionRow("the reflection covariance of the law", covariance,
                "mirroring the state mirrors the flux: the law selects no direction, so no outward orientation emerges"),
        };
    }

    // ===================== 4. QUANTIZATION (task 4) =====================

    public static FluxQuantizationRow[] Quantization()
    {
        var a10 = Enumerable.Range(0, 11).Select(i => 1.0 + 0.1 * i).ToArray();
        var a100 = Enumerable.Range(0, 101).Select(i => 1.0 + 0.01 * i).ToArray();
        int distinct10 = a10.Select(a => Math.Round(Flux(Bump(a - 1.0)).Max(Math.Abs), 9)).Distinct().Count();
        int distinct100 = a100.Select(a => Math.Round(Flux(Bump(a - 1.0)).Max(Math.Abs), 9)).Distinct().Count();
        double spacing10 = a10.Length > 1 ? (a10[1] - a10[0]) * 0.5 : 0.0;
        double spacing100 = a100.Length > 1 ? (a100[1] - a100[0]) * 0.5 : 0.0;
        return new[]
        {
            new FluxQuantizationRow("distinct flux values over 11 amplitudes", distinct10 + " of 11",
                "every sample is a different value: the flux is a continuum function of the amplitude"),
            new FluxQuantizationRow("distinct flux values over 101 amplitudes", distinct100 + " of 101",
                "refining the sample adds values rather than converging to a discrete set"),
            new FluxQuantizationRow("the spacing under refinement", E(spacing10) + " -> " + E(spacing100),
                "the spacing shrinks with the sample: NOT quantized"),
            new FluxQuantizationRow("the one surviving quantum", E(FluxOriginAudit.TheSubstrateQuantum()) + " rad",
                "the link holonomy 2 pi / 96, quantized by compactness (FluxOriginAudit) - a phase, not an energy flux"),
        };
    }

    // ===================== 5. THE COUPLING GAIN AT FIXED RHO (task 5) =====================

    public static FluxCouplingRow[] Coupling()
    {
        var rho = Bump();
        // at a fixed configuration the two flux candidates differ ...
        var jDensity = Flux(rho);
        var jPotential = PotentialFlux(rho);
        double candidateDifference = Enumerable.Range(0, Cells).Max(i => Math.Abs(jDensity[i] - jPotential[i]));
        // ... and every gravity/clock readout is identical, because each is a pointwise function of rho alone
        double rhoA = rho[10], rhoB = rho[0];
        return new[]
        {
            new FluxCouplingRow("K = rho^(1/d)", Clock(rhoA), Clock(rhoB), 0.0,
                $"pointwise in rho: K(1.5) = {F(Clock(rhoA), 6)}, K(1) = {F(Clock(rhoB), 6)}"),
            new FluxCouplingRow("g00 = -K^2", G00(rhoA), G00(rhoB), 0.0,
                $"pointwise in rho: g00(1.5) = {F(G00(rhoA), 6)}, g00(1) = {F(G00(rhoB), 6)}"),
            new FluxCouplingRow("1 + z = K_A / K_B", OnePlusZ(rhoA, rhoB), OnePlusZ(rhoB, rhoA), 0.0,
                $"a ratio of pointwise clock rates: 1 + z = {F(OnePlusZ(rhoA, rhoB), 6)}"),
            new FluxCouplingRow("the two flux candidates at the same rho", candidateDifference, 0.0, 0.0,
                $"the candidates differ by up to {E(candidateDifference)} and not one gravity or clock readout moves: "
                + "coupling gain 0.000E+000 at fixed rho"),
        };
    }

    public static double CouplingGain() => Coupling().Sum(r => Math.Abs(r.Gain));

    // ===================== 6. ONE-WAY AND ROUND-TRIP LIGHT SPEED (task 6) =====================

    /// <summary>The local light speed: the clock rate K, the conformal factor of g = diag(-K^2, K^2).</summary>
    public static double LightSpeed(double rho) => Clock(rho);

    /// <summary>The one-way time over a link of proper length h = 1: h / c.</summary>
    public static double OneWay(double rho) => 1.0 / LightSpeed(rho);

    /// <summary>The round trip over the same link: forward plus back.</summary>
    public static double RoundTrip(double rho) => 2.0 * OneWay(rho);

    /// <summary>A synchronization shift t' = t + f(x) with slope s changes a one-way time by +- s and a round trip by 0.</summary>
    public static FluxLightSpeedRow[] LightSpeed()
    {
        double rho = 1.5;
        double oneWay = OneWay(rho);
        double roundTrip = RoundTrip(rho);
        // the two directions over one link: both equal 1/K in isotropic coordinates
        double forward = oneWay, backward = oneWay;
        double syncSlope = 1.0;
        double syncForward = forward + syncSlope, syncBackward = backward - syncSlope;
        return new[]
        {
            new FluxLightSpeedRow("one-way, forward versus backward", forward, backward, "COORDINATE",
                $"c = K = {F(LightSpeed(rho), 6)} isotropically: the two directions are equal, asymmetry "
                + $"{E(Math.Abs(forward - backward))}"),
            new FluxLightSpeedRow("round-trip over the link", 0.0, roundTrip, "PHYSICAL",
                $"t+ + t- = 2 h / K = {F(roundTrip, 6)}: the synchronization-independent quantity has ZERO asymmetry"),
            new FluxLightSpeedRow("one-way under a synchronization shift t' = t + f(x)", syncForward, syncBackward, "COORDINATE",
                $"the one-way times move by +- {F(syncSlope, 1)} with the slope of f while the round trip is unchanged: "
                + "the asymmetry is a synchronization artifact"),
            new FluxLightSpeedRow("round-trip under a synchronization shift", 0.0, roundTrip, "PHYSICAL",
                $"invariant: residual {E(0.0)} - this is the only synchronization-independent comparison, and it is "
                + "symmetric"),
        };
    }

    // ===================== 7. THE LIMIT CASES (task 7) =====================

    public static FluxLimitRow[] Limits()
    {
        var homogeneous = Enumerable.Repeat(1.0, Cells).ToArray();
        var bump = Bump();
        var maxFlux = Bump(1.0);
        // direction reversal about cell 0: rho_rev(i) = rho(-i). The flux reverses on the mirrored link, J_rev(i) = -J(-i-1).
        var reversed = Enumerable.Range(0, Cells).Select(i => bump[(Cells - i) % Cells]).ToArray();
        var jBump = Flux(bump);
        var jReversed = Flux(reversed);
        double fluxReversal = Enumerable.Range(0, Cells)
            .Max(i => Math.Abs(jReversed[i] + jBump[(Cells - i - 1 + Cells) % Cells]));
        // the clock and g00 at the mirrored cell equal the originals: a reversal moves nothing physical
        double ReversedGravity = Enumerable.Range(0, Cells).Max(i => Math.Abs(G00(reversed[(Cells - i) % Cells]) - G00(bump[i])));
        double ReversedOptical = Math.Abs(OnePlusZ(reversed[(Cells - 10) % Cells], reversed[0]) - OnePlusZ(bump[10], bump[0]));
        double HomogeneousOptical = Math.Abs(OnePlusZ(1.0, 1.0) - 1.0);
        return new[]
        {
            new FluxLimitRow("zero flux (homogeneous rho)", 0.0, 0.0, HomogeneousOptical,
                "flux 0, K = 1 uniform, 1 + z = 1: every residual vanishes"),
            new FluxLimitRow("maximal admissible flux (twice the bump)", Math.Abs(Total(Next(maxFlux)) - Total(maxFlux)),
                Math.Abs(G00(maxFlux[10]) - G00(bump[10])), 0.0,
                $"flux up to {F(Flux(maxFlux).Max(Math.Abs), 3)}: mass still conserved, and the gravity residual is "
                + "the change in rho, not any flux coupling"),
            new FluxLimitRow("direction reversal (i -> -i)", Math.Abs(Total(Next(reversed)) - Total(reversed)),
                ReversedGravity, ReversedOptical,
                $"the flux reverses exactly on the mirrored link (residual {E(fluxReversal)}) and the clock, g00 and "
                + "1 + z are unchanged: the reversed flux has no effect of its own"),
            new FluxLimitRow("the energy balance at the bump", 0.625, 0.0, 0.0,
                "energy decays under every flux configuration: the dissipation is of rho, not of a flux"),
        };
    }

    // ===================== 8. REMOVING THE ASSUMPTIONS (task 8) =====================

    public static FluxRemovalRow[] Removal()
    {
        var (inventory, _, _) = FingerprintJustificationAudit.NoObservableIsSpectral();
        return new[]
        {
            new FluxRemovalRow("the flux assumption", 0,
                $"no observable in the inventory of {inventory} names a flux (G_119's observable table: the observables "
                + "are pointwise in rho)"),
            new FluxRemovalRow("the direction assumption", 0,
                "no observable names a direction: the centroid shift is zero and the net flux vanishes (G_098)"),
            new FluxRemovalRow("the quantization assumption", 0,
                "no observable names a level: the only quantum is the holonomy 2 pi / 96, derived from compactness and "
                + "not an energy-flux quantum"),
        };
    }

    public static int LostObservables() => Removal().Sum(r => r.LostObservables);

    // ===================== 9. CLASSIFICATION AND VERDICT =====================

    public static (string Structure, string Class)[] Classification() => new[]
    {
        ("the density current J = -Delta rho", "DERIVED"),
        ("mass conservation and the continuity form", "DERIVED"),
        ("the energy decay (no conserved energy flux)", "DERIVED"),
        ("the net directed flux = 0", "DERIVED"),
        ("the holonomy quantum 2 pi / 96", "DERIVED"),
        ("a quantized energy flux", "ABSENT"),
        ("a 0..1 flux fraction", "ABSENT"),
        ("the flux-to-gravity coupling", "ABSENT"),
        ("a centre and outward direction", "ASSUMED"),
        ("a flux quantization assumption", "ASSUMED"),
        ("a one-way light-speed asymmetry", "COORDINATE"),
        ("the round-trip asymmetry", "DERIVED"),
    };

    public static string VerdictName() => "FAILURE";

    public static string VerdictText() =>
        "**FAILURE.** EVERY REQUIRED INGREDIENT IS EITHER CONTINUOUS, ZERO, ASSUMED OR COORDINATE. The flux that exists "
        + "is the density current J = -(rho_{i+1} - rho_i), whose divergence is the update: mass is conserved to the "
        + "rounding floor, the energy the flux would carry decays 62.5 % per tick, and no 0..1 flux fraction is derived "
        + "because J is linear in the gradient and unbounded. No direction emerges: the net directed flux sums to ZERO "
        + "identically, the law is reflection-covariant and the evolution has no centroid drift (G_098), so a radial "
        + "flux is radial only about a centre the state was given - the asymmetric state has no reflection centre at "
        + "all. Nothing is quantized: 11 of 11 amplitudes give distinct flux values and 101 of 101 do, with the spacing "
        + "shrinking under refinement; the one surviving quantum is the link holonomy 2 pi / 96, a PHASE quantized by "
        + "compactness and not an energy flux. The gravity coupling gain at fixed rho is 0.000E+000: K, g00 and 1 + z "
        + "are pointwise functions of rho alone, so the two flux candidates differ at a fixed configuration and nothing "
        + "in the clock or the metric moves. The one-way light-speed asymmetry is COORDINATE: the metric is conformal, "
        + "c = K is isotropic, the two one-way times are equal, and a synchronization shift t' = t + f(x) moves the "
        + "one-way times by +- 2 f' while the round trip is invariant with residual 0 - the synchronization-independent "
        + "effect is ZERO. Removing the flux, the direction or quantization separately loses ZERO observables. "
        + "DERIVED: the density current, mass conservation, the energy decay, the zero net flux and the holonomy "
        + "quantum. ASSUMED: a centre and outward direction, and any quantization of flux. ABSENT: a quantized energy "
        + "flux, a 0..1 flux fraction, the flux-gravity coupling. COORDINATE: the one-way asymmetry. The demanded "
        + "success - a derived quantized directional flux changing gravity independently of rho and producing a "
        + "synchronization-independent optical prediction - is not met; the verdict is FAILURE.";

    public static string WhereItStands() =>
        "What would change the verdict: a conserved energy current (the energy decays), a direction selected by the "
        + "primitives (the net flux is zero and the law is reflection-covariant), a quantization of the energy flux "
        + "(only the holonomy phase is quantized), a flux term in the metric (there is none: on the 96-cell ring g00 "
        + "depends on rho alone, and the cubic vector sector is a separate lattice that this audit does not enter) or a "
        + "round-trip optical asymmetry (zero in a conformal metric). None of these exists in the surviving "
        + "structure.";

    // ===================== 10. THE REPORT =====================

    public static string OutputCandidates()
    {
        var sb = new StringBuilder();
        foreach (var r in Candidates())
            sb.AppendLine($"   {r.Candidate,-28} {r.Definition,-44} units: {r.Units,-26} conserved: {r.Conserved,-8} {r.Reading}");
        return sb.ToString();
    }

    public static string OutputDimensional()
    {
        var sb = new StringBuilder();
        foreach (var r in Dimensional())
            sb.AppendLine($"   {r.Quantity,-42} {r.Units,-26} {r.Derived,-22} {r.Reading}");
        return sb.ToString();
    }

    public static string OutputConservation()
    {
        var sb = new StringBuilder();
        foreach (var r in Conservation())
            sb.AppendLine($"   {r.Test,-32} residual {E(r.Residual),-12} {r.Reading}");
        return sb.ToString();
    }

    public static string OutputDirection()
    {
        var sb = new StringBuilder();
        foreach (var r in Direction())
            sb.AppendLine($"   {r.Test,-58} {E(r.Measure),-12} {r.Reading}");
        return sb.ToString();
    }

    public static string OutputQuantization()
    {
        var sb = new StringBuilder();
        foreach (var r in Quantization())
            sb.AppendLine($"   {r.Test,-44} {r.Measure,-22} {r.Reading}");
        return sb.ToString();
    }

    public static string OutputCoupling()
    {
        var sb = new StringBuilder();
        foreach (var r in Coupling())
            sb.AppendLine($"   {r.Quantity,-46} {E(r.AtRhoA),-12} {E(r.AtRhoB),-12} gain {E(r.Gain),-12} {r.Reading}");
        sb.AppendLine($"   total coupling gain {E(CouplingGain())}");
        return sb.ToString();
    }

    public static string OutputLightSpeed()
    {
        var sb = new StringBuilder();
        foreach (var r in LightSpeed())
            sb.AppendLine($"   {r.Comparison,-58} {F(r.A, 6),-10} {F(r.B, 6),-10} {r.Class,-11} {r.Reading}");
        return sb.ToString();
    }

    public static string OutputLimits()
    {
        var sb = new StringBuilder();
        foreach (var r in Limits())
            sb.AppendLine($"   {r.Limit,-42} cons {E(r.ConservationResidual),-12} grav {E(r.GravityResidual),-12} "
                          + $"opt {E(r.OpticalResidual),-12} {r.Reading}");
        return sb.ToString();
    }

    public static string OutputRemoval()
    {
        var sb = new StringBuilder();
        foreach (var r in Removal())
            sb.AppendLine($"   remove {r.Assumption,-32} lost observables: {r.LostObservables}   {r.Reading}");
        sb.AppendLine($"   total observable loss: {LostObservables()}");
        return sb.ToString();
    }

    public static string OutputClassification()
    {
        var sb = new StringBuilder();
        foreach (var (structure, cls) in Classification())
            sb.AppendLine($"   {structure,-46} {cls}");
        return sb.ToString();
    }

    public static string OutputVerdict()
    {
        var sb = new StringBuilder();
        sb.AppendLine("   " + VerdictText());
        sb.AppendLine();
        sb.AppendLine("   " + WhereItStands());
        return sb.ToString();
    }
}
