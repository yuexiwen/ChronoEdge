namespace ZPingMCP.Server.IndexRuntime;

public sealed class IndexOptions
{
    public required string IndexId { get; init; }

    public required string IndexType { get; init; }

    public required string SnapshotRootPath { get; init; }

    public string LoadMode { get; init; } = "Latest";

    public string? ActiveSnapshotId { get; init; }

    public bool StartupFailFast { get; init; } = true;
}
