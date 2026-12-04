using System.Text.Json.Serialization;
using HYingAgent.Contracts.Management.Tasks.Models;
using HYingAgent.Contracts.Management.Users.Models;

namespace HYingAgent.Contracts.Management.Sessions.Models;

/// <summary>Represents a point-in-time session state, not a live execution handle.</summary>
/// <param name="Id">The session identifier.</param>
/// <param name="UserId">The owning user; ownership alone is not authorization.</param>
/// <param name="Name">The display name.</param>
/// <param name="Status">The session lifecycle state, not the outcome of its most recent task.</param>
/// <param name="CurrentTaskId">The associated current task, or null when none is associated.</param>
/// <param name="CreatedAt">The creation timestamp; local implementations use UTC.</param>
/// <param name="LastActiveAt">The latest recorded activity timestamp; local implementations use UTC.</param>
public sealed record SessionInfo(
    SessionId Id,
    [property: JsonRequired] UserId UserId,
    string Name,
    SessionStatus Status,
    TaskId? CurrentTaskId,
    DateTimeOffset CreatedAt,
    DateTimeOffset LastActiveAt);
