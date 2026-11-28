using Asp.Versioning;
using FSPBook.Application.Profiles;
using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Authorization; // JWT (disabled for now)

namespace FSPBook.Controllers.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class ProfilesController(IProfileService profiles) : ControllerBase
{
    /// <summary>Lists all profiles.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProfileDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProfileDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await profiles.GetAllAsync(cancellationToken));
    }

    /// <summary>Gets one profile with all of their posts (newest first).</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProfileDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProfileDetailsDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await profiles.GetByIdAsync(id, cancellationToken));
    }
}
