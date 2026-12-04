using ZPingMCP.Server.IndexRuntime.Models;

namespace ZPingMCP.Server.IndexRuntime.Abstractions;
/// <summary>
/// Thread-safe holder of the currently active snapshot.
/// </summary>
/// <typeparam name="TData">The module-specific data published as one snapshot.</typeparam>
/// <remarks>Publication is atomic; callers must treat the snapshot and its data as read-only.</remarks>
public interface IActiveIndexStore<TData> where TData : class
{
    /// <summary>Reads the currently published snapshot without loading or validating it.</summary>
    /// <returns>The active snapshot, or null before the first publication.</returns>
    IndexSnapshot<TData>? GetActive();

    /// <summary>Atomically publishes a snapshot for subsequent readers.</summary>
    /// <param name="nextSnapshot">The fully loaded snapshot to publish.</param>
    /// <returns>The previously active snapshot, or null if none was active.</returns>
    IndexSnapshot<TData>? Swap(IndexSnapshot<TData> nextSnapshot);
}
