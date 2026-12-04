using System.Text.Json.Serialization;
using HyAgent.Contracts.Agent.Capabilities.Conversation.Models;

namespace HyAgent.Contracts.Agent.Capabilities.Conversation.Operations.Responses;

public sealed record ConversationMessagePage(
    [property: JsonRequired] IReadOnlyList<ConversationMessage> Items,
    string? ContinuationToken);
