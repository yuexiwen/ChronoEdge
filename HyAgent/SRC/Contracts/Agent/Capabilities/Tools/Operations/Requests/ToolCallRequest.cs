using HyAgent.Contracts.Agent.Capabilities.Tools.Models;

namespace HyAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;

public sealed record ToolCallRequest(
    ToolCallId Id,
    string ToolName,
    string ArgumentsJson);
