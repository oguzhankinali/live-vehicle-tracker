using TransitRealtime;

namespace VehicleTracker.Infrastructure.Entur;

public sealed record GtfsRealtimeResponse(
    FeedMessage Message,
    byte[] Payload,
    DateTime ReceivedAtUtc);
