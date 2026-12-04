using HyAgent.Contracts.Agent.Capabilities.Conversation.Models;
using HyAgent.Contracts.Agent.Capabilities.Conversation.Operations.Requests;
using HyAgent.Contracts.Agent.Capabilities.Conversation.Operations.Responses;
using HyAgent.Contracts.Management.Users.Models;

namespace HyAgent.Runtime.Agent.Capabilities.Conversation;

/// <summary>Defines owner-scoped persistence for ordered conversation messages.</summary>
public interface IConversationStore
{
    /// <summary>Appends a message once, returning an identical retry and rejecting conflicting ID reuse.</summary>
    /// <param name="request">The validated message identity, ownership links, and detached content.</param>
    /// <param name="owner">The caller whose session and task access must be checked.</param>
    /// <param name="now">The creation timestamp for a new message.</param>
    /// <param name="cancellationToken">A token used to cancel this operation.</param>
    /// <returns>The stored message with its session-local sequence.</returns>
    ConversationMessage Append(
        AppendConversationMessageRequest request, UserId owner, DateTimeOffset now, CancellationToken cancellationToken);
    /// <summary>Retrieves a message accessible to the owner, or null if the identifier is unknown.</summary>
    ConversationMessage? Get(MessageId id, UserId owner, CancellationToken cancellationToken);
    /// <summary>Returns a newest-first page with ascending sequence order within the page.</summary>
    ConversationMessagePage List(
        ListConversationMessagesRequest request, UserId owner, CancellationToken cancellationToken);
}
