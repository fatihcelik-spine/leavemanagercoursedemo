using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using LeaveManager.Contracts.SystemStatus;

namespace LeaveManager.Web.SystemStatus;

/// <summary>Asks the server for its status and reduces every failure to one outcome.</summary>
public sealed class SystemStatusClient(HttpClient http, TimeProvider timeProvider)
{
    /// <summary>No answer within this time counts as an unreachable server (spec 0001).</summary>
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    public async Task<SystemStatusResult> GetAsync()
    {
        using var timeout = new CancellationTokenSource(Timeout, timeProvider);
        try
        {
            using var response = await http.GetAsync("api/system/status", timeout.Token);
            if (response.StatusCode != HttpStatusCode.OK)
            {
                return new SystemStatusResult.ServerUnreachable();
            }

            var status = await response.Content.ReadFromJsonAsync<SystemStatusResponse>(timeout.Token);
            return status switch
            {
                { Database: DatabaseState.Reachable, Version: { Length: > 0 } version } => new SystemStatusResult.Working(version),
                { Database: DatabaseState.Unreachable } => new SystemStatusResult.DatabaseUnreachable(),
                _ => new SystemStatusResult.ServerUnreachable(),
            };
        }
        catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException or JsonException or NotSupportedException)
        {
            return new SystemStatusResult.ServerUnreachable();
        }
    }
}
