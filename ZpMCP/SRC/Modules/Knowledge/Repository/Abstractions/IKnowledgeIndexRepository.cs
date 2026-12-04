using ZpMCP.Server.Modules.Knowledge.Repository.Models;

namespace ZpMCP.Server.Modules.Knowledge.Repository.Abstractions;

public interface IKnowledgeIndexRepository
{
    IReadOnlyList<RepositorySummary> GetRepositories();

    /// <summary>
    /// Lists all known sections under one repository.
    /// Returns empty list if repository is not found.
    /// </summary>
    IReadOnlyList<string> GetSections(string repoId);

    /// <summary>
    /// Returns all section items for one repository section.
    /// Found=false when repo or section is missing.
    /// </summary>
    SectionItemsResult GetSectionItems(string repoId, string section);

    /// <summary>
    /// Returns one item detail by repoId + section + itemId.
    /// Found=false when item or backing document is missing.
    /// </summary>
    ItemDetailResult GetItemDetail(string repoId, string section, string itemId);

    EmbeddingSearchResult SearchByEmbedding(
        string query,
        int topK = 10,
        string? repoId = null,
        string? section = null,
        IReadOnlyList<string>? viewTypes = null,
        double minScore = 0);
}
