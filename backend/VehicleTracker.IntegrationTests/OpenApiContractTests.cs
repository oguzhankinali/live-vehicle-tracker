using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;

namespace VehicleTracker.IntegrationTests;

/// <summary>
/// The frontend generates its types from backend/openapi.json. This test fails when the API changes
/// without that file. Run it once with UPDATE_OPENAPI=1 to write the new version.
/// </summary>
[Collection(ApiCollection.Name)]
public sealed class OpenApiContractTests(TrackerApiFactory api)
{
    private const string UpdateVariable = "UPDATE_OPENAPI";

    [Fact]
    public async Task CommittedDocument_MatchesTheApi()
    {
        var actual = await api.CreateClient().GetStringAsync("/swagger/v1/swagger.json");
        var path = GetDocumentPath();

        if (Environment.GetEnvironmentVariable(UpdateVariable) == "1")
        {
            await File.WriteAllTextAsync(path, actual.ReplaceLineEndings("\n") + "\n");
        }

        var committed = await File.ReadAllTextAsync(path);

        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(committed), JsonNode.Parse(actual)),
            $"openapi.json is out of date. Run the tests with {UpdateVariable}=1 and regenerate the frontend types.");
    }

    private static string GetDocumentPath([CallerFilePath] string sourceFile = "") =>
        Path.Combine(Path.GetDirectoryName(sourceFile)!, "..", "openapi.json");
}
