using System.Text.Json.Serialization;
using HyAgent.Contracts.Agent.LanguageModels.Models;

namespace HyAgent.Contracts.Agent.Execution.Models;

public sealed record ExecutionOutcome(
    [property: JsonRequired] ExecutionConclusion Conclusion,
    string? Text,
    [property: JsonRequired] ModelFinishReason FinishReason,
    ModelUsage? Usage = null,
    string? ProviderFinishReason = null);
