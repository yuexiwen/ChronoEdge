using ZPingMCP.Server.IndexRuntime.Models;

namespace ZPingMCP.Server.IndexRuntime.Abstractions;

/// <summary>Exposes initialization and status for a configured index instance.</summary>
public interface IIndexRuntime
{
    /// <summary>Gets the configured index instance identifier, not the active snapshot identifier.</summary>
    string IndexId { get; }

    /// <summary>Attempts to activate the configured startup snapshot.</summary>
    /// <param name="cancellationToken">A token passed to snapshot validation and loading.</param>
    /// <returns>A task that completes after the initialization attempt.</returns>
    /// <remarks>
    /// Startup failure policy determines whether reported failures throw or are logged.
    /// Completion alone does not guarantee an active snapshot; inspect <see cref="GetStatus"/>.
    /// </remarks>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads current activation status without loading a snapshot.</summary>
    /// <returns>The active identifier and the latest recorded refresh/error information.</returns>
    IndexStatus GetStatus();
}
