using System.Text.Json.Serialization;
using HyAgent.Contracts.Agent.Capabilities.Conversation.Models;
using HyAgent.Contracts.Management.Sessions.Models;
using HyAgent.Contracts.Management.Tasks.Models;

namespace HyAgent.Contracts.Agent.Capabilities.Conversation.Operations.Requests;

public sealed record AppendConversationMessageRequest(
    [property: JsonRequired] MessageId Id,
    [property: JsonRequired] SessionId SessionId,
    TaskId? TaskId,
    [property: JsonRequired] ConversationContent Content);
