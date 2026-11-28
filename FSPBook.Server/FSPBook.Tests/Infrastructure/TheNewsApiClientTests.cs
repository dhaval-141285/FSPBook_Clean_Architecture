using System.Net;
using FSPBook.Infrastructure.News;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace FSPBook.Tests.Infrastructure;

public class TheNewsApiClientTests
{
    [Fact]
    public async Task GetTechnologyHeadlinesAsync_RequestsFiveEnglishTechnologyArticles()
    {
        var handler = new RecordingHandler("""
            {
              "data": [
                { "title": "Chip news", "url": "https://example.com/chips", "source": "example.com",
                  "description": "A short summary", "published_at": "2026-11-27T13:27:37.000000Z" },
                { "title": " ", "url": "https://example.com/blank", "source": "example.com" }
              ]
            }
            """);
        var client = CreateClient(handler, "secret-token");

        var result = await client.GetTechnologyHeadlinesAsync();

        Assert.True(result.Succeeded);
        var headline = Assert.Single(result.Headlines);
        Assert.Equal("Chip news", headline.Title);
        Assert.Equal("https://example.com/chips", headline.Url);
        Assert.Equal("example.com", headline.Source);
        Assert.Single(handler.RequestUris);
        Assert.Contains("categories=tech", handler.LastRequestUri);
        Assert.Contains("language=en", handler.LastRequestUri);
        Assert.Contains("sort=published_at", handler.LastRequestUri);
        Assert.Contains("limit=5", handler.LastRequestUri);
        Assert.Contains("api_token=secret-token", handler.LastRequestUri);
    }

    [Fact]
    public async Task GetTechnologyHeadlinesAsync_PagesWhenThePlanCapsEachResponseAtThree()
    {
        var handler = new RecordingHandler(
            (HttpStatusCode.UnprocessableEntity, """{ "error": { "code": "invalid_limit", "message": "The limit may not be greater than 3." } }"""),
            (HttpStatusCode.OK, PageJson(1, "One", "Two", "Three")),
            (HttpStatusCode.OK, PageJson(2, "Four", "Five")));
        var client = CreateClient(handler, "secret-token");

        var result = await client.GetTechnologyHeadlinesAsync();

        Assert.True(result.Succeeded);
        Assert.Equal(["One", "Two", "Three", "Four", "Five"], result.Headlines.Select(headline => headline.Title).ToArray());
        Assert.Contains("limit=5", handler.RequestUris[0]);
        Assert.Contains("limit=3&page=1", handler.RequestUris[1]);
        Assert.Contains("limit=3&page=2", handler.RequestUris[2]);
    }

    [Fact]
    public async Task GetTechnologyHeadlinesAsync_DoesNotCallTheApiWhenTheTokenIsMissing()
    {
        var handler = new RecordingHandler("{}");
        var client = CreateClient(handler, "  ");

        var result = await client.GetTechnologyHeadlinesAsync();

        Assert.False(result.Succeeded);
        Assert.Empty(result.Headlines);
        Assert.Empty(handler.RequestUris);
    }

    private static string PageJson(int page, params string[] titles)
    {
        var articles = string.Join(",", titles.Select(title =>
            $$"""{ "title": "{{title}}", "url": "https://example.com/{{title.ToLowerInvariant()}}", "source": "example.com", "published_at": "2026-11-27T13:27:37.000000Z" }"""));

        return $$"""{ "meta": { "found": 5, "returned": {{titles.Length}}, "limit": 3, "page": {{page}} }, "data": [{{articles}}] }""";
    }

    private static TheNewsApiClient CreateClient(HttpMessageHandler handler, string apiToken)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://api.thenewsapi.com/") };

        return new TheNewsApiClient(
            httpClient,
            Options.Create(new NewsApiOptions { BaseUrl = "https://api.thenewsapi.com/", ApiToken = apiToken }),
            NullLogger<TheNewsApiClient>.Instance);
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        private readonly Queue<(HttpStatusCode Status, string Body)> _responses;

        public RecordingHandler(string json) : this((HttpStatusCode.OK, json))
        {
        }

        public RecordingHandler(params (HttpStatusCode Status, string Body)[] responses)
        {
            _responses = new Queue<(HttpStatusCode, string)>(responses);
        }

        public List<string> RequestUris { get; } = [];

        public string LastRequestUri => RequestUris[^1];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestUris.Add(request.RequestUri!.ToString());
            var (status, body) = _responses.Count > 0 ? _responses.Dequeue() : (HttpStatusCode.OK, "{}");

            return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });
        }
    }
}
