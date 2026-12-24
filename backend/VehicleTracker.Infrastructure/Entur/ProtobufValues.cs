namespace VehicleTracker.Infrastructure.Entur;

/// <summary>Protobuf has no null: missing text is "" and missing numbers are 0.</summary>
internal static class ProtobufValues
{
    // 9999-12-31T23:59:59Z, the largest value DateTimeOffset accepts.
    private const ulong MaxUnixSeconds = 253_402_300_799;

    public static string? NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value;

    public static DateTime? ToUtcDateTime(ulong unixSeconds) =>
        unixSeconds is 0 or > MaxUnixSeconds
            ? null
            : DateTimeOffset.FromUnixTimeSeconds((long)unixSeconds).UtcDateTime;
}
