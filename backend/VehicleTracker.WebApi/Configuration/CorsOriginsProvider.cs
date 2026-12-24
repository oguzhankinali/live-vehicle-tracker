namespace VehicleTracker.WebApi.Configuration;

public static class CorsOriginsProvider
{
    private const string SectionName = "Cors:AllowedOrigins";

    /// <summary>Reads the trusted origins and refuses to start with a missing or malformed list.</summary>
    public static string[] GetAllowedOrigins(this IConfiguration configuration)
    {
        var origins = configuration.GetSection(SectionName).Get<string[]>() ?? [];

        if (origins.Length == 0)
        {
            throw new InvalidOperationException($"{SectionName} must contain at least one trusted origin.");
        }

        if (origins.FirstOrDefault(origin => !IsOrigin(origin)) is { } invalid)
        {
            throw new InvalidOperationException($"{SectionName} contains an invalid origin: '{invalid}'.");
        }

        return origins;
    }

    // An origin is only scheme, host and port, for example http://localhost:3000.
    private static bool IsOrigin(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
        && value == uri.GetLeftPart(UriPartial.Authority)
        && string.IsNullOrEmpty(uri.UserInfo);
}
