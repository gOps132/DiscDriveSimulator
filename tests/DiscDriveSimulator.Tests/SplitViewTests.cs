using DiscDriveSimulator.Models;
using DiscDriveSimulator.Services;

namespace DiscDriveSimulator.Tests;

public class SplitViewTests
{
    private static SimulationService NewSim() => new(new DiscGenerator(7));

    [Fact]
    public void EverySelectableSet_HasBothSetEffects()
    {
        Assert.Equal(30, DiscSetEffects.SelectableSets.Length);
        Assert.All(DiscSetEffects.SelectableSets, set =>
        {
            var effect = DiscSetEffects.All[set];
            Assert.False(string.IsNullOrWhiteSpace(effect.TwoPiece), $"{set} 2-piece");
            Assert.False(string.IsNullOrWhiteSpace(effect.FourPiece), $"{set} 4-piece");
        });
    }

    [Fact]
    public void Carousel_ListsAllStagesNewestFirst()
    {
        var numbers = RoutineCleanupStage.NewestFirst.Select(s => int.Parse(s.Id["stage_".Length..]));

        Assert.Equal(Enumerable.Range(1, 15).Reverse(), numbers);
        Assert.Equal("stage_15", new SimulationState().SelectedCleanupStageId);
    }

    [Fact]
    public void EveryStage_HasIntelAndTwoSetsNoOtherStageDrops()
    {
        Assert.All(RoutineCleanupStage.AllStages, s =>
        {
            Assert.NotEmpty(s.BuffedAttributes);
            Assert.False(string.IsNullOrWhiteSpace(s.SpecialEffect));
        });
        var sets = RoutineCleanupStage.AllStages.SelectMany(s => new[] { s.Set1, s.Set2 }).ToList();
        Assert.Equal(30, sets.Distinct().Count());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(27)]
    public async Task AutoCombat_RunsOncePerBatteryAndLeavesHeldChargeAlone(int uses)
    {
        var sim = NewSim();
        sim.State.BatteryCharge = 240;
        sim.State.EtherBatteries = 27;

        var result = await sim.AutoCombatAsync(uses);

        Assert.Equal(uses, result.Runs);
        Assert.Equal(uses * 60, result.BatterySpent);
        Assert.Equal(240, sim.State.BatteryCharge);
        Assert.Equal(27 - uses, sim.State.EtherBatteries);
        Assert.InRange(result.TotalDrops, uses * 2, uses * 3);
    }

    [Fact]
    public async Task AutoCombat_IsCappedAtTheBatteriesOwned()
    {
        var sim = NewSim();
        sim.State.EtherBatteries = 3;

        Assert.Equal(3, (await sim.AutoCombatAsync(10)).Runs);
        Assert.Equal(0, sim.State.EtherBatteries);
        Assert.Equal(0, (await sim.AutoCombatAsync(1)).Runs);
    }

    [Theory]
    [InlineData(2, 2, 3)]
    [InlineData(99, 5, 0)]
    [InlineData(0, 0, 5)]
    [InlineData(-4, 0, 5)]
    public void ConvertEtherBatteries_Adds60ChargeForEachBatteryUsed(int requested, int used, int left)
    {
        var sim = NewSim();
        sim.State.BatteryCharge = 10;
        sim.State.EtherBatteries = 5;

        Assert.Equal(used, sim.ConvertEtherBatteries(requested));
        Assert.Equal(left, sim.State.EtherBatteries);
        Assert.Equal(10 + used * 60, sim.State.BatteryCharge);
    }

    [Fact]
    public void MaxEtherUses_NeverOverflowsBatteryCharge()
    {
        int uses = SimulationConfig.MaxEtherUses(240, 99_999_999);

        Assert.True(240L + uses * 60L <= int.MaxValue);
        Assert.True(uses > 0);
    }

    [Theory]
    [InlineData(null, 1, 3)]
    [InlineData(null, 10, 30)]
    [InlineData(1, 1, 6)]
    [InlineData(1, 10, 60)]
    public void BardicNeedle_TuneCosts(int? partition, int count, int cost)
    {
        var sim = NewSim();
        sim.State.HiFiMasterCopies = cost;

        Assert.Equal(cost, count * SimulationConfig.CraftCost(partition));
        Assert.Equal(count, sim.CraftMultiple(partition, count, DiscSet.YunkuiTales));
        Assert.Equal(0, sim.State.HiFiMasterCopies);
        Assert.All(sim.State.Inventory, d =>
        {
            Assert.Equal(DiscSet.YunkuiTales, d.Set);
            if (partition is int p) Assert.Equal(p, d.Partition);
        });
    }
}
