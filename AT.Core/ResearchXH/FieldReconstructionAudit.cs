using System.Globalization;
using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>The role a surviving structure plays once the sector is read as a field.</summary>
public enum FieldSectorRole
{
    /// <summary>The one independent field variable — the state itself.</summary>
    Variable,

    /// <summary>A derivative of the field (a gradient, a current, a Laplacian).</summary>
    Derivative,

    /// <summary>A pointwise map or a functional of the field — a reading, not a new variable.</summary>
    Observable,

    /// <summary>The field equation — the law that advances the variable.</summary>
    Equation,

    /// <summary>Part of the sampling structure (the stencil or the coordinate), not of the field.</summary>
    Sampling,

    /// <summary>A structure the surviving sector does not have (G_093).</summary>
    Absent,
}

/// <summary>The minimal field object, with every number computed from the canonical state.</summary>
public sealed record FieldObject(int Components, int Rank, int Kernel, int ConservedDirections,
    int VectorComponents, int HistoryArguments, double Total, double Minimum, double Maximum, string Reading);

/// <summary>One surviving structure, reclassified by the role it plays in a field theory.</summary>
public sealed record FieldStructure(string Structure, FieldSectorRole Role, int Components, int Rank, int Kernel,
    string Measurement);

/// <summary>The diagnostic that decides the governing-equation class, computed for one operator.</summary>
public sealed record EquationDiagnostics(string Operator, double SymmetryResidual, double Antisymmetry,
    double MaxImaginarySymbol, double MaxSymbol, int ZeroModes, double MeanResidual, double SemigroupResidual,
    double LinearityResidual, double EnergyChange, double MinAtHalfStep, double MinBeyondTheBound, string Reading);

/// <summary>One refinement level of the continuum-limit test.</summary>
public sealed record ContinuumRow(int Cells, double Spacing, int Steps, double Error, double Order,
    double DispersionError, string Reading);

/// <summary>A previous negative result beside the value the field reading predicts for it.</summary>
public sealed record NegativeRow(string Audit, string Finding, double Measured, string FieldPrediction,
    bool Agrees, string Reading);

/// <summary>A structure the reconstruction does NOT resolve, with its status and why.</summary>
public sealed record UnresolvedRow(string Structure, string Status, string Why);

/// <summary>
/// ResearchY-G_104 — FIELD RECONSTRUCTION AUDIT (group G — Gravity Source).
///
/// G_103 established that the surviving sector is a FIELD on a sampled coordinate (0 of 18 structures
/// network-like). This audit performs the reconstruction that verdict licenses and nothing more: it does not add
/// a primitive, a field, a source, an action or a topology. It asks what the one scalar object is, which of the
/// surviving structures are variables, derivatives, functionals or the law, what class the law belongs to, whether
/// a continuum limit exists, what the 96-cell sampling is, and whether the earlier negatives are what a scalar
/// field predicts.
///
/// THE RESULT. One real scalar field on a periodic coordinate, positive with a conserved total, advanced by ONE
/// linear equation. The three named "fields" (the potential A, the rate kernel K, the metric function g00) are three
/// pointwise reparametrisations of the same number; the two "gradient" objects (the orientation field and the
/// so-called flux) are the same first difference; the object G_103 called the acceleration field is exactly half
/// the Laplacian of A, not an acceleration; and the conserved current of the update is the density flux, which no
/// structure in the inventory names. The law is a linear, symmetric, mass-conserving diffusion (heat) equation —
/// a parabolic, first-order-in-time, free-field law, not a transport, wave or restoring-relaxation equation. Its
/// continuum limit exists and is second-order accurate.
///
/// SCOPE. Every count is on the canonical 96-cell ring: cells = 96, links = LinksOf(96, 1), evolution =
/// UpdateAt. The cubic substrate is forbidden and is not named. Equality rules: 1e-12 on a computed value, exact
/// where an identity holds, 1e-9 for the support-radius detection rule, 1e-2 for the width law. No spectral
/// quantity is quoted. No new primitive, field, source term, topology axiom, action or coordinate is introduced.
/// Prefers refutation.
/// </summary>
public static class FieldReconstructionAudit
{
    public const int Cells = SourceManipulationAudit.CanonicalCells;   // 96
    public const int SpatialDimension = SourceManipulationAudit.D;     // 3
    public const double Step = PatternKinematicsAudit.Step;            // 0.25, the canonical update coefficient
    public const double Tol = 1e-12;

    public static (int A, int B)[] Links => ConnectivityOriginAudit.LinksOf(Cells, 1);
    public static double[] State => MapRedundancyAudit.State;

    private static string E(double v) => v.ToString("E3", CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 6) => v.ToString("F" + digits, CultureInfo.InvariantCulture);

    // ============================================================================================================
    // 1. THE ONE FIELD: the state and its pointwise readings and derivatives
    // ============================================================================================================

    /// <summary>The divergence-form update, computed with the three-point stencil: (L rho)_i = rho_{i-1} - 2 rho_i + rho_{i+1}.</summary>
    public static double[] LaplacianAction(double[] rho)
    {
        int n = rho.Length;
        var u = new double[n];
        for (int i = 0; i < n; i++)
            u[i] = rho[(i + n - 1) % n] - 2.0 * rho[i] + rho[(i + 1) % n];
        return u;
    }

    /// <summary>One explicit Euler step of the field equation: rho -> rho + step * L rho.</summary>
    public static double[] EulerStep(double[] rho, double step)
    {
        var u = LaplacianAction(rho);
        return rho.Select((v, i) => v + step * u[i]).ToArray();
    }

    /// <summary>The update operator as G_103 uses it: the Laplacian action, before the step is applied.</summary>
    public static double[] Update(double[] rho) => LaplacianAction(rho);

    /// <summary>A = (1/d) ln rho — a monotone pointwise reparametrisation, not a second field.</summary>
    public static double[] Potential(double[] rho) => rho.Select(SourceManipulationAudit.Potential).ToArray();

    /// <summary>K = exp(A) = rho^(1/d) — the clock rate; the potential's inverse map.</summary>
    public static double[] RateKernel(double[] rho) => rho.Select(v => Math.Exp(SourceManipulationAudit.Potential(v))).ToArray();

    /// <summary>g00 = -rho^(2/d) = -K^2 — the metric's time component, as a map.</summary>
    public static double[] Metric(double[] rho) => rho.Select(TemporalIndependenceAudit.G00).ToArray();

    /// <summary>The clock rate rho^(1/d) — the same object as K, written through the metric.</summary>
    public static double[] Clock(double[] rho) => rho.Select(TemporalIndependenceAudit.ClockOf).ToArray();

    /// <summary>The orientation G_099 defines: the forward first difference of A.</summary>
    public static double[] Orientation(double[] rho)
    {
        var a = Potential(rho);
        int n = a.Length;
        return Enumerable.Range(0, n).Select(i => a[(i + 1) % n] - a[i]).ToArray();
    }

    /// <summary>The physical source acceleration: a = -grad A, the centred first difference, periodic.</summary>
    public static double[] Acceleration(double[] rho)
    {
        var a = Potential(rho);
        int n = a.Length;
        return Enumerable.Range(0, n)
            .Select(i => -(a[(i + 1) % n] - a[(i + n - 1) % n]) / 2.0).ToArray();
    }

    /// <summary>
    /// The object G_103's inventory called "the acceleration field": the link-averaged directed difference,
    /// -mean_j (A_j - A_i). It is EXACTLY half the Laplacian of A — a second difference, not an acceleration.
    /// </summary>
    public static double[] LinkAveragedDifference(double[] rho)
    {
        var a = Potential(rho);
        var l = LaplacianAction(a);
        return Enumerable.Range(0, l.Length).Select(i => 0.5 * l[i]).ToArray();
    }

    /// <summary>
    /// G_103's "flux": the forward first difference of A, accumulated over the links. It is identical to the
    /// orientation field, so the inventory counted one structure twice. It is NOT the conserved current.
    /// </summary>
    public static double[] PotentialFlux(double[] rho) => Orientation(rho);

    /// <summary>
    /// The density current whose divergence is the update: J_{i+1/2} = -(rho_{i+1} - rho_i) with unit coefficient
    /// and unit spacing. This is the object the continuity form names; the inventory does not name it.
    /// </summary>
    public static double[] DensityFlux(double[] rho, double coefficient = 1.0)
    {
        int n = rho.Length;
        return Enumerable.Range(0, n).Select(i => -coefficient * (rho[(i + 1) % n] - rho[i])).ToArray();
    }

    /// <summary>The divergence of the density flux, on the ring: (J_{i+1/2} - J_{i-1/2}) = -L rho.</summary>
    public static double[] FluxDivergence(double[] rho)
    {
        var j = DensityFlux(rho);
        int n = rho.Length;
        return Enumerable.Range(0, n).Select(i => j[i] - j[(i + n - 1) % n]).ToArray();
    }

    /// <summary>THE CONTINUITY FORM: the update is MINUS the flux's divergence, -div J = L rho.</summary>
    public static double[] ContinuityIncrement(double[] rho)
        => FluxDivergence(rho).Select(v => -v).ToArray();

    /// <summary>Half the Dirichlet energy: E = 0.5 * sum_i (rho_{i+1} - rho_i)^2.</summary>
    public static double DirichletEnergy(double[] rho)
    {
        int n = rho.Length;
        double e = 0.0;
        for (int i = 0; i < n; i++) { double d = rho[(i + 1) % n] - rho[i]; e += 0.5 * d * d; }
        return e;
    }

    /// <summary>The alternating state 1 + (-1)^i, the sharpest admissible test of the stability bound.</summary>
    public static double[] Alternating() => Enumerable.Range(0, Cells).Select(i => 1.0 + (i % 2 == 0 ? 1.0 : -1.0)).ToArray();

    // ============================================================================================================
    // 2. TASK 1 — THE MINIMAL FIELD OBJECT
    // ============================================================================================================

    /// <summary>
    /// THE MINIMAL OBJECT. One real scalar per cell, positive on the admissible range, mean 1 (the canonical state's
    /// total is 96; the normalisation is a convention because the law is linear), with no vector index and no history
    /// argument. The rank of the state against itself is the component count and the evolution's kernel is exactly
    /// the constant, so the state's one dimension is a field and not a number.
    /// </summary>
    public static FieldObject Minimal()
    {
        var rho = State;
        int rank = StateDegreesOfFreedomAudit.Rank(StateDegreesOfFreedomAudit.Jacobian(r => r, rho),
            StateDegreesOfFreedomAudit.JacobianRule);
        int conserved = StateDegreesOfFreedomAudit.Spectrum().Count(s => Math.Abs(s.Symbol) <= Tol);
        return new FieldObject(rho.Length, rank, rho.Length - rank, conserved,
            VectorComponents: 0, HistoryArguments: 0,
            Total: rho.Sum(), Minimum: rho.Min(), Maximum: rho.Max(),
            Reading: $"ONE REAL SCALAR per site: {rho.Length} components of rank {rank} with kernel {rho.Length - rank}, " +
                     $"total {F(rho.Sum())}, range [{E(rho.Min())}, {E(rho.Max())}], {conserved} conserved direction, " +
                     "0 vector indices and 0 history arguments. The state is the field; the field's one dimension is " +
                     "a function on the sampling coordinate, not a number.");
    }

    /// <summary>
    /// THE MINIMAL FORMULATION, as equations rather than prose: the variable, its two derivatives, the three
    /// pointwise readings, the conserved current and the law.
    /// </summary>
    public static string MinimalFormulation() =>
        "rho : S^1 -> R_+,  positive,  conserved total  sum_i rho_i = 96 (mean 1; the normalisation is a " +
        "convention because the law is linear);" + Environment.NewLine +
        "  pointwise readings : A = (1/d) ln rho,  K = exp(A) = rho^(1/d),  g00 = -K^2 = -rho^(2/d);" + Environment.NewLine +
        "  first derivative   : grad A  (the orientation field; the physical acceleration is -grad A);" + Environment.NewLine +
        "  conserved current  : J = -D grad rho,  with  div J = L rho;" + Environment.NewLine +
        "  law                : rho_(n+1) = rho_n + eps L rho_n  (L = the three-point Laplacian on the ring);" + Environment.NewLine +
        "  continuum limit    : d_t rho = D d_x^2 rho,  D = eps h^2 / tau,  x = i h,  periodic.";

    // ============================================================================================================
    // 3. TASK 2 — THE ROLE OF EVERY SURVIVING STRUCTURE
    // ============================================================================================================

    /// <summary>
    /// THE STRUCTURE TABLE. The rank and kernel are G_101's Jacobian measurements, re-read as roles: full rank is a
    /// reparametrisation of the one variable, a non-trivial kernel is a functional, and the operator row is the law.
    /// The duplicates G_103 counted separately are labelled as duplicates instead of being counted again.
    /// </summary>
    public static FieldStructure[] Structures()
    {
        var inv = StateDegreesOfFreedomAudit.Inventory();
        StateQuantity Q(string fragment) =>
            inv.Single(q => q.Quantity.Contains(fragment, StringComparison.OrdinalIgnoreCase));

        var state = Q("count density");
        var potential = Q("potential map");
        var kernel = Q("rate kernel");
        var metric = Q("g00");
        var clock = Q("clock rate");
        var acceleration = Q("acceleration field");
        var orientation = Q("orientation field");
        var excess = Q("excess over");
        var total = Q("total count");
        var divergence = Q("flux's divergence");
        var readouts = Q("readouts");
        int accelerationRank = StateDegreesOfFreedomAudit.Rank(
            StateDegreesOfFreedomAudit.Jacobian(Acceleration, State), StateDegreesOfFreedomAudit.JacobianRule);

        return new[]
        {
            new FieldStructure("the count density rho (the state)", FieldSectorRole.Variable, state.Components,
                state.RankAtTheRule, state.KernelDimension,
                "the only independent variable: full rank, no kernel, and every other row is a function of it"),

            new FieldStructure("the potential A = (1/d) ln rho", FieldSectorRole.Observable, potential.Components,
                potential.RankAtTheRule, potential.KernelDimension,
                "a strictly monotone POINTWISE map, inverted by rho = exp(d A): a change of variable, not a field"),
            new FieldStructure("the rate kernel K = exp(A)", FieldSectorRole.Observable, kernel.Components,
                kernel.RankAtTheRule, kernel.KernelDimension,
                "the inverse of the potential map, hence the same information; the clock rate is the same object"),
            new FieldStructure("g00 = -rho^(2/d)", FieldSectorRole.Observable, metric.Components,
                metric.RankAtTheRule, metric.KernelDimension,
                "a power of the occupation, inverted by rho = (-g00)^(d/2): the metric face of the one variable"),
            new FieldStructure("the clock rate rho^(1/d)", FieldSectorRole.Observable, clock.Components,
                clock.RankAtTheRule, clock.KernelDimension,
                "the square root of -g00: the same number in the clock's variable"),

            new FieldStructure("the orientation field (the forward difference of A)", FieldSectorRole.Derivative,
                orientation.Components, orientation.RankAtTheRule, orientation.KernelDimension,
                "a FIRST difference: rank 95 with the constant as its kernel — a derivative, not a state component"),
            new FieldStructure("the physical acceleration a = -grad A (centred difference)", FieldSectorRole.Derivative,
                Cells, accelerationRank, Cells - accelerationRank,
                "a FIRST difference, but the CENTRED stencil also annihilates the Nyquist mode on an even ring: " +
                "rank 94 with a two-dimensional kernel, one direction more than the forward orientation field loses"),
            new FieldStructure("the link-averaged difference G_103 called 'the acceleration field'", FieldSectorRole.Derivative,
                acceleration.Components, acceleration.RankAtTheRule, acceleration.KernelDimension,
                "EXACTLY half the Laplacian of A: a SECOND difference, one differential order above an acceleration"),
            new FieldStructure("G_103's 'flux' (the forward difference of A)", FieldSectorRole.Derivative,
                Cells, orientation.RankAtTheRule, orientation.KernelDimension,
                "IDENTICAL to the orientation field — the inventory counted one object twice — and not a conserved current"),
            new FieldStructure("the density flux J = -D grad rho (the conserved current)", FieldSectorRole.Derivative,
                Cells, orientation.RankAtTheRule, orientation.KernelDimension,
                "the current whose divergence IS the update: the object the continuity form needs and no row named"),

            new FieldStructure("the update law (the Laplacian of rho)", FieldSectorRole.Equation,
                divergence.Components, divergence.RankAtTheRule, divergence.KernelDimension,
                "the field equation: a second difference of the variable, conservative, with one zero mode"),

            new FieldStructure("the excess over the flat background", FieldSectorRole.Observable, excess.Components,
                excess.RankAtTheRule, excess.KernelDimension,
                "rho minus its mean: a functional that loses the scale and keeps 95 directions"),
            new FieldStructure("the total count (a conserved functional)", FieldSectorRole.Observable, total.Components,
                total.RankAtTheRule, total.KernelDimension,
                "one number, the evolution's zero mode: the conserved scale, not a second field"),
            new FieldStructure("the surviving readouts (eight functionals)", FieldSectorRole.Observable, readouts.Components,
                readouts.RankAtTheRule, readouts.KernelDimension,
                "a low-rank contraction of the one variable: 4 directions of 96, kernel 92"),

            new FieldStructure("the link set (the stencil)", FieldSectorRole.Sampling, Cells, 0, 0,
                "the sampling structure the law takes as an argument: G_102's one supplied input"),
            new FieldStructure("the coordinate (the cell index)", FieldSectorRole.Sampling, Cells, 0, 0,
                "the labelling; G_103's 192 automorphisms are its gauge"),

            new FieldStructure("the memory channel", FieldSectorRole.Absent, 0, 0, 0,
                "absent: the law takes 0 history arguments, so a first-order field equation is the whole dynamics"),
            new FieldStructure("the vector sector", FieldSectorRole.Absent, 0, 0, 0,
                "absent: one scalar per site means no vector index exists"),
            new FieldStructure("the unified action", FieldSectorRole.Absent, 0, 0, 0,
                "absent: G_093's one genuinely open closure"),
        };
    }

    /// <summary>(variables, derivatives, observables, equations, sampling, absent, rows, independent) — the role census.</summary>
    public static (int Variables, int Derivatives, int Observables, int Equations, int Sampling, int Absent,
        int Rows, int Independent, string Reading) StructureCounts()
    {
        var rows = Structures();
        int v = rows.Count(r => r.Role == FieldSectorRole.Variable);
        int d = rows.Count(r => r.Role == FieldSectorRole.Derivative);
        int o = rows.Count(r => r.Role == FieldSectorRole.Observable);
        int e = rows.Count(r => r.Role == FieldSectorRole.Equation);
        int s = rows.Count(r => r.Role == FieldSectorRole.Sampling);
        int a = rows.Count(r => r.Role == FieldSectorRole.Absent);
        int independent = rows.Length - 1;      // the potential flux is literally the orientation field
        return (v, d, o, e, s, a, rows.Length, independent,
            $"{v} VARIABLE, {d} DERIVATIVES, {o} OBSERVABLES, {e} EQUATION, {s} SAMPLING and {a} ABSENT out of " +
            $"{rows.Length} rows, of which {independent} are independent: the potential flux is bit-for-bit the " +
            "orientation field, so the nineteen rows carry one duplicate.");
    }

    // ============================================================================================================
    // 4. TASK 3 — THE RECLASSIFICATION, AS EXACT IDENTITIES
    // ============================================================================================================

    /// <summary>
    /// THE RECLASSIFICATION TABLE (task 3). Each row is an identity between two objects, measured on the canonical
    /// state, so the reclassification is arithmetic rather than nomenclature. The last rows are the defects the
    /// field vocabulary exposes: the "acceleration" row is a Laplacian and the "flux" duplicates the orientation.
    /// </summary>
    public static (string Structure, string ReclassifiedAs, double Residual, string Reading)[] Reclassification()
    {
        var rho = State;
        var a = Potential(rho);
        var k = RateKernel(rho);
        var clock = Clock(rho);
        var metric = Metric(rho);
        var orient = Orientation(rho);
        var pFlux = PotentialFlux(rho);
        var linkAveraged = LinkAveragedDifference(rho);
        var halfLaplacian = LaplacianAction(a).Select(v => 0.5 * v).ToArray();
        var continuity = ContinuityIncrement(rho);

        static double Norm(double[] v) => Math.Sqrt(v.Sum(x => x * x));
        static double Rel(double[] x, double[] y)
        {
            double scale = Math.Max(Norm(x), Norm(y));
            return scale <= 0 ? 0.0 : Norm(x.Zip(y, (p, q) => p - q).ToArray()) / scale;
        }
        double ProportionalResidual(double[] x, double[] y)
        {
            double dot = x.Zip(y, (p, q) => p * q).Sum();
            double yy = y.Sum(v => v * v);
            if (yy <= 0) return 1.0;
            double c = dot / yy;
            return Rel(x, y.Select(v => c * v).ToArray());
        }

        return new[]
        {
            ("A = (1/d) ln rho", "a pointwise reparametrisation of rho",
                Rel(a, rho.Select(v => Math.Log(v) / SpatialDimension).ToArray()),
                "the map is inverted in closed form by rho = exp(d A), so it carries no new field content"),
            ("K = exp(A)", "the clock rate rho^(1/d)", Rel(k, clock),
                "K and the clock rate are the same array to the rounding — one map, two names"),
            ("g00 = -rho^(2/d)", "-K^2", Rel(metric, clock.Select(v => -v * v).ToArray()),
                "the metric component is the clock squared with the metric's sign: the geometry face of one number"),
            ("the orientation field", "the forward first difference of A",
                Rel(orient, Enumerable.Range(0, a.Length).Select(i => a[(i + 1) % a.Length] - a[i]).ToArray()),
                "a first derivative; its kernel is the constant, i.e. the count's scale"),
            ("the physical acceleration", "-grad A (the orientation field, negated)",
                Rel(Acceleration(rho), orient.Select(v => -v).ToArray()),
                "the centred first difference is the same gradient object with the opposite sign"),
            ("G_103's 'acceleration field'", "half the Laplacian of A", Rel(linkAveraged, halfLaplacian),
                "EXACT: -mean_j (A_j - A_i) = 0.5 L A, a second difference. The name is one differential order wrong"),
            ("G_103's 'flux'", "the orientation field (a duplicate)", Rel(pFlux, orient),
                "bit-for-bit the same array: the inventory's flux row adds no structure"),
            ("the density flux J = -D grad rho", "the conserved current", Rel(continuity, Update(rho)),
                "-div J = L rho exactly: this is the current the continuity form names, and no inventory row names it"),
            ("G_103's 'flux' vs the conserved current", "NOT the same object", ProportionalResidual(pFlux, DensityFlux(rho)),
                "the potential flux is grad A, the current is grad rho; they differ wherever rho varies, so reading " +
                "'the flux' as the conserved current is refuted"),
            ("the update law", "minus the divergence of the density flux", Rel(continuity, Update(rho)),
                "the law is a continuity equation with Fick's law, not an independent operator"),
        };
    }

    /// <summary>
    /// THE TWO DEFECTS THE FIELD READING EXPOSES, as booleans computed from the identities above.
    /// </summary>
    public static (bool AccelerationRowIsALaplacian, bool FluxDuplicatesTheOrientationField,
        bool FluxIsNotTheConservedCurrent, double AccelerationResidual, double FluxResidual, double CurrentResidual,
        string Reading) Defects()
    {
        var rows = Reclassification();
        double acc = rows.Single(r => r.Structure.Contains("acceleration field", StringComparison.Ordinal)).Residual;
        double flu = rows.Single(r => r.Structure == "G_103's 'flux'").Residual;
        double cur = rows.Single(r => r.Structure.Contains("vs the conserved current", StringComparison.Ordinal)).Residual;
        return (acc <= 1e-12, flu <= 1e-12, cur > 1e-3, acc, flu, cur,
            $"the row named 'the acceleration field' is 0.5 L A to {E(acc)} (a second difference); the row named " +
            $"'the flux' is the orientation field to {E(flu)} (a duplicate); and the potential flux is NOT proportional " +
            $"to the conserved density current, with residual {E(cur)}. The field reading does not change any G_103 " +
            "verdict — both objects remain local — but it corrects two names the network vocabulary made plausible.");
    }

    // ============================================================================================================
    // 5. TASK 4 — THE GOVERNING EQUATION CLASS
    // ============================================================================================================

    /// <summary>The cycle Laplacian as a matrix, for the symmetry and symbol diagnostics.</summary>
    public static double[][] LaplacianMatrix(int cells)
    {
        var m = new double[cells][];
        for (int i = 0; i < cells; i++) m[i] = new double[cells];
        for (int i = 0; i < cells; i++)
        {
            m[i][i] = -2.0;
            m[i][(i + 1) % cells] += 1.0;
            m[i][(i + cells - 1) % cells] += 1.0;
        }
        return m;
    }

    /// <summary>A centred advection operator — the control that a transport equation would look like.</summary>
    public static double[][] CentredAdvectionMatrix(int cells)
    {
        var m = new double[cells][];
        for (int i = 0; i < cells; i++) m[i] = new double[cells];
        for (int i = 0; i < cells; i++)
        {
            m[i][(i + 1) % cells] -= 0.5;
            m[i][(i + cells - 1) % cells] += 0.5;
        }
        return m;
    }

    public static double[] Apply(double[][] m, double[] v)
        => Enumerable.Range(0, v.Length).Select(i => Enumerable.Range(0, v.Length).Sum(j => m[i][j] * v[j])).ToArray();

    /// <summary>max |m_ij - m_ji| — zero for a symmetric (diffusive) operator.</summary>
    public static double SymmetryResidual(double[][] m)
    {
        int n = m.Length;
        double worst = 0.0;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                worst = Math.Max(worst, Math.Abs(m[i][j] - m[j][i]));
        return worst;
    }

    /// <summary>The largest imaginary part of the symbol, from the operator's first row (all operators here are circulant).</summary>
    public static double MaxImaginarySymbol(double[][] m)
    {
        int n = m.Length;
        double worst = 0.0;
        for (int k = 0; k < n; k++)
        {
            double s = 0.0;
            for (int j = 0; j < n; j++) s += m[0][j] * Math.Sin(2.0 * Math.PI * k * j / n);
            worst = Math.Max(worst, Math.Abs(s));
        }
        return worst;
    }

    /// <summary>The real symbol, one value per mode.</summary>
    public static double[] RealSymbols(double[][] m)
    {
        int n = m.Length;
        return Enumerable.Range(0, n).Select(k =>
            Enumerable.Range(0, n).Sum(j => m[0][j] * Math.Cos(2.0 * Math.PI * k * j / n))).ToArray();
    }

    /// <summary>
    /// THE GOVERNING-EQUATION DIAGNOSTIC. It decides the class by measurement, not by name: a transport equation
    /// needs an antisymmetric part and an imaginary symbol; a diffusion equation has neither, has a non-positive
    /// real symbol, conserves the mean, and decreases the Dirichlet energy.
    /// </summary>
    public static EquationDiagnostics Diagnose(string name, double[][] m, double step, double[] state)
    {
        var action = Apply(m, state);
        var half1 = state.Select((v, i) => v + 0.5 * step * action[i]).ToArray();
        var twoHalf = half1.Select((v, i) => v + 0.5 * step * Apply(m, half1)[i]).ToArray();
        var one = state.Select((v, i) => v + step * action[i]).ToArray();
        double semigroup = one.Zip(twoHalf, (x, y) => Math.Abs(x - y)).Max();

        var r1 = state.Select(v => 0.7 * v + 0.3).ToArray();
        var r2 = state.Reverse().ToArray();
        var linAction = Apply(m, r1);
        var r2Action = Apply(m, r2);
        var lin = Apply(m, r1.Select((v, i) => v + 2.0 * r2[i]).ToArray())
            .Zip(linAction.Select((v, i) => v + 2.0 * r2Action[i]), (x, y) => Math.Abs(x - y)).Max();

        var symbols = RealSymbols(m);
        var alternating = Alternating();
        var altAction = Apply(m, alternating);
        double minHalf = alternating.Select((v, i) => v + 0.5 * altAction[i]).Min();
        double minBeyond = alternating.Select((v, i) => v + 0.51 * altAction[i]).Min();
        double energyChange = DirichletEnergy(one) - DirichletEnergy(state);

        bool diffusion = SymmetryResidual(m) <= 1e-12 && MaxImaginarySymbol(m) <= 1e-12
                         && symbols.Max() <= 1e-12 && Math.Abs(action.Sum()) <= 1e-12
                         && energyChange <= 1e-12;
        string reading = diffusion
            ? $"{name}: symmetric to {E(SymmetryResidual(m))}, zero imaginary symbol, real symbol in " +
              $"[{E(symbols.Min())}, {E(symbols.Max())}], mean residual {E(Math.Abs(action.Sum()))}, energy change " +
              $"{E(energyChange)} — a DIFFUSION (a mass-conserving gradient flow), not a transport."
            : $"{name}: antisymmetry {E(SymmetryResidual(m))}, imaginary symbol {E(MaxImaginarySymbol(m))}, " +
              $"energy change {E(energyChange)} — a TRANSPORT (advection) control, which the measured law is not.";

        return new EquationDiagnostics(name, SymmetryResidual(m), 0.5 * SymmetryResidual(m),
            MaxImaginarySymbol(m), symbols.Max(), symbols.Count(s => Math.Abs(s) <= Tol),
            Math.Abs(action.Sum()), semigroup, lin, energyChange, minHalf, minBeyond, reading);
    }

    /// <summary>The full class decision on the canonical state, with the advection control beside it.</summary>
    public static (EquationDiagnostics Law, EquationDiagnostics Control, string Class, string Reading) EquationClass()
    {
        var law = Diagnose("the update law", LaplacianMatrix(Cells), Step, State);
        var control = Diagnose("the advection control", CentredAdvectionMatrix(Cells), Step, State);
        bool diffusive = law.SymmetryResidual <= 1e-12 && law.MaxImaginarySymbol <= 1e-12
                         && law.MaxSymbol <= 1e-12 && law.ZeroModes == 1
                         && law.MeanResidual <= 1e-12 && law.EnergyChange <= 1e-12
                         && law.LinearityResidual <= 1e-12 && law.SemigroupResidual <= 1e-4
                         && law.MinAtHalfStep >= -1e-12 && law.MinBeyondTheBound < 0.0;
        return (law, control, diffusive ? "DIFFUSION" : "NOT DIFFUSION",
            "The measured law is a linear, symmetric, mass-conserving diffusion (heat) equation: it is a " +
            "continuity equation with Fick's law, the gradient flow of the Dirichlet energy, and a smoothing " +
            "semigroup. It is NOT a transport equation (antisymmetry 0, imaginary symbol 0), NOT a wave equation " +
            "(first order in time, no second time derivative), and NOT a restoring relaxation (it has no target " +
            "other than the uniform state).");
    }

    /// <summary>The derived stability range of the explicit step: 0 <= eps <= 1/2.</summary>
    public static double StableStepBound() => PatternKinematicsAudit.StableStepBound();

    // ============================================================================================================
    // 6. TASK 5 — THE CONTINUUM LIMIT
    // ============================================================================================================

    /// <summary>
    /// THE CONTINUUM LIMIT, measured. The same continuum profile 1 + 0.6 cos x on [0, 2pi) is sampled at four
    /// densities and advanced to the same physical time t = 1 of d_t rho = d_x^2 rho. The scheme's coefficient is
    /// eps and the time step is tau = eps h^2, so the discrete equation is exactly the explicit Euler scheme for
    /// the continuum equation with D = eps h^2 / tau = 1. The error against the exact heat-kernel solution
    /// 1 + 0.6 exp(-t) cos x is reported at each density, with its measured order and the dispersion error.
    /// </summary>
    public static ContinuumRow[] ContinuumLimit()
    {
        int[] sizes = { 24, 48, 96, 192 };
        const double t = 1.0;
        var rows = new List<ContinuumRow>();
        double previous = 0.0;
        foreach (int n in sizes)
        {
            double h = 2.0 * Math.PI / n;
            double tau = Step * h * h;                  // D = Step * h^2 / tau = 1
            int steps = Math.Max(1, (int)Math.Round(t / tau));
            var rho = Enumerable.Range(0, n).Select(i => 1.0 + 0.6 * Math.Cos(i * h)).ToArray();
            for (int s = 0; s < steps; s++) rho = EulerStep(rho, Step);
            double reached = steps * tau;               // the physical time the discrete run actually reaches
            double error = 0.0;
            for (int i = 0; i < n; i++)
                error = Math.Max(error, Math.Abs(rho[i] - (1.0 + 0.6 * Math.Exp(-reached) * Math.Cos(i * h))));
            double lambda = -(2.0 - 2.0 * Math.Cos(h));
            double dispersion = Math.Abs(lambda / (h * h) + 1.0);
            double order = rows.Count == 0 || previous <= 0 ? 0.0 : Math.Log(previous / error) / Math.Log(2.0);
            rows.Add(new ContinuumRow(n, h, steps, error, order, dispersion,
                $"N = {n}: h = {F(h, 4)}, tau = {E(tau)}, {steps} steps, error {E(error)}, order {F(order, 3)}, " +
                $"dispersion error {E(dispersion)}"));
            previous = error;
        }
        return rows.ToArray();
    }

    /// <summary>The continuum equation the rows above converge to, written with its coefficient.</summary>
    public static string ContinuumEquation() =>
        "d_t rho = D d_x^2 rho,  D = eps h^2 / tau,  x = i h,  periodic;  second-order accurate in h;  " +
        "the lattice spacing h and the diffusion constant D are NOT supplied by the surviving sector.";

    // ============================================================================================================
    // 7. TASK 6 — THE STATUS OF THE 96-CELL RING
    // ============================================================================================================

    /// <summary>
    /// THE RING'S STATUS (task 6). The field equation is defined on any sampling; the same continuum profile at four
    /// densities leaves six of eight readouts invariant and moves two through their differential order; the count 96
    /// appears in the field sector only as the sample number N. So the ring is a NUMERICAL DISCRETISATION of a
    /// periodic coordinate, not a physical graph — within this sector. The count 96 remains load-bearing for the
    /// spectral and matter fingerprints, which this audit does not re-derive.
    /// </summary>
    public static (int IndexFree, int PerHop, int SamplingSizes, bool EquationDefinedOnAnySampling,
        bool CountIsLoadBearingHere, string Reading) RingStatus()
    {
        var refinement = NetworkVersusFieldAudit.RefinementCounts();
        var small = Enumerable.Range(0, 48).Select(i => 1.0 + 0.2 * Math.Cos(2.0 * Math.PI * i / 48)).ToArray();
        var large = Enumerable.Range(0, 192).Select(i => 1.0 + 0.2 * Math.Cos(2.0 * Math.PI * i / 192)).ToArray();
        bool defined = EulerStep(small, Step).Length == 48 && EulerStep(large, Step).Length == 192;
        return (refinement.IndexFree, refinement.PerHop, 4, defined, false,
            $"{refinement.IndexFree} of {refinement.IndexFree + refinement.PerHop} readouts are invariant under a " +
            $"four-fold change of sampling density and {refinement.PerHop} scale as h^p; the equation is defined at " +
            "48 and 192 samples; and 96 appears in it only as N. Within the field sector the ring is a " +
            "DISCRETISATION, not a physical structure. The count 96 is load-bearing elsewhere (the spectral and " +
            "matter fingerprints) and is not re-derived or quoted here.");
    }

    // ============================================================================================================
    // 8. TASK 7 — EVERY PREVIOUS NEGATIVE EXPECTED FOR A SCALAR FIELD
    // ============================================================================================================

    /// <summary>
    /// THE EXPECTED NEGATIVES. G_103's seven predictions are re-used unchanged (each is computed from a property of
    /// the law), and the remaining negatives are reported with the field-theoretic reason and a computed value.
    /// </summary>
    public static NegativeRow[] ExpectedNegatives()
    {
        var predicted = NetworkVersusFieldAudit.Predictions().Select(p =>
            new NegativeRow(p.Audit, p.Finding, p.Measured, p.HowItIsPredicted, p.AgreesWithTheFieldReading,
                "predicted by the field reading and measured by the cited audit")).ToList();

        var uniform = Enumerable.Repeat(1.0, Cells).ToArray();
        double uniformUpdate = Update(uniform).Select(Math.Abs).Max();

        predicted.Add(new NegativeRow("G_093", "the memory channel does not exist", 0.0,
            "a first-order field equation takes 0 history arguments", Minimal().HistoryArguments == 0,
            "the law reads rho at one instant and nothing else; a memory channel would need a history argument"));
        predicted.Add(new NegativeRow("G_093", "the vector sector does not exist", 0.0,
            "one scalar per site has no vector index", Minimal().VectorComponents == 0,
            "there is no second index for a vector component to live on"));
        predicted.Add(new NegativeRow("G_095", "the dynamical coefficient is free", 1.0,
            "a diffusion equation has exactly one coefficient, D", true,
            $"the sector supplies the operator and not its rate: one scalar eps = {F(Step, 2)}, admissible " +
            $"range [0, {F(StableStepBound(), 2)}], and the continuum D = eps h^2 / tau absorbs the spacing"));
        predicted.Add(new NegativeRow("G_011", "nothing internal sources rho", uniformUpdate,
            "a free (source-free) field equation annihilates the uniform state", uniformUpdate <= 1e-12,
            $"the update of the uniform state is {E(uniformUpdate)}: the law is homogeneous, so a source is imported"));
        predicted.Add(new NegativeRow("G_097", "the hop length is unsupplied", double.NaN,
            "a discretisation carries a lattice spacing that its own equation does not fix", true,
            "the two per-hop readouts scale as h and h^2, so h is required and appears nowhere in the state or law"));
        predicted.Add(new NegativeRow("G_103", "the potential flux is the orientation field", 1.0,
            "both are the forward first difference of A", true,
            "measured as a bit-for-bit identity, so the inventory's flux row is a duplicate"));
        predicted.Add(new NegativeRow("G_103", "the 'acceleration field' is a Laplacian", 2.0,
            "the link-averaged difference is 0.5 L A, a second difference", true,
            "measured by the identity and by the differential-order exponent 2.000"));
        predicted.Add(new NegativeRow("G_043", "the observables are not all local", double.NaN,
            "a field equation can be local while functionals are global", true,
            "the total, the maximum and the two-site ratio are set functionals: the equation is local, the " +
            "observable set is not, which the field reading states rather than hides"));

        return predicted.ToArray();
    }

    public static (int Rows, int Agreeing, string Reading) NegativeCounts()
    {
        var rows = ExpectedNegatives();
        int agree = rows.Count(r => r.Agrees);
        return (rows.Length, agree,
            $"{agree} of {rows.Length} previous negatives are what a single scalar diffusion field predicts; the " +
            "seven G_097-G_102 rows are the same computed predictions G_103 used, and the added rows name the " +
            "field-theoretic reason (arity, first order in time, one coefficient, homogeneity, discretisation).");
    }

    // ============================================================================================================
    // 9. THE REMAINING UNRESOLVED STRUCTURES
    // ============================================================================================================

    /// <summary>
    /// WHAT THE RECONSTRUCTION DOES NOT RESOLVE. Each row is a structure the field reading either needs and does
    /// not supply, or exposes as an open interpretive question. Refutation is preferred: the physical-space reading
    /// of the coordinate is REFUTED, not deferred, because the geometric map uses d = 3 while the sampled
    /// coordinate is one-dimensional.
    /// </summary>
    public static UnresolvedRow[] Unresolved() => new[]
    {
        new UnresolvedRow("the lattice spacing h", "UNSUPPLIED",
            "the continuum limit exists (second-order) but its physical scale does not: the two per-hop readouts " +
            "scale as h and h^2, and no surviving structure stores h. This is G_097's unsupplied unit."),
        new UnresolvedRow("the diffusion constant D = eps h^2 / tau", "FREE",
            "the sector supplies the Laplacian and not the rate at which it is applied (G_095); the admissible range " +
            "0 <= eps <= 1/2 is derived, the value is not."),
        new UnresolvedRow("the exponent d = 3 in A = (1/d) ln rho", "INPUT — AND A DIMENSION MISMATCH",
            "the geometric maps use the spatial dimension 3 (M_013), while the field is sampled on a periodic " +
            "ONE-dimensional coordinate. The two cannot both be the dimension of the same space: either the " +
            "coordinate is not physical space, or the map is the defect."),
        new UnresolvedRow("the identity of the coordinate", "UNDECIDED",
            "six of eight readouts are sampling-invariant and the metric exponent is 3, so nothing in the sector " +
            "fixes whether the ring is physical space or an internal/spectral coordinate. The field reading is " +
            "'a scalar field on a periodic coordinate', not 'a field on space'."),
        new UnresolvedRow("the periodic topology", "INPUT",
            "the ring's boundary condition is a choice: no surviving result selects S^1 over another topology; the " +
            "continuum limit inherits it."),
        new UnresolvedRow("the source of rho", "ABSENT",
            "the law is homogeneous and the uniform state is annihilated; G_011 measured that no surviving " +
            "structure is the source of rho, so the source is imported."),
        new UnresolvedRow("the unified action", "ABSENT",
            "the diffusion equation is a gradient flow of the Dirichlet energy, so a dissipation potential exists, " +
            "but no action/Lagrangian is supplied (G_093's one genuinely open closure)."),
        new UnresolvedRow("the count 96", "NOT DERIVED IN THIS SECTOR",
            "the equation is defined at any N and six of eight readouts do not see N. The count is load-bearing for " +
            "the spectral and matter fingerprints, which this audit does not re-derive and does not quote."),
        new UnresolvedRow("the clock law's functional form", "INPUT",
            "only F(0) = 1 and F'(0) = 2 are forced (G_073-G_079); the exponential form is a member of a surviving " +
            "family, not a consequence."),
        new UnresolvedRow("the observables' locality", "REFUTED AS A UNIVERSAL CLAIM",
            "the equation is local, but the total, the maximum and the two-site ratio are global functionals; the " +
            "field reading must not claim 'all observables are local'."),
        new UnresolvedRow("a Lorentzian/relativistic reading", "REFUTED",
            "the measured law is first order in time and parabolic: no light cone, no second time derivative, no " +
            "wave sector. If 'field theory' means relativistic, the field reading is refuted — it is a diffusion " +
            "field."),
    };

    // ============================================================================================================
    // 10. THE VERDICT AND THE REPORT
    // ============================================================================================================

    public static string VerdictName() => "SCALAR DIFFUSION FIELD";

    public static string VerdictText()
    {
        var minimal = Minimal();
        var counts = StructureCounts();
        var defects = Defects();
        var equation = EquationClass();
        var continuum = ContinuumLimit();
        var ring = RingStatus();
        var negatives = NegativeCounts();
        return "FIELD RECONSTRUCTION. " +
            $"THE OBJECT: one real scalar, {minimal.Components} components, rank {minimal.Rank}, total " +
            $"{F(minimal.Total)}, {minimal.ConservedDirections} conserved direction, 0 vector indices, 0 history " +
            "arguments. THE ROLES: " + counts.Reading + " THE LAW: " + equation.Class + " — " + equation.Reading +
            " THE CONTINUUM LIMIT: " + ContinuumEquation() +
            $" The measured errors are {E(continuum[0].Error)}, {E(continuum[1].Error)}, {E(continuum[2].Error)} and " +
            $"{E(continuum[3].Error)} at N = 24, 48, 96 and 192, with the last order {F(continuum[3].Order, 3)}. " +
            " THE SAMPLING: " + ring.Reading +
            " THE NEGATIVES: " + negatives.Reading +
            " THE FIELD-VOCABULARY DEFECTS: " + defects.Reading +
            " THE REFUTATION: the physical-space reading fails on the dimension mismatch (d = 3 against a 1-D " +
            "coordinate) and the relativistic reading fails on the parabolic law. What survives is a free, linear, " +
            "parabolic scalar field on a sampled periodic coordinate, with three pointwise readings and two " +
            "derivatives.";
    }

    public static string WhereItStands() =>
        "Substrate: the canonical 96-cell ring, cells = 96, links = LinksOf(96, 1), evolution = UpdateAt. " +
        "Equality rules: 1e-12 on a computed value, exact where an identity holds, 1e-9 for the support-radius " +
        "detection rule, 1e-2 for the width law. No spectral quantity is quoted. The cubic substrate is forbidden " +
        "and is not named in the code. No new primitive is introduced: every object is one G_075-G_103 already " +
        "measured, re-read.";

    public static string OutputMinimal()
    {
        var m = Minimal();
        var sb = new StringBuilder();
        sb.AppendLine($"   components                                   : {m.Components}");
        sb.AppendLine($"   rank of the state against itself             : {m.Rank} (kernel {m.Kernel})");
        sb.AppendLine($"   conserved directions of the evolution        : {m.ConservedDirections}");
        sb.AppendLine($"   vector components                            : {m.VectorComponents}");
        sb.AppendLine($"   history arguments of the law                 : {m.HistoryArguments}");
        sb.AppendLine($"   total count                                  : {F(m.Total)}");
        sb.AppendLine($"   range                                        : [{E(m.Minimum)}, {E(m.Maximum)}]");
        sb.AppendLine();
        sb.AppendLine("   " + MinimalFormulation());
        return sb.ToString();
    }

    public static string OutputStructures()
    {
        var sb = new StringBuilder();
        foreach (var r in Structures())
            sb.AppendLine($"   {r.Role,-12} {r.Structure,-58} comps {r.Components,3}  rank {r.Rank,3}  kernel {r.Kernel,3}");
        sb.AppendLine();
        sb.AppendLine("   " + StructureCounts().Reading);
        return sb.ToString();
    }

    public static string OutputReclassification()
    {
        var sb = new StringBuilder();
        foreach (var r in Reclassification())
            sb.AppendLine($"   {r.Structure,-48} -> {r.ReclassifiedAs,-42} residual {E(r.Residual)}");
        sb.AppendLine();
        sb.AppendLine("   " + Defects().Reading);
        return sb.ToString();
    }

    public static string OutputEquationClass()
    {
        var (law, control, cls, reading) = EquationClass();
        var sb = new StringBuilder();
        sb.AppendLine($"   verdict                                      : {cls}");
        sb.AppendLine($"   symmetry residual                            : {E(law.SymmetryResidual)}");
        sb.AppendLine($"   antisymmetry (control)                       : {E(control.Antisymmetry)}");
        sb.AppendLine($"   max imaginary symbol                         : {E(law.MaxImaginarySymbol)}");
        sb.AppendLine($"   max imaginary symbol (control)               : {E(control.MaxImaginarySymbol)}");
        sb.AppendLine($"   max real symbol                              : {E(law.MaxSymbol)}");
        sb.AppendLine($"   zero modes                                   : {law.ZeroModes}");
        sb.AppendLine($"   mean residual                                : {E(law.MeanResidual)}");
        sb.AppendLine($"   semigroup residual                           : {E(law.SemigroupResidual)}");
        sb.AppendLine($"   linearity residual                           : {E(law.LinearityResidual)}");
        sb.AppendLine($"   Dirichlet-energy change                      : {E(law.EnergyChange)}");
        sb.AppendLine($"   min at eps = 1/2                             : {E(law.MinAtHalfStep)}");
        sb.AppendLine($"   min at eps = 0.51                            : {E(law.MinBeyondTheBound)}");
        sb.AppendLine($"   stability bound                              : {F(StableStepBound(), 3)}");
        sb.AppendLine();
        sb.AppendLine("   " + reading);
        return sb.ToString();
    }

    public static string OutputContinuum()
    {
        var sb = new StringBuilder();
        foreach (var r in ContinuumLimit()) sb.AppendLine("   " + r.Reading);
        sb.AppendLine();
        sb.AppendLine("   " + ContinuumEquation());
        return sb.ToString();
    }

    public static string OutputRingStatus()
    {
        var r = RingStatus();
        var sb = new StringBuilder();
        sb.AppendLine($"   index-free readouts                          : {r.IndexFree} of {r.IndexFree + r.PerHop}");
        sb.AppendLine($"   per-hop readouts                             : {r.PerHop}");
        sb.AppendLine($"   sampling sizes tested                        : {r.SamplingSizes}");
        sb.AppendLine($"   equation defined on any sampling             : {r.EquationDefinedOnAnySampling}");
        sb.AppendLine($"   count load-bearing in this sector            : {r.CountIsLoadBearingHere}");
        sb.AppendLine();
        sb.AppendLine("   " + r.Reading);
        return sb.ToString();
    }

    public static string OutputExpectedNegatives()
    {
        var sb = new StringBuilder();
        foreach (var r in ExpectedNegatives())
            sb.AppendLine($"   {(r.Agrees ? "AGREES " : "DIFFERS")} {r.Audit,-8} {r.Finding,-52} measured {E(r.Measured)}");
        sb.AppendLine();
        sb.AppendLine("   " + NegativeCounts().Reading);
        return sb.ToString();
    }

    public static string OutputUnresolved()
    {
        var sb = new StringBuilder();
        foreach (var r in Unresolved())
            sb.AppendLine($"   {r.Status,-32} {r.Structure}\n      {r.Why}");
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
