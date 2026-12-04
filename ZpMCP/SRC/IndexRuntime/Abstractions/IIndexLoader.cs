using ZpMCP.Server.IndexRuntime.Models;

namespace ZpMCP.Server.IndexRuntime.Abstractions;

public interface IIndexLoader<TData> where TData : class
{
    Task<IndexLoadResult<TData>> LoadAsync(string snapshotDirectoryPath, CancellationToken cancellationToken = default);
}
