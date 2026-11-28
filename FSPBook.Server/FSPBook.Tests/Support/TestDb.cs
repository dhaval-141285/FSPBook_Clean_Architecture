using FSPBook.Application.Posts;
using FSPBook.Application.Profiles;
using FSPBook.Domain.Entities;
using FSPBook.Infrastructure.Persistence;
using FSPBook.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FSPBook.Tests.Support;

/// <summary>Fresh in-memory database plus the real repositories/services wired on top of it.</summary>
internal sealed class TestDb : IDisposable
{
    public static readonly DateTimeOffset Now = new(2026, 11, 28, 12, 0, 0, TimeSpan.Zero);

    public TestDb()
    {
        Context = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

        var posts = new PostRepository(Context);
        var profiles = new ProfileRepository(Context);

        PostService = new PostService(posts, profiles, new UnitOfWork(Context), new FixedTimeProvider(Now));
        ProfileService = new ProfileService(profiles, posts);
    }

    public AppDbContext Context { get; }
    public PostService PostService { get; }
    public ProfileService ProfileService { get; }

    public async Task<Profile> AddProfileAsync(string firstName = "Jane", string lastName = "Doe", string jobTitle = "Developer")
    {
        var profile = Profile.Create(firstName, lastName, jobTitle);
        Context.Profiles.Add(profile);
        await Context.SaveChangesAsync();
        return profile;
    }

    public async Task AddPostAsync(Profile author, string content, DateTimeOffset postedAt)
    {
        Context.Posts.Add(Post.Create(author.Id, content, postedAt));
        await Context.SaveChangesAsync();
    }

    public void Dispose() => Context.Dispose();

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
