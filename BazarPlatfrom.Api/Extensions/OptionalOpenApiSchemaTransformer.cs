using BazarPlatform.Application.Common;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace BazarPlatfrom.Api.Extensions;

public sealed class OptionalOpenApiSchemaTransformer
    : IOpenApiSchemaTransformer
{
    public async Task TransformAsync(
        OpenApiSchema schema,
        OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken)
    {
        var currentType = context.JsonTypeInfo.Type;

        // 1. Convert Optional<T> into its actual value type
        if (IsOptional(currentType))
        {
            var valueType = currentType.GetGenericArguments()[0];

            var valueSchema = await context.GetOrCreateSchemaAsync(
                valueType,
                cancellationToken: cancellationToken);

            if (valueSchema.Type.HasValue)
            {
                // Make the value type nullable
                schema.Type = valueSchema.Type.Value | JsonSchemaType.Null;
            }

            schema.Format = valueSchema.Format;

            // Remove Optional<T> internal properties
            schema.Properties?.Clear();
            schema.Required?.Clear();
            schema.Items = null;
        }

        // 2. Optional<T> properties should not be required
        foreach (var property in context.JsonTypeInfo.Properties)
        {
            if (IsOptional(property.PropertyType))
            {
                schema.Required?.Remove(property.Name);
            }
        }
    }

    private static bool IsOptional(Type type)
    {
        return type.IsGenericType &&
               type.GetGenericTypeDefinition() == typeof(Optional<>);
    }
}