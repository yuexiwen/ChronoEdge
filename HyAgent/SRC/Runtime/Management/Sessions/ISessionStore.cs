using HyAgent.Contracts.Management.Sessions.Models;
using HyAgent.Contracts.Management.Users.Models;

namespace HyAgent.Runtime.Management.Sessions;

public interface ISessionStore
{
    SessionInfo Add(UserId owner, string name, DateTimeOffset now, CancellationToken cancellationToken);
    SessionInfo? Get(SessionId id, UserId owner, CancellationToken cancellationToken);
    IReadOnlyList<SessionInfo> List(UserId owner, CancellationToken cancellationToken);
    void Hide(SessionId id, UserId owner, CancellationToken cancellationToken);
    SessionInfo Close(SessionId id, UserId owner, DateTimeOffset now, CancellationToken cancellationToken);
    IDisposable BeginTurn(SessionId id, UserId owner, CancellationToken cancellationToken);
}
