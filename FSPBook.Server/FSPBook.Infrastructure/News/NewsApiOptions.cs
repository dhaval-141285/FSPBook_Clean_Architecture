namespace FSPBook.Infrastructure.News;

public class NewsApiOptions
{
    public const string SectionName = "NewsApi";

    /// <summary>Base address of thenewsapi.com, e.g. https://api.thenewsapi.com/</summary>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>API token. Keep it out of source control (user-secrets / environment variable).</summary>
    public string ApiToken { get; set; } = string.Empty;

    public int TimeoutSeconds { get; set; } = 15;

    /// <summary>How long successful headline responses are cached (protects the free-plan quota). 0 disables caching.</summary>
    public int CacheMinutes { get; set; } = 10;
}
