using System.Text.Json;
using ZPingMCP.Server.Protocol.Abstractions;
using ZPingMCP.Server.Protocol.Models;
using ZPingMCP.Server.Modules.Knowledge.Repository.Abstractions;

namespace ZPingMCP.Server.Modules.Knowledge.Tools.Handlers;

/// <summary>Exposes ranked snapshot chunk search as an MCP tool.</summary>
public sealed class SearchEmbeddingToolHandler : IMcpToolHandler
{
    private readonly IKnowledgeIndexRepository _repository;

    public SearchEmbeddingToolHandler(IKnowledgeIndexRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    /// <inheritdoc />
    public McpToolDefinition Definition => new()
    {
        Name = KnowledgeToolNames.SearchEmbedding,
        Description = "Find ranked knowledge chunks for a text query, optionally filtered by repository, section, or view. " +
            "Uses a local deterministic pseudo-embedding plus lexical overlap, not a query embedding model. " +
            "Returns chunk snippets and item identifiers for get_item_detail; multiple hits may refer to the same item.",
        Parameters =
        [
            new McpToolParameterDefinition
            {
                Name = "query",
                Type = "string",
                Required = true,
                Description = "Non-empty text to search for in the active snapshot's embedding chunks."
            },
            new McpToolParameterDefinition
            {
                Name = "topK",
                Type = "number",
                Required = false,
                Description = "Positive integer maximum number of ranked chunks to return. Defaults to 10."
            },
            new McpToolParameterDefinition
            {
                Name = "repoId",
                Type = "string",
                Required = false,
                Description = "Optional exact, case-sensitive repository identifier from list_repositories. Omit for all repositories."
            },
            new McpToolParameterDefinition
            {
                Name = "section",
                Type = "string",
                Required = false,
                Description = "Optional exact, case-sensitive section name from list_repo_sections. Omit for all sections."
            },
            new McpToolParameterDefinition
            {
                Name = "viewTypes",
                Type = "array",
                Required = false,
                Description = "Optional case-insensitive view filters, typically name, summary, or content. " +
                    "Omit or pass an empty array for all views.",
                ItemType = "string"
            },
            new McpToolParameterDefinition
            {
                Name = "minScore",
                Type = "number",
                Required = false,
                Description = "Inclusive minimum weighted ranking score in [0,1]. Defaults to 0. Scores are not probabilities."
            }
        ]
    };

    /// <inheritdoc />
    public Task<McpToolResult> InvokeAsync(JsonElement arguments, CancellationToken cancellationToken = default)
    {
        if (!TryGetRequiredString(arguments, "query", out var query, out var error))
        {
            return Task.FromResult(Failed(error));
        }

        var topK = TryGetInt(arguments, "topK") ?? 10;
        var repoId = TryGetString(arguments, "repoId");
        var section = TryGetString(arguments, "section");
        var minScore = TryGetDouble(arguments, "minScore") ?? 0;
        var viewTypes = TryGetStringArray(arguments, "viewTypes");

        return Task.FromResult(new McpToolResult
        {
            Succeeded = true,
            Payload = _repository.SearchByEmbedding(
                query!,
                topK,
                repoId,
                section,
                viewTypes,
                minScore),
            ErrorMessage = null
        });
    }

    private static bool TryGetRequiredString(JsonElement arguments, string propertyName, out string? value, out string? error)
    {
        value = null;
        error = null;

        if (arguments.ValueKind != JsonValueKind.Object ||
            !arguments.TryGetProperty(propertyName, out var property) ||
            property.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(property.GetString()))
        {
            error = $"Missing required string argument: {propertyName}";
            return false;
        }

        value = property.GetString();
        return true;
    }

    private static string? TryGetString(JsonElement arguments, string propertyName)
    {
        if (arguments.ValueKind != JsonValueKind.Object ||
            !arguments.TryGetProperty(propertyName, out var property) ||
            property.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        var value = property.GetString();
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    private static int? TryGetInt(JsonElement arguments, string propertyName)
    {
        if (arguments.ValueKind != JsonValueKind.Object ||
            !arguments.TryGetProperty(propertyName, out var property))
        {
            return null;
        }

        if (property.ValueKind == JsonValueKind.Number && property.TryGetInt32(out var intValue))
        {
            return intValue;
        }

        return null;
    }

    private static double? TryGetDouble(JsonElement arguments, string propertyName)
    {
        if (arguments.ValueKind != JsonValueKind.Object ||
            !arguments.TryGetProperty(propertyName, out var property))
        {
            return null;
        }

        if (property.ValueKind == JsonValueKind.Number && property.TryGetDouble(out var value))
        {
            return value;
        }

        return null;
    }

    private static IReadOnlyList<string>? TryGetStringArray(JsonElement arguments, string propertyName)
    {
        if (arguments.ValueKind != JsonValueKind.Object ||
            !arguments.TryGetProperty(propertyName, out var property) ||
            property.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        var list = property.EnumerateArray()
            .Where(item => item.ValueKind == JsonValueKind.String)
            .Select(item => item.GetString())
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => value!)
            .ToList();

        return list.Count == 0 ? null : list;
    }

    private static McpToolResult Failed(string? error)
    {
        return new McpToolResult
        {
            Succeeded = false,
            Payload = null,
            ErrorMessage = error
        };
    }
}
