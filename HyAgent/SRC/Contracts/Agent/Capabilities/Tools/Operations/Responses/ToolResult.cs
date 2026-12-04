using HyAgent.Contracts.Agent.Capabilities.Tools.Models;

namespace HyAgent.Contracts.Agent.Capabilities.Tools.Operations.Responses;

public sealed record ToolResult(
    ToolCallStatus Status,
    string? Content,
    string? Error = null);
