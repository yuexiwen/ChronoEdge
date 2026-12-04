using HyAgent.Contracts.Agent.Capabilities.Memory.Operations.Requests;
using HyAgent.Contracts.Agent.Capabilities.Memory.Operations.Responses;

namespace HyAgent.Contracts.Agent.Capabilities.Memory.Operations;

/// <summary>
/// Manages authoritative long-term memories; asynchronous indexing may delay search visibility.
/// </summary>
public interface ILongTermMemoryManager : IMemoryWriter
{
    Task<IReadOnlyList<MemorySearchResult>> SearchAsync(
        MemorySearchRequest query,
        CancellationToken cancellationToken);
}
