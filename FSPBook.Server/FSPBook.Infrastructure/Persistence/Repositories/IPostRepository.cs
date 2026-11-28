using FSPBook.Domain.Entities;

namespace FSPBook.Infrastructure.Persistence.Repositories;

public interface IPostRepository
{
    /// <summary>Returns one page of posts (newest first, author loaded) and the total number of posts.</summary>
    Task<(IReadOnlyList<Post> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Returns every post written by one author, newest first.</summary>
    Task<IReadOnlyList<Post>> GetByAuthorAsync(int authorId, CancellationToken cancellationToken = default);

    /// <summary>Returns a single post with its author loaded.</summary>
    Task<Post?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Post post, CancellationToken cancellationToken = default);
}
