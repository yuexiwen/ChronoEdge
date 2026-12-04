using ZpMCP.Server.Snapshot.Models;

namespace ZpMCP.Server.Snapshot.Abstractions;

public interface ISnapshotManager
{
    Task InitializeAsync(CancellationToken cancellationToken = default);

    LoadedSnapshot GetRequiredActiveSnapshot();

    SnapshotManagerStatus GetStatus();

    IReadOnlyList<SnapshotCandidate> ListAvailableSnapshots();

    Task<SnapshotSwitchResult> TrySwitchAsync(string snapshotId, CancellationToken cancellationToken = default);
}
