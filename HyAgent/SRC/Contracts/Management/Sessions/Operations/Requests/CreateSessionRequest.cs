using System.Text.Json.Serialization;
using HyAgent.Contracts.Management.Users.Models;

namespace HyAgent.Contracts.Management.Sessions.Operations.Requests;

/// <summary>Requests a new session for an existing user.</summary>
/// <param name="UserId">The intended owner, which must match the local caller.</param>
/// <param name="Name">A nonblank display name.</param>
public sealed record CreateSessionRequest(
    [property: JsonRequired] UserId UserId,
    string Name);
