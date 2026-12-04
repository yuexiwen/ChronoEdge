namespace HYingAgent.Contracts.Agent.LanguageModels.Models;

/// <summary>Contains provider-reported token usage, not the context builder's estimate.</summary>
/// <param name="InputTokens">The input-token count, or null when unavailable.</param>
/// <param name="OutputTokens">The output-token count, or null when unavailable.</param>
public sealed record ModelUsage(
    int? InputTokens,
    int? OutputTokens);
