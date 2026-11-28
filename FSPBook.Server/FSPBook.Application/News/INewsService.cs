namespace FSPBook.Application.News;

public interface INewsService
{
    Task<NewsFeedDto> GetTechnologyHeadlinesAsync(CancellationToken cancellationToken = default);
}
