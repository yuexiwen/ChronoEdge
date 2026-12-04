using System.Text.Json.Serialization;
using HyAgent.Contracts.Management.Sessions.Models;

namespace HyAgent.Contracts.Agent.Capabilities.Conversation.Operations.Requests;

/// <summary>Requests a page of history, starting with the newest messages.</summary>
/// <param name="SessionId">The session whose history is requested.</param>
/// <param name="PageSize">The page size from 1 through 200; defaults to 20.</param>
/// <param name="ContinuationToken">An opaque token for an older page, or null for the newest page.</param>
public sealed record ListConversationMessagesRequest(
    [property: JsonRequired] SessionId SessionId,
    int PageSize = 20,
    string? ContinuationToken = null);
