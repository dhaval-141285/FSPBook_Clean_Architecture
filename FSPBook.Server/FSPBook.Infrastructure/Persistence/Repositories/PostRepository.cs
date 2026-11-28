using FSPBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FSPBook.Infrastructure.Persistence.Repositories;

internal sealed class PostRepository(AppDbContext context) : IPostRepository
{
    public async Task<(IReadOnlyList<Post> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = context.Posts.AsNoTracking();
        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Include(post => post.Author)
            .OrderByDescending(post => post.DateTimePosted)
            .ThenByDescending(post => post.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<Post>> GetByAuthorAsync(int authorId, CancellationToken cancellationToken = default)
    {
        return await context.Posts.AsNoTracking()
            .Where(post => post.AuthorId == authorId)
            .OrderByDescending(post => post.DateTimePosted)
            .ThenByDescending(post => post.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<Post?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return context.Posts.AsNoTracking()
            .Include(post => post.Author)
            .FirstOrDefaultAsync(post => post.Id == id, cancellationToken);
    }

    public async Task AddAsync(Post post, CancellationToken cancellationToken = default)
    {
        await context.Posts.AddAsync(post, cancellationToken);
    }
}
