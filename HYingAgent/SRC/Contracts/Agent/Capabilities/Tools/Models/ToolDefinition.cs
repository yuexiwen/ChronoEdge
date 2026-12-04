namespace HYingAgent.Contracts.Agent.Capabilities.Tools.Models;

/// <summary>Describes a tool's discoverable capabilities and invocation constraints.</summary>
/// <param name="Name">The unique, case-sensitive registered name.</param>
/// <param name="Description">The model-facing purpose and usage guidance.</param>
/// <param name="InputJsonSchema">The JSON object describing accepted arguments.</param>
/// <param name="HasSideEffects">Whether invocation may change external or application state.</param>
/// <param name="Timeout">An optional positive cooperative-cancellation timeout, not a forced execution limit.</param>
public sealed record ToolDefinition(
    string Name,
    string Description,
    string InputJsonSchema,
    bool HasSideEffects = false,
    TimeSpan? Timeout = null);
