using ZhangpingMCP.Server.Snapshot.Models;

namespace ZhangpingMCP.Server.Snapshot.Abstractions;

public interface ISnapshotValidator
{
    Task<SnapshotValidationResult> ValidateAsync(string snapshotDirectoryPath, CancellationToken cancellationToken = default);
}
