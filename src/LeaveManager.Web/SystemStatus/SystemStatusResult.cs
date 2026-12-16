namespace LeaveManager.Web.SystemStatus;

/// <summary>What the status panel can show once the server has answered, or failed to.</summary>
public abstract record SystemStatusResult
{
    private SystemStatusResult()
    {
    }

    /// <summary>The server answered and its database is reachable.</summary>
    public sealed record Working(string Version) : SystemStatusResult;

    /// <summary>The server answered that it cannot reach its database.</summary>
    public sealed record DatabaseUnreachable : SystemStatusResult;

    /// <summary>No usable answer: no connection, no answer in time, or an unexpected one.</summary>
    public sealed record ServerUnreachable : SystemStatusResult;
}
