namespace DiscDriveSimulator.Models;

// The platter animation that plays between a tune and its Obtain window. One runs at a time;
// it can be skipped (the result shows at once) or cancelled (the result is dropped).
public sealed class TuningSequence
{
    public static readonly TimeSpan Duration = TimeSpan.FromMilliseconds(750);

    // One started sequence. The tune that started it holds on to it, so a cancelled tune that
    // is still awaiting something can never finish a later one.
    public sealed class Run
    {
        internal readonly TaskCompletionSource<bool> Outcome =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    private Run? current;

    public bool IsRunning => current != null;

    // Null while a sequence is already running, so a double click cannot spend twice.
    public Run? TryStart() => current == null ? current = new Run() : null;

    public void Skip() => current?.Outcome.TrySetResult(true);

    // Ends the sequence at once: whatever asked for the cancel is already taking over the screen.
    public void Cancel()
    {
        current?.Outcome.TrySetResult(false);
        current = null;
    }

    // Waits out the animation. False means it was cancelled.
    public async Task<bool> PlayAsync(Run run, TimeSpan duration)
    {
        var outcome = run.Outcome.Task;
        if (duration > TimeSpan.Zero)
        {
            await Task.WhenAny(outcome, Task.Delay(duration));
        }

        return !outcome.IsCompleted || outcome.Result;
    }

    // Releases the run. Safe to call after a cancel, when a newer run may already be current.
    public void Finish(Run run)
    {
        if (current == run) current = null;
    }
}
