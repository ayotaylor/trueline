using Trueline.Api.Tests.Infrastructure;

namespace Trueline.Api.Tests.Cors;

public sealed class CorsTests(PostgresFixture postgres)
{
    private const string AllowedOrigin = "http://localhost:8081";

    [Fact]
    public async Task Configured_origin_is_allowed()
    {
        var response = await GetHealthFrom(AllowedOrigin);

        Assert.True(response.Headers.TryGetValues("Access-Control-Allow-Origin", out var values));
        Assert.Equal(AllowedOrigin, Assert.Single(values));
    }

    [Fact]
    public async Task Other_origins_are_not_allowed()
    {
        var response = await GetHealthFrom("https://example.com");

        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    private async Task<HttpResponseMessage> GetHealthFrom(string origin)
    {
        await using var factory = new TruelineApiFactory(
            postgres.ConnectionString,
            new Dictionary<string, string?> { ["Cors:AllowedOrigins:0"] = AllowedOrigin });
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        request.Headers.Add("Origin", origin);

        return await client.SendAsync(request, TestContext.Current.CancellationToken);
    }
}
