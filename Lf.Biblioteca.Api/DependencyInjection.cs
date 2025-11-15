using Lf.Library.Application;
using Lf.Biblioteca.Api.Middlewares;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;

namespace Lf.Biblioteca.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPresentation(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddEnvironmentSystem();
            services.AddControllers();
            services.AddHttpClient();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Name = "Authorization",
                    Description = "Bearer Authentication with JWT Token",
                    Type = SecuritySchemeType.Http
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Id = "Bearer",
                                Type = ReferenceType.SecurityScheme
                            }
                        },
                        new List<string>()
                    }
                });
            });

            services.AddScoped<IAuthorizationMiddlewareResultHandler, AuthenticationMiddlewareHandlerWeb>();

            services.AddCors(policyBuilder =>
               policyBuilder.AddDefaultPolicy(policy =>
                   policy
                    .WithOrigins(configuration.GetSection("AllowedHosts").Value ?? "*")
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowAnyOrigin()
               )
            );

            return services;
        }
    }
}
