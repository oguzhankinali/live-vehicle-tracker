using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Localization;
using VehicleTracker.WebApi.Localization;

namespace VehicleTracker.WebApi.Validation;

/// <summary>
/// Validates every action argument that has a registered validator before the action runs, so
/// controllers and services only see valid requests.
/// </summary>
public sealed class RequestValidationFilter(IStringLocalizer<ApiMessages> localizer) : IAsyncActionFilter
{
    private const string CodesExtension = "codes";

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        foreach (var argument in context.ActionArguments.Values.OfType<object>())
        {
            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());

            if (context.HttpContext.RequestServices.GetService(validatorType) is not IValidator validator)
            {
                continue;
            }

            var result = await validator.ValidateAsync(
                new ValidationContext<object>(argument),
                context.HttpContext.RequestAborted);

            if (!result.IsValid)
            {
                context.Result = new BadRequestObjectResult(CreateProblem(result, context.HttpContext));
                return;
            }
        }

        await next();
    }

    private ValidationProblemDetails CreateProblem(ValidationResult result, HttpContext httpContext)
    {
        var errors = result.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => localizer[error.ErrorCode].Value).ToArray());

        return new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = localizer[ApiMessages.ValidationFailed],
            Instance = httpContext.Request.Path,
            Extensions = { [CodesExtension] = result.Errors.Select(error => error.ErrorCode).Distinct().ToArray() }
        };
    }
}
