namespace LeaveManager.Api.Tests.SystemStatus;

/// <summary>The browser client is a separate app: only its configured origin may call the API (plan 0001, A-3).</summary>
[Trait("Category", "Integration")]
public sealed class CorsTests
{
    [Theory]
    [InlineData(ApiFactory.AllowedOrigin, true)]
    [InlineData("http://other.test", false)]
    public async Task GetStatus_FromOrigin_AllowsOnlyTheConfiguredOne(string origin, bool allowed)
    {
        using var database = new TemporaryDatabase();
        await using var factory = new ApiFactory(database.ConnectionString);
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/system/status");
        request.Headers.Add("Origin", origin);

        using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        var header = response.Headers.TryGetValues("Access-Control-Allow-Origin", out var values) ? values.Single() : null;
        Assert.Equal(allowed ? origin : null, header);
    }
}
