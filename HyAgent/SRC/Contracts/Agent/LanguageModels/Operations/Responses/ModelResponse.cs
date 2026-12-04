using System.Text.Json.Serialization;
using HyAgent.Contracts.Agent.LanguageModels.Models;
using HyAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;

namespace HyAgent.Contracts.Agent.LanguageModels.Operations.Responses;

public sealed record ModelResponse(
    string? Text,
    [property: JsonRequired] IReadOnlyList<ToolCallRequest> ToolCalls,
    [property: JsonRequired] ModelFinishReason FinishReason,
    ModelUsage? Usage = null,
    string? ProviderFinishReason = null);
