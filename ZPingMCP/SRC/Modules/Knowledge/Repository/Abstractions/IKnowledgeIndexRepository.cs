using ZPingMCP.Server.Modules.Knowledge.Repository.Models;

namespace ZPingMCP.Server.Modules.Knowledge.Repository.Abstractions;

/// <summary>Queries the active knowledge snapshot without modifying its contents.</summary>
/// <remarks>Operations require an active snapshot and throw if none has been loaded.</remarks>
public interface IKnowledgeIndexRepository
{
    /// <summary>Lists repositories represented in the active snapshot.</summary>
    /// <returns>Repository summaries ordered by identifier using ordinal comparison.</returns>
    IReadOnlyList<RepositorySummary> GetRepositories();

    /// <summary>
    /// Lists all known sections under one repository.
    /// Returns empty list if repository is not found.
    /// </summary>
    /// <param name="repoId">The nonblank, exact repository identifier.</param>
    /// <returns>Section names ordered using ordinal comparison, or an empty list.</returns>
    IReadOnlyList<string> GetSections(string repoId);

    /// <summary>
    /// Returns all section items for one repository section.
    /// Found=false when repo or section is missing.
    /// </summary>
    /// <param name="repoId">The nonblank, exact repository identifier.</param>
    /// <param name="section">The nonblank, exact section name.</param>
    /// <returns>Items in stored section order; a missing section has an empty list and <c>Found = false</c>.</returns>
    SectionItemsResult GetSectionItems(string repoId, string section);

    /// <summary>
    /// Returns one item detail by repoId + section + itemId.
    /// Found=false when item or backing document is missing.
    /// </summary>
    /// <param name="repoId">The nonblank, exact repository identifier.</param>
    /// <param name="section">The nonblank, exact section name.</param>
    /// <param name="itemId">The nonblank, exact item identifier within the section.</param>
    /// <returns>The item and document content, or a result with <c>Found = false</c>.</returns>
    ItemDetailResult GetItemDetail(string repoId, string section, string itemId);

    /// <summary>Returns ranked embedding chunks matching a text query and optional filters.</summary>
    /// <param name="query">The nonblank search text.</param>
    /// <param name="topK">The positive maximum number of returned chunks; defaults to 10.</param>
    /// <param name="repoId">An exact, case-sensitive repository filter, or null for all repositories.</param>
    /// <param name="section">An exact, case-sensitive section filter, or null for all sections.</param>
    /// <param name="viewTypes">Case-insensitive view filters; null includes all, while an empty list includes none.</param>
    /// <param name="minScore">The inclusive weighted-score threshold from 0 through 1; defaults to 0.</param>
    /// <returns>At most <paramref name="topK"/> chunks ordered by descending weighted score.</returns>
    /// <remarks>
    /// The snapshot-backed implementation uses a deterministic 64-dimensional pseudo-embedding
    /// and lexical overlap, not a model-backed query embedding. Hits are not deduplicated by item.
    /// Scores include suggested weights and are not probabilities or necessarily bounded by 1.
    /// </remarks>
    /// <exception cref="ArgumentException">The query is blank or the threshold is outside the accepted range.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The requested result count is not positive.</exception>
    EmbeddingSearchResult SearchByEmbedding(
        string query,
        int topK = 10,
        string? repoId = null,
        string? section = null,
        IReadOnlyList<string>? viewTypes = null,
        double minScore = 0);
}
