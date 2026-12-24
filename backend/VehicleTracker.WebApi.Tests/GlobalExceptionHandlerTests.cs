using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using VehicleTracker.WebApi.ExceptionHandling;
using VehicleTracker.WebApi.Localization;

namespace VehicleTracker.WebApi.Tests;

public sealed class GlobalExceptionHandlerTests
{
    private const string GenericMessage = "An unexpected server error occurred.";

    private readonly IProblemDetailsService _problems = Substitute.For<IProblemDetailsService>();
    private readonly GlobalExceptionHandler _handler;

    public GlobalExceptionHandlerTests()
    {
        var localizer = Substitute.For<IStringLocalizer<ApiMessages>>();
        localizer[ApiMessages.UnexpectedError]
            .Returns(new LocalizedString(ApiMessages.UnexpectedError, GenericMessage));

        _problems.TryWriteAsync(default!).ReturnsForAnyArgs(true);
        _handler = new GlobalExceptionHandler(
            _problems, localizer, NullLogger<GlobalExceptionHandler>.Instance);
    }

    [Fact]
    public async Task UnexpectedException_IsAnsweredWithoutInternalDetails()
    {
        var context = new DefaultHttpContext();

        Assert.True(await _handler.TryHandleAsync(
            context, new InvalidOperationException("secret-123"), CancellationToken.None));

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        await _problems.Received(1).TryWriteAsync(Arg.Is<ProblemDetailsContext>(problem =>
            problem.ProblemDetails.Title == GenericMessage
            && problem.ProblemDetails.Detail == null
            && problem.Exception == null));
    }

    [Fact]
    public async Task RequestAbortedByTheClient_IsNotReportedAsServerError()
    {
        var context = new DefaultHttpContext { RequestAborted = new CancellationToken(canceled: true) };

        Assert.True(await _handler.TryHandleAsync(
            context, new OperationCanceledException(), CancellationToken.None));

        Assert.Equal(StatusCodes.Status499ClientClosedRequest, context.Response.StatusCode);
        await _problems.DidNotReceiveWithAnyArgs().TryWriteAsync(default!);
    }
}
