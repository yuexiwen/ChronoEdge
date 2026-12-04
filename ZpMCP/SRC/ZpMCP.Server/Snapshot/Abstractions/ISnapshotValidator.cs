using ZpMCP.Server.Snapshot.Models;

namespace ZpMCP.Server.Snapshot.Abstractions;

public interface ISnapshotValidator
{
    Task<SnapshotValidationResult> ValidateAsync(string snapshotDirectoryPath, CancellationToken cancellationToken = default);
}
