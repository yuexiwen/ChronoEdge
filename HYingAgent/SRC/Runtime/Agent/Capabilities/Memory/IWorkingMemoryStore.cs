using HYingAgent.Contracts.Agent.Capabilities.Memory.Models;
using HYingAgent.Contracts.Agent.Capabilities.Memory.Operations.Requests;

namespace HYingAgent.Runtime.Agent.Capabilities.Memory;

/// <summary>
/// Defines the internal storage boundary for working memory, not a remote service contract.
/// Implementations must provide atomic mutations and materialized, detached collection snapshots.
/// Business validation, readable states, expiration, ordering and limits belong to the manager.
/// </summary>
public interface IWorkingMemoryStore
{
    /// <summary>
    /// Atomically adds a validated item without replacing an existing ID.
    /// </summary>
    /// <param name="item">The validated, immutable memory record.</param>
    /// <param name="cancellationToken">A token used to cancel this operation.</param>
    /// <returns>A task that completes after insertion.</returns>
    /// <exception cref="InvalidOperationException">The ID already exists.</exception>
    Task AddAsync(MemoryItem item, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the stored item regardless of status or expiration, or null if the ID is unknown.
    /// </summary>
    /// <param name="memoryId">The exact memory identifier.</param>
    /// <param name="cancellationToken">A token used to cancel this query.</param>
    /// <returns>The raw stored item, or null if absent.</returns>
    Task<MemoryItem?> GetAsync(MemoryId memoryId, CancellationToken cancellationToken);

    /// <summary>
    /// Atomically applies a validated full update, preserving Id, Owner, Type and CreatedAt.
    /// UpdatedAt becomes the later of the stored timestamp and the supplied candidate timestamp.
    /// Concurrent updates use last-applied-wins semantics, not optimistic version checks.
    /// A null ExpiresAt clears expiration; expired timestamps are retained as supplied.
    /// </summary>
    /// <param name="memoryId">The exact identifier of the existing memory.</param>
    /// <param name="update">Validated replacement values for all mutable fields.</param>
    /// <param name="updatedAt">The candidate update timestamp.</param>
    /// <param name="cancellationToken">A token used to cancel this update.</param>
    /// <returns>The atomically updated record.</returns>
    /// <exception cref="KeyNotFoundException">The ID is unknown.</exception>
    Task<MemoryItem> UpdateAsync(
        MemoryId memoryId,
        MemoryUpdateRequest update,
        DateTimeOffset updatedAt,
        CancellationToken cancellationToken);

    /// <summary>
    /// Atomically deletes the item rather than changing its status.
    /// </summary>
    /// <param name="memoryId">The exact identifier to delete.</param>
    /// <param name="cancellationToken">A token used to cancel this deletion.</param>
    /// <returns>A task that completes after deletion.</returns>
    /// <exception cref="KeyNotFoundException">The ID is unknown.</exception>
    Task DeleteAsync(MemoryId memoryId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a snapshot for the exact owner, including inactive and expired items.
    /// No ordering or limit is applied; changing the returned collection must not affect storage.
    /// </summary>
    /// <param name="owner">The exact ownership key; scopes are not expanded.</param>
    /// <param name="cancellationToken">A token used to cancel this query.</param>
    /// <returns>A materialized, detached collection snapshot.</returns>
    Task<IReadOnlyList<MemoryItem>> ListByOwnerAsync(
        MemoryOwner owner,
        CancellationToken cancellationToken);
}
