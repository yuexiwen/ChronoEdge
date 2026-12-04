using ZPingMCP.Server.IndexRuntime.Models;

namespace ZPingMCP.Server.IndexRuntime.Abstractions;

/// <summary>Checks a snapshot directory before loading and activation.</summary>
public interface ISnapshotValidator
{
    /// <summary>Validates required files and module-specific snapshot metadata.</summary>
    /// <param name="snapshotDirectoryPath">The candidate directory to inspect.</param>
    /// <param name="cancellationToken">A token passed to asynchronous validation reads.</param>
    /// <returns>Validation diagnostics; an empty error list means the checks passed.</returns>
    Task<SnapshotValidationResult> ValidateAsync(string snapshotDirectoryPath, CancellationToken cancellationToken = default);
}
