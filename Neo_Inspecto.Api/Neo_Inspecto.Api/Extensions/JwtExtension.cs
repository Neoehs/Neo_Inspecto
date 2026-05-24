using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Neo_Inspecto.Api.Extensions;

public static class JwtExtension
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAuthentication(
            JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(
                                    configuration["Jwt:Key"]!)),

                        ValidateIssuer = false,

                        ValidateAudience = false,

                        ValidateLifetime = true
                    };

                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();

                        context.Response.StatusCode = 401;

                        context.Response.ContentType =
                            "application/json";

                        await context.Response.WriteAsJsonAsync(
                            new
                            {
                                StatusCode = 401,
                                Message = "Unauthorized"
                            });
                    }
                };
            });

        return services;
    }
}