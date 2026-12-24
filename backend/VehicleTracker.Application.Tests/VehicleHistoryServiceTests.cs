using Microsoft.Extensions.Options;
using NSubstitute;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Application.Ingestion;
using VehicleTracker.Application.Vehicles;
using VehicleTracker.Domain.Entities;
using VehicleTracker.TestSupport;

namespace VehicleTracker.Application.Tests;

public sealed class VehicleHistoryServiceTests
{
    private static readonly DateTime Now = TestVehicles.Now;
    private static readonly DateTime RetentionStart = Now.AddHours(-3);

    private readonly IVehicleHistoryRepository _repository = Substitute.For<IVehicleHistoryRepository>();
    private readonly VehicleHistoryService _service;

    public VehicleHistoryServiceTests()
    {
        _repository
            .GetHistoryAsync(Arg.Any<VehicleHistoryCriteria>(), Arg.Any<CancellationToken>())
            .Returns(new PagedResult<VehiclePositionRecord>([TestVehicles.Create()], 1, 1, 50));

        _service = new VehicleHistoryService(
            _repository,
            Options.Create(new IngestionOptions { Retention = TimeSpan.FromHours(3) }),
            new FixedTimeProvider(Now));
    }

    [Fact]
    public async Task MissingDates_UseTheWholeRetentionWindow()
    {
        await _service.GetHistoryAsync("1001", new VehicleHistoryRequest());

        await AssertQueriedAsync(RetentionStart, Now);
    }

    [Fact]
    public async Task DatesOutsideTheWindow_AreClamped()
    {
        await _service.GetHistoryAsync("1001", new VehicleHistoryRequest(Now.AddHours(-10), Now.AddHours(1)));

        await AssertQueriedAsync(RetentionStart, Now);
    }

    [Fact]
    public async Task RangeOlderThanRetention_IsEmptyWithoutAQuery()
    {
        var result = await _service.GetHistoryAsync(
            "1001",
            new VehicleHistoryRequest(Now.AddHours(-10), Now.AddHours(-9)));

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalPages);
        await _repository.DidNotReceiveWithAnyArgs().GetHistoryAsync(default!, default);
    }

    [Fact]
    public async Task Records_AreMappedToDtos()
    {
        var result = await _service.GetHistoryAsync("1001", new VehicleHistoryRequest());

        Assert.Equal("1001", Assert.Single(result.Items).VehicleId);
        Assert.Equal(1, result.TotalCount);
    }

    private Task AssertQueriedAsync(DateTime from, DateTime to) =>
        _repository.Received(1).GetHistoryAsync(
            new VehicleHistoryCriteria("1001", from, to, 1, 50),
            Arg.Any<CancellationToken>());
}
