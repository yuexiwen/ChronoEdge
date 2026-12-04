using System.Text.Json.Serialization;
using HYingAgent.Contracts.Agent.LanguageModels.Models;

namespace HYingAgent.Contracts.Agent.Execution.Models;

/// <summary>Contains an interpreted model response, not a saved terminal task result.</summary>
/// <param name="Conclusion">The executor's interpretation of delivery.</param>
/// <param name="Text">Available model text, which may be partial or absent.</param>
/// <param name="FinishReason">The normalized model finish reason.</param>
/// <param name="Usage">Provider-reported usage, or null when unavailable.</param>
/// <param name="ProviderFinishReason">The original provider finish reason, if supplied.</param>
public sealed record ExecutionOutcome(
    [property: JsonRequired] ExecutionConclusion Conclusion,
    string? Text,
    [property: JsonRequired] ModelFinishReason FinishReason,
    ModelUsage? Usage = null,
    string? ProviderFinishReason = null);
