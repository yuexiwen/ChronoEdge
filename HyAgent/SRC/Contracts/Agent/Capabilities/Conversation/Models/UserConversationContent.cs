using System.Text.Json.Serialization;

namespace HyAgent.Contracts.Agent.Capabilities.Conversation.Models;

/// <summary>Represents user-authored text stored in conversation history.</summary>
/// <param name="Text">The nonblank user message.</param>
public sealed record UserConversationContent(
    [property: JsonRequired] string Text) : ConversationContent;
