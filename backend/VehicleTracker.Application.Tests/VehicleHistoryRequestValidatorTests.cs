using VehicleTracker.Application.Common.Models;
using VehicleTracker.Application.Common.Validation;
using VehicleTracker.Application.Vehicles;
using VehicleTracker.TestSupport;

namespace VehicleTracker.Application.Tests;

public sealed class VehicleHistoryRequestValidatorTests
{
    private static readonly DateTime Now = TestVehicles.Now;

    private readonly VehicleHistoryRequestValidator _validator = new(new FixedTimeProvider(Now));

    [Fact]
    public void DefaultRequest_IsValid()
    {
        Assert.True(_validator.Validate(new VehicleHistoryRequest()).IsValid);
    }

    [Fact]
    public void LargestAllowedPageSize_IsValid()
    {
        Assert.True(_validator.Validate(new VehicleHistoryRequest(PageSize: 500)).IsValid);
    }

    [Theory]
    [InlineData(0, 50, ValidationErrorCodes.InvalidPage)]
    [InlineData(-1, 50, ValidationErrorCodes.InvalidPage)]
    [InlineData(1, 0, ValidationErrorCodes.InvalidPageSize)]
    [InlineData(1, 501, ValidationErrorCodes.InvalidPageSize)]
    [InlineData(int.MaxValue, 500, ValidationErrorCodes.PageOffsetTooLarge)]
    public void InvalidPaging_IsRejected(int page, int pageSize, string expectedCode)
    {
        AssertRejected(new VehicleHistoryRequest(Page: page, PageSize: pageSize), expectedCode);
    }

    [Fact]
    public void StartInTheFuture_IsRejected()
    {
        AssertRejected(new VehicleHistoryRequest(From: Now.AddMinutes(1)), ValidationErrorCodes.StartTimeInFuture);
    }

    [Fact]
    public void StartAfterEnd_IsRejected()
    {
        AssertRejected(
            new VehicleHistoryRequest(From: Now.AddMinutes(-10), To: Now.AddMinutes(-20)),
            ValidationErrorCodes.StartTimeAfterEnd);
    }

    private void AssertRejected(VehicleHistoryRequest request, string expectedCode)
    {
        var error = Assert.Single(_validator.Validate(request).Errors);
        Assert.Equal(expectedCode, error.ErrorCode);
    }
}
