using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ZPingMCP.Server.IndexRuntime.Abstractions;
using ZPingMCP.Server.IndexRuntime.Models;

namespace ZPingMCP.Server.Modules.Knowledge.Loading;

/// <summary>Checks required knowledge files and configured metadata constraints before loading.</summary>
public sealed class KnowledgeSnapshotValidator : ISnapshotValidator
{
    private static readonly string[] RequiredFiles =
    [
        "metadata.json",
        "repo-catalog.json",
        "section-items.json",
        "item-index.json",
        "doc-forward.json"
    ];

    private readonly KnowledgeIndexOptions _options;
    private readonly ILogger<KnowledgeSnapshotValidator> _logger;

    public KnowledgeSnapshotValidator(
        IOptions<KnowledgeIndexOptions> options,
        ILogger<KnowledgeSnapshotValidator> logger)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(options.Value, nameof(options));
        ArgumentNullException.ThrowIfNull(logger);

        _options = options.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<SnapshotValidationResult> ValidateAsync(
        string snapshotDirectoryPath,
        CancellationToken cancellationToken = default)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(snapshotDirectoryPath))
        {
            errors.Add("Snapshot directory path cannot be null or empty.");
            return new SnapshotValidationResult { Errors = errors };
        }

        if (!Directory.Exists(snapshotDirectoryPath))
        {
            errors.Add($"Snapshot directory not found: {snapshotDirectoryPath}");
            return new SnapshotValidationResult { Errors = errors };
        }

        foreach (var fileName in RequiredFiles)
        {
            var fullPath = Path.Combine(snapshotDirectoryPath, fileName);
            if (!File.Exists(fullPath))
            {
                errors.Add($"Missing required snapshot file: {fileName}");
            }
        }

        if (errors.Count > 0)
        {
            return new SnapshotValidationResult { Errors = errors };
        }

        try
        {
            var metadataPath = Path.Combine(snapshotDirectoryPath, "metadata.json");
            var metadataDoc = await ReadJsonAsync(metadataPath, cancellationToken);

            var snapshotId = TryGetString(metadataDoc.RootElement, "snapshotId");
            var status = TryGetString(metadataDoc.RootElement, "status");

            if (string.IsNullOrWhiteSpace(snapshotId))
            {
                errors.Add("metadata.json: 'snapshotId' is missing or empty.");
            }

            if (string.IsNullOrWhiteSpace(status))
            {
                errors.Add("metadata.json: 'status' is missing or empty.");
            }
            else if (_options.RequireCompletedStatus &&
                     !status.Equals("completed", StringComparison.OrdinalIgnoreCase))
            {
                errors.Add("metadata.json: 'status' must be 'completed'.");
            }

            var vectorMetadataPath = Path.Combine(snapshotDirectoryPath, "scenario-vector-metadata.json");
            var invertedIndexPath = Path.Combine(snapshotDirectoryPath, "scenario-inverted-index.json");
            var embeddingsPath = Path.Combine(snapshotDirectoryPath, "scenario-embeddings.jsonl");

            if (File.Exists(vectorMetadataPath))
            {
                var vectorMetadataDoc = await ReadJsonAsync(vectorMetadataPath, cancellationToken);
                var vectorSnapshotId = TryGetString(vectorMetadataDoc.RootElement, "snapshotId");
                if (!string.IsNullOrWhiteSpace(snapshotId) &&
                    !string.Equals(vectorSnapshotId, snapshotId, StringComparison.Ordinal))
                {
                    errors.Add("scenario-vector-metadata.json: 'snapshotId' does not match metadata.json.");
                }
            }

            if (File.Exists(invertedIndexPath))
            {
                var invertedIndexDoc = await ReadJsonAsync(invertedIndexPath, cancellationToken);
                var invertedSnapshotId = TryGetString(invertedIndexDoc.RootElement, "snapshotId");
                if (!string.IsNullOrWhiteSpace(snapshotId) &&
                    !string.Equals(invertedSnapshotId, snapshotId, StringComparison.Ordinal))
                {
                    errors.Add("scenario-inverted-index.json: 'snapshotId' does not match metadata.json.");
                }
            }

            if (File.Exists(embeddingsPath) && !File.Exists(vectorMetadataPath))
            {
                errors.Add("scenario-embeddings.jsonl exists but scenario-vector-metadata.json is missing.");
            }

            var docForwardPath = Path.Combine(snapshotDirectoryPath, "doc-forward.json");
            var docForwardDoc = await ReadJsonAsync(docForwardPath, cancellationToken);
            var docKeySet = new HashSet<string>(StringComparer.Ordinal);

            if (docForwardDoc.RootElement.ValueKind != JsonValueKind.Array)
            {
                errors.Add("doc-forward.json must be a JSON array.");
            }
            else
            {
                foreach (var item in docForwardDoc.RootElement.EnumerateArray())
                {
                    var docKey = TryGetString(item, "docKey");
                    if (string.IsNullOrWhiteSpace(docKey))
                    {
                        errors.Add("doc-forward.json contains an entry with missing 'docKey'.");
                        continue;
                    }

                    docKeySet.Add(docKey);
                }
            }

            var itemIndexPath = Path.Combine(snapshotDirectoryPath, "item-index.json");
            var itemIndexDoc = await ReadJsonAsync(itemIndexPath, cancellationToken);
            var itemKeySet = new HashSet<string>(StringComparer.Ordinal);

            if (itemIndexDoc.RootElement.ValueKind != JsonValueKind.Array)
            {
                errors.Add("item-index.json must be a JSON array.");
            }
            else
            {
                foreach (var item in itemIndexDoc.RootElement.EnumerateArray())
                {
                    var repoId = TryGetString(item, "repoId");
                    var section = TryGetString(item, "section");
                    var itemId = TryGetString(item, "itemId");
                    var docKey = TryGetString(item, "docKey");

                    if (string.IsNullOrWhiteSpace(repoId) ||
                        string.IsNullOrWhiteSpace(section) ||
                        string.IsNullOrWhiteSpace(itemId))
                    {
                        errors.Add("item-index.json contains an entry with missing repoId/section/itemId.");
                    }
                    else
                    {
                        itemKeySet.Add(BuildRepoSectionItemKey(repoId, section, itemId));
                    }

                    if (string.IsNullOrWhiteSpace(docKey))
                    {
                        errors.Add("item-index.json contains an entry with missing 'docKey'.");
                        continue;
                    }

                    if (!docKeySet.Contains(docKey))
                    {
                        errors.Add($"item-index references docKey '{docKey}' not found in doc-forward.");
                    }
                }
            }

            var sectionItemsPath = Path.Combine(snapshotDirectoryPath, "section-items.json");
            var sectionItemsDoc = await ReadJsonAsync(sectionItemsPath, cancellationToken);

            if (sectionItemsDoc.RootElement.ValueKind != JsonValueKind.Array)
            {
                errors.Add("section-items.json must be a JSON array.");
            }
            else
            {
                foreach (var sectionEntry in sectionItemsDoc.RootElement.EnumerateArray())
                {
                    var repoId = TryGetString(sectionEntry, "repoId");
                    var section = TryGetString(sectionEntry, "section");

                    if (string.IsNullOrWhiteSpace(repoId) || string.IsNullOrWhiteSpace(section))
                    {
                        errors.Add("section-items.json contains an entry with missing 'repoId' or 'section'.");
                        continue;
                    }

                    if (!sectionEntry.TryGetProperty("items", out var itemsElement) ||
                        itemsElement.ValueKind != JsonValueKind.Array)
                    {
                        errors.Add($"section-items entry ({repoId}, {section}) has invalid 'items'.");
                        continue;
                    }

                    foreach (var item in itemsElement.EnumerateArray())
                    {
                        var itemId = TryGetString(item, "id");
                        if (string.IsNullOrWhiteSpace(itemId))
                        {
                            errors.Add($"section-items entry ({repoId}, {section}) contains item with missing 'id'.");
                            continue;
                        }

                        var key = BuildRepoSectionItemKey(repoId, section, itemId);
                        if (!itemKeySet.Contains(key))
                        {
                            errors.Add($"section-items entry ({repoId}, {section}, {itemId}) not found in item-index.");
                        }
                    }
                }
            }
        }
        catch (JsonException ex)
        {
            errors.Add($"Invalid JSON format: {ex.Message}");
        }
        catch (IOException ex)
        {
            errors.Add($"I/O error while validating snapshot: {ex.Message}");
        }

        if (errors.Count == 0)
        {
            _logger.LogInformation("Snapshot validation passed for {Path}", snapshotDirectoryPath);
        }
        else
        {
            _logger.LogWarning("Snapshot validation failed for {Path}. ErrorCount={Count}", snapshotDirectoryPath, errors.Count);
        }

        return new SnapshotValidationResult { Errors = errors };
    }

    private static async Task<JsonDocument> ReadJsonAsync(string path, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        return await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
    }

    private static string? TryGetString(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            return null;
        }

        return property.ValueKind == JsonValueKind.String ? property.GetString() : null;
    }

    private static string BuildRepoSectionItemKey(string repoId, string section, string itemId)
    {
        return $"{repoId}::{section}::{itemId}";
    }
}
