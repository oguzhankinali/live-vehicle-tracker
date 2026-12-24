using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using VehicleTracker.Application.Vehicles;
using VehicleTracker.Domain.Entities;
using VehicleTracker.Infrastructure.Persistence;
using VehicleTracker.WebApi.Controllers;

namespace VehicleTracker.WebApi.Tests;

public sealed class ArchitectureTests
{
    private const string ProjectPrefix = "VehicleTracker.";

    private static readonly Assembly Domain = typeof(VehiclePositionRecord).Assembly;
    private static readonly Assembly Application = typeof(VehicleQueryService).Assembly;
    private static readonly Assembly Infrastructure = typeof(ApplicationDbContext).Assembly;
    private static readonly Assembly WebApi = typeof(VehiclesController).Assembly;

    [Fact]
    public void Dependencies_PointInwards()
    {
        Assert.Empty(GetProjectReferences(Domain));
        Assert.Equal(["VehicleTracker.Domain"], GetProjectReferences(Application));
        Assert.DoesNotContain("VehicleTracker.WebApi", GetProjectReferences(Infrastructure));
    }

    [Fact]
    public void Application_DoesNotKnowDatabaseOrWebFrameworks()
    {
        var forbidden = Application.GetReferencedAssemblies()
            .Select(reference => reference.Name!)
            .Where(name => name.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal)
                || name.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal)
                || name.StartsWith("Npgsql", StringComparison.Ordinal));

        Assert.Empty(forbidden);
    }

    [Fact]
    public void Controllers_DependOnlyOnInterfaces()
    {
        var concreteDependencies = WebApi.GetTypes()
            .Where(type => type.IsSubclassOf(typeof(ControllerBase)))
            .SelectMany(type => type.GetConstructors())
            .SelectMany(constructor => constructor.GetParameters())
            .Where(parameter => !parameter.ParameterType.IsInterface)
            .Select(parameter => $"{parameter.Member.DeclaringType!.Name}: {parameter.ParameterType.Name}");

        Assert.Empty(concreteDependencies);
    }

    private static IEnumerable<string> GetProjectReferences(Assembly assembly) =>
        assembly.GetReferencedAssemblies()
            .Select(reference => reference.Name!)
            .Where(name => name.StartsWith(ProjectPrefix, StringComparison.Ordinal));
}
