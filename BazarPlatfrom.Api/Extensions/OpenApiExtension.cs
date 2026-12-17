using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace BazarPlatfrom.Api.Extensions;

public class OpenApiExtension : IOpenApiDocumentTransformer
{
    
    public Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        document.Info = new OpenApiInfo
        {
            Title = "Bazar API",
            Version = "v1",
            Description = "Backend API for Bazar Platform — Developed by Huthaifa Mohamed (Leader)",
            Contact = new OpenApiContact
            {
                Name = "Huthaifa Mohamed (Leader)",
                Email = "jhuth981@gmail.com"
            }
        };

        var scheme = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter The Bearer Token here.",
        };

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = scheme;

        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });

        return Task.CompletedTask;
    }
}