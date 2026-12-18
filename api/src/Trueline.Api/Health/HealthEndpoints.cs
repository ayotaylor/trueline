using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Trueline.Infrastructure.Persistence;

namespace Trueline.Api.Health;

public sealed record HealthResponse(string Status, string Database);

public static class HealthEndpoints
{
    private const string DatabaseCheck = "database";

    public static IServiceCollection AddHealth(this IServiceCollection services)
    {
        services.AddHealthChecks().AddDbContextCheck<AppDbContext>(DatabaseCheck);
        return services;
    }

    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/health", GetHealth)
            .WithName("GetHealth")
            .WithTags("Health")
            .Produces<HealthResponse>(StatusCodes.Status503ServiceUnavailable);

        return app;
    }

    private static async Task<Results<Ok<HealthResponse>, JsonHttpResult<HealthResponse>>> GetHealth(
        HealthCheckService healthChecks,
        CancellationToken cancellationToken)
    {
        var report = await healthChecks.CheckHealthAsync(cancellationToken);
        var databaseOk = report.Entries.TryGetValue(DatabaseCheck, out var entry)
            && entry.Status == HealthStatus.Healthy;

        return databaseOk
            ? TypedResults.Ok(new HealthResponse("ok", "ok"))
            : TypedResults.Json(
                new HealthResponse("degraded", "unavailable"),
                statusCode: StatusCodes.Status503ServiceUnavailable);
    }
}
