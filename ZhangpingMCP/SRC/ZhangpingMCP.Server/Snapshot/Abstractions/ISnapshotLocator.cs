using ZhangpingMCP.Server.Snapshot.Models;

namespace ZhangpingMCP.Server.Snapshot.Abstractions;

public interface ISnapshotLocator
{
    IReadOnlyList<SnapshotCandidate> ListCandidates(string snapshotRootPath);

    SnapshotCandidate? ResolveLatest(string snapshotRootPath);
}
