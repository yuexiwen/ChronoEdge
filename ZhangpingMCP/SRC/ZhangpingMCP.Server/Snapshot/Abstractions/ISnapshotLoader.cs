using ZhangpingMCP.Server.Snapshot.Models;

namespace ZhangpingMCP.Server.Snapshot.Abstractions;

public interface ISnapshotLoader
{
    Task<SnapshotLoadResult> LoadAsync(string snapshotDirectoryPath, CancellationToken cancellationToken = default);
}
