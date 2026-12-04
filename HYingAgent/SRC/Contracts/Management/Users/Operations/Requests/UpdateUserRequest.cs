using HYingAgent.Contracts.Management.Users.Models;

namespace HYingAgent.Contracts.Management.Users.Operations.Requests;

/// <summary>Replaces the display name of an existing user.</summary>
/// <param name="UserId">The user identifier to update.</param>
/// <param name="DisplayName">The replacement nonblank name.</param>
public sealed record UpdateUserRequest(
    UserId UserId,
    string DisplayName);
