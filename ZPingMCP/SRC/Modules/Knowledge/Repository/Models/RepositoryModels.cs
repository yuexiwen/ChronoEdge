namespace ZPingMCP.Server.Modules.Knowledge.Repository.Models;

/// <summary>Contains repository discovery metadata from the active snapshot.</summary>
public sealed class RepositorySummary
{
    /// <summary>Gets or sets the exact identifier accepted by repository filters and lookups.</summary>
    public required string RepoId { get; set; }

    /// <summary>Gets or sets the repository's display name.</summary>
    public required string Name { get; set; }

    /// <summary>Gets or sets the team label stored in the snapshot.</summary>
    public required string Team { get; set; }

    /// <summary>Gets or sets the repository description.</summary>
    public required string Summary { get; set; }
}

/// <summary>Identifies a section item and its backing document without loading document content.</summary>
public sealed class SectionItem
{
    /// <summary>Gets or sets the item identifier within its repository and section.</summary>
    public required string Id { get; set; }

    /// <summary>Gets or sets the item's discovery summary.</summary>
    public required string Summary { get; set; }

    /// <summary>Gets or sets the backing document identifier.</summary>
    public required string DocId { get; set; }

    /// <summary>Gets or sets the document path recorded in the snapshot, not an instruction to read a local file.</summary>
    public required string DocPath { get; set; }
}

/// <summary>Contains the items of a section or an explicit not-found outcome.</summary>
public sealed class SectionItemsResult
{
    /// <summary>Gets or sets whether the requested repository-section entry exists.</summary>
    public required bool Found { get; set; }

    /// <summary>Gets or sets the requested repository identifier.</summary>
    public required string RepoId { get; set; }

    /// <summary>Gets or sets the requested section name.</summary>
    public required string Section { get; set; }

    /// <summary>Gets or sets items in stored order; empty when the section is missing.</summary>
    public required IReadOnlyList<SectionItem> Items { get; set; }
}

/// <summary>Contains an item's backing document or an explicit not-found outcome.</summary>
public sealed class ItemDetailResult
{
    /// <summary>Gets or sets whether both the item and its backing document were found.</summary>
    public required bool Found { get; set; }

    /// <summary>Gets or sets the requested repository identifier.</summary>
    public required string RepoId { get; set; }

    /// <summary>Gets or sets the requested section name.</summary>
    public required string Section { get; set; }

    /// <summary>Gets or sets the requested item identifier.</summary>
    public required string ItemId { get; set; }

    /// <summary>Gets or sets the item summary, or null when not found.</summary>
    public string? Summary { get; set; }

    /// <summary>Gets or sets the backing document identifier, or null when not found.</summary>
    public string? DocId { get; set; }

    /// <summary>Gets or sets the recorded document path, or null when not found.</summary>
    public string? DocPath { get; set; }

    /// <summary>Gets or sets the backing document title, or null when not found.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets the complete stored document content, or null when not found.</summary>
    public string? Content { get; set; }

    /// <summary>Gets or sets the snapshot-provided content hash, or null when not found.</summary>
    public string? ContentHash { get; set; }

    /// <summary>Gets or sets the document update timestamp exposed with a zero offset, or null when not found.</summary>
    public DateTimeOffset? LastUpdated { get; set; }
}

/// <summary>Contains ranked chunk hits after filtering, thresholding, and the result limit.</summary>
public sealed class EmbeddingSearchResult
{
    /// <summary>Gets or sets the original search text.</summary>
    public required string Query { get; set; }

    /// <summary>Gets or sets the requested maximum result count.</summary>
    public required int RequestedTopK { get; set; }

    /// <summary>Gets or sets the returned hit count, not the total number of pre-limit candidates.</summary>
    public required int CandidateCount { get; set; }

    /// <summary>Gets or sets chunk hits ordered by descending weighted score; items may repeat across chunks.</summary>
    public required IReadOnlyList<EmbeddingSearchHit> Items { get; set; }
}

/// <summary>Describes one ranked embedding chunk rather than a unique knowledge item.</summary>
public sealed class EmbeddingSearchHit
{
    /// <summary>Gets or sets the one-based position in the returned result list.</summary>
    public required int Rank { get; set; }

    /// <summary>Gets or sets the weighted combined similarity/lexical score; it is not a probability.</summary>
    public required double Score { get; set; }

    /// <summary>Gets or sets cosine similarity with negative values clamped to zero, before lexical weighting.</summary>
    public required double Similarity { get; set; }

    /// <summary>Gets or sets the repository identifier used to retrieve the item.</summary>
    public required string RepoId { get; set; }

    /// <summary>Gets or sets the section name used to retrieve the item.</summary>
    public required string Section { get; set; }

    /// <summary>Gets or sets the item identifier used for detail lookup.</summary>
    public required string ItemId { get; set; }

    /// <summary>Gets or sets the backing document identifier.</summary>
    public required string DocId { get; set; }

    /// <summary>Gets or sets the document path recorded in the snapshot.</summary>
    public required string DocPath { get; set; }

    /// <summary>Gets or sets the indexed view, typically <c>name</c>, <c>summary</c>, or <c>content</c>.</summary>
    public required string ViewType { get; set; }

    /// <summary>Gets or sets the chunk identifier within the indexed document view.</summary>
    public required string ChunkId { get; set; }

    /// <summary>Gets or sets the chunk heading, if present.</summary>
    public string? Heading { get; set; }

    /// <summary>Gets or sets the snapshot-provided multiplier applied to the combined score.</summary>
    public required float SuggestedWeight { get; set; }

    /// <summary>Gets or sets trimmed chunk text, with normalized line endings, limited to 200 UTF-16 code units.</summary>
    public required string Snippet { get; set; }
}
