using HYingAgent.Contracts.Agent.Capabilities.Memory.Models;
using HYingAgent.Contracts.Agent.Capabilities.Memory.Operations.Requests;

namespace HYingAgent.Contracts.Agent.Capabilities.Memory.Operations;

/// <summary>
/// Creates, replaces mutable fields of, and deletes memory records.
/// </summary>
public interface IMemoryWriter
{
    /// <summary>Creates a memory record with a new identifier.</summary>
    /// <param name="request">The owner, content, provenance, scores, and optional expiration.</param>
    /// <param name="cancellationToken">A token used to cancel this write.</param>
    /// <returns>The created memory record.</returns>
    Task<MemoryItem> WriteAsync(
        MemoryWriteRequest request,
        CancellationToken cancellationToken);

    /// <summary>Replaces mutable fields without changing the memory's identity, owner, or type.</summary>
    /// <param name="memoryId">The identifier of the existing memory.</param>
    /// <param name="update">The full replacement values; null expiration clears the previous expiration.</param>
    /// <param name="cancellationToken">A token used to cancel this update.</param>
    /// <returns>The updated memory record.</returns>
    /// <exception cref="KeyNotFoundException">The memory does not exist.</exception>
    Task<MemoryItem> UpdateAsync(
        MemoryId memoryId,
        MemoryUpdateRequest update,
        CancellationToken cancellationToken);

    /// <summary>Deletes an existing memory rather than marking it inactive.</summary>
    /// <param name="memoryId">The identifier of the memory to delete.</param>
    /// <param name="cancellationToken">A token used to cancel this deletion.</param>
    /// <returns>A task that completes when deletion has finished.</returns>
    /// <exception cref="KeyNotFoundException">The memory does not exist.</exception>
    Task ForgetAsync(
        MemoryId memoryId,
        CancellationToken cancellationToken);
}
