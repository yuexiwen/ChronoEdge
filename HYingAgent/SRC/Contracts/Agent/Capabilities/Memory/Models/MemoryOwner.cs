using HYingAgent.Contracts.Management.Sessions.Models;
using HYingAgent.Contracts.Management.Tasks.Models;
using HYingAgent.Contracts.Management.Users.Models;

namespace HYingAgent.Contracts.Agent.Capabilities.Memory.Models;

/// <summary>Defines an exact ownership key without specifying retention or granting access.</summary>
public sealed record MemoryOwner
{
    /// <summary>Creates an ownership key with only the identifiers required by its scope.</summary>
    /// <param name="scope">The ownership scope.</param>
    /// <param name="sessionId">Required for Task and Session scopes; otherwise null.</param>
    /// <param name="taskId">Required only for Task scope.</param>
    /// <param name="userId">Required only for User scope.</param>
    /// <exception cref="ArgumentOutOfRangeException">The scope is not defined.</exception>
    /// <exception cref="ArgumentException">Identifiers are blank or do not match the scope.</exception>
    public MemoryOwner(
        MemoryScope scope,
        SessionId? sessionId = null,
        TaskId? taskId = null,
        UserId? userId = null)
    {
        if (!Enum.IsDefined(scope))
        {
            throw new ArgumentOutOfRangeException(nameof(scope), scope, "Unknown memory scope.");
        }

        if (sessionId is { } session)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(session.Value, nameof(sessionId));
        }

        if (taskId is { } task)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(task.Value, nameof(taskId));
        }

        if (userId is { } user)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(user.Value, nameof(userId));
        }

        switch (scope)
        {
            case MemoryScope.Task:
                if (sessionId is null || taskId is null || userId is not null)
                {
                    throw new ArgumentException("Task memory requires only session and task IDs.");
                }
                break;

            case MemoryScope.Session:
                if (sessionId is null || taskId is not null || userId is not null)
                {
                    throw new ArgumentException("Session memory requires only a session ID.");
                }
                break;

            case MemoryScope.User:
                if (userId is null || sessionId is not null || taskId is not null)
                {
                    throw new ArgumentException("User memory requires only a user ID.");
                }
                break;

            case MemoryScope.Global:
                if (sessionId is not null || taskId is not null || userId is not null)
                {
                    throw new ArgumentException("Global memory must not have owner IDs.");
                }
                break;
        }

        Scope = scope;
        SessionId = sessionId;
        TaskId = taskId;
        UserId = userId;
    }

    /// <summary>Gets the ownership scope; Global scope has no owner IDs.</summary>
    public MemoryScope Scope { get; }

    /// <summary>Gets the session identifier for Task or Session scope, or null otherwise.</summary>
    public SessionId? SessionId { get; }

    /// <summary>Gets the task identifier for Task scope, or null otherwise.</summary>
    public TaskId? TaskId { get; }

    /// <summary>Gets the user identifier for User scope, or null otherwise.</summary>
    public UserId? UserId { get; }
}
