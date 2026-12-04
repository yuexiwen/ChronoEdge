using System.Text.Json;
using Microsoft.Extensions.Logging;
using ZPingMCP.Server.IndexRuntime.Abstractions;
using ZPingMCP.Server.IndexRuntime.Models;
using ZPingMCP.Server.Modules.Knowledge.Models;

namespace ZPingMCP.Server.Modules.Knowledge.Loading;

/// <summary>Materializes JSON and optional search files into a detached knowledge snapshot.</summary>
public sealed class KnowledgeSnapshotLoader : IIndexLoader<KnowledgeIndexData>
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly ILogger<KnowledgeSnapshotLoader> _logger;

    public KnowledgeSnapshotLoader(ILogger<KnowledgeSnapshotLoader> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<IndexLoadResult<KnowledgeIndexData>> LoadAsync(string snapshotDirectoryPath, CancellationToken cancellationToken = default)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(snapshotDirectoryPath))
        {
            errors.Add("Snapshot directory path cannot be null or empty.");
            return Failed(errors);
        }

        if (!Directory.Exists(snapshotDirectoryPath))
        {
            errors.Add($"Snapshot directory not found: {snapshotDirectoryPath}");
            return Failed(errors);
        }

        try
        {
            var metadata = await ReadJsonAsync<SnapshotMetadata>(
                Path.Combine(snapshotDirectoryPath, "metadata.json"),
                cancellationToken,
                errors);

            var repoCatalog = await ReadJsonAsync<List<RepoCatalogEntry>>(
                Path.Combine(snapshotDirectoryPath, "repo-catalog.json"),
                cancellationToken,
                errors);

            var sectionItems = await ReadJsonAsync<List<SectionItemsEntry>>(
                Path.Combine(snapshotDirectoryPath, "section-items.json"),
                cancellationToken,
                errors);

            var itemIndex = await ReadJsonAsync<List<ItemIndexEntry>>(
                Path.Combine(snapshotDirectoryPath, "item-index.json"),
                cancellationToken,
                errors);

            var docForward = await ReadJsonAsync<List<DocForwardEntry>>(
                Path.Combine(snapshotDirectoryPath, "doc-forward.json"),
                cancellationToken,
                errors);

            var embeddings = await ReadJsonLinesAsync<EmbeddingEntry>(
                Path.Combine(snapshotDirectoryPath, "scenario-embeddings.jsonl"),
                cancellationToken,
                errors,
                required: false);

            var vectorMetadata = await ReadJsonAsync<VectorMetadata>(
                Path.Combine(snapshotDirectoryPath, "scenario-vector-metadata.json"),
                cancellationToken,
                errors,
                required: false);

            var invertedIndex = await ReadJsonAsync<InvertedIndexFile>(
                Path.Combine(snapshotDirectoryPath, "scenario-inverted-index.json"),
                cancellationToken,
                errors,
                required: false);

            if (metadata is null || repoCatalog is null || sectionItems is null || itemIndex is null || docForward is null)
            {
                return Failed(errors);
            }

            var repoCatalogById = BuildDictionary(
                repoCatalog,
                entry => entry.RepoId,
                "repo-catalog",
                errors);

            var sectionItemsByRepoSection = BuildDictionary(
                sectionItems,
                entry => BuildRepoSectionKey(entry.RepoId, entry.Section),
                "section-items",
                errors);

            var itemIndexByRepoSectionItem = BuildDictionary(
                itemIndex,
                entry => BuildRepoSectionItemKey(entry.RepoId, entry.Section, entry.ItemId),
                "item-index",
                errors);

            var docForwardByDocKey = BuildDictionary(
                docForward,
                entry => entry.DocKey,
                "doc-forward",
                errors);

            var embeddingByDocKeyChunkView = BuildDictionary(
                embeddings ?? [],
                entry => BuildEmbeddingKey(entry.DocKey, entry.ChunkId, entry.ViewType),
                "scenario-embeddings",
                errors);

            var invertedPostingsByToken = (invertedIndex?.Entries ?? [])
                .Where(entry => !string.IsNullOrWhiteSpace(entry.Token))
                .ToDictionary(
                    entry => entry.Token,
                    entry => (IReadOnlyList<InvertedPosting>)entry.Postings,
                    StringComparer.Ordinal);

            if (errors.Count > 0)
            {
                return Failed(errors);
            }

            var data = new KnowledgeIndexData
            {
                Metadata = metadata,
                RepoCatalogById = repoCatalogById,
                SectionItemsByRepoSection = sectionItemsByRepoSection,
                ItemIndexByRepoSectionItem = itemIndexByRepoSectionItem,
                DocForwardByDocKey = docForwardByDocKey,
                EmbeddingByDocKeyChunkView = embeddingByDocKeyChunkView,
                InvertedPostingsByToken = invertedPostingsByToken,
                VectorMetadata = vectorMetadata
            };

            _logger.LogInformation(
                "Loaded snapshot {SnapshotId} from {Path}. Repos={RepoCount}, Docs={DocCount}",
                metadata.SnapshotId,
                snapshotDirectoryPath,
                metadata.RepoCount,
                metadata.DocCount);

            return new IndexLoadResult<KnowledgeIndexData>
            {
                Succeeded = true,
                Snapshot = new IndexSnapshot<KnowledgeIndexData>
                {
                    SnapshotId = metadata.SnapshotId,
                    SnapshotDirectoryPath = snapshotDirectoryPath,
                    Data = data
                },
                Errors = []
            };
        }
        catch (JsonException ex)
        {
            errors.Add($"Invalid JSON format: {ex.Message}");
            return Failed(errors);
        }
        catch (IOException ex)
        {
            errors.Add($"I/O error while loading snapshot: {ex.Message}");
            return Failed(errors);
        }
    }

    private static string BuildRepoSectionKey(string repoId, string section)
    {
        return $"{repoId}::{section}";
    }

    private static string BuildRepoSectionItemKey(string repoId, string section, string itemId)
    {
        return $"{repoId}::{section}::{itemId}";
    }

    private static async Task<T?> ReadJsonAsync<T>(
        string filePath,
        CancellationToken cancellationToken,
        List<string> errors,
        bool required = true)
    {
        if (!File.Exists(filePath))
        {
            if (required)
            {
                errors.Add($"Missing required snapshot file: {Path.GetFileName(filePath)}");
            }

            return default;
        }

        await using var stream = File.OpenRead(filePath);
        var result = await JsonSerializer.DeserializeAsync<T>(stream, SerializerOptions, cancellationToken);

        if (result is null)
        {
            errors.Add($"Failed to deserialize file: {Path.GetFileName(filePath)}");
        }

        return result;
    }

    private static async Task<List<T>?> ReadJsonLinesAsync<T>(
        string filePath,
        CancellationToken cancellationToken,
        List<string> errors,
        bool required)
    {
        if (!File.Exists(filePath))
        {
            if (required)
            {
                errors.Add($"Missing required snapshot file: {Path.GetFileName(filePath)}");
            }

            return default;
        }

        var results = new List<T>();
        await using var stream = File.OpenRead(filePath);
        using var reader = new StreamReader(stream);
        var lineNumber = 0;

        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            lineNumber++;

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            try
            {
                var item = JsonSerializer.Deserialize<T>(line, SerializerOptions);
                if (item is null)
                {
                    errors.Add($"Failed to deserialize JSONL entry in {Path.GetFileName(filePath)} at line {lineNumber}.");
                    continue;
                }

                results.Add(item);
            }
            catch (JsonException ex)
            {
                errors.Add($"Invalid JSONL entry in {Path.GetFileName(filePath)} at line {lineNumber}: {ex.Message}");
            }
        }

        return results;
    }

    private static string BuildEmbeddingKey(string docKey, string chunkId, string viewType)
    {
        return $"{docKey}::{chunkId}::{viewType}";
    }

    private static IReadOnlyDictionary<string, T> BuildDictionary<T>(
        IEnumerable<T> source,
        Func<T, string> keySelector,
        string indexName,
        List<string> errors)
    {
        var map = new Dictionary<string, T>(StringComparer.Ordinal);

        foreach (var entry in source)
        {
            var key = keySelector(entry);

            if (string.IsNullOrWhiteSpace(key))
            {
                errors.Add($"{indexName} contains an entry with empty key.");
                continue;
            }

            if (!map.TryAdd(key, entry))
            {
                errors.Add($"{indexName} contains duplicate key: {key}");
            }
        }

        return map;
    }

    private IndexLoadResult<KnowledgeIndexData> Failed(List<string> errors)
    {
        _logger.LogWarning("Snapshot load failed. ErrorCount={Count}", errors.Count);
        return new IndexLoadResult<KnowledgeIndexData>
        {
            Succeeded = false,
            Snapshot = null,
            Errors = errors
        };
    }
}
