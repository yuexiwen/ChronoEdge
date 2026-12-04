using System.Text.Json;
using ZPingMCP.Server.Protocol.Abstractions;
using ZPingMCP.Server.Protocol.Models;
using ZPingMCP.Server.Modules.Knowledge.Repository.Abstractions;

namespace ZPingMCP.Server.Modules.Knowledge.Tools.Handlers;

/// <summary>Exposes a knowledge item's stored backing document as an MCP tool.</summary>
public sealed class GetItemDetailToolHandler : IMcpToolHandler
{
    private readonly IKnowledgeIndexRepository _repository;

    public GetItemDetailToolHandler(IKnowledgeIndexRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    /// <inheritdoc />
    public McpToolDefinition Definition => new()
    {
        Name = KnowledgeToolNames.GetItemDetail,
        Description = "Read a knowledge item's full backing document using identifiers from browsing or search. " +
            "Returns metadata and content, or Found=false when the item or backing document is missing.",
        Parameters =
        [
            new McpToolParameterDefinition
            {
                Name = "repoId",
                Type = "string",
                Required = true,
                Description = "Non-empty, exact, case-sensitive repository identifier from list_repositories or search_embedding."
            },
            new McpToolParameterDefinition
            {
                Name = "section",
                Type = "string",
                Required = true,
                Description = "Non-empty, exact, case-sensitive section name from list_repo_sections or search_embedding."
            },
            new McpToolParameterDefinition
            {
                Name = "itemId",
                Type = "string",
                Required = true,
                Description = "Non-empty, exact, case-sensitive item identifier from list_section_items or search_embedding."
            }
        ]
    };

    /// <inheritdoc />
    public Task<McpToolResult> InvokeAsync(JsonElement arguments, CancellationToken cancellationToken = default)
    {
        if (!TryGetRequiredString(arguments, "repoId", out var repoId, out var error))
        {
            return Task.FromResult(Failed(error));
        }

        if (!TryGetRequiredString(arguments, "section", out var section, out error))
        {
            return Task.FromResult(Failed(error));
        }

        if (!TryGetRequiredString(arguments, "itemId", out var itemId, out error))
        {
            return Task.FromResult(Failed(error));
        }

        return Task.FromResult(new McpToolResult
        {
            Succeeded = true,
            Payload = _repository.GetItemDetail(repoId!, section!, itemId!),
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
