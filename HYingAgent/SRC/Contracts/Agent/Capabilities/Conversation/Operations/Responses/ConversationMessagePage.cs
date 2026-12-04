using System.Text.Json.Serialization;
using HYingAgent.Contracts.Agent.Capabilities.Conversation.Models;

namespace HYingAgent.Contracts.Agent.Capabilities.Conversation.Operations.Responses;

/// <summary>Contains one history page; pages are retrieved newest first.</summary>
/// <param name="Items">Messages ordered by ascending session sequence within this page.</param>
/// <param name="ContinuationToken">The opaque token for older messages, or null when none remain.</param>
public sealed record ConversationMessagePage(
    [property: JsonRequired] IReadOnlyList<ConversationMessage> Items,
    string? ContinuationToken);
