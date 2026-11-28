using FSPBook.Application.Common;

namespace FSPBook.Application.Posts;

public interface IPostService
{
    Task<PagedResult<PostDto>> GetPostsAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    Task<PostDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<PostDto> CreateAsync(CreatePostRequest request, CancellationToken cancellationToken = default);
}
