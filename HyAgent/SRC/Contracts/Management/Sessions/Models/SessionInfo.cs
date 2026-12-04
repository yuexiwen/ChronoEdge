using System.Text.Json.Serialization;
using HyAgent.Contracts.Management.Tasks.Models;
using HyAgent.Contracts.Management.Users.Models;

namespace HyAgent.Contracts.Management.Sessions.Models;

public sealed record SessionInfo(
    SessionId Id,
    [property: JsonRequired] UserId UserId,
    string Name,
    SessionStatus Status,
    TaskId? CurrentTaskId,
    DateTimeOffset CreatedAt,
    DateTimeOffset LastActiveAt);
