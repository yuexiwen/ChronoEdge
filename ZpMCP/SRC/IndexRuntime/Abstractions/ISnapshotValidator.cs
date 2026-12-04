using ZpMCP.Server.IndexRuntime.Models;

namespace ZpMCP.Server.IndexRuntime.Abstractions;

public interface ISnapshotValidator
{
    Task<SnapshotValidationResult> ValidateAsync(string snapshotDirectoryPath, CancellationToken cancellationToken = default);
}
