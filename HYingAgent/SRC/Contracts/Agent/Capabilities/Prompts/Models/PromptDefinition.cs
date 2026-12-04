namespace HYingAgent.Contracts.Agent.Capabilities.Prompts.Models;

/// <summary>Exposes prompt metadata without its template body.</summary>
/// <param name="Name">The unique, case-sensitive catalog name.</param>
/// <param name="Description">The purpose of the prompt.</param>
/// <param name="Arguments">All declared string substitutions; an empty list means no arguments.</param>
public sealed record PromptDefinition(
    string Name,
    string Description,
    IReadOnlyList<PromptArgumentDefinition> Arguments);
