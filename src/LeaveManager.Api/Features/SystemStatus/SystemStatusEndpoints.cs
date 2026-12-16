using System.Reflection;
using LeaveManager.Api.Data;
using LeaveManager.Contracts.SystemStatus;

namespace LeaveManager.Api.Features.SystemStatus;

/// <summary>The public system status: is the database reachable, and which version runs.</summary>
public static class SystemStatusEndpoints
{
    private static readonly string _version =
        typeof(SystemStatusEndpoints).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "0.0.0";

    public static IEndpointRouteBuilder MapSystemStatus(this IEndpointRouteBuilder app)
    {
        // Anonymous on purpose (spec 0001): the session spec keeps it so under its fallback policy.
        app.MapGet("/api/system/status", GetStatusAsync).AllowAnonymous();
        return app;
    }

    private static async Task<SystemStatusResponse> GetStatusAsync(LeaveManagerDbContext db, CancellationToken cancellationToken)
    {
        // A real attempt: CanConnectAsync opens the database and reports false on any failure,
        // without creating a missing database file.
        var reachable = await db.Database.CanConnectAsync(cancellationToken);
        return new SystemStatusResponse(reachable ? DatabaseState.Reachable : DatabaseState.Unreachable, _version);
    }
}
