using DiscDriveSimulator.Models;
using DiscDriveSimulator.Services;

namespace DiscDriveSimulator.Tests;

public class BaselineStateTests
{
    private static SimulationService NewSim() => new(new DiscGenerator());

    private static (int Charge, int Ether, int Copies) Wallet(SimulationState s) =>
        (s.BatteryCharge, s.EtherBatteries, s.HiFiMasterCopies);

    [Fact]
    public void NewState_StartsWithOneDayOfChargeAndNothingElse()
    {
        Assert.Equal((240, 0, 0), Wallet(new SimulationState()));
    }

    [Fact]
    public void Reset_RestoresTheSameWalletAsANewState()
    {
        var sim = NewSim();
        sim.State.BatteryCharge = 5;
        sim.State.EtherBatteries = 7;
        sim.State.HiFiMasterCopies = 9;

        sim.Reset();

        Assert.Equal(Wallet(new SimulationState()), Wallet(sim.State));
    }

    // Components render before the saved state loads, so loading has to notify them.
    [Fact]
    public void SetState_NotifiesSubscribersWithTheNewState()
    {
        var sim = NewSim();
        var seen = new List<(int, int, int)>();
        sim.OnChange += () => seen.Add(Wallet(sim.State));

        sim.SetState(new SimulationState { BatteryCharge = 120, HiFiMasterCopies = 4 });

        Assert.Equal((120, 0, 4), Assert.Single(seen));
    }

    [Theory]
    [InlineData(null, 3)]
    [InlineData(1, 6)]
    [InlineData(6, 6)]
    public void CraftSingle_ChargesByWhetherPartitionWasChosen(int? partition, int cost)
    {
        var sim = NewSim();
        sim.State.HiFiMasterCopies = cost;

        Assert.NotNull(sim.CraftSingle(partition));
        Assert.Equal(0, sim.State.HiFiMasterCopies);
    }

    [Theory]
    [InlineData(null, 3)]
    [InlineData(4, 6)]
    public void CraftSingle_RefusesOneCopyShort(int? partition, int cost)
    {
        var sim = NewSim();
        sim.State.HiFiMasterCopies = cost - 1;

        Assert.Null(sim.CraftSingle(partition));
        Assert.Equal(cost - 1, sim.State.HiFiMasterCopies);
        Assert.Empty(sim.State.Inventory);
    }

    [Theory]
    [InlineData(null, 30)]
    [InlineData(2, 60)]
    public void CraftMultiple_TenCrafts(int? partition, int cost)
    {
        var sim = NewSim();
        sim.State.HiFiMasterCopies = cost;

        Assert.Equal(10, sim.CraftMultiple(partition, 10));
        Assert.Equal(0, sim.State.HiFiMasterCopies);
    }

    [Theory]
    [InlineData(null, 4, 2)]
    [InlineData(3, 2, 2)]
    public void CraftMax_SpendsUpToTheAffordableCount(int? partition, int crafted, int left)
    {
        var sim = NewSim();
        sim.State.HiFiMasterCopies = 14;

        Assert.Equal(crafted, sim.CraftMax(partition));
        Assert.Equal(left, sim.State.HiFiMasterCopies);
    }
}
