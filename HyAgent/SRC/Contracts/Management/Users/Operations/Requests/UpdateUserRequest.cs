using HyAgent.Contracts.Management.Users.Models;

namespace HyAgent.Contracts.Management.Users.Operations.Requests;

public sealed record UpdateUserRequest(
    UserId UserId,
    string DisplayName);
