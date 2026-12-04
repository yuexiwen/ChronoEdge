namespace ZpMCP.Server.Modules.Knowledge.Models;

public sealed class SnapshotMetadata
{
    public required string SnapshotId { get; set; }

    public required DateTime BuildTime { get; set; }

    public required int RepoCount { get; set; }

    public required int DocCount { get; set; }

    public required string Status { get; set; }
}

public sealed class RepoCatalogEntry
{
    public required string RepoId { get; set; }

    public required string Name { get; set; }

    public required string Team { get; set; }

    public required string Summary { get; set; }

    public required List<string> Sections { get; set; }
}

public sealed class SectionItemsEntry
{
    public required string RepoId { get; set; }

    public required string Section { get; set; }

    public required List<SectionItemSummary> Items { get; set; }
}

public sealed class SectionItemSummary
{
    public required string Id { get; set; }

    public required string Summary { get; set; }

    public required string DocId { get; set; }

    public required string DocPath { get; set; }
}

public sealed class ItemIndexEntry
{
    public required string ItemKey { get; set; }

    public required string RepoId { get; set; }

    public required string Section { get; set; }

    public required string ItemId { get; set; }

    public required string Summary { get; set; }

    public required string DocId { get; set; }

    public required string DocPath { get; set; }

    public required string DocKey { get; set; }
}

public sealed class DocForwardEntry
{
    public required string DocKey { get; set; }

    public required string RepoId { get; set; }

    public required string DocId { get; set; }

    public required string Section { get; set; }

    public required string ItemId { get; set; }

    public required string DocPath { get; set; }

    public required string Title { get; set; }

    public required string Content { get; set; }

    public required string ContentHash { get; set; }

    public required DateTime LastUpdated { get; set; }
}

/// <summary>
/// Embedding entry loaded from scenario-embeddings.jsonl.
/// </summary>
public sealed class EmbeddingEntry
{
    public required string RepoId { get; set; }

    public required string Section { get; set; }

    public required string ItemId { get; set; }

    public required string DocKey { get; set; }

    public required string DocId { get; set; }

    public required string DocPath { get; set; }

    public required string ViewType { get; set; }

    public required string ChunkId { get; set; }

    public required int ChunkOrder { get; set; }

    public string? Heading { get; set; }

    public required bool IsLeadingSection { get; set; }

    public required float SuggestedWeight { get; set; }

    public required string Title { get; set; }

    public required string Summary { get; set; }

    public required string Text { get; set; }

    public required List<float> Embedding { get; set; }

    public required string ContentHash { get; set; }
}

public sealed class VectorMetadata
{
    public required string SnapshotId { get; set; }

    public required DateTime GeneratedAtUtc { get; set; }

    public required string EmbeddingModel { get; set; }

    public required int EmbeddingDimensions { get; set; }

    public required string DistanceMetric { get; set; }

    public required bool Normalized { get; set; }

    public required int ScenarioCount { get; set; }

    public required int NameViewCount { get; set; }

    public required int SummaryViewCount { get; set; }

    public required int ContentViewCount { get; set; }

    public required int ContentLeadingSectionCount { get; set; }
}

/// <summary>
/// Inverted index loaded from scenario-inverted-index.json.
/// </summary>
public sealed class InvertedIndexFile
{
    public required string SnapshotId { get; set; }

    public required DateTime GeneratedAtUtc { get; set; }

    public required int TokenCount { get; set; }

    public required List<InvertedIndexEntry> Entries { get; set; }
}

public sealed class InvertedIndexEntry
{
    public required string Token { get; set; }

    public required List<InvertedPosting> Postings { get; set; }
}

public sealed class InvertedPosting
{
    public required string RepoId { get; set; }

    public required string Section { get; set; }

    public required string ItemId { get; set; }

    public required string DocKey { get; set; }

    public required string ViewType { get; set; }

    public required string ChunkId { get; set; }

    public required int TermFrequency { get; set; }
}
