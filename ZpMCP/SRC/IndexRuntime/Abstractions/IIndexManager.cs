using ZpMCP.Server.IndexRuntime.Models;

namespace ZpMCP.Server.IndexRuntime.Abstractions;

public interface IIndexManager<TData> : IIndexRuntime where TData : class
{
    IndexSnapshot<TData> GetRequiredActiveSnapshot();

    IReadOnlyList<SnapshotCandidate> ListAvailableSnapshots();

    Task<SnapshotSwitchResult> TrySwitchAsync(string snapshotId, CancellationToken cancellationToken = default);
}
