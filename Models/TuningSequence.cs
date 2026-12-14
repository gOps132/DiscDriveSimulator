namespace DiscDriveSimulator.Models;

// The platter animation that plays between a tune and its Obtain window. One runs at a time;
// it can be skipped (the result shows at once) or cancelled (the result is dropped).
public sealed class TuningSequence
{
    public static readonly TimeSpan Duration = TimeSpan.FromMilliseconds(750);

    private TaskCompletionSource<bool>? current;

    public bool IsRunning => current != null;

    // False while a sequence is already running, so a double click cannot spend twice.
    public bool TryStart()
    {
        if (current != null) return false;
        current = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        return true;
    }

    public void Skip() => current?.TrySetResult(true);

    public void Cancel() => current?.TrySetResult(false);

    // Waits out the animation and ends the sequence. False means it was cancelled.
    public async Task<bool> PlayAsync(TimeSpan duration)
    {
        var running = current;
        if (running == null) return false;

        if (duration > TimeSpan.Zero)
        {
            await Task.WhenAny(running.Task, Task.Delay(duration));
        }

        current = null;
        return !(running.Task.IsCompletedSuccessfully && !running.Task.Result);
    }
}
