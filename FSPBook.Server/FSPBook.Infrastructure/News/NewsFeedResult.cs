namespace FSPBook.Infrastructure.News;

public sealed record NewsHeadline(string Title, string Url, string? Source, string? Description, DateTimeOffset? PublishedAt);

public sealed record NewsFeedResult(bool Succeeded, string? Error, IReadOnlyList<NewsHeadline> Headlines)
{
    public static NewsFeedResult Ok(IReadOnlyList<NewsHeadline> headlines) => new(true, null, headlines);

    public static NewsFeedResult Failed(string error) => new(false, error, []);
}
