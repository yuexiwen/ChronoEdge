using System.Text.Json.Serialization;
using HyAgent.Contracts.Agent.LanguageModels.Models;
using HyAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;

namespace HyAgent.Contracts.Agent.Capabilities.Conversation.Models;

public sealed record AssistantConversationContent(
    string? Text,
    [property: JsonRequired] IReadOnlyList<ToolCallRequest> ToolCalls,
    ModelFinishReason? FinishReason = null,
    string? ProviderFinishReason = null) : ConversationContent;
