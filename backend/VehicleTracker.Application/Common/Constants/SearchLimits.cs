namespace VehicleTracker.Application.Common.Constants;

public static class SearchLimits
{
    /// <summary>Every word is compared with every vehicle, so an endless term would keep the server busy.</summary>
    public const int MaxTermLength = 100;
}
