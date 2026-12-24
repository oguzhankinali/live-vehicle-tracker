namespace VehicleTracker.Infrastructure.Options;

public sealed class EnturOptions
{
    public const string SectionName = "Entur";

    /// <summary>Entur asks every consumer to identify itself with this header.</summary>
    public const string ClientNameHeader = "ET-Client-Name";

    public string VehiclePositionsUrl { get; set; } = string.Empty;

    public string TripUpdatesUrl { get; set; } = string.Empty;

    public string ServiceAlertsUrl { get; set; } = string.Empty;

    public string JourneyPlannerUrl { get; set; } = string.Empty;

    public string ClientName { get; set; } = string.Empty;

    public int TimeoutSeconds { get; set; } = 10;

    public bool HasValidUrls() =>
        new[] { VehiclePositionsUrl, TripUpdatesUrl, ServiceAlertsUrl, JourneyPlannerUrl }.All(IsHttpsUrl);

    private static bool IsHttpsUrl(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps;
}
