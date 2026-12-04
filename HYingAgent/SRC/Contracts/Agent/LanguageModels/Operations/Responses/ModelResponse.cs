using System.Text.Json.Serialization;
using HYingAgent.Contracts.Agent.LanguageModels.Models;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;

namespace HYingAgent.Contracts.Agent.LanguageModels.Operations.Responses;

/// <summary>Contains a normalized provider response without executing requested tools.</summary>
/// <param name="Text">Available assistant text; may be absent or incomplete.</param>
/// <param name="ToolCalls">Requested tool invocations, or an empty list when none were returned.</param>
/// <param name="FinishReason">The normalized termination reason, not a task status.</param>
/// <param name="Usage">Provider-reported usage, or null when unavailable.</param>
/// <param name="ProviderFinishReason">The original provider reason, retained for diagnostics when available.</param>
public sealed record ModelResponse(
    string? Text,
    [property: JsonRequired] IReadOnlyList<ToolCallRequest> ToolCalls,
    [property: JsonRequired] ModelFinishReason FinishReason,
    ModelUsage? Usage = null,
    string? ProviderFinishReason = null);
