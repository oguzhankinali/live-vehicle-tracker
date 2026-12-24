using System.Threading.Channels;

namespace VehicleTracker.WebApi.Hubs;

/// <summary>
/// Bounded outbox of one client. A client that cannot keep up only fills its own queue; it is then
/// marked for a resync instead of slowing down the producer or the other clients.
/// </summary>
internal sealed class ClientMessageQueue
{
    private const int Capacity = 50;

    private readonly Channel<HubMessage> _messages = Channel.CreateBounded<HubMessage>(
        new BoundedChannelOptions(Capacity) { SingleReader = true });

    private int _needsResync;

    public void Enqueue(HubMessage message)
    {
        if (!_messages.Writer.TryWrite(message))
        {
            Interlocked.Exchange(ref _needsResync, 1);
        }
    }

    public void Complete() => _messages.Writer.TryComplete();

    public IAsyncEnumerable<HubMessage> ReadAllAsync() => _messages.Reader.ReadAllAsync();

    /// <summary>
    /// Returns true once after an overflow and discards the outdated backlog. Must only be called
    /// by the single reader of the queue.
    /// </summary>
    public bool TryBeginResync()
    {
        if (Interlocked.Exchange(ref _needsResync, 0) == 0)
        {
            return false;
        }

        while (_messages.Reader.TryRead(out _))
        {
        }

        return true;
    }
}
