using ZPingMCP.Server.IndexRuntime.Abstractions;

namespace ZPingMCP.Server.Service;

public sealed class IndexStartupCoordinator
{
    private readonly IReadOnlyList<IIndexRuntime> _indexes;

    public IndexStartupCoordinator(IEnumerable<IIndexRuntime> indexes)
    {
        ArgumentNullException.ThrowIfNull(indexes);
        var registered = new Dictionary<string, IIndexRuntime>(StringComparer.Ordinal);
        foreach (var index in indexes)
        {
            if (!registered.TryAdd(index.IndexId, index))
            {
                throw new InvalidOperationException($"Duplicate index registered: {index.IndexId}");
            }
        }

        _indexes = registered.Values.ToArray();
    }

    public Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        return Task.WhenAll(_indexes.Select(async index => await index.InitializeAsync(cancellationToken)));
    }
}
