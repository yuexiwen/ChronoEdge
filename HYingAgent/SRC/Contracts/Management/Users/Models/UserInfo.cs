namespace HYingAgent.Contracts.Management.Users.Models;

/// <summary>Represents a stored user profile, not an authentication credential.</summary>
/// <param name="Id">The user identifier used by ownership fields.</param>
/// <param name="DisplayName">The human-readable name.</param>
/// <param name="CreatedAt">The creation timestamp; local implementations use UTC.</param>
/// <param name="UpdatedAt">The latest profile-update timestamp; local implementations use UTC.</param>
public sealed record UserInfo(
    UserId Id,
    string DisplayName,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
