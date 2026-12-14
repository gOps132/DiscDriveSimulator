using DiscDriveSimulator.Models;

namespace DiscDriveSimulator.Services;

public interface ISimulationService
{
    SimulationState State { get; }
    event Action? OnChange;

    void SetState(SimulationState state);
    SimulationRunResult RunSimulation(int batteryCharge);
    Task<SimulationRunResult> RunSimulationAsync(int batteryCharge, IProgress<double>? progress = null, CancellationToken ct = default);
    // Uses up to count Ether Batteries, 60 charge each. Returns how many were used.
    int ConvertEtherBatteries(int count);
    // Uses up to batteries Ether Batteries and immediately runs one cleanup per battery.
    Task<SimulationRunResult> AutoCombatAsync(int batteries, IProgress<double>? progress = null, CancellationToken ct = default);
    bool DismantleDisc(Disc disc);
    int DismantleDiscs(IEnumerable<Disc> discs);
    int DismantleNonMatching();
    // Tunes count discs, applying the auto-dismantle filter when it is on. Does nothing
    // (Runs == 0) unless the whole batch is affordable up front.
    SimulationRunResult Tune(int? partition, int count, DiscSet? set = null);
    Disc? CraftSingle(int? partition = null, DiscSet? set = null);
    int CraftMultiple(int? partition, int count, DiscSet? set = null);
    int CraftMax(int? partition, DiscSet? set = null);
    bool MatchesFilter(Disc disc);
    List<Disc> GetFilteredDiscs();

    // Filtered, sorted, and tallied inventory in a single pass.
    // Prefer this over GetFilteredDiscs for rendering: it avoids the repeated
    // filter-and-sort passes a full inventory would otherwise pay on every render.
    StorageView GetStorageView();
    void Reset();
    void NotifyStateChanged();
}
