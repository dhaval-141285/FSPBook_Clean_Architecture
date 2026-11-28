using Asp.Versioning;
using FSPBook.Application.Common;
using FSPBook.Application.Posts;
using FSPBook.Controllers.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
// using Microsoft.AspNetCore.Authorization; // JWT (disabled for now)

namespace FSPBook.Controllers.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class PostsController(IPostService posts) : ControllerBase
{
    /// <summary>Gets posts, newest first, one page at a time.</summary>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="pageSize">Posts per page (default 10, maximum 50).</param>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PostDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<PostDto>>> GetPosts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = PostService.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        return Ok(await posts.GetPostsAsync(page, pageSize, cancellationToken));
    }

    /// <summary>Gets a single post.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PostDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PostDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await posts.GetByIdAsync(id, cancellationToken));
    }

    /// <summary>Creates a post on behalf of a profile.</summary>
    // [Authorize] // JWT (disabled for now)
    [HttpPost]
    [EnableRateLimiting(RateLimitingExtensions.WritePolicy)]
    [ProducesResponseType(typeof(PostDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<PostDto>> Create([FromBody] CreatePostRequest request, CancellationToken cancellationToken)
    {
        var created = await posts.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
