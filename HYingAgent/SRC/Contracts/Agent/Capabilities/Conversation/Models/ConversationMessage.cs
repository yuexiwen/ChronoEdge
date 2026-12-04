using System.Text.Json.Serialization;
using HYingAgent.Contracts.Management.Sessions.Models;
using HYingAgent.Contracts.Management.Tasks.Models;

namespace HYingAgent.Contracts.Agent.Capabilities.Conversation.Models;

/// <summary>Represents a stored message with ordering assigned within its session.</summary>
/// <param name="Id">The stable identifier used to recognize append retries.</param>
/// <param name="SessionId">The session containing this message.</param>
/// <param name="TaskId">The associated task, or null for messages not associated with a task.</param>
/// <param name="Sequence">The session-local ordering value; use it rather than timestamps to order messages.</param>
/// <param name="Content">The role-specific message content.</param>
/// <param name="CreatedAt">The store-assigned creation timestamp; the local runtime uses UTC.</param>
public sealed record ConversationMessage(
    [property: JsonRequired] MessageId Id,
    [property: JsonRequired] SessionId SessionId,
    TaskId? TaskId,
    [property: JsonRequired] long Sequence,
    [property: JsonRequired] ConversationContent Content,
    [property: JsonRequired] DateTimeOffset CreatedAt);
