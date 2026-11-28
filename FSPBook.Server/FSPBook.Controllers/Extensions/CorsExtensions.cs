namespace FSPBook.Controllers.Extensions;

public static class CorsExtensions
{
    public const string PolicyName = "FSPBookClient";

    /// <summary>Allows the Angular client (origins listed in Cors:AllowedOrigins) to call the API.</summary>
    public static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        services.AddCors(options =>
        {
            options.AddPolicy(PolicyName, policy =>
            {
                if (origins.Length > 0)
                {
                    policy.WithOrigins(origins)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .WithExposedHeaders("Retry-After", "api-supported-versions", "api-deprecated-versions");
                }
            });
        });

        return services;
    }
}
