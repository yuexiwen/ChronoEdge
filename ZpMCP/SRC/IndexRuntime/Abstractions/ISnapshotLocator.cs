using ZpMCP.Server.IndexRuntime.Models;

namespace ZpMCP.Server.IndexRuntime.Abstractions;

public interface ISnapshotLocator
{
    IReadOnlyList<SnapshotCandidate> ListCandidates(string snapshotRootPath);

    SnapshotCandidate? ResolveLatest(string snapshotRootPath);
}
