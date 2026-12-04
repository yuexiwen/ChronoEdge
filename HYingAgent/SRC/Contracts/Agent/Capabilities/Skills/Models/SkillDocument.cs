namespace HYingAgent.Contracts.Agent.Capabilities.Skills.Models;

/// <summary>Contains a skill's metadata and instructions without executing them.</summary>
/// <param name="Definition">The discovery metadata.</param>
/// <param name="Instructions">The nonblank Markdown instruction body.</param>
public sealed record SkillDocument(SkillDefinition Definition, string Instructions);
