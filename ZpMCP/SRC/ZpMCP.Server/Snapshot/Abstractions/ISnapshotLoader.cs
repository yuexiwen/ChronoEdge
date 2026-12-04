using ZpMCP.Server.Snapshot.Models;

namespace ZpMCP.Server.Snapshot.Abstractions;

public interface ISnapshotLoader
{
    Task<SnapshotLoadResult> LoadAsync(string snapshotDirectoryPath, CancellationToken cancellationToken = default);
}
