namespace VehicleTracker.Application.Common.Extensions;

public static class DateTimeExtensions
{
    /// <summary>Converts to UTC. A value without a kind is treated as already being UTC.</summary>
    public static DateTime AsUtc(this DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };
}
