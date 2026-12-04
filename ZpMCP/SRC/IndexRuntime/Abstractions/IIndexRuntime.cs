using ZpMCP.Server.IndexRuntime.Models;

namespace ZpMCP.Server.IndexRuntime.Abstractions;

public interface IIndexRuntime
{
    string IndexId { get; }

    Task InitializeAsync(CancellationToken cancellationToken = default);

    IndexStatus GetStatus();
}
