using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FSPBook.Infrastructure.News;

/// <summary>Typed HttpClient for https://www.thenewsapi.com/ (ported from the original portal).</summary>
internal sealed class TheNewsApiClient(
    HttpClient httpClient,
    IOptions<NewsApiOptions> options,
    ILogger<TheNewsApiClient> logger) : INewsFeed
{
    public const int HeadlineLimit = 5;
    public const int FreePlanPageSize = 3;
    public const string TechnologyCategory = "tech";

    private readonly NewsApiOptions _options = options.Value;

    public async Task<NewsFeedResult> GetTechnologyHeadlinesAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiToken))
        {
            return NewsFeedResult.Failed("Technology headlines need a News API token. Set NewsApi:ApiToken (user-secrets or an environment variable).");
        }

        try
        {
            var pageSize = HeadlineLimit;
            var page = await RequestPageAsync(pageSize, 1, cancellationToken);
            if (page.LimitRejected)
            {
                // The free plan only allows 3 articles per request.
                pageSize = FreePlanPageSize;
                page = await RequestPageAsync(pageSize, 1, cancellationToken);
            }

            if (!page.Succeeded)
            {
                return NewsFeedResult.Failed("Technology headlines are unavailable right now.");
            }

            if (page.EffectiveLimit > 0 && page.EffectiveLimit < pageSize)
            {
                pageSize = page.EffectiveLimit;
            }

            var articles = new List<TheNewsApiArticle>(page.Articles);
            var pageNumber = 1;
            while (CountUseful(articles) < HeadlineLimit && page.HasMore && pageNumber < 3)
            {
                pageNumber++;
                page = await RequestPageAsync(pageSize, pageNumber, cancellationToken);
                if (!page.Succeeded)
                {
                    break;
                }

                articles.AddRange(page.Articles);
            }

            var headlines = articles
                .Where(IsUseful)
                .GroupBy(article => article.Url!, StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First())
                .Take(HeadlineLimit)
                .Select(article => new NewsHeadline(
                    article.Title!,
                    article.Url!,
                    article.Source,
                    article.Description,
                    article.PublishedAt))
                .ToList();

            return NewsFeedResult.Ok(headlines);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to load technology headlines.");
            return NewsFeedResult.Failed("Technology headlines are unavailable right now.");
        }
    }

    private async Task<NewsPage> RequestPageAsync(int limit, int page, CancellationToken cancellationToken)
    {
        var requestUri = "v1/news/all?api_token=" + Uri.EscapeDataString(_options.ApiToken)
            + "&categories=" + TechnologyCategory
            + "&language=en"
            + "&sort=published_at"
            + "&limit=" + limit
            + "&page=" + page;

        using var response = await httpClient.GetAsync(requestUri, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            var limitRejected = page == 1
                && limit > FreePlanPageSize
                && response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.UnprocessableEntity
                && body.Contains("limit", StringComparison.OrdinalIgnoreCase);

            logger.LogWarning("The News API returned status {StatusCode}.", (int)response.StatusCode);
            return NewsPage.Failed(limitRejected);
        }

        var payload = await response.Content.ReadFromJsonAsync<TheNewsApiResponse>(cancellationToken: cancellationToken);
        return NewsPage.Ok(payload);
    }

    private static bool IsUseful(TheNewsApiArticle article) =>
        !string.IsNullOrWhiteSpace(article.Title) && !string.IsNullOrWhiteSpace(article.Url);

    private static int CountUseful(IEnumerable<TheNewsApiArticle> articles) => articles.Count(IsUseful);

    private sealed class NewsPage
    {
        private NewsPage(bool succeeded, bool limitRejected, TheNewsApiResponse? payload)
        {
            Succeeded = succeeded;
            LimitRejected = limitRejected;
            Payload = payload;
        }

        public bool Succeeded { get; }
        public bool LimitRejected { get; }
        public TheNewsApiResponse? Payload { get; }
        public IReadOnlyList<TheNewsApiArticle> Articles => Payload?.Data ?? [];
        public int EffectiveLimit => Payload?.Meta?.Limit ?? 0;

        public bool HasMore
        {
            get
            {
                var meta = Payload?.Meta;
                if (meta is null || meta.Limit <= 0 || meta.Returned <= 0)
                {
                    return false;
                }

                var seenThroughThisPage = (((meta.Page <= 0 ? 1 : meta.Page) - 1) * meta.Limit) + meta.Returned;
                return meta.Found > seenThroughThisPage;
            }
        }

        public static NewsPage Ok(TheNewsApiResponse? payload) => new(true, false, payload);

        public static NewsPage Failed(bool limitRejected) => new(false, limitRejected, null);
    }

    private sealed class TheNewsApiResponse
    {
        [JsonPropertyName("meta")]
        public TheNewsApiMeta? Meta { get; set; }

        [JsonPropertyName("data")]
        public List<TheNewsApiArticle>? Data { get; set; }
    }

    private sealed class TheNewsApiMeta
    {
        [JsonPropertyName("found")]
        public int Found { get; set; }

        [JsonPropertyName("returned")]
        public int Returned { get; set; }

        [JsonPropertyName("limit")]
        public int Limit { get; set; }

        [JsonPropertyName("page")]
        public int Page { get; set; }
    }

    private sealed class TheNewsApiArticle
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }

        [JsonPropertyName("source")]
        public string? Source { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("published_at")]
        public DateTimeOffset? PublishedAt { get; set; }
    }
}
