// ---------------------------------------------------------------------------
// JWT (disabled for now - the solution does not use authentication yet).
// To enable: uncomment this file, Infrastructure/Auth/* (JwtSettings, JwtTokenGenerator), Controllers/Extensions/AuthenticationExtensions.cs,
// Controllers/Controllers/V1/AuthController.cs, the package lines in the csproj / Directory.Packages.props,
// the lines marked "JWT" in Program.cs and the [Authorize] attributes on the controllers.
// ---------------------------------------------------------------------------

// namespace FSPBook.Infrastructure.Auth;
//
// public interface IJwtTokenGenerator
// {
//     /// <summary>Creates a signed access token for a profile.</summary>
//     string Generate(int profileId, string fullName);
// }
