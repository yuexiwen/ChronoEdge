using System.Text.Json.Serialization;

namespace HyAgent.Contracts.Agent.Capabilities.Conversation.Models;

public sealed record UserConversationContent(
    [property: JsonRequired] string Text) : ConversationContent;
