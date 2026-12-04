using HyAgent.Contracts.Management.Sessions.Models;

namespace HyAgent.Contracts.Management.Tasks.Operations.Requests;

public sealed record SubmitTaskRequest(
    SessionId SessionId,
    string Input);
