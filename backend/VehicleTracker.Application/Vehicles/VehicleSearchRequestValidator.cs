using FluentValidation;
using VehicleTracker.Application.Common.Constants;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Application.Common.Validation;

namespace VehicleTracker.Application.Vehicles;

public sealed class VehicleSearchRequestValidator : AbstractValidator<VehicleSearchRequest>
{
    public VehicleSearchRequestValidator()
    {
        RuleFor(request => request.Route)
            .MaximumLength(SearchLimits.MaxTermLength)
            .WithErrorCode(ValidationErrorCodes.SearchTermTooLong);

        RuleFor(request => request.Search)
            .MaximumLength(SearchLimits.MaxTermLength)
            .WithErrorCode(ValidationErrorCodes.SearchTermTooLong);
    }
}
