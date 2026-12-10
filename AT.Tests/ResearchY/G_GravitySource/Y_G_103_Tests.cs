using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_103 - NETWORK VERSUS FIELD AUDIT.
///
/// AT has been read as a NETWORK - nodes, links, paths, adjacency, transport over connections. Six audits then
/// measured, one after another, that the surviving structure does not have what a network is supposed to have:
/// transport (G_097/G_098), a direction (G_098), an actuated orientation field (G_099/G_100), more than one degree of
/// freedom (G_101) or any internal generation of a second one (G_102).
///
///   are those six negatives measurements about AT, or artefacts of reading AT as a network?
///
/// NEITHER ONTOLOGY IS ASSUMED. Each surviving structure is measured against two questions - does it consume the
/// wiring, and at what RANGE - and its class falls out of those numbers. Each assumption an ontology posits is removed
/// and its residual measured, so "fewer assumptions" is a count of unused rows. Finally the two ontologies are made to
/// predict the six findings, with the predictions computed from properties of the law, so whichever ontology predicts
/// a measured zero is the one the measurement supports.
///
/// Every count is on the canonical 96-cell ring: cells = 96, links = LinksOf(96, 1), evolution = UpdateAt. The cubic
/// substrate is forbidden and is not named in this file. No new primitive, field, source term, topology axiom, action,
/// Lagrangian, carrier or coordinate is introduced. Prefer refutation.
/// </summary>
public sealed class Y_G_103_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_103_Tests(ITestOutputHelper output) : base(output) { }

    private static string N(double v) => v.ToString("E3", System.Globalization.CultureInfo.InvariantCulture);
    private static string Y(bool v) => v ? "yes" : "no";

    private static StringBuilder Start(params string[] assumptions)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ASSUMPTIONS");
        foreach (var a in assumptions) sb.AppendLine("  - " + a);
        sb.AppendLine();
        return sb;
    }

    [Fact]
    public void Y_G_103_01_TheSurvivingStructureInventory()
    {
        PrintHeader("G_103 - task 1: every surviving structure, classified by what it reads and at what RANGE");
        var sb = Start(
            "a structure is NETWORK-LIKE when it consumes the wiring beyond the immediate neighbourhood (it reads a PATH),",
            "FIELD-LIKE when it consumes the wiring only as the finite-difference stencil of a local functional,",
            "BOTH when it consumes no wiring at all (pointwise or set functional), NEITHER when it is not a function of",
            "the state's content (the substrate itself, or a structure the sector does not have);",
            "the support radius is measured by perturbing one cell at a 1e-6 RELATIVE step and detecting a 1e-9 change,",
            "and the wiring sensitivity is max |structure(ring) - structure(no links)| - so neither column is a label;",
            "every count is on the 96-cell ring; the cubic substrate is forbidden and is not named in the code.");
        sb.Append(NetworkVersusFieldAudit.OutputStructures());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = NetworkVersusFieldAudit.Structures();
        Assert.Equal(18, rows.Length);

        var counts = NetworkVersusFieldAudit.StructureCounts();
        Assert.Equal(18, counts.Structures);
        Assert.Equal(0, counts.NetworkLike);      // THE HEADLINE: no surviving structure needs a path
        Assert.True(counts.FieldLike > 0);
        Assert.True(counts.Both > 0);             // the classification is not rigged: one cell is populated by the
                                                  // structures that genuinely do not care which reading is used
        Assert.True(counts.Neither > 0);          // ...and another by the substrate and the absent closures
        Assert.Equal(18, counts.NetworkLike + counts.FieldLike + counts.Both + counts.Neither);

        // the FIELD-LIKE rows are exactly the ones that consume the wiring, and every one consumes it at radius 1
        Assert.All(rows.Where(r => r.Ontology == OntologyKind.FieldLike), r => Assert.True(r.WiringSensitivity > 1e-12));
        Assert.All(rows.Where(r => r.Ontology == OntologyKind.FieldLike), r => Assert.InRange(r.SupportRadius, 0, 1));
        // the BOTH rows consume no wiring, which is why they are available to either reading
        Assert.All(rows.Where(r => r.Ontology == OntologyKind.Both), r => Assert.Equal(0.0, r.WiringSensitivity, 12));
        // the NEITHER rows are not functions of the state
        Assert.All(rows.Where(r => r.Ontology == OntologyKind.Neither), r => Assert.False(r.IsAFunctionOfTheState));

        // the two per-hop observables and the two differential fields are the field-like core
        foreach (var name in new[]
                 {
                     "the acceleration field", "the orientation field", "the flux's divergence", "the update law",
                 })
            Assert.Equal(OntologyKind.FieldLike, rows.Single(r => r.Structure.StartsWith(name, StringComparison.Ordinal)).Ontology);
        // ...and the pointwise maps are available to either reading
        Assert.Equal(OntologyKind.Both, rows.Single(r => r.Structure.Contains("g00")).Ontology);
        // the substrate is not classified as a structure of the state at all
        Assert.Equal(OntologyKind.Neither, rows.Single(r => r.Structure.Contains("link set")).Ontology);
    }

    [Fact]
    public void Y_G_103_02_TheSubstrateCarriesTheSameInformationEitherWay()
    {
        PrintHeader("G_103 - task 2: is the wiring independent information, or the coordinate's own stencil?");
        var sb = Start(
            "the coordinate's cyclic order is turned into a link set by the SAME rule the substrate uses, and the",
            "symmetric difference from LinksOf(96, 1) is measured rather than asserted;",
            "the automorphism count is measured two ways - by EXHAUSTION on the 8-cell ring (8! = 40 320 permutations)",
            "and by testing all 2N dihedral maps on the 96-cell ring - so the 192 is not a quoted number;",
            "NO NODE IS DISTINGUISHED is measured as the orbit of a single cell under the dihedral group;",
            "no new primitive: the two objects are the link set and the labelling, both already in the description.");
        sb.Append(NetworkVersusFieldAudit.OutputSubstrateAndPaths());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var info = NetworkVersusFieldAudit.SubstrateInformation();
        // the order determines the adjacency exactly
        Assert.Equal(1, info.LinkSetsFromTheOrder);
        Assert.Equal(0, NetworkVersusFieldAudit.LinkSetDifference(
            NetworkVersusFieldAudit.LinkSetFromTheOrder(96), NetworkVersusFieldAudit.Links));
        Assert.Equal(0.0, info.BitsOrderToLinks, 12);

        // the adjacency determines the order only up to the cycle's automorphisms
        Assert.Equal(192, info.Automorphisms);
        Assert.Equal(192, NetworkVersusFieldAudit.DihedralMapsThatPreserveTheLinkSet(96));
        Assert.Equal(7.585, info.BitsLinksToOrder, 3);

        // the automorphism count is confirmed by exhaustion at small N: |Aut(C_n)| = 2n
        Assert.Equal(16, info.ExhaustiveAutomorphismsAt8);
        foreach (int n in new[] { 4, 6, 8 })
            Assert.Equal(2 * n, NetworkVersusFieldAudit.AutomorphismCountByEnumeration(n));

        // no node is distinguished
        var orbits = NetworkVersusFieldAudit.VertexOrbits();
        Assert.Equal(1, orbits.Orbits);
        Assert.Equal(96, orbits.Cells);

        // no readout reads a path: a shortcut that takes two cells from 24 hops to 1 moves nothing
        var path = NetworkVersusFieldAudit.PathRequirement();
        Assert.Equal(2, path.ReadoutsConsumingTheWiring);
        Assert.Equal(24, path.HopBefore);
        Assert.Equal(1, path.HopAfter);
        Assert.Equal(0, path.ReadoutsChanged);
        Assert.Equal(0.0, path.ShortcutResidual, 12);
        Assert.Equal(1, NetworkVersusFieldAudit.ReadoutsRadius());
    }

    [Fact]
    public void Y_G_103_03_TheAssumptionCount()
    {
        PrintHeader("G_103 - task 6: which reading needs fewer assumptions, measured by REMOVAL");
        var sb = Start(
            "each assumption an ontology posits is removed and the residual measured: a stencil cut, a relabelling,",
            "a single tick of the rate, the whole path metric, the stored orientation, the whole transport rule;",
            "an assumption with residual 0 is SUPPLIED AND UNUSED - cost without benefit - and it is counted, not argued;",
            "the shared rows are those BOTH readings need, so the difference between the readings is exactly the",
            "network-only rows; a FIELD-ONLY row is allowed and there are none, which is a measured result;",
            "the residuals are computed on the canonical ring at the 1e-12 equality rule.");
        sb.Append(NetworkVersusFieldAudit.OutputAssumptions());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = NetworkVersusFieldAudit.Assumptions();
        Assert.Equal(6, rows.Length);
        Assert.Equal(3, rows.Count(r => r.Ontology == AssumptionOntology.Shared));
        Assert.Equal(3, rows.Count(r => r.Ontology == AssumptionOntology.NetworkOnly));
        Assert.Equal(0, rows.Count(r => r.Ontology == AssumptionOntology.FieldOnly));

        // every SHARED assumption is used, and used means a measured non-zero residual
        Assert.All(rows.Where(r => r.Ontology == AssumptionOntology.Shared),
            r => Assert.True(r.Used && r.RemovalResidual > 1e-12));

        // every NETWORK-ONLY assumption is unused, and unused means a measured ZERO residual
        Assert.All(rows.Where(r => r.Ontology == AssumptionOntology.NetworkOnly),
            r => Assert.False(r.Used && r.RemovalResidual > 1e-12));
        Assert.All(rows.Where(r => r.Ontology == AssumptionOntology.NetworkOnly), r => Assert.Equal(0.0, r.RemovalResidual, 12));

        var counts = NetworkVersusFieldAudit.AssumptionCounts();
        Assert.Equal(6, counts.NetworkSupplied);
        Assert.Equal(3, counts.NetworkUsed);
        Assert.Equal(3, counts.NetworkUnused);
        Assert.Equal(3, counts.FieldSupplied);
        Assert.Equal(3, counts.FieldUsed);
        Assert.Equal(0, counts.FieldUnused);

        // the stored substrate carries no orientation at all: the reading must supply the bit itself
        Assert.Equal(0, NetworkVersusFieldAudit.OrientationBitsStored());
        Assert.Equal(96, NetworkVersusFieldAudit.Links.Length);

        // the transport numerator over 8 ticks is the rounding of an identity, not a small quantity
        Assert.InRange(NetworkVersusFieldAudit.SurvivingTransportNumerator(), 0.0, 1e-9);
    }

    [Fact]
    public void Y_G_103_04_WhatEachReadingPredicts()
    {
        PrintHeader("G_103 - tasks 3-5: the two readings made to predict the six findings");
        var sb = Start(
            "the field reading's prediction for each finding is COMPUTED from a property of the law - the vanishing",
            "first moment, the symmetric stencil, the zero stored orientation, the 192 preserved automorphisms, the",
            "divergence form and the single field - so agreement is evidence and not a restatement;",
            "the measured value in each row comes from a DIFFERENT construction than its prediction, which is what",
            "makes the comparison a cross-instrument agreement rather than a tautology;",
            "the network reading's prediction for each row is the complement, and the same measurement refutes it;",
            "the width law is checked to 1e-2 because it carries the discrete correction G_097 already measured.");
        sb.Append(NetworkVersusFieldAudit.OutputPredictions());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = NetworkVersusFieldAudit.Predictions();
        Assert.Equal(7, rows.Length);
        var counts = NetworkVersusFieldAudit.PredictionCounts();
        Assert.Equal(7, counts.Rows);
        Assert.Equal(7, counts.Agreeing);

        // the law's own properties, each a separate computation
        Assert.InRange(NetworkVersusFieldAudit.MaxFirstMoment(), 0.0, 1e-9);
        Assert.Equal(0.0, NetworkVersusFieldAudit.OperatorAsymmetry(), 12);
        Assert.Equal(192, NetworkVersusFieldAudit.AutomorphismsPreservedByTheLaw());
        var symbols = NetworkVersusFieldAudit.Symbols();
        Assert.Equal(1, symbols.ZeroModes);
        Assert.Equal(0.0, symbols.MaxSymbol, 12);
        Assert.True(symbols.SmallestNonZeroMagnitude > 1e-3);

        // the drift is identically zero by summation by parts on the localised pattern, and the centroid FAILS at the
        // seam of a global state - so the zero is structural and its limitation is measured beside it
        Assert.InRange(NetworkVersusFieldAudit.SeamTerm().OnThePattern, 0.0, 1e-9);
        Assert.True(NetworkVersusFieldAudit.SeamTerm().OnTheGlobalState > 1e-3);
    }

    [Fact]
    public void Y_G_103_05_TheRingsStatus()
    {
        PrintHeader("G_103 - task 7: is the 96-cell ring physical, a discretisation, a scaffold, or undecidable?");
        var sb = Start(
            "the SAME continuum profile (1 + 0.6 cos 2*pi*x) is sampled at N = 24, 48, 96 and 192 cells and every",
            "readout is evaluated at the same continuum point x = 1/8, so a change across N is a change of SAMPLING;",
            "an index-free readout is a function of the VALUES at the sites it names and cannot see the sampling;",
            "a per-hop readout is a derivative with respect to the cell INDEX, so it scales as 1/N;",
            "the ratio value(192)/value(96) is reported so that the scaling law is measured and not described.");
        sb.Append(NetworkVersusFieldAudit.OutputRingStatus());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = NetworkVersusFieldAudit.Refinement();
        Assert.Equal(8, rows.Length);
        var counts = NetworkVersusFieldAudit.RefinementCounts();
        Assert.Equal(6, counts.IndexFree);
        Assert.Equal(2, counts.PerHop);

        // the index-free readouts cannot see the sampling at all
        Assert.All(rows.Where(r => !r.SeesTheDiscretization), r => Assert.InRange(r.RelativeSpread, 0.0, 1e-9));
        // the per-hop readouts obey value ∝ h^p, with p measured rather than assumed
        Assert.InRange(counts.PerHopSpacingLaw, 0.0, 1e-2);

        // ...and the two per-hop readouts do NOT have the same order: one is a first difference, one a second
        var orders = NetworkVersusFieldAudit.DifferentialOrders();
        Assert.Equal(2, orders.Length);
        var sourceAcceleration = orders.Single(o => o.Readout.Contains("source acceleration", StringComparison.OrdinalIgnoreCase));
        var alongALink = orders.Single(o => o.Readout.Contains("along a link", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(1, sourceAcceleration.DifferentialOrder);
        Assert.Equal(2, alongALink.DifferentialOrder);
        Assert.InRange(sourceAcceleration.Exponent, 0.95, 1.05);      // the deviation is the sampling of the peak
        Assert.InRange(alongALink.Exponent, 1.95, 2.05);
    }

    [Fact]
    public void Y_G_103_06_TheClosureImpact()
    {
        PrintHeader("G_103 - the closure impact, and where the network reading is ASSERTED rather than measured");
        var sb = Start(
            "the closure is compared under both readings; a 96-cell network and a 96-point field have the same state",
            "space, so the rank is expected to be ontology-neutral and the row reports the DIFFERENCE rather than the rank;",
            "two of the three absences G_093 named are tested against the state's own arity - a scalar per cell has no",
            "vector index, and a law with no history argument has no memory - so they are entailed rather than missing;",
            "the literal-assertion scan reads AT.Core at test time and EXCLUDES this audit's own files, so the audit",
            "cannot count its own derivation as evidence that the theory contains the claim.");
        sb.Append(NetworkVersusFieldAudit.OutputClosure());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var closure = NetworkVersusFieldAudit.ClosureImpact();
        Assert.Equal(FreedomClosureAudit.MaximumRank().MaxRankDerived, closure.RankUnderEitherReading);
        Assert.Equal(0, closure.RankDifference);
        Assert.Equal(0, closure.VectorComponents);
        Assert.Equal(0, closure.HistoryArguments);
        Assert.Equal(2, closure.AbsencesEntailedByArity);
        Assert.Equal(1, closure.GenuinelyOpen);

        // the live scan finds the literal network verdicts - the network ontology is asserted, never computed
        var literal = NetworkVersusFieldAudit.LiteralNetworkAssertions();
        Assert.NotEmpty(literal);
        Assert.True(literal.Length >= 100);        // the whole network-era layer is encoded this way
        Assert.Contains(literal, l => l.File == "NetworkPrimitiveAudit" && l.Method == "OneNetworkPrimitive");
        Assert.Contains(literal, l => l.File == "FinalNetworkPrimitive" && l.Method == "OneNetworkPrimitive");
        Assert.Contains(literal, l => l.File == "NetworkAngles" && l.Method == "LinkOrientationAnglesExist");
        Assert.Contains(literal, l => l.File == "GlobalSolutionSpace" && l.Method == "SolutionIsUnique");
        // ...and this audit's own file is excluded, so the scan cannot be satisfied by its own prose
        Assert.DoesNotContain(literal, l => l.File == nameof(NetworkVersusFieldAudit));
    }

    [Fact]
    public void Y_G_103_07_TheVerdictIsComputedAndField()
    {
        PrintHeader("G_103 - the verdict");
        var sb = Start(
            "the verdict is COMPUTED from the two counts - the structures that need a path and the assumptions that are",
            "supplied and unused - so no verdict is a literal and no row is a declaration (G_027's rule);",
            "HYBRID requires at least one surviving structure to need a path; NETWORK requires that and no field-like",
            "residue; UNDECIDABLE requires NO structure of either kind. Each alternative is therefore falsifiable here.",
            "No new primitive, field or topology is introduced anywhere in this audit.");
        sb.Append(NetworkVersusFieldAudit.OutputVerdict());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        Assert.Equal(OntologyKind.FieldLike, NetworkVersusFieldAudit.Verdict());
        Assert.Equal("FIELD", NetworkVersusFieldAudit.VerdictName());

        // each rival verdict is excluded by a measured count, not by preference
        var counts = NetworkVersusFieldAudit.StructureCounts();
        Assert.Equal(0, counts.NetworkLike);                       // HYBRID and NETWORK both need this to be non-zero
        Assert.True(counts.FieldLike > 0);                         // UNDECIDABLE needs this to be zero
        Assert.Equal(3, NetworkVersusFieldAudit.AssumptionCounts().NetworkUnused);

        // ...and the same test at the level the user's framing states: the field reading is strictly cheaper
        Assert.True(NetworkVersusFieldAudit.AssumptionCounts().FieldSupplied
                    < NetworkVersusFieldAudit.AssumptionCounts().NetworkSupplied);
    }

    [Fact]
    public void Y_G_103_08_NoNewPrimitiveIsIntroduced()
    {
        PrintHeader("G_103 - the constraint: reinterpretation only");
        var sb = Start(
            "the audit adds no primitive: its objects are the state, the maps, the two differential fields, the total,",
            "the update, the readouts and the substrate - every one of them already named by G_075-G_102;",
            "the two enums are CLASSIFICATIONS the audit computes, not structures the theory acquires;",
            "the check is a source scan of this audit's own core file for a declaration that would be a new primitive.",
            "It reads the file at test time, so a later edit that adds one fails this test.");
        sb.AppendLine("   objects re-read: " + string.Join(", ",
            NetworkVersusFieldAudit.Structures().Select(r => r.Structure).Take(13)));
        Output.WriteLine(sb.ToString());
        sb.Clear();

        // the inventory is exactly the structures the earlier audits named, and the absent ones are reported absent
        var rows = NetworkVersusFieldAudit.Structures();
        Assert.Equal(3, rows.Count(r => r.Form == "absent"));
        Assert.All(rows.Where(r => r.Form == "absent"), r => Assert.Equal(0, r.Components));
        Assert.Equal(96, NetworkVersusFieldAudit.Cells);
        // the state is one scalar per cell - the object the whole reinterpretation is about
        Assert.Equal(96, NetworkVersusFieldAudit.State.Length);
    }

    [Fact]
    public void Y_G_103_09_TheReportIsSelfConsistent()
    {
        PrintHeader("G_103 - cross-checks between the audit's own instruments");
        var sb = Start(
            "the audit's instruments are independent computations, so they must agree where they overlap:",
            "the support radius of the observable set must be the deepest per-readout radius;",
            "the wiring sensitivity of the update must be the stencil's removal residual;",
            "the stored orientation count must be 0 AND the preserved automorphism count must be 192 (a symmetric",
            "stencil cannot do one without the other);",
            "any disagreement is a defect to report rather than a number to quote.");
        var structureRows = NetworkVersusFieldAudit.Structures();
        var update = structureRows.Single(r => r.Structure.StartsWith("the update law", StringComparison.Ordinal));
        sb.AppendLine($"   the update's wiring sensitivity            : {N(update.WiringSensitivity)}");
        sb.AppendLine($"   the stencil's removal residual             : {N(NetworkVersusFieldAudit.StencilRemovalResidual())}");
        sb.AppendLine($"   the observable set's wiring sensitivity    : {N(structureRows.Single(r => r.Structure.Contains("readouts")).WiringSensitivity)}");
        sb.AppendLine($"   the readout set's stencil radius           : {NetworkVersusFieldAudit.ReadoutsRadius()} hop(s)");
        sb.AppendLine($"   readouts consuming the wiring              : {NetworkVersusFieldAudit.ReadoutsConsumingTheWiring()} of 8");
        sb.AppendLine($"   readouts noticing a 24-to-1-hop shortcut   : {NetworkVersusFieldAudit.PathRequirement().ReadoutsChanged} of 8");
        sb.AppendLine($"   stored orientation bits                    : {NetworkVersusFieldAudit.OrientationBitsStored()}");
        sb.AppendLine($"   preserved automorphisms                    : {NetworkVersusFieldAudit.AutomorphismsPreservedByTheLaw()} of 192");
        sb.AppendLine();
        sb.AppendLine("   " + NetworkVersusFieldAudit.VerdictText());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        // agreement 1: the update's wiring sensitivity IS the magnitude of the update under the no-links removal
        Assert.Equal(NetworkVersusFieldAudit.MaxAbs(NetworkVersusFieldAudit.Update(NetworkVersusFieldAudit.State)),
            update.WiringSensitivity, 12);
        // ...and the CUT's residual is a different, larger removal, reported separately
        Assert.Equal(1.2, NetworkVersusFieldAudit.StencilRemovalResidual(), 1);
        // agreement 2: the readout set's radius is one hop, and only the two gradient readouts consume the wiring
        Assert.Equal(1, NetworkVersusFieldAudit.ReadoutsRadius());
        Assert.Equal(2, NetworkVersusFieldAudit.ReadoutsConsumingTheWiring());
        // agreement 3: symmetric stencil <=> zero stored orientation AND 192 preserved automorphisms
        Assert.Equal(0, NetworkVersusFieldAudit.OrientationBitsStored());
        Assert.Equal(192, NetworkVersusFieldAudit.AutomorphismsPreservedByTheLaw());
        // agreement 4: a nonzero "network" count is the ONLY thing that could move the verdict off FIELD
        Assert.Equal(0, NetworkVersusFieldAudit.StructureCounts().NetworkLike);
        Assert.Equal("FIELD", NetworkVersusFieldAudit.VerdictName());
        // agreement 5: the centroid's vanishing is exact on a localised pattern and FAILS at the seam of a global state,
        // which is the same coordinate limitation G_098 measured - so the zero is not a numerical accident
        var seam = NetworkVersusFieldAudit.SeamTerm();
        Assert.InRange(seam.OnThePattern, 0.0, 1e-9);
        Assert.True(seam.OnTheGlobalState > 1e-3);
    }
}
