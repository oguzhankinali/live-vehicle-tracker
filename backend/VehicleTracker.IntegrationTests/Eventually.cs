namespace VehicleTracker.IntegrationTests;

/// <summary>Waits for work that happens in the background, such as the queued database writes.</summary>
internal static class Eventually
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(20);
    private static readonly TimeSpan PollDelay = TimeSpan.FromMilliseconds(100);

    public static async Task<T> GetAsync<T>(Func<Task<T>> read, Func<T, bool> isReady)
    {
        using var timeout = new CancellationTokenSource(Timeout);

        while (true)
        {
            var value = await read();

            if (isReady(value))
            {
                return value;
            }

            await Task.Delay(PollDelay, timeout.Token);
        }
    }
}
