using System.Text.Json.Serialization;
using HYingAgent.Contracts.Agent.Capabilities.Conversation.Models;
using HYingAgent.Contracts.Management.Sessions.Models;
using HYingAgent.Contracts.Management.Tasks.Models;

namespace HYingAgent.Contracts.Agent.Capabilities.Conversation.Operations.Requests;

/// <summary>Requests an idempotent append using a caller-supplied stable message identifier.</summary>
/// <param name="Id">Reuse this ID only when retrying the identical payload.</param>
/// <param name="SessionId">The target session accessible to the caller.</param>
/// <param name="TaskId">The associated task, or null when the message is not task-specific.</param>
/// <param name="Content">The message payload; ordering and creation time are assigned by the store.</param>
public sealed record AppendConversationMessageRequest(
    [property: JsonRequired] MessageId Id,
    [property: JsonRequired] SessionId SessionId,
    TaskId? TaskId,
    [property: JsonRequired] ConversationContent Content);
