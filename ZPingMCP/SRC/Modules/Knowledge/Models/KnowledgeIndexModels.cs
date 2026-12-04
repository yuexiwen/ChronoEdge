namespace ZPingMCP.Server.Modules.Knowledge.Models;

/// <summary>Contains identity, build information, and counts imported from snapshot metadata.</summary>
public sealed class SnapshotMetadata
{
    /// <summary>Gets or sets the identifier recorded by the snapshot producer.</summary>
    public required string SnapshotId { get; set; }

    /// <summary>Gets or sets the producer's build timestamp; the serialized value determines its date-time kind.</summary>
    public required DateTime BuildTime { get; set; }

    /// <summary>Gets or sets the producer-reported repository count.</summary>
    public required int RepoCount { get; set; }

    /// <summary>Gets or sets the producer-reported document count.</summary>
    public required int DocCount { get; set; }

    /// <summary>Gets or sets the build status, checked against <c>completed</c> when configured.</summary>
    public required string Status { get; set; }
}

/// <summary>Describes a repository and its available knowledge sections.</summary>
public sealed class RepoCatalogEntry
{
    /// <summary>Gets or sets the exact repository lookup identifier.</summary>
    public required string RepoId { get; set; }

    /// <summary>Gets or sets the repository display name.</summary>
    public required string Name { get; set; }

    /// <summary>Gets or sets the producer-supplied team label.</summary>
    public required string Team { get; set; }

    /// <summary>Gets or sets the repository discovery summary.</summary>
    public required string Summary { get; set; }

    /// <summary>Gets or sets the section names available for this repository.</summary>
    public required List<string> Sections { get; set; }
}

/// <summary>Groups item summaries for one repository-section lookup key.</summary>
public sealed class SectionItemsEntry
{
    /// <summary>Gets or sets the owning repository identifier.</summary>
    public required string RepoId { get; set; }

    /// <summary>Gets or sets the exact section name.</summary>
    public required string Section { get; set; }

    /// <summary>Gets or sets item summaries in the producer's stored order.</summary>
    public required List<SectionItemSummary> Items { get; set; }
}

/// <summary>Describes a discoverable section item without its backing document content.</summary>
public sealed class SectionItemSummary
{
    /// <summary>Gets or sets the item identifier within its repository and section.</summary>
    public required string Id { get; set; }

    /// <summary>Gets or sets the item discovery summary.</summary>
    public required string Summary { get; set; }

    /// <summary>Gets or sets the backing document identifier.</summary>
    public required string DocId { get; set; }

    /// <summary>Gets or sets the document path recorded by the producer.</summary>
    public required string DocPath { get; set; }
}

/// <summary>Links a repository-section item to its backing document lookup key.</summary>
public sealed class ItemIndexEntry
{
    /// <summary>Gets or sets the producer-supplied item key.</summary>
    public required string ItemKey { get; set; }

    /// <summary>Gets or sets the exact repository identifier.</summary>
    public required string RepoId { get; set; }

    /// <summary>Gets or sets the exact section name.</summary>
    public required string Section { get; set; }

    /// <summary>Gets or sets the item identifier within the repository and section.</summary>
    public required string ItemId { get; set; }

    /// <summary>Gets or sets the item summary returned by detail queries.</summary>
    public required string Summary { get; set; }

    /// <summary>Gets or sets the backing document identifier.</summary>
    public required string DocId { get; set; }

    /// <summary>Gets or sets the document path recorded by the producer.</summary>
    public required string DocPath { get; set; }

    /// <summary>Gets or sets the key used to join this item to the document-forward table.</summary>
    public required string DocKey { get; set; }
}

/// <summary>Contains stored document content and metadata used to answer item-detail queries.</summary>
public sealed class DocForwardEntry
{
    /// <summary>Gets or sets the exact key used by item and search entries to identify this document.</summary>
    public required string DocKey { get; set; }

    /// <summary>Gets or sets the owning repository identifier.</summary>
    public required string RepoId { get; set; }

    /// <summary>Gets or sets the document identifier.</summary>
    public required string DocId { get; set; }

    /// <summary>Gets or sets the source section name.</summary>
    public required string Section { get; set; }

    /// <summary>Gets or sets the source item identifier.</summary>
    public required string ItemId { get; set; }

    /// <summary>Gets or sets the source document path; queries use stored content rather than reading this path.</summary>
    public required string DocPath { get; set; }

    /// <summary>Gets or sets the document title.</summary>
    public required string Title { get; set; }

    /// <summary>Gets or sets the complete document text stored in the snapshot.</summary>
    public required string Content { get; set; }

    /// <summary>Gets or sets the producer-provided content hash.</summary>
    public required string ContentHash { get; set; }

    /// <summary>Gets or sets the source update timestamp, interpreted with a zero offset by detail queries.</summary>
    public required DateTime LastUpdated { get; set; }
}

/// <summary>
/// Embedding entry loaded from scenario-embeddings.jsonl.
/// </summary>
public sealed class EmbeddingEntry
{
    /// <summary>Gets or sets the owning repository identifier.</summary>
    public required string RepoId { get; set; }

    /// <summary>Gets or sets the source section name.</summary>
    public required string Section { get; set; }

    /// <summary>Gets or sets the item identifier used for detail lookup.</summary>
    public required string ItemId { get; set; }

    /// <summary>Gets or sets the backing document lookup key.</summary>
    public required string DocKey { get; set; }

    /// <summary>Gets or sets the backing document identifier.</summary>
    public required string DocId { get; set; }

    /// <summary>Gets or sets the recorded document path.</summary>
    public required string DocPath { get; set; }

    /// <summary>Gets or sets the indexed representation, typically name, summary, or content.</summary>
    public required string ViewType { get; set; }

    /// <summary>Gets or sets the chunk identifier used with the document key and view to identify an embedding.</summary>
    public required string ChunkId { get; set; }

    /// <summary>Gets or sets the producer-supplied chunk ordering value.</summary>
    public required int ChunkOrder { get; set; }

    /// <summary>Gets or sets the optional section heading for this chunk.</summary>
    public string? Heading { get; set; }

    /// <summary>Gets or sets whether the producer marked this chunk as a leading section.</summary>
    public required bool IsLeadingSection { get; set; }

    /// <summary>Gets or sets the multiplier applied to the combined search score.</summary>
    public required float SuggestedWeight { get; set; }

    /// <summary>Gets or sets the source title associated with the embedding.</summary>
    public required string Title { get; set; }

    /// <summary>Gets or sets the source summary associated with the embedding.</summary>
    public required string Summary { get; set; }

    /// <summary>Gets or sets chunk text used for lexical scoring and result snippets.</summary>
    public required string Text { get; set; }

    /// <summary>Gets or sets the stored vector compared with the locally generated query vector.</summary>
    public required List<float> Embedding { get; set; }

    /// <summary>Gets or sets the producer-provided content hash.</summary>
    public required string ContentHash { get; set; }
}

/// <summary>Describes how the snapshot producer generated its stored vectors.</summary>
/// <remarks>This metadata does not cause the query implementation to call the named embedding model.</remarks>
public sealed class VectorMetadata
{
    /// <summary>Gets or sets the snapshot identifier associated with these vectors.</summary>
    public required string SnapshotId { get; set; }

    /// <summary>Gets or sets the producer-reported UTC generation timestamp.</summary>
    public required DateTime GeneratedAtUtc { get; set; }

    /// <summary>Gets or sets the producer-reported embedding model name.</summary>
    public required string EmbeddingModel { get; set; }

    /// <summary>Gets or sets the producer-reported vector dimensions.</summary>
    public required int EmbeddingDimensions { get; set; }

    /// <summary>Gets or sets the producer-reported distance metric.</summary>
    public required string DistanceMetric { get; set; }

    /// <summary>Gets or sets whether the producer reports normalized vectors.</summary>
    public required bool Normalized { get; set; }

    /// <summary>Gets or sets the producer-reported scenario count.</summary>
    public required int ScenarioCount { get; set; }

    /// <summary>Gets or sets the number of name-view entries reported by the producer.</summary>
    public required int NameViewCount { get; set; }

    /// <summary>Gets or sets the number of summary-view entries reported by the producer.</summary>
    public required int SummaryViewCount { get; set; }

    /// <summary>Gets or sets the number of content-view entries reported by the producer.</summary>
    public required int ContentViewCount { get; set; }

    /// <summary>Gets or sets the producer-reported count of leading content sections.</summary>
    public required int ContentLeadingSectionCount { get; set; }
}

/// <summary>
/// Inverted index loaded from scenario-inverted-index.json.
/// </summary>
public sealed class InvertedIndexFile
{
    /// <summary>Gets or sets the snapshot identifier associated with the inverted index.</summary>
    public required string SnapshotId { get; set; }

    /// <summary>Gets or sets the producer-reported UTC generation timestamp.</summary>
    public required DateTime GeneratedAtUtc { get; set; }

    /// <summary>Gets or sets the producer-reported indexed token count.</summary>
    public required int TokenCount { get; set; }

    /// <summary>Gets or sets token entries loaded into the token-to-postings table.</summary>
    public required List<InvertedIndexEntry> Entries { get; set; }
}

/// <summary>Associates one indexed token with its matching document chunks.</summary>
public sealed class InvertedIndexEntry
{
    /// <summary>Gets or sets the indexed token used as the lookup key.</summary>
    public required string Token { get; set; }

    /// <summary>Gets or sets the chunk references containing this token.</summary>
    public required List<InvertedPosting> Postings { get; set; }
}

/// <summary>Identifies a token occurrence aggregate within one document chunk and view.</summary>
public sealed class InvertedPosting
{
    /// <summary>Gets or sets the owning repository identifier.</summary>
    public required string RepoId { get; set; }

    /// <summary>Gets or sets the source section name.</summary>
    public required string Section { get; set; }

    /// <summary>Gets or sets the source item identifier.</summary>
    public required string ItemId { get; set; }

    /// <summary>Gets or sets the backing document lookup key.</summary>
    public required string DocKey { get; set; }

    /// <summary>Gets or sets the indexed document representation.</summary>
    public required string ViewType { get; set; }

    /// <summary>Gets or sets the chunk identifier within that representation.</summary>
    public required string ChunkId { get; set; }

    /// <summary>Gets or sets the producer-reported token occurrence count in the chunk.</summary>
    public required int TermFrequency { get; set; }
}
