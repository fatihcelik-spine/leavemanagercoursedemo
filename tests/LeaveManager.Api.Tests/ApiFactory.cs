using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace LeaveManager.Api.Tests;

/// <summary>
/// The API under test with its own database. The environment is "Testing", never Development, so no
/// test migrates a database it did not ask for (plan 0001, A-1); a test that needs Development says so.
/// </summary>
public sealed class ApiFactory(string connectionString, string environment = "Testing") : WebApplicationFactory<Program>
{
    public const string AllowedOrigin = "http://web.test";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(environment);
        builder.UseSetting("ConnectionStrings:LeaveManager", connectionString);
        builder.UseSetting("Cors:AllowedOrigins:0", AllowedOrigin);
    }
}

/// <summary>A SQLite database file of the test's own in the temp directory, deleted with its WAL files.</summary>
internal sealed class TemporaryDatabase : IDisposable
{
    public string FilePath { get; } = Path.Combine(Path.GetTempPath(), $"leavemanager-test-{Guid.NewGuid():N}.db");

    public string ConnectionString => $"Data Source={FilePath}";

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        foreach (var file in new[] { FilePath, FilePath + "-wal", FilePath + "-shm" })
        {
            File.Delete(file);
        }
    }
}
