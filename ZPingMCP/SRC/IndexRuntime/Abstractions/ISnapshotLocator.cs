using ZPingMCP.Server.IndexRuntime.Models;

namespace ZPingMCP.Server.IndexRuntime.Abstractions;

/// <summary>Discovers snapshot locations without validating their contents.</summary>
public interface ISnapshotLocator
{
    /// <summary>Lists candidates under a snapshot root.</summary>
    /// <param name="snapshotRootPath">The root path interpreted by the locator.</param>
    /// <returns>Discovered candidates; the file-system locator orders timestamp-shaped names newest first.</returns>
    IReadOnlyList<SnapshotCandidate> ListCandidates(string snapshotRootPath);

    /// <summary>Selects the latest candidate according to the locator's ordering.</summary>
    /// <param name="snapshotRootPath">The root path interpreted by the locator.</param>
    /// <returns>The selected candidate, or null if none are discovered.</returns>
    SnapshotCandidate? ResolveLatest(string snapshotRootPath);
}
