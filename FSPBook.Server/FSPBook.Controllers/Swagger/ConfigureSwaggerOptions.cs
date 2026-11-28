using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace FSPBook.Controllers.Swagger;

/// <summary>Creates one Swagger document per API version (v1, v2, ...).</summary>
public sealed class ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider) : IConfigureOptions<SwaggerGenOptions>
{
    public void Configure(SwaggerGenOptions options)
    {
        foreach (var description in provider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(description.GroupName, new OpenApiInfo
            {
                Title = "FSPBook API",
                Version = description.ApiVersion.ToString(),
                Description = description.IsDeprecated
                    ? "A simple social network API. This version has been deprecated."
                    : "A simple social network API: posts, profiles and technology news."
            });
        }
    }
}
