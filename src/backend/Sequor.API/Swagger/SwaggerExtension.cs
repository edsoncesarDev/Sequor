using Microsoft.OpenApi;

namespace Sequor.API.Swagger;

public static class SwaggerExtension
{
    public static IServiceCollection AddSwagger(this IServiceCollection services)
    {
        const string AUTHENTICATION_TYPE = "Bearer";

        services.AddSwaggerGen(options =>
        {
            var securityScheme = new OpenApiSecurityScheme
            {
                Description = @"JWT Authorization header using the Bearer scheme.
                      Enter 'Bearer' [space] and then your token in the text input below.
                      Example: 'Bearer 12345abcdef'",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = AUTHENTICATION_TYPE,
                BearerFormat = "JWT"
            };

            options.AddSecurityDefinition(AUTHENTICATION_TYPE, securityScheme);

            options.AddSecurityRequirement((options) =>
            {
                var requirement = new OpenApiSecurityRequirement();
                var schemeRef = new OpenApiSecuritySchemeReference(AUTHENTICATION_TYPE, options);
                requirement.Add(schemeRef, []);
                return requirement;
            });

        });

        return services;
    }
}
