using HYingAgent.Contracts.Management.Users.Models;

namespace HYingAgent.Runtime.Management.Users;

/// <summary>Defines local profile persistence without authentication or credential management.</summary>
public interface IUserStore
{
    /// <summary>Creates a user with a generated identifier and supplied creation timestamp.</summary>
    UserInfo Add(string displayName, DateTimeOffset now, CancellationToken cancellationToken);
    /// <summary>Returns a stored profile, or null if the identifier is unknown.</summary>
    UserInfo? Get(UserId id, CancellationToken cancellationToken);
    /// <summary>Returns a materialized list of stored user profiles.</summary>
    IReadOnlyList<UserInfo> List(CancellationToken cancellationToken);
    /// <summary>Replaces a profile's display name and update timestamp; unknown users are rejected.</summary>
    UserInfo Update(UserId id, string displayName, DateTimeOffset now, CancellationToken cancellationToken);
}
