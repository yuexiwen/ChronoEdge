using ZPingMCP.Server.IndexRuntime.Models;

namespace ZPingMCP.Server.IndexRuntime.Abstractions;

/// <summary>Coordinates snapshot discovery, validation, loading, and activation for one index.</summary>
/// <typeparam name="TData">The module-specific data held by each snapshot.</typeparam>
public interface IIndexManager<TData> : IIndexRuntime where TData : class
{
    /// <summary>Retrieves the active snapshot without triggering initialization.</summary>
    /// <returns>The currently active snapshot; consumers must not mutate it.</returns>
    /// <exception cref="InvalidOperationException">No snapshot is active.</exception>
    IndexSnapshot<TData> GetRequiredActiveSnapshot();

    /// <summary>Lists discovered candidates without validating or loading their contents.</summary>
    /// <returns>The candidates under the configured root, in locator-defined order.</returns>
    IReadOnlyList<SnapshotCandidate> ListAvailableSnapshots();

    /// <summary>Validates and loads a named candidate before replacing the active snapshot.</summary>
    /// <param name="snapshotId">The nonblank identifier of a discovered candidate.</param>
    /// <param name="cancellationToken">A token passed to validation and loading.</param>
    /// <returns>The switch outcome, including previous and resulting active identifiers.</returns>
    /// <remarks>
    /// A missing candidate or reported validation/load failure leaves the existing snapshot active.
    /// The method does not catch all dependency exceptions or serialize concurrent switches.
    /// </remarks>
    Task<SnapshotSwitchResult> TrySwitchAsync(string snapshotId, CancellationToken cancellationToken = default);
}
