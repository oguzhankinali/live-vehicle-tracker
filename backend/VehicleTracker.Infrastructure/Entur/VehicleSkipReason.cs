namespace VehicleTracker.Infrastructure.Entur;

internal enum VehicleSkipReason
{
    None,
    NoPosition,
    NoEntityId,
    NoVehicleId,
    NoTimestamp,
    InvalidCoordinates
}
