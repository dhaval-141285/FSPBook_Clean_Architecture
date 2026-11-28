using FSPBook.Application.Common;
using FSPBook.Tests.Support;

namespace FSPBook.Tests.Application;

public class ProfileServiceTests
{
    [Fact]
    public async Task GetByIdAsync_ReturnsOnlyThatProfilesPostsNewestFirst()
    {
        using var db = new TestDb();
        var jane = await db.AddProfileAsync("Jane", "Doe", "Developer");
        var john = await db.AddProfileAsync("John", "Smith", "Consultant");
        await db.AddPostAsync(jane, "Older", new DateTimeOffset(2026, 1, 1, 9, 0, 0, TimeSpan.Zero));
        await db.AddPostAsync(john, "Not Jane's", new DateTimeOffset(2026, 1, 2, 9, 0, 0, TimeSpan.Zero));
        await db.AddPostAsync(jane, "Newer", new DateTimeOffset(2026, 1, 3, 9, 0, 0, TimeSpan.Zero));

        var profile = await db.ProfileService.GetByIdAsync(jane.Id);

        Assert.Equal("Jane Doe", profile.FullName);
        Assert.Equal("Developer", profile.JobTitle);
        Assert.Equal(["Newer", "Older"], profile.Posts.Select(post => post.Content).ToArray());
        Assert.All(profile.Posts, post => Assert.Equal("Jane Doe", post.AuthorName));
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsWhenTheProfileDoesNotExist()
    {
        using var db = new TestDb();

        await Assert.ThrowsAsync<NotFoundException>(() => db.ProfileService.GetByIdAsync(42));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsProfilesSortedByName()
    {
        using var db = new TestDb();
        await db.AddProfileAsync("Pete", "Jackson");
        await db.AddProfileAsync("Jane", "Doe");

        var profiles = await db.ProfileService.GetAllAsync();

        Assert.Equal(["Jane Doe", "Pete Jackson"], profiles.Select(profile => profile.FullName).ToArray());
    }
}
