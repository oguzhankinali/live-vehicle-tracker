using VehicleTracker.Application.Common.Models;
using VehicleTracker.Application.Trips;
using VehicleTracker.Domain.Entities;
using VehicleTracker.TestSupport;

namespace VehicleTracker.Application.Tests;

public sealed class TripProgressCalculatorTests
{
    private static readonly DateTime Now = TestVehicles.Now;

    [Fact]
    public void Estimate_IsTheTimetablePlusTheDelay()
    {
        var progress = Calculate([Update("A", 0), Update("B", 240)], [Call("A", -10), Call("B", 5)]);

        var stop = Assert.Single(progress.UpcomingStops);
        Assert.Equal("B", stop.StopId);
        Assert.Equal(Now.AddMinutes(9), stop.EstimatedArrivalUtc);
        Assert.Equal(240, progress.DelaySeconds);
    }

    [Fact]
    public void LateVehicle_StillHasAStopAheadThatWasPlannedInThePast()
    {
        var progress = Calculate([Update("A", 600)], [Call("A", -5)]);

        Assert.Equal("A", Assert.Single(progress.UpcomingStops).StopId);
    }

    [Fact]
    public void StopWithoutUpdate_InheritsThePreviousDelay()
    {
        var progress = Calculate([Update("A", 120)], [Call("A", 1), Call("B", 5)]);

        Assert.Equal([120, 120], progress.UpcomingStops.Select(stop => stop.DelaySeconds));
    }

    [Fact]
    public void StopVisitedTwice_UsesTheUpdateOfEachVisit()
    {
        var progress = Calculate(
            [Update("A", 0), Update("B", 60), Update("A", 180)],
            [Call("A", 1), Call("B", 5), Call("A", 10)]);

        Assert.Equal([0, 60, 180], progress.UpcomingStops.Select(stop => stop.DelaySeconds));
    }

    [Fact]
    public void FinishedTrip_ReportsTheDelayOfItsLastStop()
    {
        var progress = Calculate([Update("A", 30), Update("B", 90)], [Call("A", -20), Call("B", -10)]);

        Assert.Empty(progress.UpcomingStops);
        Assert.Equal(90, progress.DelaySeconds);
    }

    [Fact]
    public void SkippedStop_IsMarked()
    {
        var progress = Calculate([new StopTimeUpdate("A", null, IsSkipped: true)], [Call("A", 5)]);

        Assert.True(Assert.Single(progress.UpcomingStops).IsSkipped);
    }

    [Fact]
    public void UpcomingStops_AreLimited()
    {
        var calls = Enumerable.Range(1, 20).Select(minute => Call($"stop-{minute}", minute)).ToList();

        Assert.Equal(TripProgressCalculator.MaxUpcomingStops, Calculate([], calls).UpcomingStops.Count);
    }

    [Fact]
    public void CancelledTrip_HasNoStops()
    {
        var progress = TripProgressCalculator.Calculate(
            new TripUpdate("trip", null, IsCancelled: true, []), [Call("A", 5)], Now);

        Assert.True(progress.IsCancelled);
        Assert.Empty(progress.UpcomingStops);
    }

    [Fact]
    public void UnknownTimetable_LeavesTheDelayUnknown()
    {
        Assert.Null(Calculate([Update("A", 60)], []).DelaySeconds);
    }

    private static TripProgressDto Calculate(
        IReadOnlyList<StopTimeUpdate> updates,
        IReadOnlyList<PlannedCall> calls) =>
        TripProgressCalculator.Calculate(new TripUpdate("trip", null, IsCancelled: false, updates), calls, Now);

    private static StopTimeUpdate Update(string stopId, int delaySeconds) => new(stopId, delaySeconds, IsSkipped: false);

    private static PlannedCall Call(string stopId, int minutesFromNow) =>
        new(stopId, $"Stop {stopId}", Now.AddMinutes(minutesFromNow));
}
