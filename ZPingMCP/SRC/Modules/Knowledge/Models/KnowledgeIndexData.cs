namespace ZPingMCP.Server.Modules.Knowledge.Models;

/// <summary>Holds the materialized lookup tables for one knowledge snapshot.</summary>
/// <remarks>Read-only dictionary interfaces do not make their values immutable; do not mutate published data.</remarks>
public sealed class KnowledgeIndexData
{
    /// <summary>Gets or sets snapshot identity and build metadata.</summary>
    public required SnapshotMetadata Metadata { get; set; }

    /// <summary>Gets or sets repository catalog entries keyed by exact repository identifier.</summary>
    public required IReadOnlyDictionary<string, RepoCatalogEntry> RepoCatalogById { get; set; }

    /// <summary>Gets or sets sections keyed by <c>repoId::section</c>.</summary>
    public required IReadOnlyDictionary<string, SectionItemsEntry> SectionItemsByRepoSection { get; set; }

    /// <summary>Gets or sets items keyed by <c>repoId::section::itemId</c>.</summary>
    public required IReadOnlyDictionary<string, ItemIndexEntry> ItemIndexByRepoSectionItem { get; set; }

    /// <summary>Gets or sets backing documents keyed by their stored document keys.</summary>
    public required IReadOnlyDictionary<string, DocForwardEntry> DocForwardByDocKey { get; set; }

    /// <summary>Gets or sets embeddings keyed by the loader's document/chunk/view composite key.</summary>
    public required IReadOnlyDictionary<string, EmbeddingEntry> EmbeddingByDocKeyChunkView { get; set; }

    /// <summary>Gets or sets inverted-index postings keyed by token; empty when no inverted index is loaded.</summary>
    public required IReadOnlyDictionary<string, IReadOnlyList<InvertedPosting>> InvertedPostingsByToken { get; set; }

    /// <summary>Gets or sets optional vector-generation metadata; null when it was not supplied.</summary>
    public VectorMetadata? VectorMetadata { get; set; }
}
