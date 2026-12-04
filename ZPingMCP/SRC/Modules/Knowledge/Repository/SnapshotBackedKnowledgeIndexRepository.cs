using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using ZPingMCP.Server.Modules.Knowledge.Repository.Abstractions;
using ZPingMCP.Server.Modules.Knowledge.Repository.Models;
using ZPingMCP.Server.IndexRuntime.Abstractions;
using ZPingMCP.Server.Modules.Knowledge.Models;

namespace ZPingMCP.Server.Modules.Knowledge.Repository;

/// <summary>Queries one captured active snapshot per operation without external embedding-service calls.</summary>
public sealed class SnapshotBackedKnowledgeIndexRepository : IKnowledgeIndexRepository
{
    private static readonly Regex TokenRegex = new(@"[\p{L}\p{Nd}]{2,}", RegexOptions.Compiled);
    private const int EmbeddingDimensions = 64;

    private readonly IIndexManager<KnowledgeIndexData> _snapshotManager;
    private readonly ILogger<SnapshotBackedKnowledgeIndexRepository> _logger;

    public SnapshotBackedKnowledgeIndexRepository(
        IIndexManager<KnowledgeIndexData> snapshotManager,
        ILogger<SnapshotBackedKnowledgeIndexRepository> logger)
    {
        ArgumentNullException.ThrowIfNull(snapshotManager);
        ArgumentNullException.ThrowIfNull(logger);

        _snapshotManager = snapshotManager;
        _logger = logger;
    }

    /// <inheritdoc />
    public IReadOnlyList<RepositorySummary> GetRepositories()
    {
        var snapshot = _snapshotManager.GetRequiredActiveSnapshot().Data;

        return snapshot.RepoCatalogById.Values
            .Select(repo => new RepositorySummary
            {
                RepoId = repo.RepoId,
                Name = repo.Name,
                Team = repo.Team,
                Summary = repo.Summary
            })
            .OrderBy(repo => repo.RepoId, StringComparer.Ordinal)
            .ToList();
    }

    /// <inheritdoc />
    public IReadOnlyList<string> GetSections(string repoId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(repoId);

        var snapshot = _snapshotManager.GetRequiredActiveSnapshot().Data;

        if (!snapshot.RepoCatalogById.TryGetValue(repoId, out var repo))
        {
            _logger.LogDebug("Repository not found for section query. RepoId={RepoId}", repoId);
            return [];
        }

        return repo.Sections
            .OrderBy(section => section, StringComparer.Ordinal)
            .ToList();
    }

    /// <inheritdoc />
    public SectionItemsResult GetSectionItems(string repoId, string section)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(repoId);
        ArgumentException.ThrowIfNullOrWhiteSpace(section);

        var snapshot = _snapshotManager.GetRequiredActiveSnapshot().Data;
        var key = BuildRepoSectionKey(repoId, section);

        if (!snapshot.SectionItemsByRepoSection.TryGetValue(key, out var sectionEntry))
        {
            return new SectionItemsResult
            {
                Found = false,
                RepoId = repoId,
                Section = section,
                Items = []
            };
        }

        var items = sectionEntry.Items
            .Select(item => new SectionItem
            {
                Id = item.Id,
                Summary = item.Summary,
                DocId = item.DocId,
                DocPath = item.DocPath
            })
            .ToList();

        return new SectionItemsResult
        {
            Found = true,
            RepoId = repoId,
            Section = section,
            Items = items
        };
    }

    /// <inheritdoc />
    public ItemDetailResult GetItemDetail(string repoId, string section, string itemId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(repoId);

        ArgumentException.ThrowIfNullOrWhiteSpace(section);

        ArgumentException.ThrowIfNullOrWhiteSpace(itemId);

        var snapshot = _snapshotManager.GetRequiredActiveSnapshot().Data;
        var itemKey = BuildRepoSectionItemKey(repoId, section, itemId);

        if (!snapshot.ItemIndexByRepoSectionItem.TryGetValue(itemKey, out var itemEntry))
        {
            return NotFoundItemDetail(repoId, section, itemId);
        }

        if (!snapshot.DocForwardByDocKey.TryGetValue(itemEntry.DocKey, out var docEntry))
        {
            _logger.LogWarning(
                "Item found but backing doc is missing. RepoId={RepoId}, Section={Section}, ItemId={ItemId}, DocKey={DocKey}",
                repoId,
                section,
                itemId,
                itemEntry.DocKey);

            return NotFoundItemDetail(repoId, section, itemId);
        }

        return new ItemDetailResult
        {
            Found = true,
            RepoId = repoId,
            Section = section,
            ItemId = itemId,
            Summary = itemEntry.Summary,
            DocId = itemEntry.DocId,
            DocPath = itemEntry.DocPath,
            Title = docEntry.Title,
            Content = docEntry.Content,
            ContentHash = docEntry.ContentHash,
            LastUpdated = new DateTimeOffset(docEntry.LastUpdated, TimeSpan.Zero)
        };
    }

    /// <inheritdoc />
    public EmbeddingSearchResult SearchByEmbedding(
        string query,
        int topK = 10,
        string? repoId = null,
        string? section = null,
        IReadOnlyList<string>? viewTypes = null,
        double minScore = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(topK);

        if (minScore < 0 || minScore > 1)
        {
            throw new ArgumentException("minScore must be in [0,1].", nameof(minScore));
        }

        var snapshot = _snapshotManager.GetRequiredActiveSnapshot().Data;
        // Keep this local approximation distinct from a model-backed query embedding.
        var queryVector = ComputePseudoEmbedding(query, EmbeddingDimensions);

        var allowedViewTypes = viewTypes is null
            ? null
            : new HashSet<string>(viewTypes.Where(v => !string.IsNullOrWhiteSpace(v)), StringComparer.OrdinalIgnoreCase);

        var candidates = snapshot.EmbeddingByDocKeyChunkView.Values
            .Where(entry => repoId is null || string.Equals(entry.RepoId, repoId, StringComparison.Ordinal))
            .Where(entry => section is null || string.Equals(entry.Section, section, StringComparison.Ordinal))
            .Where(entry => allowedViewTypes is null || allowedViewTypes.Contains(entry.ViewType))
            .Select(entry =>
            {
                var similarity = CosineSimilarity(queryVector, entry.Embedding);
                var lexical = ComputeLexicalScore(query, entry.Text);
                var score = ((0.85 * similarity) + (0.15 * lexical)) * entry.SuggestedWeight;

                return new
                {
                    Entry = entry,
                    Similarity = similarity,
                    Score = score
                };
            })
            .Where(candidate => candidate.Score >= minScore)
            .OrderByDescending(candidate => candidate.Score)
            .ThenBy(candidate => candidate.Entry.RepoId, StringComparer.Ordinal)
            .ThenBy(candidate => candidate.Entry.Section, StringComparer.Ordinal)
            .ThenBy(candidate => candidate.Entry.ItemId, StringComparer.Ordinal)
            .Take(topK)
            .ToList();

        var hits = candidates
            .Select((candidate, index) => new EmbeddingSearchHit
            {
                Rank = index + 1,
                Score = candidate.Score,
                Similarity = candidate.Similarity,
                RepoId = candidate.Entry.RepoId,
                Section = candidate.Entry.Section,
                ItemId = candidate.Entry.ItemId,
                DocId = candidate.Entry.DocId,
                DocPath = candidate.Entry.DocPath,
                ViewType = candidate.Entry.ViewType,
                ChunkId = candidate.Entry.ChunkId,
                Heading = candidate.Entry.Heading,
                SuggestedWeight = candidate.Entry.SuggestedWeight,
                Snippet = BuildSnippet(candidate.Entry.Text)
            })
            .ToList();

        return new EmbeddingSearchResult
        {
            Query = query,
            RequestedTopK = topK,
            CandidateCount = hits.Count,
            Items = hits
        };
    }

    private static ItemDetailResult NotFoundItemDetail(string repoId, string section, string itemId)
    {
        return new ItemDetailResult
        {
            Found = false,
            RepoId = repoId,
            Section = section,
            ItemId = itemId,
            Summary = null,
            DocId = null,
            DocPath = null,
            Title = null,
            Content = null,
            ContentHash = null,
            LastUpdated = null
        };
    }

    private static string BuildRepoSectionKey(string repoId, string section)
    {
        return $"{repoId}::{section}";
    }

    private static string BuildRepoSectionItemKey(string repoId, string section, string itemId)
    {
        return $"{repoId}::{section}::{itemId}";
    }

    private static string BuildSnippet(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        var normalized = text.Replace("\r\n", "\n", StringComparison.Ordinal).Trim();
        return normalized.Length <= 200 ? normalized : normalized[..200];
    }

    private static double CosineSimilarity(IReadOnlyList<float> left, IReadOnlyList<float> right)
    {
        var length = Math.Min(left.Count, right.Count);
        if (length == 0)
        {
            return 0;
        }

        double dot = 0;
        double leftNorm = 0;
        double rightNorm = 0;

        for (var i = 0; i < length; i++)
        {
            dot += left[i] * right[i];
            leftNorm += left[i] * left[i];
            rightNorm += right[i] * right[i];
        }

        if (leftNorm == 0 || rightNorm == 0)
        {
            return 0;
        }

        var cosine = dot / (Math.Sqrt(leftNorm) * Math.Sqrt(rightNorm));
        return Math.Max(0, cosine);
    }

    private static double ComputeLexicalScore(string query, string text)
    {
        var queryTokens = EnumerateTokens(query).ToList();
        if (queryTokens.Count == 0 || string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        var textTokens = new HashSet<string>(EnumerateTokens(text), StringComparer.Ordinal);
        if (textTokens.Count == 0)
        {
            return 0;
        }

        var matched = queryTokens.Count(token => textTokens.Contains(token));
        return (double)matched / queryTokens.Count;
    }

    private static List<float> ComputePseudoEmbedding(string text, int dimensions)
    {
        var vector = new float[dimensions];
        var tokens = EnumerateTokens(text).ToList();
        if (tokens.Count == 0)
        {
            return vector.ToList();
        }

        foreach (var token in tokens)
        {
            var tokenHash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            for (var i = 0; i < dimensions; i++)
            {
                vector[i] += (tokenHash[i % tokenHash.Length] / 255.0f) - 0.5f;
            }
        }

        var norm = MathF.Sqrt(vector.Sum(value => value * value));
        if (norm > 0)
        {
            for (var i = 0; i < dimensions; i++)
            {
                vector[i] /= norm;
            }
        }

        return vector.ToList();
    }

    private static IEnumerable<string> EnumerateTokens(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            yield break;
        }

        foreach (Match match in TokenRegex.Matches(text))
        {
            var token = match.Value.ToLowerInvariant();
            if (token.Length >= 2)
            {
                yield return token;
            }
        }
    }
}
