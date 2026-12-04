using HYingAgent.Contracts.Agent.Capabilities.Memory.Operations.Requests;
using HYingAgent.Contracts.Agent.Capabilities.Memory.Operations.Responses;

namespace HYingAgent.Contracts.Agent.Capabilities.Memory.Operations;

/// <summary>
/// Manages authoritative long-term memories; asynchronous indexing may delay search visibility.
/// </summary>
public interface ILongTermMemoryManager : IMemoryWriter
{
    /// <summary>Searches indexed long-term memories within the requested ownership boundary.</summary>
    /// <param name="query">The search text, owner, optional type filter, and result limit.</param>
    /// <param name="cancellationToken">A token used to cancel this search.</param>
    /// <returns>Matching memories with implementation-specific relevance scores.</returns>
    /// <remarks>No long-term memory implementation is currently provided by the local runtime.</remarks>
    Task<IReadOnlyList<MemorySearchResult>> SearchAsync(
        MemorySearchRequest query,
        CancellationToken cancellationToken);
}
