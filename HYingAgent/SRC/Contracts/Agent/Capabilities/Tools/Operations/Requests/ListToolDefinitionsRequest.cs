using HYingAgent.Contracts.Management.Sessions.Models;
using HYingAgent.Contracts.Management.Tasks.Models;

namespace HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;

/// <summary>Requests registered tool definitions for an active task.</summary>
/// <param name="SessionId">The session that owns the task.</param>
/// <param name="TaskId">The active task accessible to the caller.</param>
/// <param name="AllowedTools">
/// Exact registered names; null includes all policy-permitted tools, while an empty list includes none.
/// Unknown names are rejected rather than ignored.
/// </param>
public sealed record ListToolDefinitionsRequest(
    SessionId SessionId,
    TaskId TaskId,
    IReadOnlyList<string>? AllowedTools = null);
