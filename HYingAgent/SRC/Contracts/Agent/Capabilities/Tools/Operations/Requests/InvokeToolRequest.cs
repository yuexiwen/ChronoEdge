using HYingAgent.Contracts.Management.Sessions.Models;
using HYingAgent.Contracts.Management.Tasks.Models;

namespace HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;

/// <summary>Associates a tool invocation with an active task in a session.</summary>
/// <param name="SessionId">The session that owns the task.</param>
/// <param name="TaskId">The active task accessible to the caller.</param>
/// <param name="Call">The uniquely identified invocation and its JSON arguments.</param>
public sealed record InvokeToolRequest(
    SessionId SessionId,
    TaskId TaskId,
    ToolCallRequest Call);
