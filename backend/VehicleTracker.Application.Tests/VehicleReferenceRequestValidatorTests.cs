using VehicleTracker.Application.Common.Models;
using VehicleTracker.Application.Common.Validation;
using VehicleTracker.Application.Vehicles;

namespace VehicleTracker.Application.Tests;

public sealed class VehicleReferenceRequestValidatorTests
{
    private readonly VehicleReferenceRequestValidator _validator = new();

    [Theory]
    [InlineData("VKT:Line:54", null, null)]
    [InlineData(null, "NSR:Quay:33333", null)]
    [InlineData(null, null, "FIN:ServiceJourney:5726")]
    public void OneWellFormedIdentifier_IsEnough(string? routeId, string? stopId, string? tripId)
    {
        Assert.True(_validator.Validate(new VehicleReferenceRequest(routeId, stopId, tripId)).IsValid);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void MissingIdentifiers_AreRejected(string? routeId)
    {
        AssertRejected(new VehicleReferenceRequest(routeId), ValidationErrorCodes.ReferenceIdRequired);
    }

    [Theory]
    [InlineData("54", null, null)]
    [InlineData(null, "NSR:StopPlace:1", null)]
    [InlineData(null, null, "FIN:Line:5726")]
    public void MalformedIdentifier_IsRejected(string? routeId, string? stopId, string? tripId)
    {
        AssertRejected(
            new VehicleReferenceRequest(routeId, stopId, tripId),
            ValidationErrorCodes.InvalidReferenceId);
    }

    [Fact]
    public void OverlongIdentifier_IsRejected()
    {
        AssertRejected(
            new VehicleReferenceRequest($"VKT:Line:{new string('1', 200)}"),
            ValidationErrorCodes.InvalidReferenceId);
    }

    private void AssertRejected(VehicleReferenceRequest request, string expectedCode)
    {
        var error = Assert.Single(_validator.Validate(request).Errors);
        Assert.Equal(expectedCode, error.ErrorCode);
    }
}
