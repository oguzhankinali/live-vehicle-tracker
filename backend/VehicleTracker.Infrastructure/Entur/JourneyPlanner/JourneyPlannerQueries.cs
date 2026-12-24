namespace VehicleTracker.Infrastructure.Entur.JourneyPlanner;

internal static class JourneyPlannerQueries
{
    public const string Line = """
        query ($id: ID!) {
          line(id: $id) {
            id
            publicCode
            name
            transportMode
            operator { name }
          }
        }
        """;

    public const string Quay = """
        query ($id: String!) {
          quay(id: $id) {
            id
            name
            stopPlace { name }
          }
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
}
