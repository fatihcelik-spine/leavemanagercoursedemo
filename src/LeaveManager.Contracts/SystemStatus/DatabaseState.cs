using System.Text.Json.Serialization;

namespace LeaveManager.Contracts.SystemStatus;

/// <summary>Whether the server could reach its database. Travels as a string on the wire.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<DatabaseState>))]
public enum DatabaseState
{
    Reachable,
    Unreachable,
}
