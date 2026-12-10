using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_104 - FIELD RECONSTRUCTION AUDIT.
///
/// G_103 established that the surviving sector is a FIELD on a sampled coordinate: 0 of 18 structures network-like,
/// the network reading's extra assumptions supplied and unused, and the field reading predicting 7 of 7 of the six
/// earlier negatives. This audit performs the reconstruction that verdict licenses - and nothing more.
///
///   what is the one object, which structures are variables, derivatives and observables, what class is the law,
///   does a continuum limit exist, what is the 96-cell sampling, and which previous negatives follow from the field?
///
/// No new primitive, field, source, action, topology or coordinate is introduced. Every number is computed from the
/// canonical state on the 96-cell ring; the cubic substrate is forbidden and is not named in this file. The audit
/// also records the two naming defects the field vocabulary exposes: the object G_103 called the acceleration field
/// is half the Laplacian of A, and its flux is a bit-for-bit duplicate of the orientation field and not the
/// conserved current. Prefer refutation.
/// </summary>
public sealed class Y_G_104_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_104_Tests(ITestOutputHelper output) : base(output) { }

    private static string N(double v) => v.ToString("E3", System.Globalization.CultureInfo.InvariantCulture);
    private static string F(double v, int digits = 6) => v.ToString("F" + digits, System.Globalization.CultureInfo.InvariantCulture);

    private static StringBuilder Start(params string[] assumptions)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ASSUMPTIONS");
        foreach (var a in assumptions) sb.AppendLine("  - " + a);
        sb.AppendLine();
        return sb;
    }

    [Fact]
    public void Y_G_104_01_TheMinimalFieldObject()
    {
        PrintHeader("G_104 - task 1: the minimal field object represented by rho");
        var sb = Start(
            "the sector is read as a field, not a network: no nodes, links, paths or transport are assumed;",
            "the state is one real scalar per cell on the 96-cell ring, and the law is rho -> rho + eps L rho;",
            "the rank is the Jacobian rank of the state against itself at the stated rule 1e-8 (G_101's rule),",
            "the conserved directions are the zero modes of the update's symbol at 1e-12;",
            "no spectral quantity is quoted and the cubic substrate is forbidden and not named here.");
        sb.Append(FieldReconstructionAudit.OutputMinimal());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var m = FieldReconstructionAudit.Minimal();
        Assert.Equal(96, m.Components);
        Assert.Equal(96, m.Rank);                       // the state is the coordinate's own identity
        Assert.Equal(0, m.Kernel);
        Assert.Equal(1, m.ConservedDirections);         // the uniform mode, exactly
        Assert.Equal(0, m.VectorComponents);            // one scalar per site: no second index exists
        Assert.Equal(0, m.HistoryArguments);            // first order in time
        Assert.Equal(96.0, m.Total, 6);                 // mean 1 on 96 cells; the normalisation is a convention
        Assert.True(m.Minimum > 0.0);                   // positive on the admissible range
        Assert.True(m.Maximum > m.Minimum);

        // the two statements of the same fact: the state has one independent coordinate, not one number
        Assert.True(m.Rank > 1);
        Assert.Equal(FieldReconstructionAudit.Cells - m.Rank, m.Kernel);
    }

    [Fact]
    public void Y_G_104_02_TheRoleOfEverySurvivingStructure()
    {
        PrintHeader("G_104 - task 2: field variables, field derivatives and field observables");
        var sb = Start(
            "a VARIABLE is an independent state coordinate;",
            "a DERIVATIVE is a difference of the variable (a gradient, a current, a Laplacian);",
            "an OBSERVABLE is a pointwise map or a functional of the variable;",
            "the EQUATION is the operator that advances the variable;",
            "SAMPLING is the stencil or the coordinate, not the field; ABSENT is a structure the sector does not have;",
            "rank and kernel are G_101's Jacobian measurements at the rule 1e-8, re-read as roles.");
        sb.Append(FieldReconstructionAudit.OutputStructures());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = FieldReconstructionAudit.Structures();
        var counts = FieldReconstructionAudit.StructureCounts();
        Assert.Equal(1, counts.Variables);              // THE FIELD: exactly one
        Assert.Equal(5, counts.Derivatives);
        Assert.Equal(7, counts.Observables);            // A, K, g00, clock, excess, total, readouts
        Assert.Equal(1, counts.Equations);
        Assert.Equal(2, counts.Sampling);
        Assert.Equal(3, counts.Absent);
        Assert.Equal(rows.Length, counts.Rows);
        Assert.Equal(rows.Length - 1, counts.Independent);  // the potential flux duplicates the orientation field

        // the one variable is the state and nothing else
        Assert.Single(rows, r => r.Role == FieldSectorRole.Variable);
        Assert.Equal("the count density rho (the state)",
            rows.Single(r => r.Role == FieldSectorRole.Variable).Structure);

        // the three named "fields" are observables, not variables: full rank, no kernel
        foreach (var name in new[] { "potential A", "rate kernel K", "g00", "clock rate" })
        {
            var row = rows.Single(r => r.Structure.Contains(name, StringComparison.Ordinal));
            Assert.Equal(FieldSectorRole.Observable, row.Role);
            Assert.Equal(96, row.Rank);
            Assert.Equal(0, row.Kernel);
        }

        // every derivative loses the constant; the CENTRED acceleration also loses the Nyquist mode on an even ring
        var derivatives = rows.Where(r => r.Role == FieldSectorRole.Derivative).ToArray();
        Assert.Equal(5, derivatives.Length);
        foreach (var row in derivatives)
        {
            if (row.Structure.Contains("centred difference", StringComparison.Ordinal))
            {
                Assert.Equal(94, row.Rank);
                Assert.Equal(2, row.Kernel);
            }
            else
            {
                Assert.Equal(95, row.Rank);
                Assert.Equal(1, row.Kernel);
            }
        }
        // the equation is the Laplacian: rank 95, kernel 1
        var law = rows.Single(r => r.Role == FieldSectorRole.Equation);
        Assert.Equal(95, law.Rank);
        Assert.Equal(1, law.Kernel);
        // the three absences are reported as absences, not as zeros
        Assert.All(rows.Where(r => r.Role == FieldSectorRole.Absent), r => Assert.Equal(0, r.Components));
    }

    [Fact]
    public void Y_G_104_03_TheReclassificationAndTheTwoDefects()
    {
        PrintHeader("G_104 - task 3: A, K, g00, the orientation, the acceleration, the flux and the update law");
        var sb = Start(
            "each reclassification is an identity measured on the canonical state, not a naming preference;",
            "a duplicate is an object that is bit-for-bit another object (residual 0 at 1e-12);",
            "a defect is a name that is one differential order - or one scale - away from the object it names;",
            "the conserved current is defined by div J = the update, not by the word 'flux'.");
        sb.Append(FieldReconstructionAudit.OutputReclassification());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = FieldReconstructionAudit.Reclassification();
        double R(string name) => rows.Single(r => r.Structure == name).Residual;

        // the three pointwise readings are the same number in three variables
        Assert.True(R("K = exp(A)") <= 1e-12);
        Assert.True(R("g00 = -rho^(2/d)") <= 1e-12);
        Assert.True(R("A = (1/d) ln rho") <= 1e-12);
        // the orientation is a derivative of A, and the physical acceleration is its negative
        Assert.True(R("the orientation field") <= 1e-12);
        // the two defects the field vocabulary exposes
        var defects = FieldReconstructionAudit.Defects();
        Assert.True(defects.AccelerationRowIsALaplacian);
        Assert.True(defects.FluxDuplicatesTheOrientationField);
        Assert.True(defects.FluxIsNotTheConservedCurrent);
        Assert.True(defects.AccelerationResidual <= 1e-12);
        Assert.True(defects.FluxResidual <= 1e-12);
        Assert.True(defects.CurrentResidual > 1e-3);
        // the law is the divergence of the density current, exactly
        Assert.True(R("the density flux J = -D grad rho") <= 1e-12);
        Assert.True(R("the update law") <= 1e-12);

        // and the identities hold as arrays, independently of the table
        var rho = FieldReconstructionAudit.State;
        var metric = FieldReconstructionAudit.Metric(rho);
        var clock = FieldReconstructionAudit.Clock(rho);
        var worstMetric = metric.Zip(clock.Select(c => -c * c), (m, k) => Math.Abs(m - k)).Max();
        Assert.True(worstMetric <= 1e-12);
    }

    [Fact]
    public void Y_G_104_04_TheGoverningEquationClass()
    {
        PrintHeader("G_104 - task 4: transport, diffusion, relaxation or smoothing?");
        var sb = Start(
            "the class is decided by the operator's properties, not by its name:",
            "TRANSPORT needs an antisymmetric part and a non-zero imaginary symbol;",
            "DIFFUSION has a symmetric operator, a real non-positive symbol, mean conservation and a decreasing",
            "Dirichlet energy; the explicit step's admissible range is derived from the symbol's most negative value;",
            "the centred advection operator is the control that proves the diagnostic can see a transport.",
            "the canonical coefficient is eps = 0.25 (the sector's convention), not a fitted number.");
        sb.Append(FieldReconstructionAudit.OutputEquationClass());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var (law, control, cls, reading) = FieldReconstructionAudit.EquationClass();
        Assert.Equal("DIFFUSION", cls);
        Assert.True(reading.Contains("NOT a transport", StringComparison.Ordinal));

        // the law: symmetric, real, non-positive, conservative, contractive
        Assert.True(law.SymmetryResidual <= 1e-12);
        Assert.True(law.MaxImaginarySymbol <= 1e-12);
        Assert.True(law.MaxSymbol <= 1e-12);
        Assert.Equal(1, law.ZeroModes);
        Assert.True(law.MeanResidual <= 1e-12);
        Assert.True(law.EnergyChange <= 0.0);
        Assert.True(law.SemigroupResidual <= 1e-4);
        Assert.True(law.LinearityResidual <= 1e-10);
        Assert.True(law.MinAtHalfStep >= -1e-12);       // the derived range 0 <= eps <= 1/2
        Assert.True(law.MinBeyondTheBound < 0.0);        // and its failure just past 1/2
        Assert.Equal(0.5, FieldReconstructionAudit.StableStepBound(), 3);

        // the control IS a transport, so the zeros above are measurements and not an instrument that cannot see
        Assert.True(control.Antisymmetry >= 0.5);
        Assert.True(control.MaxImaginarySymbol > 0.5);
        Assert.True(Math.Abs(control.MeanResidual) <= 1e-12);   // a centred advection also conserves the mean
    }

    [Fact]
    public void Y_G_104_05_TheContinuumLimit()
    {
        PrintHeader("G_104 - task 5: the continuum limit of the discrete law");
        var sb = Start(
            "the same continuum profile 1 + 0.6 cos x is sampled at N = 24, 48, 96, 192 on [0, 2pi);",
            "each run advances to the same physical time t = 1 of d_t rho = d_x^2 rho with the explicit scheme",
            "and the matched time step tau = eps h^2, so D = eps h^2 / tau = 1;",
            "the exact solution is the heat-kernel mode 1 + 0.6 exp(-t) cos x;",
            "the order is measured as log2(error(N) / error(2N)), not assumed.");
        sb.Append(FieldReconstructionAudit.OutputContinuum());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = FieldReconstructionAudit.ContinuumLimit();
        Assert.Equal(4, rows.Length);
        Assert.All(rows, r => Assert.True(r.Steps > 0));
        Assert.All(rows, r => Assert.True(r.Error > 0.0));
        for (int i = 1; i < rows.Length; i++)
            Assert.True(rows[i].Error < rows[i - 1].Error, "the error must fall under refinement");
        // second-order convergence: the last two measured orders are inside [1.6, 2.4]
        foreach (var row in rows.Skip(2))
            Assert.InRange(row.Order, 1.6, 2.4);
        Assert.True(rows[^1].Error < 1e-3);
        // the dispersion error is the symbol's own O(h^2) defect and falls by ~4 per doubling
        Assert.True(rows[^1].DispersionError < rows[0].DispersionError / 3.0);
        Assert.True(rows[^1].DispersionError < 1e-3);

        // the continuum equation states its coefficient and its two unsupplied inputs
        var equation = FieldReconstructionAudit.ContinuumEquation();
        Assert.Contains("D = eps h^2 / tau", equation);
        Assert.Contains("NOT supplied", equation);
    }

    [Fact]
    public void Y_G_104_06_TheStatusOfTheSamplingRing()
    {
        PrintHeader("G_104 - task 6: is the 96-cell ring physical, numerical or a scaffold?");
        var sb = Start(
            "the status is a measurement of what the readouts see under a change of sampling density;",
            "an index-free readout is invariant; a per-hop readout scales as h^p with p measured;",
            "the field equation is defined on any sampling, so the sample number N is a parameter of the description;",
            "the count 96 remains load-bearing for the spectral/matter fingerprints, which this audit does not",
            "re-derive and does not quote.");
        sb.Append(FieldReconstructionAudit.OutputRingStatus());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var ring = FieldReconstructionAudit.RingStatus();
        Assert.Equal(6, ring.IndexFree);
        Assert.Equal(2, ring.PerHop);
        Assert.Equal(4, ring.SamplingSizes);
        Assert.True(ring.EquationDefinedOnAnySampling);
        Assert.False(ring.CountIsLoadBearingHere);
        Assert.Contains("DISCRETISATION", ring.Reading);

        // cross-check against the instrument G_103 used
        var refinement = NetworkVersusFieldAudit.RefinementCounts();
        Assert.Equal(refinement.IndexFree, ring.IndexFree);
        Assert.Equal(refinement.PerHop, ring.PerHop);
        // the two per-hop readouts have measured differential orders 1 and 2
        var orders = NetworkVersusFieldAudit.DifferentialOrders();
        Assert.Equal(2, orders.Length);
        Assert.Contains(orders, o => o.DifferentialOrder == 1);
        Assert.Contains(orders, o => o.DifferentialOrder == 2);
    }

    [Fact]
    public void Y_G_104_07_EveryPreviousNegativeExpectedForAField()
    {
        PrintHeader("G_104 - task 7: the previous negatives, beside what a scalar field predicts");
        var sb = Start(
            "G_103's seven predictions are re-used unchanged: each is computed from a property of the law;",
            "the added rows name the field-theoretic reason (arity, first order in time, one coefficient,",
            "homogeneity, discretisation, locality) and carry a computed value where one exists;",
            "agreement is a prediction met, not a restatement: the field value is computed independently.");
        sb.Append(FieldReconstructionAudit.OutputExpectedNegatives());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = FieldReconstructionAudit.ExpectedNegatives();
        var counts = FieldReconstructionAudit.NegativeCounts();
        Assert.Equal(rows.Length, counts.Rows);
        Assert.Equal(rows.Length, counts.Agreeing);     // no previous negative contradicts the field reading
        Assert.True(rows.Length >= 15);

        // the six G_097-G_102 findings are present and agree
        foreach (var audit in new[] { "G_097", "G_098", "G_099", "G_101", "G_102" })
            Assert.Contains(rows, r => r.Audit == audit && r.Agrees);
        // the added negatives are computed, not merely cited
        Assert.Contains(rows, r => r.Finding.Contains("memory channel", StringComparison.Ordinal) && r.Measured == 0.0);
        Assert.Contains(rows, r => r.Finding.Contains("vector sector", StringComparison.Ordinal) && r.Measured == 0.0);
        Assert.Contains(rows, r => r.Finding.Contains("sources rho", StringComparison.Ordinal) &&
                                   Math.Abs(r.Measured) <= 1e-12);
        Assert.Contains(rows, r => r.Finding.Contains("coefficient", StringComparison.Ordinal) && r.Agrees);
    }

    [Fact]
    public void Y_G_104_08_TheRemainingUnresolvedStructures()
    {
        PrintHeader("G_104 - the structures the reconstruction does NOT resolve");
        var sb = Start(
            "a reconstruction that hides its open structures is incomplete; each row names what is missing and why;",
            "refutation is preferred: the physical-space and relativistic readings are marked REFUTED, not deferred;",
            "the dimension mismatch is reported as a defect: the geometric maps use d = 3 while the sampled",
            "coordinate is one-dimensional.");
        sb.Append(FieldReconstructionAudit.OutputUnresolved());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = FieldReconstructionAudit.Unresolved();
        Assert.True(rows.Length >= 10);
        Assert.All(rows, r => Assert.False(string.IsNullOrWhiteSpace(r.Why)));

        var statuses = rows.Select(r => r.Status).ToArray();
        Assert.Contains(statuses, s => s.Contains("UNSUPPLIED", StringComparison.Ordinal));
        Assert.Contains(statuses, s => s.Contains("FREE", StringComparison.Ordinal));
        Assert.Contains(statuses, s => s.Contains("MISMATCH", StringComparison.Ordinal));
        Assert.Contains(statuses, s => s.Contains("UNDECIDED", StringComparison.Ordinal));
        Assert.Contains(statuses, s => s.Contains("ABSENT", StringComparison.Ordinal));
        Assert.Contains(statuses, s => s.Contains("NOT DERIVED", StringComparison.Ordinal));
        Assert.Contains(statuses, s => s.Contains("REFUTED", StringComparison.Ordinal));

        // the dimension mismatch is a measured pair of numbers, not a phrase
        Assert.Equal(3, FieldReconstructionAudit.SpatialDimension);
        Assert.Equal(96, FieldReconstructionAudit.Cells);
        Assert.Contains(rows, r => r.Structure.Contains("d = 3", StringComparison.Ordinal));

        // no row claims a new primitive
        Assert.DoesNotContain(rows, r => r.Status.Contains("ADDED", StringComparison.Ordinal));
    }

    [Fact]
    public void Y_G_104_09_TheReportIsSelfConsistent()
    {
        PrintHeader("G_104 - cross-checks between the audit's own instruments");
        var sb = Start(
            "the instruments are independent computations, so they must agree where they overlap:",
            "the Euler step must be the update composed with the identity;",
            "the density flux's divergence must BE the update;",
            "the energy change must obey its own identity E' - E = -eps ||L rho||^2 + eps^2 E(L rho);",
            "any disagreement is a defect to report rather than a number to quote.");
        var rho = FieldReconstructionAudit.State;
        var l = FieldReconstructionAudit.Update(rho);
        var e0 = FieldReconstructionAudit.DirichletEnergy(rho);
        var e1 = FieldReconstructionAudit.DirichletEnergy(FieldReconstructionAudit.EulerStep(rho, FieldReconstructionAudit.Step));
        double identity = -FieldReconstructionAudit.Step * l.Sum(v => v * v)
                          + FieldReconstructionAudit.Step * FieldReconstructionAudit.Step
                          * FieldReconstructionAudit.DirichletEnergy(l);

        sb.AppendLine($"   |Euler - (rho + eps L rho)|                  : {N(FieldReconstructionAudit.EulerStep(rho, FieldReconstructionAudit.Step)
            .Zip(rho.Select((v, i) => v + FieldReconstructionAudit.Step * l[i]), (a, b) => Math.Abs(a - b)).Max())}");
        sb.AppendLine($"   |div J - L rho|                               : {N(FieldReconstructionAudit.ContinuityIncrement(rho)
            .Zip(l, (a, b) => Math.Abs(a - b)).Max())}");
        sb.AppendLine($"   Dirichlet energy change                      : {N(e1 - e0)}");
        sb.AppendLine($"   energy identity residual                     : {N(Math.Abs((e1 - e0) - identity))}");
        sb.AppendLine($"   |K - clock|                                  : {N(FieldReconstructionAudit.RateKernel(rho)
            .Zip(FieldReconstructionAudit.Clock(rho), (a, b) => Math.Abs(a - b)).Max())}");
        sb.AppendLine($"   |g00 + K^2|                                  : {N(FieldReconstructionAudit.Metric(rho)
            .Zip(FieldReconstructionAudit.RateKernel(rho).Select(k => k * k), (a, b) => Math.Abs(a + b)).Max())}");
        sb.AppendLine();
        sb.AppendLine("   " + FieldReconstructionAudit.VerdictText());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        // agreement 1: the step and the update are one relation
        var step = FieldReconstructionAudit.EulerStep(rho, FieldReconstructionAudit.Step);
        Assert.All(step.Select((v, i) => Math.Abs(v - (rho[i] + FieldReconstructionAudit.Step * l[i]))),
            d => Assert.True(d <= 1e-12));
        // agreement 2: the conserved current is exactly the update's divergence
        Assert.All(FieldReconstructionAudit.ContinuityIncrement(rho).Zip(l, (a, b) => Math.Abs(a - b)),
            d => Assert.True(d <= 1e-12));
        // agreement 3: the energy identity
        Assert.True(Math.Abs((e1 - e0) - identity) <= 1e-10);
        Assert.True(e1 < e0);
        // agreement 4: the three readings are one number
        Assert.True(FieldReconstructionAudit.RateKernel(rho)
            .Zip(FieldReconstructionAudit.Clock(rho), (a, b) => Math.Abs(a - b)).Max() <= 1e-12);
        Assert.True(FieldReconstructionAudit.Metric(rho)
            .Zip(FieldReconstructionAudit.RateKernel(rho).Select(k => k * k), (a, b) => Math.Abs(a + b)).Max() <= 1e-12);
        // agreement 5: the verdict is the computed one
        Assert.Equal("SCALAR DIFFUSION FIELD", FieldReconstructionAudit.VerdictName());
        Assert.Contains("DIFFUSION", FieldReconstructionAudit.VerdictText());
        Assert.Contains("REFUTATION", FieldReconstructionAudit.VerdictText());
    }
}
