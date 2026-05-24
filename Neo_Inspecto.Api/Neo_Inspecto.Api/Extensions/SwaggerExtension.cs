using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;

namespace Neo_Inspecto.Api.Extensions;

public static class SwaggerExtension
{
    public static IServiceCollection AddSwaggerDocumentation(
        this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(
                "v1",
                new OpenApiInfo
                {
                    Title = "Neo Inspecto API",

                    Version = "v1",

                    Description =
                        "Neo Inspecto API developed using ASP.NET Core 10.0, Dapper, JWT Authentication, Hangfire, and Clean Architecture.",

                    Contact = new OpenApiContact
                    {
                        Name = "Developer - Gobicsk",
                        Email = "gobinath.r@ardhas.com"
                    }
                });

            options.AddSecurityDefinition(
                "Bearer",
                new OpenApiSecurityScheme
                {
                    Name = "Authorization",

                    Type = SecuritySchemeType.Http,

                    Scheme = "bearer",

                    BearerFormat = "JWT",

                    In = ParameterLocation.Header,

                    Description =
                        "Enter JWT Token"
                });

            options.AddSecurityRequirement(
                new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference =
                                new OpenApiReference
                                {
                                    Type =
                                        ReferenceType.SecurityScheme,

                                    Id = "Bearer"
                                }
                        },

                        Array.Empty<string>()
                    }
                });
        });

        return services;
    }
}