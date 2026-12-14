using DiscDriveSimulator.Models;
using DiscDriveSimulator.Services;

namespace DiscDriveSimulator.Tests;

public class BardicFilterTests
{
    private const int Count = 200;

    private static SimulationService NewSim(int seed = 11) => new(new DiscGenerator(seed));

    // The same seed rolls the same discs, so this is what a tune is expected to filter.
    private static List<Disc> Rolls(int? partition, int count = Count)
    {
        var sim = NewSim();
        sim.State.HiFiMasterCopies = count * SimulationConfig.CraftCost(partition);
        sim.CraftMultiple(partition, count);
        return sim.State.Inventory;
    }

    private static (int, StatType, string) Shape(Disc d) =>
        (d.Partition, d.MainStat, string.Join(",", d.Substats.Select(s => s.Stat)));

    [Fact]
    public void AutoDismantleOnCraft_DefaultsOnAndResetsOn()
    {
        var sim = NewSim();
        Assert.True(sim.State.AutoDismantleOnCraft);

        sim.State.AutoDismantleOnCraft = false;
        sim.Reset();

        Assert.True(sim.State.AutoDismantleOnCraft);
    }

    [Fact]
    public void AutoDismantleOnCraft_SurvivesSerializationAndIsOnForOlderSaves()
    {
        var json = System.Text.Json.JsonSerializer.Serialize(new SimulationState { AutoDismantleOnCraft = false });

        Assert.False(System.Text.Json.JsonSerializer.Deserialize<SimulationState>(json)!.AutoDismantleOnCraft);
        Assert.True(System.Text.Json.JsonSerializer.Deserialize<SimulationState>("{}")!.AutoDismantleOnCraft);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(1)]
    [InlineData(4)]
    public void Tune_KeepsDiscsAtOrAboveMinRvAndRefundsOneCopyForEachOther(int? partition)
    {
        var sim = NewSim();
        int cost = SimulationConfig.CraftCost(partition);
        sim.State.HiFiMasterCopies = Count * cost;
        var priorities = sim.State.GetPrioritizedSubstatsForPartition(partition);
        var expected = Rolls(partition).Where(d => d.GetRollValue(priorities) >= sim.State.MinCleanupRv).ToList();

        var result = sim.Tune(partition, Count);

        int dismantled = Count - expected.Count;
        Assert.InRange(dismantled, 1, Count - 1);
        Assert.Equal(expected.Select(Shape), sim.State.Inventory.Select(Shape));
        Assert.Equal(sim.State.Inventory, result.KeptDiscs);
        Assert.Equal(dismantled, result.DismantledCount);
        Assert.Equal(dismantled, result.CountFor(DismantleReason.BelowMinRollValue));
        Assert.Equal(dismantled, sim.State.HiFiMasterCopies);
        Assert.Equal(dismantled, sim.State.TotalDiscsDismantled);
        Assert.Equal(Count, sim.State.TotalDiscsCrafted);
    }

    [Theory]
    [InlineData(null, -2)]
    [InlineData(5, -5)]
    public void Tune_DismantledDiscCostsItsPriceLessOneCopy(int? partition, int net)
    {
        var sim = NewSim();
        sim.State.HiFiMasterCopies = 100;
        sim.State.MinCleanupRv = 5; // unreachable: at most 4 substats

        var result = sim.Tune(partition, 1);

        Assert.Empty(result.KeptDiscs);
        Assert.Empty(sim.State.Inventory);
        Assert.Equal(100 + net, sim.State.HiFiMasterCopies);
    }

    [Fact]
    public void Tune_KeepsEverythingWhenAutoDismantleIsOff()
    {
        var sim = NewSim();
        sim.State.AutoDismantleOnCraft = false;
        sim.State.MinCleanupRv = 5;
        sim.State.HiFiMasterCopies = 30;

        var result = sim.Tune(null, 10);

        Assert.Equal(10, sim.State.Inventory.Count);
        Assert.Equal(10, result.KeptDiscs.Count);
        Assert.Equal(0, result.DismantledCount);
        Assert.Equal(0, sim.State.HiFiMasterCopies);
    }

    [Fact]
    public void Tune_IgnoresRoutineCleanupTargetPartition()
    {
        var sim = NewSim();
        sim.State.TargetCleanupPartition = 2;
        sim.State.HiFiMasterCopies = Count * SimulationConfig.MasterCopiesPerTargetedCraft;
        var priorities = sim.State.GetPrioritizedSubstatsForPartition(4);
        int expected = Rolls(4).Count(d => d.GetRollValue(priorities) >= sim.State.MinCleanupRv);

        var result = sim.Tune(4, Count);

        Assert.Equal(expected, result.KeptDiscs.Count);
        Assert.Equal(0, result.CountFor(DismantleReason.PartitionMismatch));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(6)]
    public void Tune_ScoresWithTheListForThePlatterSelection(int? partition)
    {
        var sim = NewSim();
        sim.State.MinCleanupRv = 1;
        // Only the list for the platter selection holds anything a disc can match.
        foreach (var list in sim.State.PartitionPrioritizedSubstats.Values) list.Clear();
        sim.State.GetEditablePriorities(partition).Add(StatType.PEN);
        sim.State.HiFiMasterCopies = Count * SimulationConfig.CraftCost(partition);

        var result = sim.Tune(partition, Count);

        Assert.NotEmpty(result.KeptDiscs);
        Assert.All(result.KeptDiscs, d => Assert.Contains(d.Substats, s => s.Stat == StatType.PEN));
    }

    [Fact]
    public void Priorities_EditedForASlotAreTheOnesCleanupUses()
    {
        var sim = NewSim();
        sim.State.GetEditablePriorities(3).Add(StatType.PEN);
        sim.State.TargetCleanupPartition = 3;

        Assert.Same(sim.State.GetEditablePriorities(3), sim.State.GetActivePrioritizedSubstats());
        Assert.Contains(StatType.PEN, sim.State.GetRunPriorities(3));
    }

    [Theory]
    [InlineData(10, 29)]
    [InlineData(0, 30)]
    public void Tune_DoesNothingUnlessTheWholeBatchIsAffordable(int count, int copies)
    {
        var sim = NewSim();
        sim.State.HiFiMasterCopies = copies;

        Assert.Equal(0, sim.Tune(null, count).Runs);
        Assert.Equal(copies, sim.State.HiFiMasterCopies);
        Assert.Equal(0, sim.State.TotalDiscsCrafted);
    }
}
