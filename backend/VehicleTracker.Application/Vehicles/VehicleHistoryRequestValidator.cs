using FluentValidation;
using VehicleTracker.Application.Common.Constants;
using VehicleTracker.Application.Common.Extensions;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Application.Common.Validation;

namespace VehicleTracker.Application.Vehicles;

public sealed class VehicleHistoryRequestValidator : AbstractValidator<VehicleHistoryRequest>
{
    public VehicleHistoryRequestValidator(TimeProvider timeProvider)
    {
        RuleFor(request => request.Page)
            .GreaterThanOrEqualTo(PagingLimits.FirstPage)
            .WithErrorCode(ValidationErrorCodes.InvalidPage);

        RuleFor(request => request.PageSize)
            .InclusiveBetween(1, PagingLimits.MaxPageSize)
            .WithErrorCode(ValidationErrorCodes.InvalidPageSize);

        RuleFor(request => request.Page)
            .Must((request, page) => ((long)page - 1) * request.PageSize <= int.MaxValue)
            .WithErrorCode(ValidationErrorCodes.PageOffsetTooLarge);

        RuleFor(request => request.From)
            .Must(from => from!.Value.AsUtc() <= timeProvider.GetUtcNow().UtcDateTime)
            .When(request => request.From.HasValue)
            .WithErrorCode(ValidationErrorCodes.StartTimeInFuture);

        RuleFor(request => request.From)
            .Must((request, from) => from!.Value.AsUtc() <= request.To!.Value.AsUtc())
            .When(request => request.From.HasValue && request.To.HasValue)
            .WithErrorCode(ValidationErrorCodes.StartTimeAfterEnd);
    }
}
