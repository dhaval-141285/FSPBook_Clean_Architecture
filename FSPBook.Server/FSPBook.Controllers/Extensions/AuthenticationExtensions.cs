// JWT (disabled for now) - see the note in Infrastructure/Auth/IJwtTokenGenerator.cs
// Needs the Microsoft.AspNetCore.Authentication.JwtBearer package and Infrastructure/Auth/JwtSettings.cs.

// using System.Text;
// using FSPBook.Infrastructure.Auth;
// using Microsoft.AspNetCore.Authentication.JwtBearer;
// using Microsoft.IdentityModel.Tokens;
//
// namespace FSPBook.Controllers.Extensions;
//
// public static class AuthenticationExtensions
// {
//     public const string AuthenticatedPolicy = "Authenticated";
//
//     public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
//     {
//         var jwt = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
//             ?? throw new InvalidOperationException("Missing 'Jwt' configuration section.");
//
//         if (string.IsNullOrWhiteSpace(jwt.SigningKey) || jwt.SigningKey.Length < 32)
//         {
//             throw new InvalidOperationException("Jwt:SigningKey must be at least 32 characters (use user-secrets).");
//         }
//
//         services
//             .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//             .AddJwtBearer(options =>
//             {
//                 options.TokenValidationParameters = new TokenValidationParameters
//                 {
//                     ValidateIssuer = true,
//                     ValidIssuer = jwt.Issuer,
//                     ValidateAudience = true,
//                     ValidAudience = jwt.Audience,
//                     ValidateIssuerSigningKey = true,
//                     IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
//                     ValidateLifetime = true,
//                     ClockSkew = TimeSpan.FromSeconds(30)
//                 };
//             });
//
//         // Authorization policies (use with [Authorize(Policy = AuthenticationExtensions.AuthenticatedPolicy)]).
//         services.AddAuthorizationBuilder()
//             .AddPolicy(AuthenticatedPolicy, policy => policy.RequireAuthenticatedUser());
//
//         return services;
//     }
// }
