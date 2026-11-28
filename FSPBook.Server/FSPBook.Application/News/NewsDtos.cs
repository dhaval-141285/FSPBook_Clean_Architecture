namespace FSPBook.Application.News;

public sealed record NewsHeadlineDto(string Title, string Url, string? Source, string? Description, DateTimeOffset? PublishedAt);

public sealed record NewsFeedDto(bool Succeeded, string? Error, IReadOnlyList<NewsHeadlineDto> Headlines)
{
    public static NewsFeedDto Ok(IReadOnlyList<NewsHeadlineDto> headlines) => new(true, null, headlines);

    public static NewsFeedDto Failed(string error) => new(false, error, []);
}
