namespace ZpMCP.Server.Modules.Knowledge.Models;

public sealed class KnowledgeIndexData
{
    public required SnapshotMetadata Metadata { get; set; }

    public required IReadOnlyDictionary<string, RepoCatalogEntry> RepoCatalogById { get; set; }

    public required IReadOnlyDictionary<string, SectionItemsEntry> SectionItemsByRepoSection { get; set; }

    public required IReadOnlyDictionary<string, ItemIndexEntry> ItemIndexByRepoSectionItem { get; set; }

    public required IReadOnlyDictionary<string, DocForwardEntry> DocForwardByDocKey { get; set; }

    public required IReadOnlyDictionary<string, EmbeddingEntry> EmbeddingByDocKeyChunkView { get; set; }

    public required IReadOnlyDictionary<string, IReadOnlyList<InvertedPosting>> InvertedPostingsByToken { get; set; }

    public VectorMetadata? VectorMetadata { get; set; }
}
