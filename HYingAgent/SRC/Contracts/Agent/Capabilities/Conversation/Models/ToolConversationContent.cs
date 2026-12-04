using System.Text.Json.Serialization;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Responses;

namespace HYingAgent.Contracts.Agent.Capabilities.Conversation.Models;

/// <summary>Represents a tool observation; local text-only history does not yet accept this content.</summary>
/// <param name="Observation">The normalized tool outcome and invocation metadata.</param>
public sealed record ToolConversationContent(
    [property: JsonRequired] ToolObservation Observation) : ConversationContent;
