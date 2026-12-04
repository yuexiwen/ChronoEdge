using System.Text.Json.Serialization;
using HyAgent.Contracts.Management.Users.Models;

namespace HyAgent.Contracts.Management.Sessions.Operations.Requests;

public sealed record CreateSessionRequest(
    [property: JsonRequired] UserId UserId,
    string Name);
