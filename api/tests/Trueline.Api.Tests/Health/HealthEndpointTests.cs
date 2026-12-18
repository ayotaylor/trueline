using System.Net;
using System.Net.Http.Json;
using Trueline.Api.Health;
using Trueline.Api.Tests.Infrastructure;

namespace Trueline.Api.Tests.Health;

public sealed class HealthEndpointTests(PostgresFixture postgres)
{
    // Port 1 is reserved and never has Postgres listening; fail fast instead of waiting.
    private const string UnreachableDatabase =
        "Host=127.0.0.1;Port=1;Database=none;Username=none;Password=none;Timeout=2";

    [Fact]
    public async Task Health_returns_ok_when_database_is_reachable()
    {
        await using var factory = new TruelineApiFactory(postgres.ConnectionString);
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<HealthResponse>(TestContext.Current.CancellationToken);
        Assert.Equal(new HealthResponse("ok", "ok"), body);
    }

    [Fact]
    public async Task Health_returns_503_when_database_is_unreachable()
    {
        await using var factory = new TruelineApiFactory(UnreachableDatabase);
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<HealthResponse>(TestContext.Current.CancellationToken);
        Assert.Equal(new HealthResponse("degraded", "unavailable"), body);
    }

    [Fact]
    public async Task Health_uses_camelCase_json()
    {
        await using var factory = new TruelineApiFactory(postgres.ConnectionString);
        using var client = factory.CreateClient();

        var json = await client.GetStringAsync("/health", TestContext.Current.CancellationToken);

        Assert.Equal("""{"status":"ok","database":"ok"}""", json);
    }
}
