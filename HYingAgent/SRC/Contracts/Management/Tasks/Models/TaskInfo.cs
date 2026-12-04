using HYingAgent.Contracts.Management.Sessions.Models;

namespace HYingAgent.Contracts.Management.Tasks.Models;

/// <summary>Represents a snapshot of a business task's lifecycle.</summary>
/// <param name="Id">The business task identifier, not a .NET asynchronous task identifier.</param>
/// <param name="SessionId">The owning session.</param>
/// <param name="Input">The original user input.</param>
/// <param name="Status">The execution state observed when this snapshot was taken.</param>
/// <param name="Version">The lifecycle version used to detect stale operations.</param>
/// <param name="CreatedAt">The creation timestamp; the local runtime uses UTC.</param>
/// <param name="UpdatedAt">The latest state-change timestamp; the local runtime uses UTC.</param>
/// <param name="CompletedAt">The terminal timestamp, or null while unfinished.</param>
public sealed record TaskInfo(
    TaskId Id,
    SessionId SessionId,
    string Input,
    TaskStatus Status,
    long Version,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset? CompletedAt);
