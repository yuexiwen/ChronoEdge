using System.Text.Json.Serialization;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;

namespace HYingAgent.Contracts.Agent.LanguageModels.Models;

/// <summary>Represents prior assistant output supplied to a model.</summary>
/// <param name="Text">The assistant text, or null for a response without text.</param>
/// <param name="ToolCalls">Requested tool calls; text-only adapters require an empty list.</param>
public sealed record ModelAssistantMessage(
    string? Text,
    [property: JsonRequired] IReadOnlyList<ToolCallRequest> ToolCalls) : ModelMessage;
