using System.Text.Json.Serialization;
using HyAgent.Contracts.Agent.Capabilities.Tools.Operations.Responses;

namespace HyAgent.Contracts.Agent.Capabilities.Conversation.Models;

public sealed record ToolConversationContent(
    [property: JsonRequired] ToolObservation Observation) : ConversationContent;
