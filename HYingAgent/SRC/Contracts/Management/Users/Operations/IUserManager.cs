using HYingAgent.Contracts.Management.Users.Models;
using HYingAgent.Contracts.Management.Users.Operations.Requests;

namespace HYingAgent.Contracts.Management.Users.Operations;

/// <summary>Creates, queries, and updates user profiles; it does not authenticate callers.</summary>
public interface IUserManager
{
    /// <summary>Creates a user profile with a generated identifier.</summary>
    /// <param name="request">A nonblank display name; it need not be a unique identity.</param>
    /// <param name="cancellationToken">A token used to cancel creation.</param>
    /// <returns>The created user profile.</returns>
    Task<UserInfo> CreateAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken);

    /// <summary>
    /// Returns null when the user does not exist.
    /// </summary>
    /// <param name="userId">The identifier of the user to retrieve.</param>
    /// <param name="cancellationToken">A token used to cancel this query.</param>
    /// <returns>The stored profile, or null if it does not exist.</returns>
    Task<UserInfo?> GetAsync(
        UserId userId,
        CancellationToken cancellationToken);

    /// <summary>Lists stored user profiles.</summary>
    /// <param name="cancellationToken">A token used to cancel this query.</param>
    /// <returns>The available profiles, or an empty list.</returns>
    Task<IReadOnlyList<UserInfo>> ListAsync(
        CancellationToken cancellationToken);

    /// <summary>
    /// Updates the display name of an existing user and rejects an unknown user.
    /// </summary>
    /// <param name="request">The existing user ID and replacement nonblank display name.</param>
    /// <param name="cancellationToken">A token used to cancel this update.</param>
    /// <returns>The updated profile, preserving its identifier and creation time.</returns>
    /// <exception cref="KeyNotFoundException">The user does not exist.</exception>
    Task<UserInfo> UpdateAsync(
        UpdateUserRequest request,
        CancellationToken cancellationToken);
}
