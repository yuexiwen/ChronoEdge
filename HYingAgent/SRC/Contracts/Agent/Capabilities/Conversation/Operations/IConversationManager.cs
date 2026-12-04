using HYingAgent.Contracts.Agent.Capabilities.Conversation.Models;
using HYingAgent.Contracts.Agent.Capabilities.Conversation.Operations.Requests;
using HYingAgent.Contracts.Agent.Capabilities.Conversation.Operations.Responses;

namespace HYingAgent.Contracts.Agent.Capabilities.Conversation.Operations;

/// <summary>
/// Appends and retrieves session conversation history accessible to the caller.
/// </summary>
public interface IConversationManager
{
    /// <summary>
    /// Appends once for a stable message ID, returns a matching retry unchanged,
    /// and rejects reuse of that ID for a different payload.
    /// </summary>
    /// <param name="request">The stable message ID, session, optional task, and content to append.</param>
    /// <param name="cancellationToken">A token used to cancel this operation.</param>
    /// <returns>The stored message with its assigned sequence and creation timestamp.</returns>
    Task<ConversationMessage> AppendAsync(
        AppendConversationMessageRequest request,
        CancellationToken cancellationToken);

    /// <summary>
    /// Returns null when the message does not exist.
    /// </summary>
    /// <param name="messageId">The identifier of the stored message.</param>
    /// <param name="cancellationToken">A token used to cancel this query.</param>
    /// <returns>The accessible message, or null if it does not exist.</returns>
    Task<ConversationMessage?> GetAsync(
        MessageId messageId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Returns the newest page first, ordered by sequence ascending within each page,
    /// with a continuation token for older messages.
    /// </summary>
    /// <param name="request">The session, page size, and optional opaque token for an older page.</param>
    /// <param name="cancellationToken">A token used to cancel this query.</param>
    /// <returns>A page of messages and a token for older messages, if any.</returns>
    Task<ConversationMessagePage> ListBySessionAsync(
        ListConversationMessagesRequest request,
        CancellationToken cancellationToken);
}
