using HYingAgent.Contracts.Agent.Capabilities.Tools.Models;

namespace HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;

/// <summary>Describes one tool invocation without executing it.</summary>
/// <param name="Id">The invocation identifier; the local manager rejects reuse after admission.</param>
/// <param name="ToolName">The exact registered tool name.</param>
/// <param name="ArgumentsJson">A nonblank JSON object encoded as text.</param>
public sealed record ToolCallRequest(
    ToolCallId Id,
    string ToolName,
    string ArgumentsJson);
