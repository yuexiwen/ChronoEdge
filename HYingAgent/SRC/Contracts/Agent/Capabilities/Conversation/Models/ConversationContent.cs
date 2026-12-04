using System.Text.Json.Serialization;

namespace HYingAgent.Contracts.Agent.Capabilities.Conversation.Models;

/// <summary>Represents stored conversation content discriminated by its serialized role.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "role")]
[JsonDerivedType(typeof(UserConversationContent), "user")]
[JsonDerivedType(typeof(AssistantConversationContent), "assistant")]
[JsonDerivedType(typeof(ToolConversationContent), "tool")]
public abstract record ConversationContent;
