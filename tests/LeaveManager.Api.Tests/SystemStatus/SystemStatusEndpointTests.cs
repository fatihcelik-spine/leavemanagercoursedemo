using System.Net;
using System.Text.Json;
using LeaveManager.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LeaveManager.Api.Tests.SystemStatus;

[Trait("Category", "Integration")]
public sealed class SystemStatusEndpointTests
{
    // AC-1
    [Fact]
    public async Task GetStatus_DatabaseReachable_ReturnsReachableAndVersion()
    {
        using var database = new TemporaryDatabase();
        await using var factory = new ApiFactory(database.ConnectionString);
        using (var scope = factory.Services.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<LeaveManagerDbContext>().Database.MigrateAsync(TestContext.Current.CancellationToken);
        }

        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/api/system/status", TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode); // no credentials sent
        Assert.Contains("\"database\":\"Reachable\"", body, StringComparison.Ordinal);
        Assert.Matches(@"^\d+\.\d+\.\d+$", Properties(body)["version"]);
    }

    // AC-2
    [Fact]
    public async Task GetStatus_DatabaseUnreachable_ReturnsUnreachableWithoutInternals()
    {
        var missingDirectory = Path.Combine(Path.GetTempPath(), $"leavemanager-missing-{Guid.NewGuid():N}");
        var databasePath = Path.Combine(missingDirectory, "leavemanager.db");
        await using var factory = new ApiFactory($"Data Source={databasePath}");

        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/api/system/status", TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var properties = Properties(body);
        Assert.Equal(["database", "version"], properties.Keys.Order(StringComparer.Ordinal));
        Assert.Equal("Unreachable", properties["database"]);
        Assert.Matches(@"^\d+\.\d+\.\d+$", properties["version"]);
        foreach (var leak in new[] { "Data Source", databasePath, missingDirectory, "Exception", "Sqlite", "LeaveManager." })
        {
            Assert.DoesNotContain(leak, body, StringComparison.OrdinalIgnoreCase);
        }

        Assert.False(Directory.Exists(missingDirectory)); // the status query creates nothing
    }

    private static Dictionary<string, string> Properties(string json) =>
        JsonDocument.Parse(json).RootElement.EnumerateObject().ToDictionary(property => property.Name, property => property.Value.ToString());
}
