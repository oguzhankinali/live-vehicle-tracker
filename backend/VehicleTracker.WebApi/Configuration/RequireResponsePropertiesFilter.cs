using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.WebApi.Configuration;

/// <summary>
/// The serializer writes every DTO property, even when it is null. Marking them as required gives
/// generated clients "value or null" instead of "maybe missing".
/// </summary>
public sealed class RequireResponsePropertiesFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        var isDto = context.Type.Assembly == typeof(VehiclePositionDto).Assembly;

        if (isDto && schema is OpenApiSchema { Properties: { Count: > 0 } properties } concreteSchema)
        {
            concreteSchema.Required = properties.Keys.ToHashSet();
        }
    }
}
