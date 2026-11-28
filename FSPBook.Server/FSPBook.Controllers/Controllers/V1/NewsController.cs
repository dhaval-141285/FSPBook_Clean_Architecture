using Asp.Versioning;
using FSPBook.Application.News;
using Microsoft.AspNetCore.Mvc;

namespace FSPBook.Controllers.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class NewsController(INewsService newsService) : ControllerBase
{
    /// <summary>
    /// Gets the five most recent technology headlines. Always returns 200: when the news provider is
    /// unavailable <c>succeeded</c> is false and <c>error</c> explains why, so the client can show a friendly message.
    /// </summary>
    [HttpGet("technology")]
    [ProducesResponseType(typeof(NewsFeedDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<NewsFeedDto>> GetTechnology(CancellationToken cancellationToken)
    {
        return Ok(await newsService.GetTechnologyHeadlinesAsync(cancellationToken));
    }
}
