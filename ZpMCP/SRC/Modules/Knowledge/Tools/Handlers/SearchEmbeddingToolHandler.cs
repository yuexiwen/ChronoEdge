using System.Text.Json;
using ZpMCP.Server.Protocol.Abstractions;
using ZpMCP.Server.Protocol.Models;
using ZpMCP.Server.Modules.Knowledge.Repository.Abstractions;

namespace ZpMCP.Server.Modules.Knowledge.Tools.Handlers;

public sealed class SearchEmbeddingToolHandler : IMcpToolHandler
{
    private readonly IKnowledgeIndexRepository _repository;

    public SearchEmbeddingToolHandler(IKnowledgeIndexRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public McpToolDefinition Definition => new()
    {
        Name = KnowledgeToolNames.SearchEmbedding,
        Description = "Search knowledge embeddings by semantic similarity and return ranked candidates.",
        Parameters =
        [
            new McpToolParameterDefinition
            {
                Name = "query",
                Type = "string",
                Required = true,
                Description = "Free text query to search in embedding index."
            },
            new McpToolParameterDefinition
            {
                Name = "topK",
                Type = "number",
                Required = false,
                Description = "Maximum number of ranked candidates to return."
            },
            new McpToolParameterDefinition
            {
                Name = "repoId",
                Type = "string",
                Required = false,
                Description = "Optional repository filter."
            },
            new McpToolParameterDefinition
            {
                Name = "section",
                Type = "string",
                Required = false,
                Description = "Optional section filter."
            },
            new McpToolParameterDefinition
            {
                Name = "viewTypes",
                Type = "array",
                Required = false,
                Description = "Optional view type filters (name, summary, content).",
                ItemType = "string"
            },
            new McpToolParameterDefinition
            {
                Name = "minScore",
                Type = "number",
                Required = false,
                Description = "Optional minimum score threshold in [0,1]."
            }
        ]
    };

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
