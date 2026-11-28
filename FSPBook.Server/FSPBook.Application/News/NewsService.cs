using FSPBook.Infrastructure.News;

namespace FSPBook.Application.News;

public sealed class NewsService(INewsFeed newsFeed) : INewsService
{
    public async Task<NewsFeedDto> GetTechnologyHeadlinesAsync(CancellationToken cancellationToken = default)
    {
        var feed = await newsFeed.GetTechnologyHeadlinesAsync(cancellationToken);

        var headlines = feed.Headlines
            .Select(item => new NewsHeadlineDto(item.Title, item.Url, item.Source, item.Description, item.PublishedAt))
            .ToList();

        return new NewsFeedDto(feed.Succeeded, feed.Error, headlines);
    }
}
