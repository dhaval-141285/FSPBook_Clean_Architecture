using System.ComponentModel.DataAnnotations;
using FSPBook.Domain.Entities;

namespace FSPBook.Application.Posts;

public sealed class CreatePostRequest
{
    /// <summary>The profile the post is created on behalf of.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Choose a person to post on behalf of")]
    public int ProfileId { get; init; }

    /// <summary>The text of the post.</summary>
    [Required(ErrorMessage = "Write a post")]
    [StringLength(Post.MaxContentLength, MinimumLength = 1, ErrorMessage = "A post must be between 1 and 2000 characters")]
    public string Content { get; init; } = string.Empty;
}
