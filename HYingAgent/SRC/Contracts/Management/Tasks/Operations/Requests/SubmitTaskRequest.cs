using HYingAgent.Contracts.Management.Sessions.Models;

namespace HYingAgent.Contracts.Management.Tasks.Operations.Requests;

/// <summary>Requests acceptance of a new business task, not synchronous completion.</summary>
/// <param name="SessionId">The caller's session, which must be available for new work.</param>
/// <param name="Input">The nonblank user input to execute.</param>
public sealed record SubmitTaskRequest(
    SessionId SessionId,
    string Input);
