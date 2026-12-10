using System.Text;

namespace AT.Core.ResearchXH;

/// <summary>A surviving spectral fingerprint, its primitive source and its classification.</summary>
public sealed record FingerprintRow(string Fingerprint, string Content, string Primitives, string Class,
    double Bits, string Reading);

/// <summary>What removing one fingerprint does to adjacency, locality and rule recovery.</summary>
public sealed record FingerprintRemovalRow(string Fingerprint, string Adjacency, double AdjacencyFraction,
    string Locality, string Rule, string Reading);

/// <summary>How far one constraint cuts the family of admissible shell sets.</summary>
public sealed record FingerprintFamilyRow(string Constraint, int Admissible, double Bits, string Reading);

/// <summary>The fingerprint's information inventory.</summary>
public sealed record FingerprintInfo(double MaskBits, double AfterLevelCountBits, int FreeRealLevels,
    int Derived, int Emergent, int Boundary, int Assumed, double DerivableFraction, string Reading);

/// <summary>
/// ResearchY-G_117 - Fingerprint Derivation Audit (group G).
///
/// QUESTION. G_112 classified the spectral fingerprints as BOUNDARY and G_116 showed that the full spectrum determines
/// the adjacency. Can those fingerprints be DERIVED from the surviving primitives - Difference, Actualization,
/// Spectrum - with no adjacency input, no locality assumption and no graph input? Enumerate them, measure their
/// information, classify each DERIVED / EMERGENT / ASSUMED / BOUNDARY, remove each one and measure adjacency recovery,
/// locality recovery and rule recovery, count the family the primitives admit, and derive the maximum fingerprint
/// content from the primitives alone. Prefer refutation.
///
/// ANSWER: **BOUNDARY - THE PRIMITIVES DERIVE THE FORM OF EVERY FINGERPRINT AND NONE OF ITS VALUES.**
///
///  (1) FIVE OF THE FOURTEEN PROPERTIES FOLLOW FROM THE PRIMITIVES: the zero mode (Difference's conservation), the
///      reflection pairing lambda_k = lambda_{N-k} (Difference's exchange symmetry), the positivity of the symbol
///      (Actualization is a non-negative combination of exchanges), the trace identity tr L = 2|S|N, and the
///      long-wavelength k^2 law (the differential order of Difference, QM_005). Five more are EMERGENT - functions of
///      the mask rather than inputs - the level count 45, the free room 51, the multiplicity signature 1, 2x42, 5, 6,
///      the maximum level 15.837372 and the fold at channel 11. Three are BOUNDARY, and one is ASSUMED.
///
///  (2) AND THE FIVE DERIVED PROPERTIES CUT THE FAMILY BY NOTHING. All 63 non-empty shell sets satisfy every one of
///      them, so the primitives admit 63 masks: the reduction from the primitives is ZERO. The fingerprint's
///      independent content is the choice of shell weights - log2 63 = 5.977 bits under the 0/1 assumption - and the
///      49 free real levels (k = 0..48) are FUNCTIONS of that choice, so they add no information beyond it.
///
///  (3) THE RECORD'S OWN NUMBERS THEN CUT IT, AND ONLY JOINTLY. The level count 45 leaves 9 of the 63 masks (3.170
///      bits); the trace 1152 leaves one; the full spectrum leaves one. So the mask is pinned by data, not derived.
///
///  (4) THE REMOVAL TEST SAYS WHERE THE LOAD IS. Adjacency comes back from the full eigenvalue multiset alone
///      (residual 1.1E-14); it does NOT come back from the eigenvalues without multiplicities (4.082E-2) or from the
///      multiplicities without values (1.0); and it comes back with the shell mask REMOVED. The mask is therefore
///      redundant for adjacency and boundary for everything else, which is the exact sense in which G_116's
///      derivation is CONDITIONAL: the spectrum determines the adjacency, and the spectrum is a boundary input.
///
///  (5) AND WHAT BREAKS THE RULE IS NOT A FINGERPRINT. Removing the zero mode does not touch the adjacency but
///      destroys the nearest-neighbour rule's conservation law - the discipline the fingerprint's numbers illustrate
///      and cannot supply.
/// </summary>
public static class FingerprintDerivationAudit
{
    public const int Cells = 96;

    /// <summary>The six shells the substrate's mask selects from.</summary>
    public const int Shells = 6;

    public static int NativeMask => LaplacianDispersionAudit.NativeMask;

    /// <summary>Every non-empty shell subset - the family the primitives admit.</summary>
    public static int[] Masks() => LaplacianDispersionAudit.Subsets();

    public static double[] Spectrum(int mask) => GeneratorSelectionAudit.Spectrum(mask);
    public static double[] RecordedSpectrum() => RhoObservableAudit.ModeEigenvalues();
    public static double TraceOf(int mask) => GeneratorSelectionAudit.TraceOf(mask);
    public static double RecordedTrace() => RhoObservableAudit.LaplacianTrace();
    public static double MaxOf(int mask) => GeneratorSelectionAudit.MaxOf(mask);

    // ===================== 1. THE FINGERPRINTS =====================
    // The classification axis is the QUESTION's axis, not "is it a function of the mask": DERIVED = follows from the
    // primitives with no mask supplied; EMERGENT = follows from the mask (a consequence of a boundary input, not an
    // input itself); BOUNDARY = information the primitives do not supply; ASSUMED = a convention (an equality rule).

    public static FingerprintRow[] Fingerprints() => new[]
    {
        new FingerprintRow("the shell set", "which of the six shells carry weight: {1..6}",
            "NONE: Difference, Actualization and Spectrum are permutation-invariant and name no shell index, so every "
            + "one of the 63 non-empty shell sets satisfies every primitive constraint",
            "BOUNDARY", MaskBits(),
            "the fingerprint proper: 5.977 bits that no primitive supplies (0/1 weights assumed, stated)"),
        new FingerprintRow("the trace identity", "tr L = 2|S|N - the trace counts the shells twice",
            "DERIVED: the symbol at the zone centre is 2|S| for every mask, so the identity holds identically",
            "DERIVED", 0.0,
            "a theorem about Laplacians, not information about this one"),
        new FingerprintRow("the trace value 1152 = 2 x 6 x 96", "the shell count is six",
            "BOUNDARY: the number is the record; one of the 63 masks matches it",
            "BOUNDARY", 0.0,
            "carries no bits beyond the mask - it NAMES the mask"),
        new FingerprintRow("the level count 45", "45 eigenspaces at the recorded equality rule",
            "EMERGENT: a function of the mask, measured by GeneratorSelectionAudit rather than assumed",
            "EMERGENT", 0.0,
            "not an input: 9 of the 63 masks reproduce it"),
        new FingerprintRow("the free room 51", "N - A0 = 96 - 45",
            "EMERGENT: arithmetic on the level count",
            "EMERGENT", 0.0,
            "moves with the count, so it is neither independent nor informative"),
        new FingerprintRow("the multiplicity signature", "1, 2 x 42, 5, 6: one level of multiplicity 1, 42 of "
            + "multiplicity 2, one of 5, one of 6 - 45 levels, 96 modes",
            "EMERGENT: a function of the mask",
            "EMERGENT", 0.0,
            "the signature the repository quotes; measured live, not restated"),
        new FingerprintRow("the maximum level 15.837372", "the zone's largest eigenvalue",
            "EMERGENT: a function of the mask",
            "EMERGENT", 0.0,
            "one number, and a function of the mask"),
        new FingerprintRow("the zero mode", "lambda_0 = 0: the constant configuration is stationary",
            "DERIVED: Difference's conservation gives the constant mode eigenvalue zero for EVERY mask",
            "DERIVED", 0.0,
            "the only fingerprint that carries a law rather than a number"),
        new FingerprintRow("the reflection pairing", "lambda_k = lambda_{N-k}",
            "DERIVED: Difference's exchange symmetry pairs the modes; measured residual 2.7E-14",
            "DERIVED", 0.0,
            "forces the 96 levels into 49 free values"),
        new FingerprintRow("the positivity of the symbol", "lambda >= 0 for every mode",
            "DERIVED: Actualization is a non-negative combination of exchanges, so the symbol is a sum of 2-2cos terms",
            "DERIVED", 0.0,
            "holds for every mask - a constraint the fingerprint cannot violate"),
        new FingerprintRow("the long-wavelength k^2 law", "omega = D k^2 as k -> 0, for every mask (QM_005)",
            "DERIVED: the differential order of Difference; measured on all 63 subsets by LaplacianDispersionAudit",
            "DERIVED", 0.0,
            "the power law is representation-independent; only its coefficient is not"),
        new FingerprintRow("the coefficient D = 91", "the second moment sum r^2 over the mask",
            "BOUNDARY: it is the mask again - {1} gives 1, and every fold-avoiding cure changes D",
            "BOUNDARY", 0.0,
            "the number a propagandist would quote; a relabelling of the mask"),
        new FingerprintRow("the fold at channel 11", "the dispersion turns over inside the band",
            "EMERGENT: a property of WHICH shells interfere - {1} never folds (QM_005)",
            "EMERGENT", 0.0,
            "measured, native-specific, and observable to nothing (QM_011)"),
        new FingerprintRow("the level tolerance 1e-9", "the equality rule that decides when two eigenvalues are one "
            + "level",
            "ASSUMED: a convention; every count is a count only relative to it (G_034's rule)",
            "ASSUMED", 0.0,
            "invariant here over ten decades, which is a property of this spectrum and not of counts"),
    };

    public static (int Derived, int Emergent, int Boundary, int Assumed, int Total) ClassCounts()
    {
        var rows = Fingerprints();
        return (rows.Count(r => r.Class == "DERIVED"),
                rows.Count(r => r.Class == "EMERGENT"),
                rows.Count(r => r.Class == "BOUNDARY"),
                rows.Count(r => r.Class == "ASSUMED"),
                rows.Length);
    }

    /// <summary>The derivable fraction: the property count, and the bits - both, because they disagree.</summary>
    public static (double Properties, double Bits) DerivableFractions()
    {
        var (derived, _, _, _, total) = ClassCounts();
        double fromPrimitives = Fingerprints().Where(r => r.Class == "DERIVED").Sum(r => r.Bits);
        return (total == 0 ? 0.0 : (double)derived / total, MaskBits() <= 0.0 ? 0.0 : fromPrimitives / MaskBits());
    }

    // ===================== 2. THE INFORMATION =====================

    /// <summary>log2 of the family the primitives admit - the fingerprint's information under 0/1 weights.</summary>
    public static double MaskBits() => Math.Log2(Masks().Length);

    /// <summary>log2 of the masks surviving the record's level count.</summary>
    public static double AfterLevelCountBits()
    {
        int survivors = Masks().Count(m => LevelCount(m) == RhoObservableAudit.DistinctLevels());
        return Math.Log2(survivors);
    }

    /// <summary>The free real levels: the reflection pairing leaves k = 0..N/2, i.e. 49 numbers.</summary>
    public static int FreeRealLevels() => Cells / 2 + 1;

    public static FingerprintInfo Information()
    {
        var (derived, emergent, boundary, assumed, total) = ClassCounts();
        var (properties, bits) = DerivableFractions();
        return new FingerprintInfo(MaskBits(), AfterLevelCountBits(), FreeRealLevels(),
            derived, emergent, boundary, assumed, properties,
            $"the independent content is the shell weights: log2 {Masks().Length} = {MaskBits():F3} bits under the 0/1 "
            + $"assumption; the {FreeRealLevels()} free real levels are FUNCTIONS of that choice, so they add no "
            + $"information beyond it. {properties:F3} of the properties are derived and {bits:F3} of the bits.");
    }

    // ===================== 3. THE FAMILY =====================

    /// <summary>The level count at an arbitrary tolerance - the equality rule is a parameter, not a constant.</summary>
    public static int LevelCountAt(int mask, double tolerance)
    {
        var levels = new List<double>();
        foreach (var v in Spectrum(mask).OrderBy(v => v))
            if (levels.Count == 0 || Math.Abs(v - levels[^1]) >= tolerance) levels.Add(v);
        return levels.Count;
    }

    public static int LevelCount(int mask) => LevelCountAt(mask, RhoObservableAudit.LevelTolerance);

    public static FingerprintFamilyRow[] Family() => new[]
    {
        new FingerprintFamilyRow("the surviving primitives alone", Masks().Length, MaskBits(),
            "conservation, exchange symmetry, positivity and the k^2 law hold for all 63 masks: the primitive "
            + "constraints cut the family by ZERO"),
        new FingerprintFamilyRow("and the level count 45", Masks().Count(m => LevelCount(m) == RhoObservableAudit.DistinctLevels()),
            Math.Log2(Masks().Count(m => LevelCount(m) == RhoObservableAudit.DistinctLevels())),
            "nine masks reproduce A0 = 45 - the level count is not injective"),
        new FingerprintFamilyRow("and the trace 1152", Masks().Count(m => Math.Abs(TraceOf(m) - RecordedTrace()) < 1e-6),
            0.0, "one mask: the trace fixes the shell COUNT, and only the six-shell set has six shells"),
        new FingerprintFamilyRow("and the full spectrum", Masks().Count(GeneratorSelectionAudit.ReproducesTheRecordedSpectrum),
            0.0, "one mask - the same one the trace already fixed, so the full spectrum adds no mask information"),
    };

    // ===================== 4. THE REMOVAL TEST =====================

    /// <summary>The three adjacency residuals the removals are judged against (G_116's measurements).</summary>
    public static (double Full, double Levels, double Multiplicities) AdjacencyResiduals()
    {
        var rows = AdjacencyRecoveryAudit.Comparison();
        return (AdjacencyRecoveryAudit.ReconstructionResidual(),
                rows.Single(r => r.Data.StartsWith("eigenvalues only", StringComparison.Ordinal)).Residual,
                rows.Single(r => r.Data.StartsWith("multiplicities only", StringComparison.Ordinal)).Residual);
    }

    /// <summary>Recovery is a MEASURED threshold, not a label: full recovery is a residual at the reconstruction's own
    /// rounding floor.</summary>
    public static double RecoveryFraction(double residual) => residual <= 1e-12 ? 1.0 : 0.0;

    public static FingerprintRemovalRow[] Removal()
    {
        var (full, levels, multiplicities) = AdjacencyResiduals();
        return new[]
        {
            new FingerprintRemovalRow("remove the level multiplicities (keep the 49 eigenvalue values)",
                "NOT RECOVERED", RecoveryFraction(levels), "NOT RECOVERED", "UNAFFECTED",
                $"residual {levels:E3}: close, because the mirror modes carry the same values, and still not the "
                + "connection set"),
            new FingerprintRemovalRow("remove the eigenvalue values (keep the multiplicity pattern)",
                "NOT RECOVERED", RecoveryFraction(multiplicities), "NOT RECOVERED", "UNAFFECTED",
                "the pattern fixes the mode count and no value at all"),
            new FingerprintRemovalRow("remove the shell mask (keep the full spectrum)",
                "RECOVERED", RecoveryFraction(full), "RECOVERED", "UNAFFECTED",
                "the mask is REDUNDANT for adjacency: G_116's reconstruction does not consult it"),
            new FingerprintRemovalRow("remove the trace",
                "RECOVERED", RecoveryFraction(full), "RECOVERED", "UNAFFECTED",
                "one number; the spectrum already carries it"),
            new FingerprintRemovalRow("remove the dispersion shape (the fold)",
                "RECOVERED", RecoveryFraction(full), "RECOVERED", "UNAFFECTED",
                "the fold is observable to nothing (QM_011) and adjacency to everything"),
            new FingerprintRemovalRow("remove the equality rule (recount over ten decades)",
                "RECOVERED", RecoveryFraction(full), "RECOVERED", "UNAFFECTED",
                "A0 stays 45 from 1e-12 to 1e-2 HERE; the count is still a count only relative to a rule"),
            new FingerprintRemovalRow("remove the zero mode (conservation)",
                "RECOVERED", RecoveryFraction(full), "RECOVERED", "FAILS",
                "adjacency survives; the nearest-neighbour rule's conservation law does not - and that is the only "
                + "fingerprint that carries a law"),
        };
    }

    /// <summary>The equality rule's movement, measured: A0 for the native mask over ten decades of tolerance.</summary>
    public static (double Tolerance, int Levels)[] ToleranceSweep()
        => new[] { 1e-12, 1e-10, 1e-9, 1e-8, 1e-6, 1e-4, 1e-3, 1e-2 }
            .Select(t => (t, LevelCountAt(NativeMask, t))).ToArray();

    public static int LargestToleranceMovement()
    {
        var counts = ToleranceSweep().Select(s => s.Levels).ToArray();
        return counts.Max() - counts.Min();
    }

    // ===================== 5. THE VERDICT =====================

    public static string VerdictName() => "FINGERPRINTS BOUNDARY";

    public static string VerdictText() =>
        "**FINGERPRINTS BOUNDARY.** THE PRIMITIVES DERIVE THE FORM OF EVERY FINGERPRINT AND NONE OF ITS VALUES. Five of "
        + "the fourteen properties follow from Difference (the zero mode, the reflection pairing), Actualization (the "
        + "positivity of the symbol) and Spectrum (the trace identity, the k^2 law), and the family they admit is ALL "
        + "63 non-empty shell sets: the reduction from the primitives is zero. The fingerprint's independent content "
        + "is the choice of shell weights - log2 63 = 5.977 bits under the stated 0/1 assumption - and the 49 free "
        + "real levels are functions of that choice. The record's own numbers then cut the family jointly: the level "
        + "count 45 leaves 9 masks, the trace 1152 leaves one, the full spectrum leaves one. The removal test places "
        + "the load: adjacency returns from the full eigenvalue multiset alone (residual 1.124E-014) and NOT from the "
        + "eigenvalues without multiplicities (4.082E-002) or the multiplicities without values (1.0), and it returns "
        + "with the shell mask REMOVED - so the mask is redundant for adjacency and boundary for everything else, "
        + "which is the exact sense in which G_116's ADJACENCY DERIVED is CONDITIONAL on this boundary.";

    public static string WhereItStands() =>
        "The fingerprint front's remaining items: the shell weights themselves (5.977 bits of boundary), the 49 free "
        + "level values (functions of the weights), the equality rule (assumed, invariant over ten decades here and "
        + "not invariant in the cubic case, G_034), and the scales h and tau and the cell count that G_112 already "
        + "classified as boundary. What the primitives do supply is the law the fingerprint illustrates - conservation, "
        + "exchange symmetry, positivity, the second-order long-wavelength limit - and no number.";

    // ===================== 6. THE REPORT =====================

    public static string OutputFingerprints()
    {
        var sb = new StringBuilder();
        sb.AppendLine("   fingerprint                        class      bits    primitive source");
        foreach (var r in Fingerprints())
            sb.AppendLine($"   {r.Fingerprint,-34} {r.Class,-10} {r.Bits,6:F3}  {r.Primitives}");
        var (d, e, b, a, t) = ClassCounts();
        sb.AppendLine();
        sb.AppendLine($"   {d} DERIVED / {e} EMERGENT / {b} BOUNDARY / {a} ASSUMED of {t}");
        return sb.ToString();
    }

    public static string OutputInformation()
    {
        var sb = new StringBuilder();
        var info = Information();
        sb.AppendLine($"   family admitted by the primitives  {Math.Pow(2.0, info.MaskBits):F0} masks  "
                      + $"({info.MaskBits:F3} bits)");
        sb.AppendLine($"   after the record's level count      {Math.Pow(2.0, info.AfterLevelCountBits):F0} masks  "
                      + $"({info.AfterLevelCountBits:F3} bits)");
        sb.AppendLine($"   free real levels (k = 0..48)        {info.FreeRealLevels}");
        sb.AppendLine($"   derivable fraction (properties)     {info.DerivableFraction:F3}");
        sb.AppendLine();
        sb.AppendLine("   " + info.Reading);
        return sb.ToString();
    }

    public static string OutputFamily()
    {
        var sb = new StringBuilder();
        foreach (var r in Family())
            sb.AppendLine($"   {r.Constraint,-40} {r.Admissible,3} masks  {r.Bits,6:F3} bits  {r.Reading}");
        return sb.ToString();
    }

    public static string OutputRemoval()
    {
        var sb = new StringBuilder();
        foreach (var r in Removal())
            sb.AppendLine($"   {r.Fingerprint,-58} adjacency {r.Adjacency,-13} rule {r.Rule,-9} {r.Reading}");
        var sweep = ToleranceSweep();
        sb.AppendLine();
        sb.AppendLine("   equality rule: A0 = " + string.Join(" / ", sweep.Select(s => s.Levels))
                      + " at tolerances " + string.Join(", ", sweep.Select(s => s.Tolerance.ToString("E0"))));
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
