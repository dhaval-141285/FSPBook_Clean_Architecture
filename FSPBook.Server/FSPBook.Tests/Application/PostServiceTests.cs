using FSPBook.Application.Common;
using FSPBook.Application.Posts;
using FSPBook.Tests.Support;

namespace FSPBook.Tests.Application;

public class PostServiceTests
{
    [Fact]
    public async Task GetPostsAsync_ReturnsNewestFirstAndNoMoreThanTenPerPage()
    {
        using var db = new TestDb();
        var jane = await db.AddProfileAsync();
        for (var day = 1; day <= 12; day++)
        {
            await db.AddPostAsync(jane, $"Post {day}", new DateTimeOffset(2026, 1, day, 9, 0, 0, TimeSpan.Zero));
        }

        var firstPage = await db.PostService.GetPostsAsync(1, 10);
        var secondPage = await db.PostService.GetPostsAsync(2, 10);

        Assert.Equal(10, firstPage.Items.Count);
        Assert.Equal(12, firstPage.TotalCount);
        Assert.True(firstPage.HasNext);
        Assert.Equal("Post 12", firstPage.Items[0].Content);
        Assert.Equal("Post 3", firstPage.Items[^1].Content);
        Assert.Equal(["Post 2", "Post 1"], secondPage.Items.Select(post => post.Content).ToArray());
        Assert.False(secondPage.HasNext);
    }

    [Fact]
    public async Task GetPostsAsync_IncludesTheAuthorsName()
    {
        using var db = new TestDb();
        var maisie = await db.AddProfileAsync("Maisie", "Jones", "Project Manager");
        await db.AddPostAsync(maisie, "Sprint plan is up", TestDb.Now);

        var page = await db.PostService.GetPostsAsync(1, 10);

        var post = Assert.Single(page.Items);
        Assert.Equal("Maisie Jones", post.AuthorName);
        Assert.Equal(maisie.Id, post.AuthorId);
    }

    [Fact]
    public async Task GetPostsAsync_CorrectsInvalidPageAndPageSize()
    {
        using var db = new TestDb();
        var jane = await db.AddProfileAsync();
        await db.AddPostAsync(jane, "Only post", TestDb.Now);

        var page = await db.PostService.GetPostsAsync(0, 1000);

        Assert.Equal(1, page.Page);
        Assert.Equal(PostService.MaxPageSize, page.PageSize);
    }

    [Fact]
    public async Task CreateAsync_SavesThePostForTheChosenProfile()
    {
        using var db = new TestDb();
        var john = await db.AddProfileAsync("John", "Smith", "Consultant");

        var created = await db.PostService.CreateAsync(new CreatePostRequest { ProfileId = john.Id, Content = "  Hello  " });

        Assert.Equal("Hello", created.Content);
        Assert.Equal("John Smith", created.AuthorName);
        Assert.Equal(TestDb.Now, created.DateTimePosted);
        Assert.Equal(1, db.Context.Posts.Count());
    }

    [Fact]
    public async Task CreateAsync_ThrowsWhenTheProfileDoesNotExist()
    {
        using var db = new TestDb();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            db.PostService.CreateAsync(new CreatePostRequest { ProfileId = 99, Content = "Hello" }));
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsWhenThePostDoesNotExist()
    {
        using var db = new TestDb();

        await Assert.ThrowsAsync<NotFoundException>(() => db.PostService.GetByIdAsync(1));
    }
}
