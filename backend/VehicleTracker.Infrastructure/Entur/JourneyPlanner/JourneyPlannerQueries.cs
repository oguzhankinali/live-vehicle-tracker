namespace VehicleTracker.Infrastructure.Entur.JourneyPlanner;

internal static class JourneyPlannerQueries
{
    public const string Lines = """
        {
          lines {
            id
            publicCode
            name
            transportMode
            authority { name }
            operator { name }
          }
        }
        """;

    public const string Stops = """
        query ($quayIds: [String], $stopPlaceIds: [String]) {
          quays(ids: $quayIds) { id name }
          stopPlaces(ids: $stopPlaceIds) { id name }
        }
        """;

    public const string ServiceJourney = """
        query ($id: String!) {
          serviceJourney(id: $id) {
            id
            publicCode
            passingTimes {
              quay { name }
              destinationDisplay { frontText }
            }
          }
        }
        """;

    public const string PlannedCalls = """
        query ($id: String!, $date: Date!) {
          serviceJourney(id: $id) {
            estimatedCalls(date: $date) {
              aimedArrivalTime
              quay { id name }
            }
          }
        }
        """;

    /// <summary>The API only looks up one trip per field, so the query repeats the field for every trip.</summary>
    public static string CreateTripLines(int tripCount)
    {
        var indexes = Enumerable.Range(0, tripCount).ToList();
        var parameters = string.Join(", ", indexes.Select(index => $"$id{index}: String!"));
        var fields = string.Join(' ', indexes.Select(index =>
            $"trip{index}: serviceJourney(id: $id{index}) {{ id line {{ id }} }}"));

        return $"query ({parameters}) {{ {fields} }}";
    }
}
