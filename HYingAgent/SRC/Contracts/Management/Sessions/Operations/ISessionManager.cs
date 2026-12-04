using HYingAgent.Contracts.Management.Sessions.Models;
using HYingAgent.Contracts.Management.Sessions.Operations.Requests;

namespace HYingAgent.Contracts.Management.Sessions.Operations;

/// <summary>Manages the caller's sessions without directly executing agent work.</summary>
public interface ISessionManager
{
    /// <summary>Creates an idle session owned by the caller.</summary>
    /// <param name="request">The caller's user ID and a nonblank session name.</param>
    /// <param name="cancellationToken">A token used to cancel creation.</param>
    /// <returns>The created session snapshot.</returns>
    /// <exception cref="UnauthorizedAccessException">The requested owner is not the caller.</exception>
    Task<SessionInfo> CreateAsync(
        CreateSessionRequest request,
        CancellationToken cancellationToken);

    /// <summary>
    /// Returns null when the session does not exist.
    /// </summary>
    /// <param name="sessionId">The identifier of a session accessible to the caller.</param>
    /// <param name="cancellationToken">A token used to cancel this query.</param>
    /// <returns>The session snapshot, or null if it does not exist.</returns>
    Task<SessionInfo?> GetAsync(
        SessionId sessionId,
        CancellationToken cancellationToken);

    /// <summary>Lists the caller's sessions that have not been hidden.</summary>
    /// <param name="cancellationToken">A token used to cancel this query.</param>
    /// <returns>Visible session snapshots, including closed sessions.</returns>
    Task<IReadOnlyList<SessionInfo>> ListAsync(
        CancellationToken cancellationToken);

    /// <summary>
    /// Hides a session from lists without deleting data or stopping its task.
    /// The session remains accessible by its ID.
    /// </summary>
    /// <param name="sessionId">The identifier of the caller's session to hide.</param>
    /// <param name="cancellationToken">A token used to cancel this operation.</param>
    /// <returns>A task that completes when the session has been hidden.</returns>
    Task HideAsync(SessionId sessionId, CancellationToken cancellationToken);

    /// <summary>
    /// Closes an idle session, returns an already closed session unchanged,
    /// and rejects a session that still has an unfinished task.
    /// </summary>
    /// <param name="sessionId">The identifier of the caller's session to close.</param>
    /// <param name="cancellationToken">A token used to cancel this operation.</param>
    /// <returns>The closed session snapshot; history remains available.</returns>
    /// <exception cref="InvalidOperationException">The session still has an unfinished task or turn.</exception>
    Task<SessionInfo> CloseAsync(
        SessionId sessionId,
        CancellationToken cancellationToken);
}
