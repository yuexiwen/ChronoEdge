using HYingAgent.Contracts.Agent.Capabilities.Memory.Models;
using HYingAgent.Contracts.Agent.Capabilities.Memory.Operations.Requests;

namespace HYingAgent.Contracts.Agent.Capabilities.Memory.Operations;

/// <summary>
/// Manages working memory; successful mutations must be visible to subsequent reads.
/// </summary>
public interface IWorkingMemoryManager : IMemoryWriter
{
    /// <summary>
    /// Returns Active or Confirmed, unexpired memories for the exact owner, newest updated first,
    /// without content search or relevance scoring.
    /// </summary>
    /// <param name="request">The exact owner, optional type filter, and positive result limit.</param>
    /// <param name="cancellationToken">A token used to cancel this query.</param>
    /// <returns>Readable memories, or an empty list when none match.</returns>
    Task<IReadOnlyList<MemoryItem>> ListRecentAsync(
        MemoryReadRequest request,
        CancellationToken cancellationToken);
}
