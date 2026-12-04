using HYingAgent.Contracts.Management.Users.Models;
using HYingAgent.Contracts.Management.Users.Operations;
using HYingAgent.Contracts.Management.Users.Operations.Requests;

namespace HYingAgent.Runtime.Management.Users;

/// <summary>Validates profile operations and supplies UTC timestamps to local user storage.</summary>
/// <param name="store">The profile persistence boundary.</param>
/// <param name="clock">The source of lifecycle timestamps.</param>
public sealed class LocalUserManager(IUserStore store, TimeProvider clock) : IUserManager
{
    /// <inheritdoc />
    public Task<UserInfo> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.DisplayName);
        return Task.FromResult(store.Add(request.DisplayName, clock.GetUtcNow(), cancellationToken));
    }

    /// <inheritdoc />
    public Task<UserInfo?> GetAsync(UserId userId, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId.Value);
        return Task.FromResult(store.Get(userId, cancellationToken));
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<UserInfo>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult(store.List(cancellationToken));

    /// <inheritdoc />
    public Task<UserInfo> UpdateAsync(UpdateUserRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.UserId.Value);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.DisplayName);
        return Task.FromResult(store.Update(request.UserId, request.DisplayName, clock.GetUtcNow(), cancellationToken));
    }
}
