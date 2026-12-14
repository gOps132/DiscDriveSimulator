namespace DiscDriveSimulator.Models;

// What the Obtain window shows for a run.
public static class ObtainSummary
{
    // The window removes discs dismantled from it, so it gets its own list: the run summary
    // must keep reporting what the run kept.
    public static List<Disc> DiscsFor(SimulationRunResult result) =>
        (result.KeptDiscs.Count > 0 ? result.KeptDiscs : result.GeneratedDiscs).ToList();

    // Discs lost to the storage cap rather than to the player's filters.
    public static int DismantledByCap(SimulationRunResult result) =>
        result.CountFor(DismantleReason.InventoryFull)
        + result.CountFor(DismantleReason.InventoryFullAllLocked)
        + result.CountFor(DismantleReason.EvictedForCap);

    public static string? CapNote(SimulationRunResult? result)
    {
        if (result == null) return null;
        int count = DismantledByCap(result);
        if (count == 0) return null;

        var cap = SimulationConfig.MaxInventoryDiscs.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        return $"Inventory full ({cap} cap): {count} {(count == 1 ? "disc" : "discs")} dismantled.";
    }
}
