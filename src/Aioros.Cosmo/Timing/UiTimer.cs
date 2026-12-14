using Avalonia.Threading;

namespace Aioros.Cosmo.Timing;

/// <summary>
/// A timer that ticks on the UI thread. On the system's clock it is a <see cref="DispatcherTimer"/>, which lives in the
/// dispatcher's own queue, so a tick never reaches the dispatcher from another thread after it stopped or was set up
/// again (an Avalonia app shutting down, a headless test session starting over); on another clock (a test's
/// <c>FakeTimeProvider</c>) it is that clock's timer, whose ticks are posted to the UI thread.
/// </summary>
internal static class UiTimer
{
    public static IDisposable Start(TimeProvider clock, Action tick, TimeSpan due, TimeSpan period)
    {
        if (clock != TimeProvider.System)
        {
            return clock.CreateTimer(_ => Dispatcher.UIThread.Post(tick), null, due, period);
        }

        var timer = new DispatcherTimer { Interval = due };
        timer.Tick += (_, _) =>
        {
            if (period == Timeout.InfiniteTimeSpan)
            {
                timer.Stop();
            }
            else
            {
                timer.Interval = period;
            }

            tick();
        };
        timer.Start();
        return new Stopping(timer);
    }

    private sealed class Stopping(DispatcherTimer timer) : IDisposable
    {
        public void Dispose() => timer.Stop();
    }
}
