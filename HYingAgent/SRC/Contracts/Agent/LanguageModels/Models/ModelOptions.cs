namespace HYingAgent.Contracts.Agent.LanguageModels.Models;

/// <summary>Provides optional per-invocation overrides for configured model settings.</summary>
/// <param name="ModelName">The provider model name, or null to use the configured default.</param>
/// <param name="Temperature">The sampling temperature, or null for the provider/configured default.</param>
/// <param name="MaxOutputTokens">The positive output-token reservation and limit, or null for the configured default.</param>
public sealed record ModelOptions(
    string? ModelName = null,
    double? Temperature = null,
    int? MaxOutputTokens = null);
