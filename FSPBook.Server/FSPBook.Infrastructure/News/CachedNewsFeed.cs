using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace FSPBook.Infrastructure.News;

/// <summary>Caches successful headline responses so every page load does not spend News API quota.</summary>
internal sealed class CachedNewsFeed(TheNewsApiClient inner, IMemoryCache cache, IOptions<NewsApiOptions> options) : INewsFeed
{
    private const string CacheKey = "news:technology";

    public async Task<NewsFeedResult> GetTechnologyHeadlinesAsync(CancellationToken cancellationToken = default)
    {
        if (cache.TryGetValue(CacheKey, out NewsFeedResult? cached) && cached is not null)
        {
            return cached;
        }

        var result = await inner.GetTechnologyHeadlinesAsync(cancellationToken);

        if (result.Succeeded && options.Value.CacheMinutes > 0)
        {
            cache.Set(CacheKey, result, TimeSpan.FromMinutes(options.Value.CacheMinutes));
        }

        return result;
    }
}
