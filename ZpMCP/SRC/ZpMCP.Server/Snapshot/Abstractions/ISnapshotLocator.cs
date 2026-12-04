using ZpMCP.Server.Snapshot.Models;

namespace ZpMCP.Server.Snapshot.Abstractions;

public interface ISnapshotLocator
{
    IReadOnlyList<SnapshotCandidate> ListCandidates(string snapshotRootPath);

    SnapshotCandidate? ResolveLatest(string snapshotRootPath);
}
