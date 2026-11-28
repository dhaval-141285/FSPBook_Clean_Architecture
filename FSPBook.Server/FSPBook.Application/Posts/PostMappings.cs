using FSPBook.Domain.Entities;

namespace FSPBook.Application.Posts;

internal static class PostMappings
{
    /// <summary>Maps a post whose <see cref="Post.Author"/> has been loaded.</summary>
    public static PostDto ToDto(this Post post) =>
        new(post.Id, post.Content, post.DateTimePosted, post.AuthorId, post.Author.FullName);
}
