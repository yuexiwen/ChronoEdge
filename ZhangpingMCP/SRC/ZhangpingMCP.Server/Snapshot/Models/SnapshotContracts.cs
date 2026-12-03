namespace ZhangpingMCP.Server.Snapshot.Models;

public sealed class SnapshotCandidate
{
    public required string SnapshotId { get; set; }

    public required string DirectoryPath { get; set; }
}

public sealed class LoadedSnapshot
{
    public required SnapshotMetadata Metadata { get; set; }

    public required string SnapshotDirectoryPath { get; set; }

    public required IReadOnlyDictionary<string, RepoCatalogEntry> RepoCatalogById { get; set; }

    public required IReadOnlyDictionary<string, SectionItemsEntry> SectionItemsByRepoSection { get; set; }

    public required IReadOnlyDictionary<string, ItemIndexEntry> ItemIndexByRepoSectionItem { get; set; }

    public required IReadOnlyDictionary<string, DocForwardEntry> DocForwardByDocKey { get; set; }

    public required IReadOnlyDictionary<string, EmbeddingEntry> EmbeddingByDocKeyChunkView { get; set; }

    public required IReadOnlyDictionary<string, IReadOnlyList<InvertedPosting>> InvertedPostingsByToken { get; set; }

    public VectorMetadata? VectorMetadata { get; set; }
}

public sealed class SnapshotValidationResult
{
    public bool IsValid => Errors.Count == 0;

    public required List<string> Errors { get; set; }
}

public sealed class SnapshotLoadResult
{
    public required bool Succeeded { get; set; }

    public LoadedSnapshot? Snapshot { get; set; }

    public required List<string> Errors { get; set; }
}

public sealed class SnapshotManagerStatus
{
    public required bool IsInitialized { get; set; }

    public string? ActiveSnapshotId { get; set; }

    public DateTimeOffset? LastRefreshAtUtc { get; set; }

    public string? LastError { get; set; }
}

public sealed class SnapshotSwitchResult
{
    public required bool Succeeded { get; set; }

    public string? PreviousSnapshotId { get; set; }

    public string? ActiveSnapshotId { get; set; }

    public string? ErrorMessage { get; set; }
}
