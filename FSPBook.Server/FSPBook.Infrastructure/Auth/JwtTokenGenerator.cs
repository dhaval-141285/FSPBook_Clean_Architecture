// JWT (disabled for now) - see the note in Infrastructure/Auth/IJwtTokenGenerator.cs
// Needs the Microsoft.IdentityModel.JsonWebTokens package.

// using System.Security.Claims;
// using System.Text;
// using Microsoft.Extensions.Options;
// using Microsoft.IdentityModel.JsonWebTokens;
// using Microsoft.IdentityModel.Tokens;
//
// namespace FSPBook.Infrastructure.Auth;
//
// internal sealed class JwtTokenGenerator(IOptions<JwtSettings> options, TimeProvider clock) : IJwtTokenGenerator
// {
//     public string Generate(int profileId, string fullName)
//     {
//         var settings = options.Value;
//         var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey));
//
//         var descriptor = new SecurityTokenDescriptor
//         {
//             Subject = new ClaimsIdentity(
//             [
//                 new Claim(JwtRegisteredClaimNames.Sub, profileId.ToString()),
//                 new Claim(JwtRegisteredClaimNames.Name, fullName)
//             ]),
//             Issuer = settings.Issuer,
//             Audience = settings.Audience,
//             Expires = clock.GetUtcNow().UtcDateTime.AddMinutes(settings.ExpiryMinutes),
//             SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
//         };
//
//         return new JsonWebTokenHandler().CreateToken(descriptor);
//     }
// }
