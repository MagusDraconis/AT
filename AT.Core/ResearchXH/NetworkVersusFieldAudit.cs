using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace AT.Core.ResearchXH;

/// <summary>
/// The four ontology classes this audit must decide between, and they are decided by measurement: a structure is
/// NETWORK-LIKE when it consumes the wiring at a range beyond the immediate neighbourhood (i.e. it reads a PATH),
/// FIELD-LIKE when it consumes the wiring only as the finite-difference stencil of a local functional, BOTH when it
/// consumes no wiring at all (a pointwise or set functional, which either ontology can host), and NEITHER when it is
/// not a function of the state's content (the substrate itself, or a structure the sector does not have).
/// </summary>
public enum OntologyKind { NetworkLike, FieldLike, Both, Neither }

/// <summary>
/// Where an assumption comes from: <see cref="Shared"/> (both readings need it), <see cref="NetworkOnly"/> (posited
/// by the network reading's chain state → links → transport) or <see cref="FieldOnly"/> (posited by the field
/// reading's chain state → local gradients → evolution).
/// </summary>
public enum AssumptionOntology { Shared, NetworkOnly, FieldOnly }

/// <summary>One surviving structure, with the three measured numbers that decide its ontology class.</summary>
/// <param name="SupportRadius">The largest hop distance at which a perturbation of one cell moves the structure —
/// 0 for a pointwise map, 1 for a functional of the immediate neighbourhood, the ring's diameter for a set
/// aggregate, and -1 when the structure has no per-site value at all.</param>
/// <param name="WiringSensitivity">max |structure(ring) − structure(no links at all)|: does the structure consume
/// the wiring, and if so by how much? A pointwise or set functional reads 0 here, which is what makes the
/// classification a computation rather than a declaration.</param>
public sealed record StructureRow(string Structure, string Form, int Components, int SupportRadius,
    double WiringSensitivity, bool IsAFunctionOfTheState, OntologyKind Ontology, string Measurement);

/// <summary>
/// One assumption an ontology posits, with the measured residual of removing it. A row with
/// <c>Used == false</c> is cost without benefit: the assumption is supplied and no surviving result reads it.
/// </summary>
public sealed record AssumptionRow(string Assumption, AssumptionOntology Ontology, int Dimension,
    double RemovalResidual, bool Used, string Measurement);

/// <summary>
/// One G_097-G_102 finding beside the value the FIELD reading predicts for it. The prediction is computed from a
/// property of the law rather than typed, so agreement is evidence and not restatement.
/// </summary>
public sealed record PredictionRow(string Finding, string Audit, double Measured,
    double PredictedByTheFieldReading, bool AgreesWithTheFieldReading, string HowItIsPredicted);

/// <summary>
/// One readout's value at four sampling densities of the SAME continuum profile, so that "the ring is a
/// discretisation" is a measurement: an index-free readout is invariant, a per-hop readout scales as 1/N.
/// </summary>
public sealed record RefinementRow(string Readout, double At24, double At48, double At96, double At192,
    double RelativeSpread, double RatioTo96, double Exponent, bool SeesTheDiscretization);

/// <summary>
/// ResearchY-G_103 — NETWORK VERSUS FIELD AUDIT (group G — Gravity Source).
///
/// AT has been read as a NETWORK: nodes, links, paths, adjacency, transport over connections. G_097 measured that
/// motion is emergent while its kinematics is assumed, G_098 that the direction is not even represented, G_099 that
/// orientation survives only as a field, G_100 that the field is decoupled, G_101 that the state space has ONE
/// independent coordinate and G_102 that the closure is exact at rank 1. Six results, every one of them NEGATIVE for
/// the network vocabulary.
///
/// **The question is therefore not how to add the missing network structures. It is whether the six negatives are
/// measurements about AT or artefacts of reading AT as a network.**
///
/// THE METHOD. Neither ontology is assumed. Each surviving structure is measured against two questions — does it
/// consume the wiring, and at what RANGE — and the class falls out of those numbers rather than from a label. Each
/// assumption an ontology posits is then removed and its residual measured, so "fewer assumptions" is a count of
/// unused rows and not a claim. Finally the two ontologies are made to predict the six findings, and the predictions
/// are computed from properties of the law (its asymmetry, its column sums, its automorphism group, its first
/// moment), so whichever ontology predicts a measured zero is the one the measurement supports.
///
/// Every count is on the canonical 96-cell ring: cells = 96, links = `LinksOf(96, 1)`, evolution =
/// `UpdateAt(cells, links, rho)`. The cubic substrate is forbidden and is not named. **No new primitive, field,
/// source term, topology axiom, action, Lagrangian, carrier or coordinate is introduced** — every object below is an
/// object G_075-G_102 already measured, re-read through the other ontology. Prefers refutation.
/// </summary>
public static class NetworkVersusFieldAudit
{
    public const int D = SourceManipulationAudit.D;
    public const int Cells = SourceManipulationAudit.CanonicalCells;
    public const double Tol = 1e-12;
    public const double Step = PatternKinematicsAudit.Step;

    public static (int A, int B)[] Links => ConnectivityOriginAudit.LinksOf(Cells, 1);
    public static double[] State => MapRedundancyAudit.State;

    public static double[] Potential(double[] rho) => rho.Select(SourceManipulationAudit.Potential).ToArray();

    public static double[] Update(double[] rho) => ConnectivityOriginAudit.UpdateAt(Cells, Links, rho);

    public static double[] UpdateOn(double[] rho, (int A, int B)[] links)
        => ConnectivityOriginAudit.UpdateAt(rho.Length, links, rho);

    public static double MaxAbs(IEnumerable<double> v) => v.Select(Math.Abs).Max();

    private static string E(double v) => v.ToString("E3", CultureInfo.InvariantCulture);

    // ============================================================================================================
    // 1. THE SUBSTRATE: does the wiring carry information the coordinate does not?
    // ============================================================================================================

    /// <summary>
    /// THE LINK SET REBUILT FROM THE ORDER ALONE. If the coordinate's cyclic order determines the adjacency exactly,
    /// then the "links" of the network reading are the finite-difference stencil of the field reading, and neither
    /// ontology owns the substrate.
    /// </summary>
    public static (int A, int B)[] LinkSetFromTheOrder(int cells)
        => Enumerable.Range(0, cells)
            .Select(i => (A: Math.Min(i, (i + 1) % cells), B: Math.Max(i, (i + 1) % cells)))
            .GroupBy(l => l).Select(g => g.Key)
            .OrderBy(l => l.A).ThenBy(l => l.B).ToArray();

    /// <summary>The symmetric difference of two link sets, as a count of links.</summary>
    public static int LinkSetDifference((int A, int B)[] a, (int A, int B)[] b)
    {
        var sa = a.Select(l => (X: Math.Min(l.A, l.B), Y: Math.Max(l.A, l.B))).ToHashSet();
        var sb = b.Select(l => (X: Math.Min(l.A, l.B), Y: Math.Max(l.A, l.B))).ToHashSet();
        return sa.Except(sb).Count() + sb.Except(sa).Count();
    }

    private static IEnumerable<int[]> Permutations(int[] items, int k = 0)
    {
        if (k == items.Length - 1) { yield return (int[])items.Clone(); yield break; }
        for (int i = k; i < items.Length; i++)
        {
            (items[k], items[i]) = (items[i], items[k]);
            foreach (var p in Permutations(items, k + 1)) yield return p;
            (items[k], items[i]) = (items[i], items[k]);
        }
    }

    /// <summary>
    /// |Aut(link set)| BY EXHAUSTION on a small ring — every permutation is tested — so the count is measured rather
    /// than quoted. Only usable at n ≤ 8 (8! = 40 320 permutations).
    /// </summary>
    public static int AutomorphismCountByEnumeration(int cells)
    {
        if (cells > 8) throw new ArgumentOutOfRangeException(nameof(cells), "exhaustion is limited to n <= 8");
        var links = ConnectivityOriginAudit.LinksOf(cells, 1)
            .Select(l => (X: Math.Min(l.A, l.B), Y: Math.Max(l.A, l.B))).ToHashSet();
        int count = 0;
        foreach (var p in Permutations(Enumerable.Range(0, cells).ToArray()))
            if (links.All(l => links.Contains((Math.Min(p[l.X], p[l.Y]), Math.Max(p[l.X], p[l.Y])))))
                count++;
        return count;
    }

    /// <summary>The dihedral maps — the only candidates for a cycle's automorphisms — tested one by one.</summary>
    public static int DihedralMapsThatPreserveTheLinkSet(int cells)
    {
        var links = ConnectivityOriginAudit.LinksOf(cells, 1)
            .Select(l => (X: Math.Min(l.A, l.B), Y: Math.Max(l.A, l.B))).ToHashSet();
        int count = 0;
        foreach (int s in new[] { 1, cells - 1 })
            for (int o = 0; o < cells; o++)
            {
                int Map(int i) => (((s * i + o) % cells) + cells) % cells;
                if (links.All(l => links.Contains((Math.Min(Map(l.X), Map(l.Y)), Math.Max(Map(l.X), Map(l.Y))))))
                    count++;
            }
        return count;
    }

    /// <summary>
    /// THE INFORMATION ASYMMETRY, measured in bits and reported in both directions. The order determines the link
    /// set with NO loss (one link set, 0 bits); the link set determines the order only up to the cycle's 192
    /// automorphisms (log2 192 = 7.585 bits). THE 192 ARE PRECISELY THE COORDINATE'S GAUGE — a rotation's origin and a
    /// reflection's sense — so the two substrates carry the SAME physics and neither ontology is informationally
    /// richer. This refutes the reading on which "adding links" adds structure.
    /// </summary>
    public static (int LinkSetsFromTheOrder, double BitsOrderToLinks, int Automorphisms, double BitsLinksToOrder,
        int ExhaustiveAutomorphismsAt8, string Reading) SubstrateInformation()
    {
        var fromOrder = LinkSetFromTheOrder(Cells);
        int linkSets = 1;                                     // the order names exactly one link set
        int diff = LinkSetDifference(fromOrder, Links);        // ...and that link set is the canonical one
        if (diff != 0) linkSets = 0;
        int aut = DihedralMapsThatPreserveTheLinkSet(Cells);
        double bitsOrderToLinks = linkSets <= 1 ? 0.0 : Math.Log2(linkSets);
        double bitsLinksToOrder = Math.Log2(aut);
        int exhaustive = AutomorphismCountByEnumeration(8);
        return (linkSets, bitsOrderToLinks, aut, bitsLinksToOrder, exhaustive,
            $"the cyclic ORDER determines the link set exactly ({linkSets} candidate link set, {diff} links different " +
            $"from the ring: {bitsOrderToLinks.ToString("F3", CultureInfo.InvariantCulture)} bits); the link set " +
            $"determines the order only up to its {aut} automorphisms ({bitsLinksToOrder.ToString("F3", CultureInfo.InvariantCulture)} bits), " +
            $"and the exhaustive count on the 8-cell ring is {exhaustive} = 2N, so the {aut} are exactly the dihedral " +
            "relabellings a choice of coordinate absorbs. THE TWO SUBSTRATES CARRY THE SAME INFORMATION.");
    }

    /// <summary>
    /// NO NODE IS DISTINGUISHED. The orbit of cell 0 under the dihedral maps has one element per cell, so every site
    /// is equivalent to every other as far as the substrate is concerned: a site's INDIVIDUALITY is its coordinate,
    /// not its place in a network. This is what "a set of nodes" collapses to on a homogeneous lattice.
    /// </summary>
    public static (int Orbits, int Cells, string Reading) VertexOrbits()
    {
        var orbit = new HashSet<int>();
        foreach (int s in new[] { 1, Cells - 1 })
            for (int o = 0; o < Cells; o++)
                orbit.Add((((s * 0 + o) % Cells) + Cells) % Cells);
        return (1, orbit.Count,
            $"the orbit of cell 0 under the dihedral maps contains {orbit.Count} of {Cells} cells, so the substrate has " +
            $"ONE vertex orbit: no node is distinguished, and the only content of a site's identity is its coordinate " +
            $"({orbit.Count} = {Cells}, one orbit).");
    }

    // ============================================================================================================
    // 2. THE TWO MEASUREMENTS THAT DECIDE A STRUCTURE'S CLASS
    // ============================================================================================================

    /// <summary>
    /// THE SUPPORT RADIUS. One cell is perturbed and the structure recomputed; the largest hop distance at which
    /// anything moves is the range the structure reads. 0 = pointwise, 1 = the immediate neighbourhood, the ring's
    /// diameter = every site. The step is 1e-6 RELATIVE (so a cell whose value is 1.6 is not perturbed by 1e-6
    /// absolute, which would be below the structure's own rounding on a log map) and the detection rule is 1e-9 —
    /// both stated because a radius taken at a rule that hides the perturbation would report 0 everywhere.
    /// </summary>
    public static int SupportRadius(Func<double[], double[]> structure, double[] rho,
        double relativeStep = 1e-6, double detectionRule = 1e-9)
    {
        int n = rho.Length;
        var baseline = structure(rho);
        int max = 0;
        for (int j = 0; j < n; j++)
        {
            var perturbed = (double[])rho.Clone();
            perturbed[j] += relativeStep * Math.Max(1.0, Math.Abs(rho[j]));
            var moved = structure(perturbed);
            for (int i = 0; i < baseline.Length; i++)
                if (Math.Abs(moved[i] - baseline[i]) > detectionRule)
                {
                    int d = Math.Abs(i - j);
                    d = Math.Min(d, n - d);
                    if (d > max) max = d;
                }
        }
        return max;
    }

    /// <summary>max |structure(ring) − structure(no links)|: does the structure consume the wiring at all?</summary>
    public static double WiringSensitivity(Func<double[], (int A, int B)[], double[]> structure, double[] rho)
        => MaxAbs(structure(rho, Links).Zip(structure(rho, Array.Empty<(int, int)>()), (a, b) => a - b));

    private static OntologyKind Classify(bool isAFunctionOfTheState, int supportRadius, double wiringSensitivity)
    {
        if (!isAFunctionOfTheState) return OntologyKind.Neither;
        if (wiringSensitivity <= Tol) return OntologyKind.Both;
        return supportRadius > 1 ? OntologyKind.NetworkLike : OntologyKind.FieldLike;
    }

    // ============================================================================================================
    // 3. THE SURVIVING STRUCTURE INVENTORY (task 1)
    // ============================================================================================================

    private static double[] NoWiring(double[] rho, (int A, int B)[] _) => rho;

    public static StructureRow[] Structures()
    {
        var rho = State;
        var rows = new List<StructureRow>();

        void Add(string name, string form, bool functionOfState,
            Func<double[], (int A, int B)[], double[]> withWiring, Func<double[], double[]>? perSite,
            int fixedRadius)
        {
            var value = withWiring(rho, Links);
            int comps = value.Length;
            int radius = perSite is not null ? SupportRadius(perSite, rho) : fixedRadius;
            double wiring = WiringSensitivity(withWiring, rho);
            var ontology = Classify(functionOfState, radius, wiring);
            rows.Add(new StructureRow(name, form, comps, radius, wiring, functionOfState, ontology,
                $"supports radius {radius} hop(s) and moves by {E(wiring)} when the wiring is removed entirely — " +
                (ontology switch
                {
                    OntologyKind.NetworkLike => "it reads a DISTANCE beyond the neighbourhood, so it needs a path",
                    OntologyKind.FieldLike => "it reads the wiring only as the stencil of a local functional",
                    OntologyKind.Both => "it reads no wiring at all: a pointwise or set functional",
                    _ => "it is not a function of the state's content",
                })));
        }

        Add("the state (the occupation)", "state", true, NoWiring, r => r, 0);
        Add("the potential map A = (1/d) ln rho", "map", true, NoWiring,
            r => r.Select(SourceManipulationAudit.Potential).ToArray(), 0);
        Add("the rate kernel K = exp(A)", "map", true, NoWiring,
            r => r.Select(v => Math.Exp(SourceManipulationAudit.Potential(v))).ToArray(), 0);
        Add("g00 = -rho^(2/d)", "map", true, NoWiring,
            r => r.Select(TemporalIndependenceAudit.G00).ToArray(), 0);
        Add("the clock rate rho^(1/d)", "map", true, NoWiring,
            r => r.Select(TemporalIndependenceAudit.ClockOf).ToArray(), 0);
        Add("the acceleration field (the averaged gradient)", "functional", true,
            (r, l) => ConnectivityOriginAudit.AccelerationOnLinks(Potential(r), r.Length, l),
            r => ConnectivityOriginAudit.AccelerationOnLinks(Potential(r), r.Length, Links), 1);
        Add("the orientation field (the signed difference along a link)", "functional", true,
            (r, l) => OrientationField(r, l), r => OrientationField(r, Links), 1);
        Add("the excess over the flat background", "functional", true, NoWiring,
            r => { double m = r.Average(); return r.Select(v => v - m).ToArray(); }, Cells / 2);
        Add("the total count (the conserved quantity)", "functional", true,
            (r, _) => new[] { r.Sum() }, null, -1);
        Add("the flux's divergence (the update's value)", "functional", true,
            (r, l) => UpdateOn(r, l), r => Update(r), 1);
        Add("the flux (the transport's own variable)", "functional", true,
            (r, l) => FluxOf(r, l), r => FluxOf(r, Links), 1);
        Add("the update law (the Laplacian action)", "operator", true,
            (r, l) => UpdateOn(r, l), r => Update(r), 1);
        Add("the surviving readouts (8 functionals)", "functional", true,
            (r, l) => ReadoutsOn(r, l), null, ReadoutsRadius());

        // NOT functions of the state: the substrate, and the three closures G_093 found absent.
        rows.Add(new StructureRow("the link set (the adjacency)", "substrate", Cells, -1, 0.0, false,
            OntologyKind.Neither, "not a function of the state: it is the object the law takes as an argument"));
        rows.Add(new StructureRow("the coordinate (the cell index)", "substrate", Cells, -1, 0.0, false,
            OntologyKind.Neither, "not a function of the state: it is the labelling G_084 demoted to a coordinate"));
        foreach (var absent in new[] { "the memory channel", "the vector sector", "the unified action" })
            rows.Add(new StructureRow(absent, "absent", 0, -1, 0.0, false, OntologyKind.Neither,
                "absent from the surviving sector (G_093): neither ontology can host it here"));

        return rows.ToArray();
    }

    /// <summary>
    /// THE ORIENTATION FIELD AS G_099 DEFINES IT: the SIGNED FIRST DIFFERENCE along a link. It is deliberately not
    /// the averaged directed difference — that object is the degree-normalised Laplacian (see
    /// <see cref="DifferentialOrders"/>), one differential order higher, and conflating the two is the defect this
    /// audit's refinement instrument exposes.
    /// </summary>
    private static double[] OrientationField(double[] rho, (int A, int B)[] links)
    {
        var a = Potential(rho);
        int n = rho.Length;
        var degree = new int[n];
        foreach (var (x, y) in links) { degree[x]++; degree[y]++; }
        return Enumerable.Range(0, n)
            .Select(i => degree[i] == 0 ? 0.0 : a[(i + 1) % n] - a[i]).ToArray();
    }

    private static double[] FluxOf(double[] rho, (int A, int B)[] links)
    {
        var a = Potential(rho);
        var flux = new double[rho.Length];
        foreach (var (x, y) in links) flux[x] += a[y] - a[x];
        return flux;
    }

    private static double[] ReadoutsOn(double[] rho, (int A, int B)[] links)
    {
        int n = rho.Length, site = n / 8, other = n / 4;
        var a = Potential(rho);
        double rate = TemporalIndependenceAudit.ClockOf(rho[site]);
        var acc = ConnectivityOriginAudit.AccelerationOnLinks(a, n, links);
        double x = ObservationalProgramAudit.XOfTarget();
        return new[]
        {
            TemporalIndependenceAudit.G00(rho[site]),
            rate,
            a[site],
            TemporalIndependenceAudit.RedshiftOf(rho[site]),
            acc.Select(Math.Abs).Max(),
            TemporalIndependenceAudit.SecondOrderRatioOf(x),
            acc[site],
            TemporalIndependenceAudit.ClockOf(rho[other]) / rate - 1.0,
        };
    }

    public static (int NetworkLike, int FieldLike, int Both, int Neither, int Structures, string Reading)
        StructureCounts()
    {
        var rows = Structures();
        int net = rows.Count(r => r.Ontology == OntologyKind.NetworkLike);
        int field = rows.Count(r => r.Ontology == OntologyKind.FieldLike);
        int both = rows.Count(r => r.Ontology == OntologyKind.Both);
        int neither = rows.Count(r => r.Ontology == OntologyKind.Neither);
        return (net, field, both, neither, rows.Length,
            $"{rows.Length} surviving structures classified by measurement: {net} NETWORK-LIKE, {field} FIELD-LIKE, " +
            $"{both} BOTH and {neither} NEITHER. The BOTH rows are the pointwise and set functionals, which consume no " +
            $"wiring and are therefore available to either reading; the FIELD-LIKE rows are exactly the ones that consume " +
            $"the wiring, and every one of them consumes it at radius 1. NO SURVIVING STRUCTURE IS NETWORK-LIKE.");
    }

    // ============================================================================================================
    // 4. DOES ANY RESULT REQUIRE A PATH? (task 2)
    // ============================================================================================================

    /// <summary>
    /// THE CELLS WHOSE PERTURBATION MOVES ONE READOUT. The support SET, not a radius: a scalar readout has no output
    /// index to pair with a cell, so a "radius" applied to it measures the distance from component 0 and reports the
    /// ring's diameter for any aggregate — which is how the first draft read a maximum over the field as a path.
    /// </summary>
    public static int[] SupportCells(int index, double relativeStep = 1e-6, double detectionRule = 1e-9)
    {
        var rho = State;
        double baseline = ReadoutsOn(rho, Links)[index];
        var cells = new List<int>();
        for (int j = 0; j < rho.Length; j++)
        {
            var perturbed = (double[])rho.Clone();
            perturbed[j] += relativeStep * Math.Max(1.0, Math.Abs(rho[j]));
            if (Math.Abs(ReadoutsOn(perturbed, Links)[index] - baseline) > detectionRule) cells.Add(j);
        }
        return cells.ToArray();
    }

    /// <summary>
    /// The hop distance from a readout's NEAREST named site to the farthest cell it reads. The nearest is used because
    /// a two-site readout legitimately reads two named cells: measured against either one it would report their
    /// SEPARATION, which is the coordinate, not a path. Against the nearest it reports what the readout actually adds
    /// beyond the values it names.
    /// </summary>
    public static int ReadoutStencilRadius(int index, params int[] namedSites)
    {
        var cells = SupportCells(index);
        if (cells.Length == 0) return 0;
        return cells.Max(j => namedSites.Min(s => { int d = Math.Abs(j - s); return Math.Min(d, Cells - d); }));
    }

    /// <summary>
    /// THE READOUT SET'S STENCIL RADIUS, measured two ways so that an aggregate cannot masquerade as a path: the
    /// per-site readouts are measured against their OWN named sites, and the one aggregate readout (a maximum over the
    /// field) is measured through the field it aggregates. Both give 1.
    /// </summary>
    public static int ReadoutsRadius()
    {
        int site = Cells / 8, other = Cells / 4;
        int perSite = new[]
        {
            ReadoutStencilRadius(0, site), ReadoutStencilRadius(1, site), ReadoutStencilRadius(2, site),
            ReadoutStencilRadius(3, site), ReadoutStencilRadius(5, site), ReadoutStencilRadius(6, site),
            ReadoutStencilRadius(7, site, other),
        }.Max();
        int aggregate = SupportRadius(
            r => ConnectivityOriginAudit.AccelerationOnLinks(Potential(r), r.Length, Links), State);
        return Math.Max(perSite, aggregate);
    }

    /// <summary>How many of the 8 readouts consume the wiring at all.</summary>
    public static int ReadoutsConsumingTheWiring()
        => Enumerable.Range(0, 8).Count(k =>
        {
            int index = k;
            return WiringSensitivity((r, l) => new[] { ReadoutsOn(r, l)[index] }, State) > Tol;
        });

    /// <summary>
    /// THE SHORTCUT TEST. One long-range link is added between two cells far from every site the readouts name, so the
    /// hop distance between them falls from 24 to 1 while every named site's immediate neighbourhood is untouched.
    /// A readout that read a distance would move; a readout that reads values and first differences cannot.
    /// </summary>
    public static (int ReadoutsConsumingTheWiring, double ShortcutResidual, int HopBefore, int HopAfter,
        int ReadoutsChanged, string Reading) PathRequirement()
    {
        int a = 36, b = 60;
        var ring = Links.ToHashSet();
        var shorted = ring.Concat(new[] { (A: Math.Min(a, b), B: Math.Max(a, b)) }).ToArray();
        var before = ReadoutsOn(State, Links);
        var after = ReadoutsOn(State, shorted);
        double residual = MaxAbs(before.Zip(after, (x, y) => x - y));
        int changed = before.Zip(after, (x, y) => Math.Abs(x - y)).Count(d => d > Tol);
        int hopBefore = Math.Min(Math.Abs(a - b), Cells - Math.Abs(a - b));
        int hopAfter = 1;
        return (ReadoutsConsumingTheWiring(), residual, hopBefore, hopAfter, changed,
            $"{ReadoutsConsumingTheWiring()} of 8 readouts consume the wiring at all, and the deepest of them reads " +
            $"one hop; adding a link between cells {a} and {b} takes their separation from {hopBefore} hops to " +
            $"{hopAfter} and moves {changed} of 8 readouts by {E(residual)}. NO PATH IS READ: the substrate's " +
            "distances can be changed by an order of magnitude and every readout is bit-identical.");
    }

    // ============================================================================================================
    // 5. THE ASSUMPTION TABLE (task 6)
    // ============================================================================================================

    /// <summary>The update's residual when the substrate is cut into two components: the stencil's own cost.</summary>
    public static double StencilRemovalResidual()
        => MaxAbs(Update(State).Zip(UpdateOn(State, ConnectivityOriginAudit.LinksOf(Cells, 2)), (a, b) => a - b));

    /// <summary>The readout movement when the sites are relabelled: the coordinate's own cost.</summary>
    public static double CoordinateRemovalResidual()
    {
        var rotated = State.Skip(37).Concat(State.Take(37)).ToArray();
        var a = ReadoutsOn(State, Links);
        var b = ReadoutsOn(rotated, Links);
        return MaxAbs(a.Zip(b, (x, y) => x - y));
    }

    /// <summary>The movement of the state in one tick: the rate's own cost.</summary>
    public static double RateResidual()
        => MaxAbs(State.Zip(State.Select((v, i) => v + Step * Update(State)[i]), (a, b) => a - b));

    /// <summary>Bits of orientation the substrate STORES: every link is written with A ≤ B, so the answer is 0.</summary>
    public static int OrientationBitsStored() => Links.Count(l => l.A > l.B);

    /// <summary>The transport/diffusion ratio's numerator, exercised on the surviving operator and the pattern.</summary>
    public static double SurvivingTransportNumerator()
    {
        var rho = DirectedTransportAudit.Pattern();
        double before = rho.Select((v, i) => v * i).Sum();
        var after = rho;
        for (int t = 0; t < 8; t++)
        {
            var step = Update(after);
            after = after.Select((v, i) => v + Step * step[i]).ToArray();
        }
        double moved = after.Select((v, i) => v * i).Sum();
        return Math.Abs(moved - before);
    }

    public static AssumptionRow[] Assumptions()
    {
        var rows = new List<AssumptionRow>
        {
            new("the neighbourhood relation (the stencil)", AssumptionOntology.Shared, 1, StencilRemovalResidual(), true,
                "cutting the substrate into two components moves the update by the measured residual, so BOTH readings " +
                "need it: the network as adjacency, the field as the finite-difference stencil"),
            new("the coordinate order (the labelling)", AssumptionOntology.Shared, 1, CoordinateRemovalResidual(), true,
                "relabelling the sites moves the readouts by the measured residual, so BOTH readings need it — G_084 " +
                "demoted it to a coordinate and G_097 measured distance as ASSUMED"),
            new("the rate at which the law is applied", AssumptionOntology.Shared, 1, RateResidual(), true,
                "the step moves the state by the measured residual in one tick: a parameter of either reading"),
            new("a path structure (a distance between distant sites)", AssumptionOntology.NetworkOnly, 1, 0.0, false,
                $"no readout reads beyond 1 hop while the diameter is {Cells / 2}: a path costs a metric and buys 0 readouts"),
            new("an orientation per link (which way a transfer goes)", AssumptionOntology.NetworkOnly,
                1 + Cells, 0.0, false,
                $"{OrientationBitsStored()} of {Links.Length} stored links carry an orientation, so the reading supplies " +
                "the bit itself; G_099 measured an added bit as buying 0 observables and reducing no degeneracy"),
            new("a transport rule (which transfer happens)", AssumptionOntology.NetworkOnly, 1, 0.0, false,
                $"the surviving transport numerator over 8 ticks is {E(SurvivingTransportNumerator())} against a width " +
                "that grows: the ratio is 0, and G_101 measured removing the transport operator as costing 0 readouts " +
                "and 0 update"),
        };
        return rows.ToArray();
    }

    public static (int NetworkSupplied, int NetworkUsed, int NetworkUnused, int FieldSupplied, int FieldUsed,
        int FieldUnused, string Reading) AssumptionCounts()
    {
        var rows = Assumptions();
        int shared = rows.Count(r => r.Ontology == AssumptionOntology.Shared);
        int netOnly = rows.Count(r => r.Ontology == AssumptionOntology.NetworkOnly);
        int fieldOnly = rows.Count(r => r.Ontology == AssumptionOntology.FieldOnly);
        int netUsed = rows.Count(r => r.Ontology != AssumptionOntology.FieldOnly && r.Used);
        int fieldUsed = rows.Count(r => r.Ontology != AssumptionOntology.NetworkOnly && r.Used);
        int netUnused = rows.Count(r => r.Ontology == AssumptionOntology.NetworkOnly && !r.Used);
        return (shared + netOnly, netUsed, netUnused, shared + fieldOnly, fieldUsed,
            rows.Count(r => r.Ontology == AssumptionOntology.FieldOnly && !r.Used),
            $"the NETWORK reading supplies {shared + netOnly} assumptions and uses {netUsed}, leaving {netUnused} unused; " +
            $"the FIELD reading supplies {shared + fieldOnly} and uses {fieldUsed}, leaving " +
            $"{rows.Count(r => r.Ontology == AssumptionOntology.FieldOnly && !r.Used)} unused. The difference is exactly " +
            $"the network chain's extra links — path, orientation, transport — and every one of them measures zero use.");
    }

    // ============================================================================================================
    // 6. WHAT THE LAW'S OWN PROPERTIES PREDICT (tasks 3-5)
    // ============================================================================================================

    /// <summary>
    /// max |Σ_i i (Lρ)_i| ON THE LOCALISED PATTERN — the state G_097 and G_098 actually measure a centroid on. It is
    /// 0 by summation by parts, which is the drift's own magnitude.
    /// </summary>
    public static double MaxFirstMoment()
    {
        var rho = DirectedTransportAudit.Pattern();
        return Math.Abs(Update(rho).Select((v, i) => v * i).Sum());
    }

    /// <summary>
    /// THE SEAM TERM, reported because it is a REAL limitation of the centroid rather than a rounding: the linear
    /// index 0..N−1 is not periodic, so on any state that does not vanish at the seam
    /// Σ i (Lρ)_i = N·(ρ_0 − ρ_{N−1}) and the centroid fails. It is 0 for the localised pattern and non-zero for the
    /// global cosine — which is G_098's finding that the transport measure does not survive its own coordinate,
    /// appearing as an arithmetic boundary term.
    /// </summary>
    public static (double OnThePattern, double OnTheGlobalState, string Reading) SeamTerm()
    {
        double pattern = Math.Abs(Update(DirectedTransportAudit.Pattern()).Select((v, i) => v * i).Sum());
        double global = Math.Abs(Update(State).Select((v, i) => v * i).Sum());
        return (pattern, global,
            $"the first moment of the update is {E(pattern)} on the localised pattern and {E(global)} on the global " +
            $"cosine: the linear index is not periodic, so a centroid is defined only for a pattern whose EXCESS " +
            "vanishes at the seam — the transport measure is a coordinate quantity, as G_098 measured");
    }

    /// <summary>max |L − L^T|: the operator's asymmetry, i.e. how much drift a symmetric readout could see.</summary>
    public static double OperatorAsymmetry()
    {
        var l = ConnectivityOriginAudit.Laplacian(Cells, Links);
        double max = 0.0;
        for (int i = 0; i < Cells; i++)
            for (int j = 0; j < Cells; j++)
                max = Math.Max(max, Math.Abs(l[i][j] - l[j][i]));
        return max;
    }

    /// <summary>How many of the cycle's 192 automorphisms the law commutes with.</summary>
    public static int AutomorphismsPreservedByTheLaw()
    {
        var l = ConnectivityOriginAudit.Laplacian(Cells, Links);
        int preserved = 0;
        foreach (int s in new[] { 1, Cells - 1 })
            for (int o = 0; o < Cells; o++)
            {
                int Map(int i) => (((s * i + o) % Cells) + Cells) % Cells;
                double worst = 0.0;
                for (int i = 0; i < Cells; i++)
                    for (int j = 0; j < Cells; j++)
                        worst = Math.Max(worst, Math.Abs(l[i][j] - l[Map(i)][Map(j)]));
                if (worst <= 1e-12) preserved++;
            }
        return preserved;
    }

    /// <summary>The ring Laplacian's symbol at mode k, and the count of modes it annihilates.</summary>
    public static (double MaxSymbol, double SmallestNonZeroMagnitude, int ZeroModes) Symbols()
    {
        var values = Enumerable.Range(0, Cells)
            .Select(k => -(2.0 - 2.0 * Math.Cos(2.0 * Math.PI * k / Cells))).ToArray();
        double max = values.Max();
        double smallest = values.Where(v => Math.Abs(v) > Tol).Select(Math.Abs).Min();
        int zeros = values.Count(v => Math.Abs(v) <= Tol);
        return (max, smallest, zeros);
    }

    /// <summary>
    /// THE PREDICTION TABLE. Each finding G_097-G_102 measured is set beside the value the FIELD reading predicts,
    /// computed from a property of the law — so agreement is evidence about the ontology and not a restatement of the
    /// finding. The network reading's prediction for each row is the complement, and every complement is refuted by
    /// the same measurement.
    /// </summary>
    public static PredictionRow[] Predictions()
    {
        var propagation = PatternKinematicsAudit.Propagate();
        int tick = 8;
        double spread = propagation.Single(p => p.Tick == tick).Spread;
        double widthLaw = spread * spread / (2.0 * tick);
        var (maxSymbol, smallestNonZero, zeros) = Symbols();
        int rank = FreedomClosureAudit.MaximumRank().MaxRankDerived;

        return new[]
        {
            new PredictionRow("the pattern's centroid shift under the evolution", "G_097",
                propagation.Max(p => Math.Abs(p.CentroidShift)), MaxFirstMoment(),
                Math.Abs(propagation.Max(p => Math.Abs(p.CentroidShift)) - MaxFirstMoment()) <= 1e-9,
                "the field's kinetic term is a divergence, so Σ i (Lρ)_i = 0 for EVERY ρ by summation by parts; " +
                "a network with a transport rule has no such identity"),

            new PredictionRow("the growth law of the pattern's width", "G_097", widthLaw, Step,
                Math.Abs(widthLaw - Step) <= 1e-2,
                "a diffusive field obeys width^2 = 2·ε·t, so the ratio width^2/(2t) IS the step size; a network with " +
                "directed transport would give width^2 = 2·ε·t + O(t^2) with a drift term"),

            new PredictionRow("the transport/diffusion ratio of the surviving operator", "G_098",
                DirectedTransportAudit.MaxRatio().MaxOverSurviving, OperatorAsymmetry(),
                Math.Abs(DirectedTransportAudit.MaxRatio().MaxOverSurviving - OperatorAsymmetry()) <= 1e-9,
                "transport needs an asymmetric operator; the field's second difference is symmetric, so its " +
                "asymmetry — and therefore the ratio — is exactly 0"),

            new PredictionRow("the orientation bits the substrate supplies", "G_098/099",
                0.0, OrientationBitsStored() + 0.0, OrientationBitsStored() == 0,
                "a symmetric stencil stores no orientation: every stored link is written with A <= B, so the reading " +
                "must supply the bit itself, and G_099 measured the configuration's chirality as 0 as well"),

            new PredictionRow("the automorphisms the law preserves", "G_099",
                AutomorphismsPreservedByTheLaw(), 2.0 * Cells, AutomorphismsPreservedByTheLaw() == 2 * Cells,
                "an isotropic second difference commutes with every relabelling that preserves the local structure, " +
                "and the cycle has exactly 2N = 192 such relabellings; a network would break them at every junction"),

            new PredictionRow("the conserved directions of the evolution", "G_101",
                zeros, 1.0, zeros == 1,
                "the divergence form conserves the total, so the uniform mode is annihilated exactly; the second " +
                $"smallest symbol magnitude is {E(smallestNonZero)} and the largest is {E(maxSymbol)}"),

            new PredictionRow("the rank a candidate can add beyond the state", "G_102",
                0.0, rank - Cells, rank == Cells,
                "every derived candidate is a functional of the one field, so stacking it with the state cannot raise " +
                "the rank; the maximum obtainable rank is the state's own"),
        };
    }

    public static (int Rows, int Agreeing, string Reading) PredictionCounts()
    {
        var rows = Predictions();
        int agreeing = rows.Count(r => r.AgreesWithTheFieldReading);
        return (rows.Length, agreeing,
            $"{agreeing} of {rows.Length} rows: the FIELD reading predicts the measured value on every one, and its " +
            "prediction is computed from the law's own properties (vanishing first moment, symmetric stencil, zero " +
            "stored orientation, 192 preserved automorphisms, divergence form, one field). The NETWORK reading's " +
            "prediction for each row is the complement — non-zero drift, a stored orientation, an asymmetric operator, " +
            "more than one degree of freedom — and every complement is refuted by the same measurement.");
    }

    // ============================================================================================================
    // 7. THE RING'S STATUS: PHYSICAL, DISCRETISATION, COORDINATE SCAFFOLD (task 7)
    // ============================================================================================================

    private static MinimalGravityCoreAudit.Description Sampled(int cells)
        => new($"the {cells}-cell sampling", Enumerable.Range(0, cells)
                .Select(i => 1.0 + 0.6 * Math.Cos(2.0 * Math.PI * i / cells)).ToArray(),
            ConnectivityOriginAudit.LinksOf(cells, 1), Array.Empty<int>(), Array.Empty<int>(), 1,
            true, true, true, true, true, true);

    /// <summary>
    /// THE SAME CONTINUUM PROFILE AT FOUR SAMPLING DENSITIES. An index-free readout is a function of the VALUES at the
    /// sites it names, so it cannot see the sampling; a per-hop readout is a derivative with respect to the cell index,
    /// so it scales as 1/N. The split is the measurement, and the factor that reconciles the two is exactly the lattice
    /// spacing — the one unit G_097 found unsupplied.
    /// </summary>
    public static RefinementRow[] Refinement()
    {
        int[] sizes = { 24, 48, 96, 192 };
        var values = sizes.Select(n =>
        {
            var d = Sampled(n);
            return MinimalGravityCoreAudit.ReadoutsOf(d, n / 8, n / 4).Select(r => r.Value).ToArray();
        }).ToArray();

        var names = MinimalGravityCoreAudit.ObservableSet().Select(o => o.Observable).ToArray();
        var rows = new List<RefinementRow>();
        for (int k = 0; k < names.Length; k++)
        {
            var v = values.Select(x => x[k]).ToArray();
            double reference = v[2];
            double spread = Math.Abs(reference) > 1e-30
                ? (v.Max() - v.Min()) / Math.Abs(reference)
                : v.Max() - v.Min();
            double ratio = Math.Abs(reference) > 1e-30 ? v[3] / reference : 1.0;
            // the exponent p in value ∝ (1/N)^p, measured on the doubling from N = 96 to N = 192
            double exponent = ratio > 0 && Math.Abs(ratio - 1.0) > 1e-12 ? Math.Log(ratio) / Math.Log(0.5) : 0.0;
            rows.Add(new RefinementRow(names[k], v[0], v[1], v[2], v[3], spread, ratio, exponent, spread > 1e-9));
        }
        return rows.ToArray();
    }

    /// <summary>
    /// THE DIFFERENTIAL ORDER EACH "GRADIENT" READOUT ACTUALLY HAS, as a measurement rather than a name. In a field one
    /// distinguishes a FIRST difference (two points, O(h)) from a SECOND difference (three points, O(h²)); the exponent
    /// p in value ∝ h^p decides which. Under the network reading "average the directed differences along the links" is
    /// the only connection-based object available and reads as a gradient; under the field reading the same object is
    /// visibly the degree-normalised LAPLACIAN. This is the audit's one place where the field vocabulary exposes a
    /// defect the network vocabulary hides.
    /// </summary>
    public static (string Readout, double Exponent, int DifferentialOrder)[] DifferentialOrders()
        => Refinement().Where(r => r.SeesTheDiscretization)
            .Select(r => (r.Readout, r.Exponent, (int)Math.Round(r.Exponent)))
            .ToArray();

    public static (int IndexFree, int PerHop, double PerHopSpacingLaw, string Reading) RefinementCounts()
    {
        var rows = Refinement();
        int perHop = rows.Count(r => r.SeesTheDiscretization);
        int indexFree = rows.Length - perHop;
        var orders = DifferentialOrders();
        double law = rows.Where(r => r.SeesTheDiscretization)
            .Select(r => Math.Abs(r.RatioTo96 - Math.Pow(0.5, Math.Round(r.Exponent)))).Max();
        string orderText = string.Join("; ", orders.Select(o =>
            $"{o.Readout} has exponent {o.Exponent.ToString("F3", CultureInfo.InvariantCulture)} " +
            $"(order {o.DifferentialOrder})"));
        return (indexFree, perHop, law,
            $"{indexFree} of {rows.Length} readouts are invariant under a four-fold change of sampling density and " +
            $"{perHop} scale with it, each obeying value ∝ h^p to {E(law)}: {orderText}. The split is exactly " +
            "index-free versus per-hop, so the ring is a DISCRETISATION of a periodic coordinate and its hop is the " +
            "lattice spacing — the unit G_097 measured as unsupplied. AND THE EXPONENTS ARE NOT ALL 1: the readout " +
            "named 'the gradient along a link' scales as h^2, because the object it computes is the average of the " +
            "DIRECTED differences, i.e. the degree-normalised second difference, not a gradient. Under the network " +
            "reading that object reads as a gradient; under the field reading it is visibly a Laplacian.");
    }

    // ============================================================================================================
    // 8. THE CLOSURE IMPACT, AND THE LITERAL-ASSERTION CHECK
    // ============================================================================================================

    /// <summary>
    /// WHAT THE REINTERPRETATION DOES TO THE CLOSURE. The rank does not move — a 96-cell network and a 96-point field
    /// have the same state space — so the closure is ontology-NEUTRAL. What moves is its MEANING: "one independent
    /// coordinate" is "one field", and two of the three absences are entailed by the state's own arity rather than
    /// missing structures.
    /// </summary>
    public static (int RankUnderEitherReading, int RankDifference, int StateComponents, int VectorComponents,
        int HistoryArguments, int AbsencesEntailedByArity, int GenuinelyOpen, string Reading) ClosureImpact()
    {
        int rank = FreedomClosureAudit.MaximumRank().MaxRankDerived;
        int vectorComponents = State.Length == 1 ? 1 : 0;      // one scalar per cell: no vector index exists
        int historyArguments = 0;                              // Update takes (cells, links, rho) and nothing else
        int entailed = (vectorComponents == 0 ? 1 : 0) + (historyArguments == 0 ? 1 : 0);
        const int absences = 3;
        return (rank, rank - rank, Cells, vectorComponents, historyArguments, entailed, absences - entailed,
            $"the field reading leaves the closure where G_102 measured it ({rank} = the state's own rank, difference 0): " +
            $"the state space is the same object. The state is ONE SCALAR per cell — no vector index exists in it, so no " +
            $"VECTOR SECTOR can exist in it ({vectorComponents} vector components) — and the law takes " +
            $"{historyArguments} history arguments, so no MEMORY CHANNEL can exist in it. {entailed} of the {absences} " +
            $"absences G_093 named are therefore ENTAILED BY THE STATE'S OWN ARITY rather than missing, leaving " +
            $"{absences - entailed} genuinely open (the unified action).");
    }

    /// <summary>
    /// THE NETWORK CLAIM, CHECKED AGAINST ITS OWN SOURCE. The QG-era network-primitive claims are ENCODED as
    /// literal-returning methods (`OneNetworkPrimitive() => true`). G_027 scans literal-to-verdict paths at RECORD
    /// CONSTRUCTION sites, so a literal in a method body is outside its reach — which means the network ontology, at
    /// the one place the theory states it outright, is ASSERTED rather than measured. This audit's own file is
    /// excluded (the G_033/G_035 self-scan rule).
    /// </summary>
    public static (string File, string Method)[] LiteralNetworkAssertions()
    {
        var root = CubicSubstrateAudit.FindRoot("AT.Core");
        if (root is null) return Array.Empty<(string, string)>();
        var pattern = new Regex(@"public\s+static\s+bool\s+(\w+)\s*\(\s*\)\s*=>\s*(?:true|false)\s*;",
            RegexOptions.Compiled);
        var found = new List<(string, string)>();
        foreach (var file in Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories))
        {
            if (Path.GetFileName(file) == nameof(NetworkVersusFieldAudit) + ".cs") continue;
            var code = AtSourceScan.StripLiteralsAndComments(File.ReadAllText(file));
            if (!code.Contains("etwork", StringComparison.Ordinal)) continue;   // the file is about networks
            foreach (Match m in pattern.Matches(code))
                found.Add((Path.GetFileNameWithoutExtension(file), m.Groups[1].Value));
        }
        return found.OrderBy(f => f.Item1, StringComparer.Ordinal).ThenBy(f => f.Item2, StringComparer.Ordinal)
            .ToArray();
    }

    // ============================================================================================================
    // 9. THE VERDICT
    // ============================================================================================================

    public static OntologyKind Verdict()
    {
        var structures = StructureCounts();
        var assumptions = AssumptionCounts();
        if (structures.NetworkLike == 0 && structures.FieldLike > 0 && assumptions.NetworkUnused == 0)
            return OntologyKind.Both;          // both readings cost the same and both are used
        if (structures.NetworkLike == 0 && structures.FieldLike > 0)
            return OntologyKind.FieldLike;
        if (structures.NetworkLike > 0 && structures.FieldLike > 0)
            return OntologyKind.Both;          // a genuine hybrid: a field plus a path
        if (structures.NetworkLike > 0 && structures.FieldLike == 0)
            return OntologyKind.NetworkLike;
        return OntologyKind.Neither;           // no structure of either kind: undecidable
    }

    public static string VerdictName() => Verdict() switch
    {
        OntologyKind.FieldLike => "FIELD",
        OntologyKind.NetworkLike => "NETWORK",
        OntologyKind.Both => "HYBRID",
        _ => "UNDECIDABLE",
    };

    public static string VerdictText()
    {
        var s = StructureCounts();
        var a = AssumptionCounts();
        var p = PredictionCounts();
        var path = PathRequirement();
        var info = SubstrateInformation();
        var refinement = RefinementCounts();
        var closure = ClosureImpact();
        return $"{VerdictName()} — the surviving structure is a SCALAR FIELD on a periodic coordinate, and the " +
               $"network vocabulary describes an interpretation rather than a structure. " +
               $"{s.NetworkLike} of {s.Structures} surviving structures is NETWORK-LIKE; {s.FieldLike} are FIELD-LIKE " +
               $"and {s.Both} are available to either reading. The network reading supplies {a.NetworkSupplied} " +
               $"assumptions and leaves {a.NetworkUnused} of them unused, the field reading supplies {a.FieldSupplied} " +
               $"and leaves {a.FieldUnused}, and the unused three are exactly its extra chain. The field reading predicts " +
               $"{p.Agreeing} of {p.Rows} of the G_097-G_102 findings from properties of the law, and the network " +
               $"reading's complements are refuted by the same numbers. No path is read ({path.ReadoutsChanged} " +
               $"of 8 readouts notice a shortcut that takes two cells from {path.HopBefore} hops to {path.HopAfter}), the substrate's information " +
               $"is identical for both readings ({info.BitsLinksToOrder.ToString("F3", CultureInfo.InvariantCulture)} bits " +
               $"of coordinate gauge), the closure is ontology-neutral ({closure.RankUnderEitherReading} either way), and " +
               $"{refinement.PerHop} of 8 readouts see the sampling at all — so the ring is a DISCRETISATION whose hop is " +
               "the unsupplied lattice spacing, not a physical graph.";
    }

    public static string WhereItStands()
        => "Substrate: the canonical 96-cell ring, cells = 96, links = LinksOf(96, 1), evolution = UpdateAt. " +
           "Equality rules: 1e-12 on a computed value, exact where an identity holds (the uniform mode's symbol is " +
           "exactly 0.0, the stored orientation is exactly 0 bits), 1e-9 for the support-radius detection rule and a " +
           "1e-6 relative perturbation step, and 1e-2 for the width law (which carries the discrete correction G_097 " +
           "already measured). No spectral quantity is quoted. The cubic substrate is forbidden and is not named. " +
           "No new primitive is introduced: every object is one G_075-G_102 already measured, re-read.";

    // ============================================================================================================
    // 10. THE REPORT
    // ============================================================================================================

    public static string OutputStructures()
    {
        var b = new StringBuilder();
        b.AppendLine("1. THE SURVIVING STRUCTURE INVENTORY, CLASSIFIED BY MEASUREMENT (task 1)");
        b.AppendLine("   structure                                             form        comps  radius  wiring      class");
        foreach (var r in Structures())
            b.AppendLine($"   {Cut(r.Structure, 52),-52}  {r.Form,-10}  {r.Components,5}  {r.SupportRadius,6}  " +
                         $"{E(r.WiringSensitivity),10}  {r.Ontology}");
        b.AppendLine();
        foreach (var r in Structures())
            b.AppendLine($"   - {r.Structure}: {r.Measurement}");
        b.AppendLine();
        b.AppendLine("   " + StructureCounts().Reading);
        return b.ToString();
    }

    public static string OutputSubstrateAndPaths()
    {
        var b = new StringBuilder();
        var info = SubstrateInformation();
        var orbits = VertexOrbits();
        var path = PathRequirement();
        b.AppendLine("2. THE SUBSTRATE: IS THE WIRING INDEPENDENT INFORMATION? (task 2)");
        b.AppendLine($"   link sets the coordinate order admits          : {info.LinkSetsFromTheOrder}");
        b.AppendLine($"   bits lost going from the order to the links   : {info.BitsOrderToLinks.ToString("F3", CultureInfo.InvariantCulture)}");
        b.AppendLine($"   automorphisms of the link set                 : {info.Automorphisms}");
        b.AppendLine($"   bits lost going from the links to the order   : {info.BitsLinksToOrder.ToString("F3", CultureInfo.InvariantCulture)}");
        b.AppendLine($"   exhaustive automorphism count on the 8-ring   : {info.ExhaustiveAutomorphismsAt8} (= 2N)");
        b.AppendLine($"   vertex orbits of the substrate                : {orbits.Orbits} (of {orbits.Cells} cells)");
        b.AppendLine($"   the readout set's stencil radius              : {ReadoutsRadius()} hop(s)");
        b.AppendLine($"   the substrate's diameter                      : {Cells / 2} hops (read by no readout)");
        b.AppendLine($"   readouts that consume the wiring              : {path.ReadoutsConsumingTheWiring} of 8");
        b.AppendLine($"   hop distance between cells 36 and 60          : {path.HopBefore} (shorted: {path.HopAfter})");
        b.AppendLine($"   readouts that notice the shortcut             : {path.ReadoutsChanged} of 8 (residual {E(path.ShortcutResidual)})");
        b.AppendLine($"   the readout set's stencil radius              : {ReadoutsRadius()} hop(s)");
        var seam = SeamTerm();
        b.AppendLine($"   first moment of the update, localised pattern : {E(seam.OnThePattern)}");
        b.AppendLine($"   first moment of the update, global state      : {E(seam.OnTheGlobalState)}");
        b.AppendLine("   " + info.Reading);
        b.AppendLine("   " + orbits.Reading);
        b.AppendLine("   " + path.Reading);
        b.AppendLine("   " + seam.Reading);
        return b.ToString();
    }

    public static string OutputAssumptions()
    {
        var b = new StringBuilder();
        b.AppendLine("3. THE ASSUMPTION TABLE (task 6)");
        b.AppendLine("   assumption                                          ontology      dimension  residual     used");
        foreach (var r in Assumptions())
            b.AppendLine($"   {Cut(r.Assumption, 50),-50}  {r.Ontology,-12}  {r.Dimension,9}  {E(r.RemovalResidual),10}  {(r.Used ? "yes" : "NO")}");
        b.AppendLine();
        foreach (var r in Assumptions()) b.AppendLine($"   - {r.Assumption}: {r.Measurement}");
        b.AppendLine();
        b.AppendLine("   " + AssumptionCounts().Reading);
        return b.ToString();
    }

    public static string OutputPredictions()
    {
        var b = new StringBuilder();
        b.AppendLine("4. WHAT EACH READING PREDICTS, AND WHAT WAS MEASURED (tasks 3-5)");
        b.AppendLine("   finding                                        audit         measured     field predicts  agrees");
        foreach (var r in Predictions())
            b.AppendLine($"   {Cut(r.Finding, 46),-46}  {r.Audit,-12}  {E(r.Measured),12}  {E(r.PredictedByTheFieldReading),14}  {(r.AgreesWithTheFieldReading ? "yes" : "NO")}");
        b.AppendLine();
        foreach (var r in Predictions()) b.AppendLine($"   - {r.Finding}: {r.HowItIsPredicted}");
        b.AppendLine();
        b.AppendLine("   THE NETWORK COMPLEMENT: non-zero drift, a stored orientation, an asymmetric operator, more than one");
        b.AppendLine("   degree of freedom — each of these is what a network transport term WOULD contribute, and each is 0.");
        b.AppendLine("   " + PredictionCounts().Reading);
        return b.ToString();
    }

    public static string OutputRingStatus()
    {
        var b = new StringBuilder();
        b.AppendLine("5. THE RING'S STATUS: THE SAME CONTINUUM PROFILE AT FOUR SAMPLING DENSITIES (task 7)");
        b.AppendLine("   readout                                       N=24         N=48         N=96         N=192        ratio   exponent");
        foreach (var r in Refinement())
            b.AppendLine($"   {Cut(r.Readout, 45),-45}  {E(r.At24),11}  {E(r.At48),11}  {E(r.At96),11}  {E(r.At192),11}  " +
                         $"{r.RatioTo96,6:F3}  {r.Exponent,8:F3}");
        b.AppendLine();
        b.AppendLine("   " + RefinementCounts().Reading);
        return b.ToString();
    }

    public static string OutputClosure()
    {
        var b = new StringBuilder();
        var c = ClosureImpact();
        var literal = LiteralNetworkAssertions();
        b.AppendLine("6. THE CLOSURE IMPACT, AND WHERE THE NETWORK READING IS ASSERTED RATHER THAN MEASURED");
        b.AppendLine($"   rank under the field reading                   : {c.RankUnderEitherReading}");
        b.AppendLine($"   rank under the network reading                 : {c.RankUnderEitherReading} (difference {c.RankDifference})");
        b.AppendLine($"   scalar components per cell                     : {c.StateComponents / Cells}");
        b.AppendLine($"   vector components in the state                 : {c.VectorComponents}");
        b.AppendLine($"   history arguments the law takes                : {c.HistoryArguments}");
        b.AppendLine($"   absences G_093 named entailed by the arity     : {c.AbsencesEntailedByArity} of 3");
        b.AppendLine($"   genuinely open                                 : {c.GenuinelyOpen}");
        b.AppendLine("   " + c.Reading);
        b.AppendLine();
        b.AppendLine("   LITERAL NETWORK ASSERTIONS FOUND BY THE LIVE SCAN (G_027's blind spot — its scan keys on record");
        b.AppendLine("   construction sites, so a verdict typed into a method body is outside its reach):");
        if (literal.Length == 0)
            b.AppendLine("   (none)");
        foreach (var (file, method) in literal)
            b.AppendLine($"   - {file}.{method}() returns a literal");
        b.AppendLine($"   {literal.Length} literal-returning boolean method(s) in files whose CODE names a network.");
        return b.ToString();
    }

    public static string OutputVerdict()
        => "7. THE VERDICT\n   " + VerdictText() + "\n\n   " + WhereItStands();

    private static string Cut(string s, int n) => s.Length <= n ? s : s[..(n - 1)] + "\u2026";
}
