# FSPBook

A simple social network (posts, profiles, technology news), rebuilt from the original `Scenario(.Net Cloud)` portal
with **.NET 10** (clean architecture API) and **Angular 21**.

```
FSPBook/
├─ FSPBook.slnx                       Solution (open in Visual Studio 2022 17.14+ / 2026, or use `dotnet`)
├─ FSPBook.Server/
│  ├─ FSPBook.Domain/                 Entities (Profile, Post) + domain rules. No dependencies.
│  ├─ FSPBook.Infrastructure/         Data layer: repository interfaces + classes, IUnitOfWork, EF Core (in-memory DB),
│  │                                  seeding, thenewsapi.com client + cache (INewsFeed). Depends on Domain.
│  ├─ FSPBook.Application/            Business layer: service interfaces + classes (PostService, ProfileService, NewsService),
│  │                                  DTOs. Injects the Infrastructure repositories. Depends on Infrastructure (and Domain).
│  ├─ FSPBook.Controllers/            ASP.NET Core Web API host: controllers inject the Application services; CORS,
│  │                                  rate limiting, versioning, Swagger. Depends on Application.
│  └─ FSPBook.Tests/                  xUnit tests
└─ FSPBook.Client/                    Angular 21 app (standalone components, signals, zoneless)
```

Dependency direction: `Controllers -> Application -> Infrastructure -> Domain`.
Controllers inject `IPostService` / `IProfileService` / `INewsService`; the services inject `IPostRepository` /
`IProfileRepository` / `IUnitOfWork` / `INewsFeed`, which are defined and implemented in Infrastructure.
`AddApplication(configuration)` registers the Application services and calls `AddInfrastructure(configuration)`.

## Run the API

Requirements: .NET 10 SDK.

```powershell
cd FSPBook.Server\FSPBook.Controllers
dotnet user-secrets set "NewsApi:ApiToken" "<your thenewsapi.com token>"   # optional - without it the news box shows a message
dotnet run --launch-profile https
```

- Swagger UI (Development only): https://localhost:7180/swagger
- Health check: https://localhost:7180/health

| Method | Route | Description |
|---|---|---|
| GET | `/api/v1/posts?page=1&pageSize=10` | Posts, newest first, paged |
| GET | `/api/v1/posts/{id}` | One post |
| POST | `/api/v1/posts` | Create a post `{ "profileId": 1, "content": "..." }` (rate limited more strictly) |
| GET | `/api/v1/profiles` | All profiles |
| GET | `/api/v1/profiles/{id}` | One profile with their posts |
| GET | `/api/v1/news/technology` | 5 technology headlines (cached 10 minutes) |

Configuration lives in `FSPBook.Controllers/appsettings.json`:
`Cors:AllowedOrigins`, `RateLimiting`, `NewsApi` (`BaseUrl`, `ApiToken`, `TimeoutSeconds`, `CacheMinutes`) and `Jwt`.

## Run the client

Requirements: Node.js 20.19+ / 22.12+ / 24+.

```powershell
cd FSPBook.Client
npm install
npm start          # http://localhost:4200
```

The development API address is in `src/environments/environment.development.ts`
(`https://localhost:7180/api/v1`). Change `src/environments/environment.ts` for production.

## Tests

```powershell
dotnet test FSPBook.slnx
```

`FSPBook.Server/FSPBook.Tests` (xUnit) covers the domain rules (`Post`), the application services (`PostService`: newest-first,
ten per page, paging limits, create; `ProfileService`: a profile's own posts only; `NewsService` mapping), `PagedResult`, and the news client
(request parameters, the free-plan 3-per-page fallback, missing token). The services are tested against the real repositories
on an EF Core in-memory database.

## Pages (Angular client)

| Route | Page |
|---|---|
| `/` | Home: latest posts, ten per page with Newer/Older paging, technology news sidebar |
| `/people` | Directory of everyone; each card links to the profile |
| `/profile/:id` | Name, job title and the person's posts, newest first |
| `/create` | Create a post on behalf of any profile |

Author names and avatars in every post link to the author's profile; each post also has a visible **View profile** link.

## Cross-cutting features

- **CORS** - policy `FSPBookClient`, origins from `Cors:AllowedOrigins` (default `http://localhost:4200`).
- **Rate limiting** - global fixed window per client IP (100 requests / 60 s) plus a stricter `write` policy (10 / 60 s) on `POST /posts`. Returns `429` + `Retry-After`.
- **API versioning** - URL segment (`/api/v1/...`), default v1, `api-supported-versions` response header.
- **Swagger** - one document per API version, registered and exposed **only in Development**.
- **Errors** - RFC 7807 problem details for 400/404/429/500 through a global exception handler.

## JWT authentication (written but commented out)

Nothing is protected right now. To switch it on, uncomment the code marked `JWT`:

1. `Directory.Packages.props` + `FSPBook.Controllers.csproj` + `FSPBook.Infrastructure.csproj` (package references)
2. `Infrastructure/Auth/IJwtTokenGenerator.cs`
3. `Infrastructure/Auth/JwtSettings.cs`, `Infrastructure/Auth/JwtTokenGenerator.cs` and the two lines in `Infrastructure/DependencyInjection.cs`
4. `Controllers/Extensions/AuthenticationExtensions.cs`, `Controllers/V1/AuthController.cs`, the Swagger bearer block in `SwaggerExtensions.cs`
5. `Program.cs`: `AddJwtAuthentication`, `UseAuthentication`, `UseAuthorization`
6. `[Authorize]` on the endpoints you want to protect
7. Set `Jwt:SigningKey` (32+ characters) with `dotnet user-secrets` - never commit it
8. Client: `core/interceptors/auth.interceptor.ts` and `withInterceptors([authInterceptor])` in `app.config.ts`

## Notes

- Data is stored in an EF Core **in-memory** database (as in the original) and is re-seeded on every start.
- The news API token is sent as a query-string parameter by thenewsapi.com, so `System.Net.Http.HttpClient` logging is kept at `Warning` to avoid logging it.
