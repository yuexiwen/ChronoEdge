using HYingAgent.Contracts.Agent.Capabilities.Tools.Models;

namespace HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Responses;

/// <summary>Represents the tool's reported outcome before invocation metadata is attached.</summary>
/// <param name="Status">The reported completion state.</param>
/// <param name="Content">Nonblank content on success; optional for other outcomes.</param>
/// <param name="Error">Null on success; nonblank details are required for other outcomes.</param>
public sealed record ToolResult(
    ToolCallStatus Status,
    string? Content,
    string? Error = null);
