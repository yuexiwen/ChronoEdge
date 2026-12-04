using HYingAgent.Contracts.Management.Sessions.Models;
using HYingAgent.Contracts.Management.Sessions.Operations;
using HYingAgent.Contracts.Management.Sessions.Operations.Requests;
using HYingAgent.Runtime.Management.Users;

namespace HYingAgent.Runtime.Management.Sessions;

/// <summary>Manages stored sessions for the current trusted local user.</summary>
/// <param name="store">The session storage and exclusion boundary.</param>
/// <param name="identity">The current local caller.</param>
/// <param name="clock">The source of UTC lifecycle timestamps.</param>
public sealed class LocalSessionManager(
    ISessionStore store,
    LocalUserContext identity,
    TimeProvider clock) : ISessionManager
{
    /// <inheritdoc />
    public async Task<SessionInfo> CreateAsync(CreateSessionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Name);
        var owner = await identity.GetUserIdAsync(cancellationToken);
        if (owner != request.UserId)
        {
            throw new UnauthorizedAccessException("Cannot create a session for another user.");
        }
        return store.Add(owner, request.Name, clock.GetUtcNow(), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<SessionInfo?> GetAsync(SessionId sessionId, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId.Value);
        return store.Get(sessionId, await identity.GetUserIdAsync(cancellationToken), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SessionInfo>> ListAsync(CancellationToken cancellationToken) =>
        store.List(await identity.GetUserIdAsync(cancellationToken), cancellationToken);

    /// <inheritdoc />
    public async Task HideAsync(SessionId sessionId, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId.Value);
        store.Hide(sessionId, await identity.GetUserIdAsync(cancellationToken), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<SessionInfo> CloseAsync(SessionId sessionId, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId.Value);
        return store.Close(sessionId, await identity.GetUserIdAsync(cancellationToken), clock.GetUtcNow(), cancellationToken);
    }

    /// <summary>Acquires a session turn lease for the local caller.</summary>
    /// <param name="sessionId">The session to reserve against competing work.</param>
    /// <param name="cancellationToken">A token used to cancel acquisition.</param>
    /// <returns>A lease that must be disposed when the turn ends.</returns>
    public async Task<IDisposable> BeginTurnAsync(SessionId sessionId, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId.Value);
        return store.BeginTurn(sessionId, await identity.GetUserIdAsync(cancellationToken), cancellationToken);
    }
}
