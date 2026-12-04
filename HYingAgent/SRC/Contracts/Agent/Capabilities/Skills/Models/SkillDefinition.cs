namespace HYingAgent.Contracts.Agent.Capabilities.Skills.Models;

/// <summary>Exposes skill discovery metadata without its instruction body.</summary>
/// <param name="Name">The unique, case-sensitive catalog name.</param>
/// <param name="Description">The skill's purpose and intended use.</param>
public sealed record SkillDefinition(string Name, string Description);
