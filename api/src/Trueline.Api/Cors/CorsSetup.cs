namespace Trueline.Api.Cors;

/// <summary>
/// Lets the Expo web build call the API from another origin. Allowed origins come from
/// configuration (<c>Cors:AllowedOrigins</c>); with none configured, no cross-origin calls are allowed.
/// </summary>
public static class CorsSetup
{
    public static IServiceCollection AddAppCors(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        services.AddCors(options => options.AddDefaultPolicy(policy => policy
            .WithOrigins(origins)
            .WithMethods(HttpMethods.Get)
            .AllowAnyHeader()));

        return services;
    }
}
