// JWT (disabled for now) - see the note in Infrastructure/Auth/IJwtTokenGenerator.cs
// Demo endpoint that issues a token for an existing profile. There is no password/user store yet,
// so replace the "TODO" with a real credential check before using it anywhere but local development.

// using Asp.Versioning;
// using FSPBook.Infrastructure.Auth;
// using FSPBook.Application.Profiles;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
//
// namespace FSPBook.Controllers.Controllers.V1;
//
// public sealed record LoginRequest(int ProfileId);
//
// public sealed record TokenResponse(string AccessToken, string TokenType, int ExpiresInMinutes);
//
// [ApiController]
// [ApiVersion("1.0")]
// [Route("api/v{version:apiVersion}/[controller]")]
// public class AuthController(IProfileService profiles, IJwtTokenGenerator tokens) : ControllerBase
// {
//     [AllowAnonymous]
//     [HttpPost("token")]
//     [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
//     [ProducesResponseType(StatusCodes.Status404NotFound)]
//     public async Task<ActionResult<TokenResponse>> CreateToken(LoginRequest request, CancellationToken cancellationToken)
//     {
//         // TODO: validate real credentials here (password, external identity provider, ...).
//         var profile = await profiles.GetByIdAsync(request.ProfileId, cancellationToken);
//         var token = tokens.Generate(profile.Id, profile.FullName);
//         return Ok(new TokenResponse(token, "Bearer", 60));
//     }
//
//     // Example of an authorization-protected endpoint:
//     // [Authorize]
//     // [HttpGet("me")]
//     // public IActionResult Me() => Ok(User.Claims.Select(c => new { c.Type, c.Value }));
// }
