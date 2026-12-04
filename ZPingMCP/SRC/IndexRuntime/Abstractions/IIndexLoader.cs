using ZPingMCP.Server.IndexRuntime.Models;

namespace ZPingMCP.Server.IndexRuntime.Abstractions;

/// <summary>Materializes module-specific snapshot data without activating it.</summary>
/// <typeparam name="TData">The data type produced by the module's loader.</typeparam>
public interface IIndexLoader<TData> where TData : class
{
    /// <summary>Loads a candidate directory into a snapshot.</summary>
    /// <param name="snapshotDirectoryPath">The snapshot directory to read.</param>
    /// <param name="cancellationToken">A token passed to asynchronous reads.</param>
    /// <returns>A result containing the snapshot on success or diagnostic errors on failure.</returns>
    Task<IndexLoadResult<TData>> LoadAsync(string snapshotDirectoryPath, CancellationToken cancellationToken = default);
}
