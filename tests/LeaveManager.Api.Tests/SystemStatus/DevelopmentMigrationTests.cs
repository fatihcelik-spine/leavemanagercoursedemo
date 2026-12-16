using System.Net.Http.Json;
using LeaveManager.Api.Data;
using LeaveManager.Contracts.SystemStatus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LeaveManager.Api.Tests.SystemStatus;

[Trait("Category", "Integration")]
public sealed class DevelopmentMigrationTests
{
    // AC-7
    [Fact]
    public async Task Startup_InDevelopmentWithoutDatabase_CreatesItFromMigrations()
    {
        using var database = new TemporaryDatabase();
        Assert.False(File.Exists(database.FilePath));
        await using var factory = new ApiFactory(database.ConnectionString, environment: "Development");

        using var client = factory.CreateClient(); // starts the app
        var status = await client.GetFromJsonAsync<SystemStatusResponse>("/api/system/status", TestContext.Current.CancellationToken);

        Assert.True(File.Exists(database.FilePath));
        Assert.Equal(DatabaseState.Reachable, status?.Database);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LeaveManagerDbContext>();
        Assert.Equal(db.Database.GetMigrations(), await db.Database.GetAppliedMigrationsAsync(TestContext.Current.CancellationToken));
        Assert.NotEmpty(db.Database.GetMigrations());
    }
}
