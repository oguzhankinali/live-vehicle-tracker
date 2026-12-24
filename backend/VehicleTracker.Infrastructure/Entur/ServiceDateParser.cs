using System.Globalization;

namespace VehicleTracker.Infrastructure.Entur;

internal static class ServiceDateParser
{
    // The specification demands yyyyMMdd, but some operators in the feed send yyyy-MM-dd.
    private static readonly string[] Formats = ["yyyyMMdd", "yyyy-MM-dd"];

    public static DateOnly? Parse(string? value) =>
        DateOnly.TryParseExact(value, Formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : null;
}
