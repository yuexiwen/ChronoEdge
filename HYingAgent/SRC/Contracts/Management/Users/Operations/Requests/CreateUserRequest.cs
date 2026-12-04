namespace HYingAgent.Contracts.Management.Users.Operations.Requests;

/// <summary>Requests a new user profile without performing authentication.</summary>
/// <param name="DisplayName">A nonblank human-readable name.</param>
public sealed record CreateUserRequest(string DisplayName);
