using DiscDriveSimulator.Models;
using DiscDriveSimulator.Services;

namespace DiscDriveSimulator.Tests;

public class ObtainAndTuningTests
{
    private static SimulationService NewSim() => new(new DiscGenerator(11));

    private static SimulationRunResult Tune(SimulationService sim, int count)
    {
        sim.State.HiFiMasterCopies = count * SimulationConfig.CraftCost(null);
        sim.State.AutoDismantleOnCraft = false;
        return sim.Tune(null, count);
    }

    [Fact]
    public void DismantlingFromTheObtainList_LeavesTheRunSummaryIntact()
    {
        var sim = NewSim();
        var result = Tune(sim, 10);

        var shown = ObtainSummary.DiscsFor(result);
        var first = shown[0];
        Assert.True(sim.DismantleDisc(first));
        shown.Remove(first);

        Assert.Equal(10, result.KeptDiscs.Count);
        Assert.Equal(9, shown.Count);
    }

    [Fact]
    public void CapNote_NamesTheCapWhenATuneOverflowsStorage()
    {
        var sim = NewSim();
        var filler = new DiscGenerator(3);
        while (sim.State.Inventory.Count < SimulationConfig.MaxInventoryDiscs)
        {
            sim.State.Inventory.Add(filler.GenerateDisc());
        }
        sim.State.HiFiMasterCopies = 100 * SimulationConfig.CraftCost(null);
        sim.State.MinCleanupRv = 1;

        var result = sim.Tune(null, 100);
        int capped = result.CountFor(DismantleReason.InventoryFull);

        Assert.True(capped > 0);
        Assert.Equal($"Inventory full (5,000 cap): {capped} discs dismantled.", ObtainSummary.CapNote(result));
    }

    [Fact]
    public void CapNote_IsAbsentWhenNothingHitTheCap()
    {
        var sim = NewSim();

        Assert.Null(ObtainSummary.CapNote(Tune(sim, 10)));
        Assert.Null(ObtainSummary.CapNote(null));
    }

    [Fact]
    public void TuningSequence_RefusesASecondStartWhileRunning()
    {
        var sequence = new TuningSequence();

        Assert.NotNull(sequence.TryStart());
        Assert.Null(sequence.TryStart());
        Assert.True(sequence.IsRunning);
    }

    [Fact]
    public async Task TuningSequence_SkipFinishesAtOnceAndKeepsTheResult()
    {
        var sequence = new TuningSequence();
        var run = sequence.TryStart()!;
        var play = sequence.PlayAsync(run, TimeSpan.FromMinutes(1));

        sequence.Skip();

        Assert.True(await play.WaitAsync(TimeSpan.FromSeconds(5)));
        sequence.Finish(run);
        Assert.False(sequence.IsRunning);
    }

    [Fact]
    public async Task TuningSequence_CancelDropsTheResultAndUnlocksAtOnce()
    {
        var sequence = new TuningSequence();
        var play = sequence.PlayAsync(sequence.TryStart()!, TimeSpan.FromMinutes(1));

        sequence.Cancel();

        Assert.False(sequence.IsRunning);
        Assert.False(await play.WaitAsync(TimeSpan.FromSeconds(5)));
    }

    [Fact]
    public async Task TuningSequence_CancelledBeforeItPlaysNeverShowsItsResultNorEndsTheNextRun()
    {
        var sequence = new TuningSequence();
        var stale = sequence.TryStart()!;
        sequence.Cancel();
        var next = sequence.TryStart();
        Assert.NotNull(next);

        Assert.False(await sequence.PlayAsync(stale, TimeSpan.FromMinutes(1)).WaitAsync(TimeSpan.FromSeconds(5)));
        sequence.Finish(stale);

        Assert.True(sequence.IsRunning);
    }

    [Fact]
    public async Task TuningSequence_PlaysOutWithNoWaitForReducedMotion()
    {
        var sequence = new TuningSequence();
        var run = sequence.TryStart()!;

        Assert.True(await sequence.PlayAsync(run, TimeSpan.Zero));
        sequence.Finish(run);
        Assert.False(sequence.IsRunning);
    }
}
