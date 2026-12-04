namespace HYingAgent.Contracts.Agent.Capabilities.Prompts.Models;

/// <summary>Describes one required string substitution in a prompt template.</summary>
/// <param name="Name">The exact, case-sensitive placeholder name.</param>
/// <param name="Description">A human-readable explanation of the expected value.</param>
public sealed record PromptArgumentDefinition(string Name, string Description);
