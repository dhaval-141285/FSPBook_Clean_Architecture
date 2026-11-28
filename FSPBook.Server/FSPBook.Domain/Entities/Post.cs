using FSPBook.Domain.Exceptions;

namespace FSPBook.Domain.Entities;

public class Post
{
    public const int MaxContentLength = 2000;

    // Used by EF Core.
    private Post() { }

    public int Id { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public DateTimeOffset DateTimePosted { get; private set; }
    public int AuthorId { get; private set; }

    public Profile Author { get; private set; } = null!;

    public static Post Create(int authorId, string content, DateTimeOffset postedAt)
    {
        if (authorId <= 0)
        {
            throw new DomainException("A post must belong to an author.");
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new DomainException("A post needs some content.");
        }

        var trimmed = content.Trim();
        if (trimmed.Length > MaxContentLength)
        {
            throw new DomainException($"A post cannot be longer than {MaxContentLength} characters.");
        }

        return new Post
        {
            AuthorId = authorId,
            Content = trimmed,
            DateTimePosted = postedAt
        };
    }
}
