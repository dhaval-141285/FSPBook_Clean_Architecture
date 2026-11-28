using Asp.Versioning;

namespace FSPBook.Controllers.Extensions;

public static class ApiVersioningExtensions
{
    public static IServiceCollection AddApiVersioningSupport(this IServiceCollection services)
    {
        services
            .AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true; // adds api-supported-versions headers
                options.ApiVersionReader = new UrlSegmentApiVersionReader(); // /api/v1/...
            })
            .AddMvc()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV"; // v1, v2, ...
                options.SubstituteApiVersionInUrl = true;
            });

        return services;
    }
}
