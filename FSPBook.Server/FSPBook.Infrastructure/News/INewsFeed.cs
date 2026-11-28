namespace FSPBook.Infrastructure.News;

/// <summary>Contract for the external technology news provider (data layer).</summary>
public interface INewsFeed
{
    Task<NewsFeedResult> GetTechnologyHeadlinesAsync(CancellationToken cancellationToken = default);
}
