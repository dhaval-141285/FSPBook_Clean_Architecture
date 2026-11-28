using FSPBook.Infrastructure.Persistence;
using FSPBook.Infrastructure.Persistence.Repositories;
using FSPBook.Application.Common;
using FSPBook.Domain.Entities;

namespace FSPBook.Application.Posts;

public sealed class PostService(
    IPostRepository posts,
    IProfileRepository profiles,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IPostService
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 50;

    public async Task<PagedResult<PostDto>> GetPostsAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = pageSize < 1 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);

        var (items, totalCount) = await posts.GetPagedAsync(page, pageSize, cancellationToken);
        return new PagedResult<PostDto>(items.Select(post => post.ToDto()).ToList(), page, pageSize, totalCount);
    }

    public async Task<PostDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var post = await posts.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Post), id);

        return post.ToDto();
    }

    public async Task<PostDto> CreateAsync(CreatePostRequest request, CancellationToken cancellationToken = default)
    {
        var author = await profiles.GetByIdAsync(request.ProfileId, cancellationToken)
            ?? throw new NotFoundException(nameof(Profile), request.ProfileId);

        var post = Post.Create(author.Id, request.Content, clock.GetUtcNow());

        await posts.AddAsync(post, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new PostDto(post.Id, post.Content, post.DateTimePosted, author.Id, author.FullName);
    }
}
