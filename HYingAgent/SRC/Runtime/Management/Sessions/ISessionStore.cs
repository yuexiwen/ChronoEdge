using HYingAgent.Contracts.Management.Sessions.Models;
using HYingAgent.Contracts.Management.Users.Models;

namespace HYingAgent.Runtime.Management.Sessions;

/// <summary>Defines owner-scoped storage and session-level exclusion for local execution.</summary>
public interface ISessionStore
{
    /// <summary>Creates an idle session with a generated identifier and the supplied timestamp.</summary>
    SessionInfo Add(UserId owner, string name, DateTimeOffset now, CancellationToken cancellationToken);
    /// <summary>Returns an accessible session, including hidden sessions, or null if unknown.</summary>
    SessionInfo? Get(SessionId id, UserId owner, CancellationToken cancellationToken);
    /// <summary>Returns the owner's visible sessions; hiding does not delete records.</summary>
    IReadOnlyList<SessionInfo> List(UserId owner, CancellationToken cancellationToken);
    /// <summary>Excludes a session from lists without closing it or cancelling its task.</summary>
    void Hide(SessionId id, UserId owner, CancellationToken cancellationToken);
    /// <summary>Closes an idle session, preserves an already closed session, and rejects unfinished work.</summary>
    SessionInfo Close(SessionId id, UserId owner, DateTimeOffset now, CancellationToken cancellationToken);
    /// <summary>Acquires a session turn lease that must be disposed to release execution exclusion.</summary>
    /// <returns>A lease for an available session; competing work is rejected rather than queued.</returns>
    IDisposable BeginTurn(SessionId id, UserId owner, CancellationToken cancellationToken);
}
