namespace HYingAgent.Contracts.Agent.Capabilities.Prompts.Models;

/// <summary>Contains rendered prompt text without invoking or configuring a model.</summary>
/// <param name="Name">The source prompt's catalog name.</param>
/// <param name="Content">The text after literal argument substitution.</param>
public sealed record RenderedPrompt(string Name, string Content);
