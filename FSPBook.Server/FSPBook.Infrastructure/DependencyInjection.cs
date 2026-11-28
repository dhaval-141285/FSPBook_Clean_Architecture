using FSPBook.Infrastructure.News;
using FSPBook.Infrastructure.Persistence;
using FSPBook.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FSPBook.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Persistence (in-memory database, like the original scenario).
        services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("FSPBookDatabase"));
        services.AddScoped<IPostRepository, PostRepository>();
        services.AddScoped<IProfileRepository, ProfileRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // News feed (thenewsapi.com). The base URL comes from configuration (NewsApi:BaseUrl).
        services.AddOptions<NewsApiOptions>()
            .Bind(configuration.GetSection(NewsApiOptions.SectionName))
            .Validate(
                options => Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out _),
                $"{NewsApiOptions.SectionName}:BaseUrl must be a valid absolute URL.")
            .ValidateOnStart();

        services.AddMemoryCache();
        services.AddHttpClient<TheNewsApiClient>((provider, client) =>
        {
            var options = provider.GetRequiredService<IOptions<NewsApiOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds > 0 ? options.TimeoutSeconds : 15);
        });
        services.AddScoped<INewsFeed, CachedNewsFeed>();

        // JWT (disabled for now):
        // services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        // services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        return services;
    }
}
