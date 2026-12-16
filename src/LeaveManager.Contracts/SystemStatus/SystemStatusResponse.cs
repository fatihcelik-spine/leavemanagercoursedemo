namespace LeaveManager.Contracts.SystemStatus;

/// <summary>The public system status: the database state and the application version, nothing else.</summary>
public sealed record SystemStatusResponse(DatabaseState Database, string Version);
