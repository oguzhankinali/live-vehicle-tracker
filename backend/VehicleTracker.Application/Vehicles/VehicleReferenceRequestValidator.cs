using FluentValidation;
using VehicleTracker.Application.Common.Constants;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Application.Common.Validation;

namespace VehicleTracker.Application.Vehicles;

public sealed class VehicleReferenceRequestValidator : AbstractValidator<VehicleReferenceRequest>
{
    public VehicleReferenceRequestValidator()
    {
        RuleFor(request => request)
            .Must(request => !string.IsNullOrWhiteSpace(request.RouteId)
                || !string.IsNullOrWhiteSpace(request.StopId)
                || !string.IsNullOrWhiteSpace(request.TripId))
            .WithErrorCode(ValidationErrorCodes.ReferenceIdRequired);

        RuleFor(request => request.RouteId)
            .Must(id => IsValid(id!, id!.Contains(TransitIdentifierRules.LineMarker, StringComparison.Ordinal)))
            .When(request => !string.IsNullOrWhiteSpace(request.RouteId))
            .WithErrorCode(ValidationErrorCodes.InvalidReferenceId);

        RuleFor(request => request.StopId)
            .Must(id => IsValid(id!, id!.StartsWith(TransitIdentifierRules.QuayPrefix, StringComparison.Ordinal)))
            .When(request => !string.IsNullOrWhiteSpace(request.StopId))
            .WithErrorCode(ValidationErrorCodes.InvalidReferenceId);

        RuleFor(request => request.TripId)
            .Must(id => IsValid(id!, id!.Contains(TransitIdentifierRules.ServiceJourneyMarker, StringComparison.Ordinal)))
            .When(request => !string.IsNullOrWhiteSpace(request.TripId))
            .WithErrorCode(ValidationErrorCodes.InvalidReferenceId);
    }

    private static bool IsValid(string id, bool hasExpectedShape) =>
        hasExpectedShape && id.Length <= TransitIdentifierRules.MaxLength;
}
