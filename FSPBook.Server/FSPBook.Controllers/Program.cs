using FSPBook.Application;
using FSPBook.Controllers.Extensions;
using FSPBook.Controllers.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ---- Layers (Controllers -> Application -> Infrastructure -> Domain) ----
builder.Services.AddApplication(builder.Configuration);   // also registers Infrastructure (repositories, news client)

// ---- Web API ----
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddHealthChecks();

builder.Services.AddApiVersioningSupport();
builder.Services.AddCorsPolicy(builder.Configuration);
builder.Services.AddRateLimiting(builder.Configuration);

// JWT (disabled for now - the solution does not use authentication yet):
// builder.Services.AddJwtAuthentication(builder.Configuration);

// Swagger is only registered for the Development environment.
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddSwaggerDocumentation();
}

var app = builder.Build();

await app.Services.InitialiseApplicationAsync();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerDocumentation();
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseCors(CorsExtensions.PolicyName);
app.UseRateLimiter();

// JWT (disabled for now):
// app.UseAuthentication();
// app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

// Makes the entry point visible to integration tests (WebApplicationFactory<Program>).
public partial class Program;
