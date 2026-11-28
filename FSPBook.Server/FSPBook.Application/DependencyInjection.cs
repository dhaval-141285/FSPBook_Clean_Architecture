using FSPBook.Application.News;
using FSPBook.Application.Posts;
using FSPBook.Application.Profiles;
using FSPBook.Infrastructure;
using FSPBook.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FSPBook.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the application services and, because the Application layer sits on top of the
    /// Infrastructure layer, the repositories / news client they depend on.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IPostService, PostService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<INewsService, NewsService>();
        return services;
    }

    /// <summary>Creates and seeds the in-memory database (sample profiles and posts).</summary>
    public static Task InitialiseApplicationAsync(this IServiceProvider services, CancellationToken cancellationToken = default) =>
        services.InitialiseDatabaseAsync(cancellationToken);
}
