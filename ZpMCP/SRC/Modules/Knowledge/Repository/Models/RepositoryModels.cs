namespace ZpMCP.Server.Modules.Knowledge.Repository.Models;

public sealed class RepositorySummary
{
    public required string RepoId { get; set; }

    public required string Name { get; set; }

    public required string Team { get; set; }

    public required string Summary { get; set; }
}

public sealed class SectionItem
{
    public required string Id { get; set; }

    public required string Summary { get; set; }

    public required string DocId { get; set; }

    public required string DocPath { get; set; }
}

public sealed class SectionItemsResult
{
    public required bool Found { get; set; }

    public required string RepoId { get; set; }

    public required string Section { get; set; }

    public required IReadOnlyList<SectionItem> Items { get; set; }
}

public sealed class ItemDetailResult
{
    public required bool Found { get; set; }

    public required string RepoId { get; set; }

    public required string Section { get; set; }

    public required string ItemId { get; set; }

    public string? Summary { get; set; }

    public string? DocId { get; set; }

    public string? DocPath { get; set; }

    public string? Title { get; set; }

    public string? Content { get; set; }

    public string? ContentHash { get; set; }

    public DateTimeOffset? LastUpdated { get; set; }
}

public sealed class EmbeddingSearchResult
{
    public required string Query { get; set; }

    public required int RequestedTopK { get; set; }

    public required int CandidateCount { get; set; }

    public required IReadOnlyList<EmbeddingSearchHit> Items { get; set; }
}

public sealed class EmbeddingSearchHit
{
    public required int Rank { get; set; }

    public required double Score { get; set; }

    public required double Similarity { get; set; }

    public required string RepoId { get; set; }

    public required string Section { get; set; }

    public required string ItemId { get; set; }

    public required string DocId { get; set; }

    public required string DocPath { get; set; }

    public required string ViewType { get; set; }

    public required string ChunkId { get; set; }

    public string? Heading { get; set; }

    public required float SuggestedWeight { get; set; }

    public required string Snippet { get; set; }
}
