using System.Text.Json.Serialization;
using HYingAgent.Contracts.Agent.LanguageModels.Models;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;

namespace HYingAgent.Contracts.Agent.Capabilities.Conversation.Models;

/// <summary>Preserves assistant output and its finish reason without implying task success.</summary>
/// <param name="Text">The assistant text, or null when no text was returned.</param>
/// <param name="ToolCalls">Requested tool calls; the current local history implementation requires an empty list.</param>
/// <param name="FinishReason">The normalized finish reason, or null when not recorded.</param>
/// <param name="ProviderFinishReason">The provider's original finish reason, if available.</param>
public sealed record AssistantConversationContent(
    string? Text,
    [property: JsonRequired] IReadOnlyList<ToolCallRequest> ToolCalls,
    ModelFinishReason? FinishReason = null,
    string? ProviderFinishReason = null) : ConversationContent;
