using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace FitnessProfileService.Api;


public sealed class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??=
            new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Paste the access token only. Swagger adds the 'Bearer ' prefix."
        };

        var reference = new OpenApiSecuritySchemeReference("Bearer", document);
        document.Security ??= [];

        if (document.Security.Count == 0)
            document.Security.Add(new OpenApiSecurityRequirement { [reference] = [] });

        return Task.CompletedTask;
    }
}
