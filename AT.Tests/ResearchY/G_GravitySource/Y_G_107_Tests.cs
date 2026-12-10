using System.Text;
using AT.Core.ResearchXH;

namespace AT.Tests.ResearchY.G_GravitySource;

/// <summary>
/// ResearchY-G_107 - STABILITY SOURCE AUDIT.
///
/// G_104 reconstructed the surviving sector as a scalar diffusion field, G_105 measured that nothing acts back on it
/// and G_106 measured that every non-constant mode decays. This audit asks whether any surviving OPEN structure
/// contains the first mathematically valid source of stability. The six candidates are the memory channel, mode
/// locking, the theta sector, the vector sector, the unified action and the empty-cell regime.
///
/// Each candidate is classified by the surviving documents, its surviving degrees of freedom are counted (0 for all
/// six), and its capacity is tested against the actual update: non-decaying modes, stationary non-constant states,
/// bounded attractors and retention gain. A detector control proves the instrument can see a persistent mode when one
/// exists, and a counterfactual shows that an independent conserved datum does not preserve the field's configuration.
///
/// No new primitive, field, source, memory channel, vector sector or dynamics is introduced; every count is on the
/// 96-cell ring and the cubic substrate is forbidden and not named. Prefer refutation.
/// </summary>
public sealed class Y_G_107_Tests : AT.Tests.Shared.ResearchTestBase
{
    public Y_G_107_Tests(ITestOutputHelper output) : base(output) { }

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
    public void Y_G_107_01_TheSixOpenStructures()
    {
        PrintHeader("G_107 - task 1: every open structure and its status in the surviving documents");
        var sb = Start(
            "the status is the surviving documents' classification, not this audit's preference;",
            "ABSENT: the memory channel, the vector sector and the unified action (G_093);",
            "CLOSED: mode locking, because a locked mode IS the occupancy (G_093);",
            "SEPARATE SECTOR: the theta chain, whose interference term is set by the phase difference (G_011/G_094);",
            "REGIME: the empty-cell regime, untested by any datum (G_078).");
        sb.Append(StabilitySourceAudit.OutputStructures());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = StabilitySourceAudit.Structures();
        Assert.Equal(6, rows.Length);
        Assert.Equal(3, rows.Count(r => r.Status == OpenStructureStatus.Absent));
        Assert.Equal(1, rows.Count(r => r.Status == OpenStructureStatus.Closed));
        Assert.Equal(1, rows.Count(r => r.Status == OpenStructureStatus.SeparateSector));
        Assert.Equal(1, rows.Count(r => r.Status == OpenStructureStatus.Regime));
        Assert.All(rows, r => Assert.Equal(0, r.SurvivingDof));            // THE HEADLINE
        Assert.All(rows, r => Assert.False(r.CouldPreserveTheField));      // none preserves the field
        Assert.Equal(3, rows.Count(r => r.CouldCarryAnIndependentDatum));   // memory, theta, vector
        Assert.Equal("CLOSED", rows.Single(r => r.Structure.Contains("locking", StringComparison.Ordinal)).Status.ToString().ToUpperInvariant());
    }

    [Fact]
    public void Y_G_107_02_TheDegreeOfFreedomCounts()
    {
        PrintHeader("G_107 - task 3: independent degrees of freedom");
        var d = StabilitySourceAudit.DofCounts();
        Output.WriteLine("   " + d.Reading);
        Output.WriteLine($"   structures {d.Structures}, surviving DOF {d.SurvivingDof}, " +
                         $"hypothetical arity {d.HypotheticalArity}, datum carriers {d.CouldCarryAnIndependentDatum}");

        Assert.Equal(6, d.Structures);
        Assert.Equal(0, d.SurvivingDof);          // no candidate is present
        Assert.Equal(480, d.HypotheticalArity);   // 96 + 96 + 288: a cost, not a resource
        Assert.Equal(3, d.CouldCarryAnIndependentDatum);
        Assert.False(StabilitySourceAudit.Structures().Any(s => s.SurvivingDof > 0));
    }

    [Fact]
    public void Y_G_107_03_TheStabilityCapacityTable()
    {
        PrintHeader("G_107 - tasks 3 and 4: non-decaying modes, stationary states and bounded attractors");
        var sb = Start(
            "the surviving spectrum is the measured one: the only non-decaying mode is the constant;",
            "a non-constant mode with rate 0 would be a stability source, and none exists;",
            "the detector control is a 2-mode system with eigenvalues -1 and 0: it must report one persistent mode;",
            "the counterfactual adds one conserved coordinate beside the diffusing field, not to it.");
        sb.Append(StabilitySourceAudit.OutputCapacity());
        Output.WriteLine(sb.ToString());
        sb.Clear();

        var rows = StabilitySourceAudit.Capacity();
        Assert.Equal(8, rows.Length);
        var qRows = rows.Take(6).ToArray();
        Assert.All(qRows, r => Assert.Equal(0, r.NonDecayingModes));
        Assert.All(qRows, r => Assert.Equal(0, r.StationaryNonConstant));
        Assert.All(qRows, r => Assert.Equal(0, r.BoundedAttractors));
        Assert.All(qRows, r => Assert.Equal(0.0, r.CapacityGain, 12));

        // the detector control proves the instrument can see persistence
        var control = rows.Single(r => r.Structure.StartsWith("DETECTOR CONTROL", StringComparison.Ordinal));
        Assert.Equal(1, control.NonDecayingModes);
        Assert.Equal(1, control.StationaryNonConstant);
        Assert.Equal(1, control.BoundedAttractors);
        Assert.Equal(1.0, control.CapacityGain, 12);

        // the counterfactual conserves a datum and still does not stabilise the field
        var counter = rows.Single(r => r.Structure.StartsWith("COUNTERFACTUAL", StringComparison.Ordinal));
        Assert.Equal(1, counter.NonDecayingModes);
        Assert.Equal(0.0, counter.CapacityGain, 12);
    }

    [Fact]
    public void Y_G_107_04_TheInformationRetentionTable()
    {
        PrintHeader("G_107 - task 2: can any candidate preserve information?");
        var rows = StabilitySourceAudit.Retention();
        foreach (var r in rows) Output.WriteLine($"   {r.Structure,-48} baseline {N(r.BaselineRetention)}  " +
                                                 $"with {N(r.WithStructureRetention)}  gain {N(r.FieldGain)}  " +
                                                 $"datum {r.IndependentDatumRetention:F1}");

        Assert.Equal(7, rows.Length);
        var qRows = rows.Take(6).ToArray();
        Assert.All(qRows, r => Assert.Equal(0.0, r.FieldGain, 12));         // no candidate changes retention
        Assert.All(qRows, r => Assert.Equal(r.BaselineRetention, r.WithStructureRetention, 12));
        Assert.True(qRows[0].BaselineRetention > 1e-5 && qRows[0].BaselineRetention < 1e-4);   // 4.54E-5
        Assert.Equal(1.0, qRows[0].IndependentDatumRetention, 12);          // the memory channel could carry one
        Assert.Equal(0.0, qRows[1].IndependentDatumRetention, 12);          // mode locking carries nothing
        Assert.Equal(1.0, rows[^1].IndependentDatumRetention, 12);          // the counterfactual datum survives
        Assert.Equal(0.0, rows[^1].FieldGain, 12);                          // the field does not
    }

    [Fact]
    public void Y_G_107_05_StationaryStatesAndTheEmptyCell()
    {
        PrintHeader("G_107 - task 5: stationary non-constant states and the empty-cell regime");
        var s = StabilitySourceAudit.StationaryStates();
        Output.WriteLine("   " + StabilitySourceAudit.OutputStationary());

        Assert.Equal(0, s.StationaryNonConstant);
        Assert.Equal(1, s.KernelDimension);
        Assert.InRange(s.SmallestNonZeroSymbol, 4.2e-3, 4.4e-3);
        Assert.True(s.PeakUpdate > 1e-6);
        Assert.Equal(1, s.EmptyCellFills);      // an empty cell fills in one step; it cannot pin a state
    }

    [Fact]
    public void Y_G_107_06_TheAttractorTable()
    {
        PrintHeader("G_107 - task 6: bounded attractors");
        var a = StabilitySourceAudit.Attractors();
        Output.WriteLine("   " + a.Reading);
        Assert.Equal(1, a.AttractorsPerConservedTotal);
        Assert.Equal(0, a.NonConstantBoundedAttractors);
    }

    [Fact]
    public void Y_G_107_07_TheReductionTest()
    {
        PrintHeader("G_107 - task 7: remove each structure and compare the stability capacity");
        var rows = StabilitySourceAudit.ReductionTest();
        foreach (var r in rows) Output.WriteLine($"   {r.Removed,-48} capacity {N(r.CapacityChange)}  " +
                                                 $"evolution {N(r.EvolutionChange)}");

        Assert.Equal(8, rows.Length);
        Assert.All(rows.Take(6), r => Assert.Equal(0.0, r.CapacityChange, 12));
        Assert.All(rows.Take(6), r => Assert.Equal(0.0, r.EvolutionChange, 12));
        Assert.All(rows.Skip(6), r => Assert.True(r.EvolutionChange > 1e-6));   // the controls move
        Assert.All(rows.Skip(6), r => Assert.Equal(0.0, r.CapacityChange, 12)); // ...but stopping is not a source
    }

    [Fact]
    public void Y_G_107_08_TheEarliestSource()
    {
        PrintHeader("G_107 - the earliest stability source");
        var e = StabilitySourceAudit.EarliestSource();
        Output.WriteLine("   " + e.Reading);
        Assert.Equal(0, e.SurvivingSources);
        Assert.Equal("the memory channel", e.EarliestOpenCandidate);
        Assert.False(e.CandidateIsSurviving);      // the earliest candidate is absent, not a source
    }

    [Fact]
    public void Y_G_107_09_TheVerdictIsNoStabilitySource()
    {
        PrintHeader("G_107 - the verdict");
        var sb = new StringBuilder();
        sb.AppendLine("   " + StabilitySourceAudit.VerdictText());
        sb.AppendLine();
        sb.AppendLine("   " + StabilitySourceAudit.WhereItStands());
        Output.WriteLine(sb.ToString());

        Assert.Equal("NO STABILITY SOURCE FOUND", StabilitySourceAudit.VerdictName());
        Assert.Contains("NO STABILITY SOURCE FOUND", StabilitySourceAudit.VerdictText());
        Assert.Contains("NONE PREVENTS ASYMPTOTIC DIFFUSION", StabilitySourceAudit.VerdictText());
        Assert.Contains("eps = 0.25", StabilitySourceAudit.WhereItStands());

        // the three independent zero counts behind the verdict
        Assert.Equal(0, StabilitySourceAudit.DofCounts().SurvivingDof);
        Assert.Equal(0, StabilitySourceAudit.Capacity()[0].NonDecayingModes);
        Assert.Equal(0, StabilitySourceAudit.StationaryStates().StationaryNonConstant);
        Assert.Equal(0, StabilitySourceAudit.Attractors().NonConstantBoundedAttractors);
    }
}
