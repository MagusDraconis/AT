using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_111 - INFORMATION INVENTORY AUDIT.
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field; G_105 measured no backreaction; G_106 measured
/// that every non-constant mode decays; G_107 found no stability source; G_108 found the observer impossible; G_109
/// found the primitive set consistent; G_110 found the departure to be an initial condition. This audit asks whether
/// any surviving structure RETAINS, SELECTS, COMPRESSES or PRESERVES information independently of the field amplitude.
///
/// The audit inventories rho, A, K, g00, the operator spectrum, the mode occupancy, the orientation field and the
/// observables; measures each one's rank, kernel, content and retention; tests selection, compression, filtering,
/// error correction and memory; computes the information rank against the state-space dimension; and removes each
/// quantity to measure the information lost.
///
/// No new field, primitive, observer, memory channel, source term or external forcing is introduced; every count is
/// on the 96-cell ring; the cubic substrate is forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_111_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_111_Tests(ITestOutputHelper output) : base(output) { }

    private static string N(double v) => v.ToString("E3", System.Globalization.CultureInfo.InvariantCulture);

    private static StringBuilder Start(params string[] assumptions)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ASSUMPTIONS");
        foreach (var a in assumptions) sb.AppendLine("  - " + a);
        sb.AppendLine();
        return sb;
    }

    [Fact]
    public void Y_G_111_01_TheInformationInventory()
    {
        PrintHeader("G_111 - tasks 1 and 2: every surviving quantity and its information content");
        var sb = Start(
            "a quantity depends on state structure if it changes when the state's configuration changes;",
            "the content is the L2 norm of the centred quantity at the initial state and after 30 000 ticks;",
            "the rank and kernel are the Jacobian measurements at G_101's rule 1e-8;",
            "the operator spectrum is a property of the ring, not a function of the state.");
        sb.Append(InformationInventoryAudit.OutputInventory());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = InformationInventoryAudit.Inventory();
        Assert.Equal(8, rows.Length);

        var rho = rows.Single(r => r.Quantity.StartsWith("rho", StringComparison.Ordinal));
        Assert.Equal(96, rho.Rank);
        Assert.Equal(0, rho.Kernel);
        Assert.Equal("STATE", rho.Status);
        Assert.True(rho.Retained < 1e-9);

        foreach (var name in new[] { "A =", "K =", "g00 =" })
        {
            var row = rows.Single(r => r.Quantity.StartsWith(name, StringComparison.Ordinal));
            Assert.Equal(96, row.Rank);
            Assert.Equal(0, row.Kernel);            // invertible: no compression
            Assert.True(row.Retained < 1e-9);       // and it decays with rho
        }

        var orientation = rows.Single(r => r.Quantity.StartsWith("the orientation", StringComparison.Ordinal));
        Assert.Equal(95, orientation.Rank);
        Assert.Equal(1, orientation.Kernel);

        var readouts = rows.Single(r => r.Quantity.StartsWith("the readouts", StringComparison.Ordinal));
        Assert.Equal(4, readouts.Rank);
        Assert.Equal(92, readouts.Kernel);

        var spectrum = rows.Single(r => r.Status == "OPERATOR");
        Assert.Equal(0.0, spectrum.InitialContent, 12);   // no state information
        Assert.Equal(0.0, spectrum.Retained, 12);

        var occupancy = rows.Single(r => r.Quantity.Contains("occupancy", StringComparison.Ordinal));
        Assert.Equal(96, occupancy.Rank);
        Assert.Equal(0, occupancy.Kernel);
    }

    [Fact]
    public void Y_G_111_02_TheRetentionTable()
    {
        PrintHeader("G_111 - tasks 3 and 6: retention and the surviving information");
        var surviving = InformationInventoryAudit.SurvivingInformation();
        Output.WriteLine("   " + surviving.Reading);

        Assert.Equal(1.0, surviving.Mean, 12);       // the conserved mean survives
        Assert.Equal(0, surviving.NonConstantSurvivors);
        Assert.Equal(1, surviving.StaticStructures);
        Assert.All(InformationInventoryAudit.Retention()
                .Where(r => r.Status is "STATE" or "DERIVED" or "READOUT"),
            r => Assert.True(r.Retained < 1e-9));
    }

    [Fact]
    public void Y_G_111_03_TheOperations()
    {
        PrintHeader("G_111 - task 4: selection, compression, filtering, error correction, memory");
        var rows = InformationInventoryAudit.Operations();
        foreach (var r in rows) Output.WriteLine($"   {r.Operation,-18} {r.Status,-22} {r.Reading}");

        Assert.Equal(5, rows.Length);
        Assert.Equal("PRESENT BUT LOSSY", rows.Single(r => r.Operation == "selection").Status);
        Assert.Equal("BOUNDED BY THE RANK", rows.Single(r => r.Operation == "compression").Status);
        Assert.Equal("THE EVOLUTION ITSELF", rows.Single(r => r.Operation == "filtering").Status);
        Assert.Equal("ABSENT", rows.Single(r => r.Operation == "error correction").Status);
        Assert.Equal("ABSENT", rows.Single(r => r.Operation == "memory").Status);
        // no operation preserves information beyond the field
        Assert.DoesNotContain(rows, r => r.Status == "PRESENT");
    }

    [Fact]
    public void Y_G_111_04_TheCompressionTable()
    {
        PrintHeader("G_111 - task 5: compression");
        var rows = InformationInventoryAudit.Compression();
        foreach (var r in rows) Output.WriteLine($"   {r.Quantity,-34} rank {r.Rank,3} lost {r.LostDirections,3} {r.Operation}");

        Assert.Equal(8, rows.Length);
        Assert.All(rows.Where(r => r.Quantity.StartsWith("A =", StringComparison.Ordinal) ||
                                   r.Quantity.StartsWith("K =", StringComparison.Ordinal) ||
                                   r.Quantity.StartsWith("g00", StringComparison.Ordinal)),
            r => Assert.Equal(0, r.LostDirections));
        Assert.Equal(1, rows.Single(r => r.Quantity.StartsWith("the orientation", StringComparison.Ordinal)).LostDirections);
        Assert.Equal(92, rows.Single(r => r.Quantity.StartsWith("the readouts", StringComparison.Ordinal)).LostDirections);
        Assert.Equal(0, rows.Single(r => r.Quantity == "the operator spectrum").LostDirections);
    }

    [Fact]
    public void Y_G_111_05_TheInformationRank()
    {
        PrintHeader("G_111 - task 5: the information rank against the state space");
        var rows = InformationInventoryAudit.Ranks();
        foreach (var r in rows) Output.WriteLine($"   {r.Quantity,-34} {r.Rank,3} of {r.StateDirections}");

        Assert.Equal(8, rows.Length);
        Assert.All(rows, r => Assert.InRange(r.Rank, 0, 96));
        Assert.Equal(96, rows.Max(r => r.Rank));       // the maximum is the state's own
        Assert.Equal(4, rows.Single(r => r.Quantity.StartsWith("the readouts", StringComparison.Ordinal)).Rank);
        // no quantity exceeds the state-space dimension
        Assert.DoesNotContain(rows, r => r.Rank > r.StateDirections);
    }

    [Fact]
    public void Y_G_111_06_TheReductionTest()
    {
        PrintHeader("G_111 - task 7: remove each quantity and measure the information lost");
        var rows = InformationInventoryAudit.Reduction();
        foreach (var r in rows)
            Output.WriteLine($"   {r.Removed,-34} state info change {N(r.StateInformationChange)}  " +
                             $"readout directions lost {r.ReadoutDirectionsLost}");

        Assert.Equal(9, rows.Length);
        Assert.All(rows, r => Assert.Equal(0.0, r.StateInformationChange, 12));
        Assert.Equal(4, rows.Single(r => r.Removed.StartsWith("the readouts", StringComparison.Ordinal)).ReadoutDirectionsLost);
        Assert.Equal(1, rows.Single(r => r.Removed.StartsWith("the orientation", StringComparison.Ordinal)).ReadoutDirectionsLost);
        Assert.Equal(0, rows.Single(r => r.Removed.StartsWith("the operator spectrum", StringComparison.Ordinal)).ReadoutDirectionsLost);
    }

    [Fact]
    public void Y_G_111_07_NoQuantityPreservesLongerThanRho()
    {
        PrintHeader("G_111 - task 3: does any quantity retain information longer than rho?");
        var rows = InformationInventoryAudit.Inventory();
        double rate = InformationRetentionAudit.SpectralDecay().Where(m => m.NonConstant).Min(m => m.Rate);
        var derived = rows.Where(r => r.Status is "STATE" or "DERIVED" or "READOUT").ToArray();

        // every state-derived quantity decays at the same slowest rate or faster
        Assert.All(derived, r => Assert.True(r.SlowestRate >= rate - 1e-15));
        // and every one is at the floor after the horizon
        Assert.All(derived, r => Assert.True(r.Retained < 1e-9));
        // the spectrum is static but carries no state information
        var spectrum = rows.Single(r => r.Status == "OPERATOR");
        Assert.Equal(0.0, spectrum.InitialContent, 12);
        Assert.Equal(0.0, spectrum.Retained, 12);
    }

    [Fact]
    public void Y_G_111_08_TheCountsAreZero()
    {
        PrintHeader("G_111 - the independent information count");
        var counts = InformationInventoryAudit.InformationCounts();
        Output.WriteLine("   " + counts.Reading);

        Assert.Equal(8, counts.Quantities);
        Assert.Equal(0, counts.IndependentSources);
        Assert.Equal(0, counts.NonConstantSurvivors);
        Assert.Contains("Every information measure is a function of rho", counts.Reading);
    }

    [Fact]
    public void Y_G_111_09_TheVerdictIsInformationAbsent()
    {
        PrintHeader("G_111 - the verdict");
        var sb = new StringBuilder();
        sb.AppendLine("   " + InformationInventoryAudit.VerdictText());
        sb.AppendLine();
        sb.AppendLine("   " + InformationInventoryAudit.WhereItStands());
        Output.WriteLine(sb.ToString());

        Assert.Equal("INFORMATION ABSENT", InformationInventoryAudit.VerdictName());
        Assert.Contains("INFORMATION ABSENT", InformationInventoryAudit.VerdictText());
        Assert.Contains("NO SURVIVING STRUCTURE RETAINS", InformationInventoryAudit.VerdictText());
        Assert.Contains("eps = 0.25", InformationInventoryAudit.WhereItStands());
        // the three zeros behind the verdict
        Assert.Equal(0, InformationInventoryAudit.InformationCounts().IndependentSources);
        Assert.Equal(0, InformationInventoryAudit.SurvivingInformation().NonConstantSurvivors);
        Assert.All(InformationInventoryAudit.Inventory()
                .Where(r => r.Status is "STATE" or "DERIVED" or "READOUT"),
            r => Assert.True(r.Retained < 1e-9));
    }
}
