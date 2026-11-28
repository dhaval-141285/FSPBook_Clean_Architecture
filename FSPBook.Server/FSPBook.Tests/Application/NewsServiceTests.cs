using FSPBook.Application.News;
using FSPBook.Infrastructure.News;

namespace FSPBook.Tests.Application;

public class NewsServiceTests
{
    [Fact]
    public async Task GetTechnologyHeadlinesAsync_MapsTheInfrastructureFeedToDtos()
    {
        var published = new DateTimeOffset(2026, 11, 27, 13, 0, 0, TimeSpan.Zero);
        var feed = new FakeNewsFeed(NewsFeedResult.Ok(
            [new NewsHeadline("Chip news", "https://example.com/chips", "example.com", "Summary", published)]));
        var service = new NewsService(feed);

        var result = await service.GetTechnologyHeadlinesAsync();

        Assert.True(result.Succeeded);
        var headline = Assert.Single(result.Headlines);
        Assert.Equal("Chip news", headline.Title);
        Assert.Equal("https://example.com/chips", headline.Url);
        Assert.Equal(published, headline.PublishedAt);
    }

    [Fact]
    public async Task GetTechnologyHeadlinesAsync_PassesTheErrorThroughWhenTheFeedFails()
    {
        var service = new NewsService(new FakeNewsFeed(NewsFeedResult.Failed("Unavailable")));

        var result = await service.GetTechnologyHeadlinesAsync();

        Assert.False(result.Succeeded);
        Assert.Equal("Unavailable", result.Error);
        Assert.Empty(result.Headlines);
    }

    private sealed class FakeNewsFeed(NewsFeedResult result) : INewsFeed
    {
        public Task<NewsFeedResult> GetTechnologyHeadlinesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(result);
    }
}
