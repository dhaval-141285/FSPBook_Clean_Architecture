using System.Reflection;
using Asp.Versioning.ApiExplorer;
using FSPBook.Controllers.Swagger;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace FSPBook.Controllers.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();

        services.AddSwaggerGen(options =>
        {
            // Show the XML comments of the controllers and DTOs.
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }

            // JWT (disabled for now) - adds the "Authorize" button to Swagger UI:
            // options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            // {
            //     Name = "Authorization",
            //     Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            //     Scheme = "bearer",
            //     BearerFormat = "JWT",
            //     In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            //     Description = "Paste the JWT access token (without the 'Bearer ' prefix)."
            // });
            // options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
            // {
            //     {
            //         new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            //         {
            //             Reference = new Microsoft.OpenApi.Models.OpenApiReference
            //             {
            //                 Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
            //                 Id = "Bearer"
            //             }
            //         },
            //         Array.Empty<string>()
            //     }
            // });
        });

        return services;
    }

    public static WebApplication UseSwaggerDocumentation(this WebApplication app)
    {
        var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            foreach (var description in provider.ApiVersionDescriptions.Reverse())
            {
                options.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json", description.GroupName.ToUpperInvariant());
            }
        });

        return app;
    }
}
