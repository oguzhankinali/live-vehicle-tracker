namespace VehicleTracker.Infrastructure.Entur;

public static class LineNames
{
    private static readonly char[] Separators = [' ', '-', '–', ':'];

    /// <summary>
    /// GTFS asks for line names that do not repeat the number, but some operators publish
    /// "FB11 Fredrikstad-Oslo" for line FB11 or only "100" for line 100.
    /// </summary>
    public static string? RemoveCode(string? name, string? publicCode)
    {
        var text = name?.Trim();

        if (string.IsNullOrEmpty(text) || text.Equals(publicCode, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var repeatsCode = !string.IsNullOrEmpty(publicCode)
            && text.StartsWith(publicCode, StringComparison.OrdinalIgnoreCase)
            && Separators.Contains(text[publicCode.Length]);

        return repeatsCode ? text[publicCode!.Length..].TrimStart(Separators) : text;
    }
}
