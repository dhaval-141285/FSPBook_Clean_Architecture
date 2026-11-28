using FSPBook.Domain.Entities;
using FSPBook.Domain.Exceptions;

namespace FSPBook.Tests.Domain;

public class PostTests
{
    [Fact]
    public void Create_TrimsContentAndKeepsAuthorAndDate()
    {
        var postedAt = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);

        var post = Post.Create(7, "  Hello team  ", postedAt);

        Assert.Equal("Hello team", post.Content);
        Assert.Equal(7, post.AuthorId);
        Assert.Equal(postedAt, post.DateTimePosted);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_RejectsBlankContent(string content)
    {
        Assert.Throws<DomainException>(() => Post.Create(1, content, DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Create_RejectsContentLongerThanTheLimit()
    {
        var content = new string('x', Post.MaxContentLength + 1);

        Assert.Throws<DomainException>(() => Post.Create(1, content, DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Create_RejectsMissingAuthor()
    {
        Assert.Throws<DomainException>(() => Post.Create(0, "Hello", DateTimeOffset.UtcNow));
    }
}
