namespace VehicleTracker.Application.Common.Constants;

/// <summary>Shape of the NeTEx identifiers used by Entur, e.g. RUT:Line:2 or NSR:Quay:7203.</summary>
public static class TransitIdentifierRules
{
    public const int MaxLength = 160;
    public const string LineMarker = ":Line:";
    public const string QuayPrefix = "NSR:Quay:";
    public const string ServiceJourneyMarker = ":ServiceJourney:";
}
