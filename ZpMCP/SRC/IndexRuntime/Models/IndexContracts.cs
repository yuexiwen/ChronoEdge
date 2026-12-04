namespace ZpMCP.Server.IndexRuntime.Models;

public sealed class SnapshotCandidate
{
    public required string SnapshotId { get; set; }

    public required string DirectoryPath { get; set; }
}

public sealed class IndexSnapshot<TData> where TData : class
{
    public required string SnapshotId { get; init; }

    public required string SnapshotDirectoryPath { get; init; }

    public required TData Data { get; init; }
}

public sealed class SnapshotValidationResult
{
    public bool IsValid => Errors.Count == 0;

    public required List<string> Errors { get; set; }
}

public sealed class IndexLoadResult<TData> where TData : class
{
    public required bool Succeeded { get; set; }

    public IndexSnapshot<TData>? Snapshot { get; set; }

    public required List<string> Errors { get; set; }
}

public sealed class IndexStatus
{
    public required string IndexId { get; init; }

    public required string IndexType { get; init; }

    public required bool IsInitialized { get; init; }

    public string? ActiveSnapshotId { get; init; }

    public DateTimeOffset? LastRefreshAtUtc { get; init; }

    public string? LastError { get; init; }
}

public sealed class SnapshotSwitchResult
{
    public required bool Succeeded { get; set; }

    public string? PreviousSnapshotId { get; set; }

    public string? ActiveSnapshotId { get; set; }

    public string? ErrorMessage { get; set; }
}
