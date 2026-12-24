using TransitRealtime;
using VehicleTracker.Domain.Entities;

using DomainOccupancyStatus = VehicleTracker.Domain.Enums.OccupancyStatus;
using DomainVehicleStopStatus = VehicleTracker.Domain.Enums.VehicleStopStatus;
using FeedOccupancyStatus = TransitRealtime.VehiclePosition.Types.OccupancyStatus;
using FeedVehicleStopStatus = TransitRealtime.VehiclePosition.Types.VehicleStopStatus;

namespace VehicleTracker.Infrastructure.Entur;

internal static class VehiclePositionMapper
{
    /// <summary>
    /// Maps one feed entity. Records without an id, a position or an observation time are skipped
    /// instead of being filled with invented values.
    /// </summary>
    public static VehiclePositionRecord? Map(
        FeedEntity entity,
        DateTime receivedAtUtc,
        out VehicleSkipReason skipReason)
    {
        var vehicle = entity.Vehicle;
        var observedAtUtc = ProtobufValues.ToUtcDateTime(vehicle?.Timestamp ?? 0);

        skipReason = FindSkipReason(entity, observedAtUtc);

        if (skipReason != VehicleSkipReason.None)
        {
            return null;
        }

        var position = vehicle!.Position;

        return new VehiclePositionRecord
        {
            FeedEntityId = entity.Id,
            VehicleId = vehicle.Vehicle.Id,
            VehicleLabel = ProtobufValues.NullIfEmpty(vehicle.Vehicle.Label),
            TripId = ProtobufValues.NullIfEmpty(vehicle.Trip?.TripId),
            ServiceDate = ServiceDateParser.Parse(vehicle.Trip?.StartDate),
            RouteId = ProtobufValues.NullIfEmpty(vehicle.Trip?.RouteId),
            DirectionId = vehicle.Trip is { HasDirectionId: true } trip ? trip.DirectionId : null,
            Latitude = position.Latitude,
            Longitude = position.Longitude,
            Bearing = position.HasBearing ? position.Bearing : null,
            Speed = position.HasSpeed ? position.Speed : null,
            StopId = ProtobufValues.NullIfEmpty(vehicle.StopId),
            CurrentStopSequence = vehicle.HasCurrentStopSequence ? vehicle.CurrentStopSequence : null,
            CurrentStatus = vehicle.HasCurrentStatus ? MapStopStatus(vehicle.CurrentStatus) : null,
            OccupancyStatus = vehicle.HasOccupancyStatus ? MapOccupancy(vehicle.OccupancyStatus) : null,
            Timestamp = observedAtUtc!.Value,
            ReceivedAtUtc = receivedAtUtc
        };
    }

    private static VehicleSkipReason FindSkipReason(FeedEntity entity, DateTime? observedAtUtc)
    {
        if (entity.Vehicle?.Position is not { } position)
        {
            return VehicleSkipReason.NoPosition;
        }

        if (string.IsNullOrWhiteSpace(entity.Id))
        {
            return VehicleSkipReason.NoEntityId;
        }

        if (string.IsNullOrWhiteSpace(entity.Vehicle.Vehicle?.Id))
        {
            return VehicleSkipReason.NoVehicleId;
        }

        if (observedAtUtc is null)
        {
            return VehicleSkipReason.NoTimestamp;
        }

        return IsValidCoordinate(position.Latitude, position.Longitude)
            ? VehicleSkipReason.None
            : VehicleSkipReason.InvalidCoordinates;
    }

    private static bool IsValidCoordinate(float latitude, float longitude) =>
        latitude is >= -90f and <= 90f && longitude is >= -180f and <= 180f;

    private static DomainVehicleStopStatus? MapStopStatus(FeedVehicleStopStatus status) => status switch
    {
        FeedVehicleStopStatus.IncomingAt => DomainVehicleStopStatus.IncomingAt,
        FeedVehicleStopStatus.StoppedAt => DomainVehicleStopStatus.StoppedAt,
        FeedVehicleStopStatus.InTransitTo => DomainVehicleStopStatus.InTransitTo,
        _ => null
    };

    private static DomainOccupancyStatus? MapOccupancy(FeedOccupancyStatus status) => status switch
    {
        FeedOccupancyStatus.Empty => DomainOccupancyStatus.Empty,
        FeedOccupancyStatus.ManySeatsAvailable => DomainOccupancyStatus.ManySeatsAvailable,
        FeedOccupancyStatus.FewSeatsAvailable => DomainOccupancyStatus.FewSeatsAvailable,
        FeedOccupancyStatus.StandingRoomOnly => DomainOccupancyStatus.StandingRoomOnly,
        FeedOccupancyStatus.CrushedStandingRoomOnly => DomainOccupancyStatus.CrushedStandingRoomOnly,
        FeedOccupancyStatus.Full => DomainOccupancyStatus.Full,
        FeedOccupancyStatus.NotAcceptingPassengers => DomainOccupancyStatus.NotAcceptingPassengers,
        FeedOccupancyStatus.NoDataAvailable => DomainOccupancyStatus.NoDataAvailable,
        FeedOccupancyStatus.NotBoardable => DomainOccupancyStatus.NotBoardable,
        _ => null
    };
}
