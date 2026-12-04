using System.Text.Json;
using ZPingMCP.Server.Protocol.Abstractions;
using ZPingMCP.Server.Protocol.Models;
using ZPingMCP.Server.Modules.Knowledge.Repository.Abstractions;

namespace ZPingMCP.Server.Modules.Knowledge.Tools.Handlers;

/// <summary>Exposes knowledge-item discovery within one repository section.</summary>
public sealed class ListSectionItemsToolHandler : IMcpToolHandler
{
    private readonly IKnowledgeIndexRepository _repository;

    public ListSectionItemsToolHandler(IKnowledgeIndexRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    /// <inheritdoc />
    public McpToolDefinition Definition => new()
    {
        Name = KnowledgeToolNames.ListSectionItems,
        Description = "Discover item identifiers, summaries, and document references within a repository section. " +
            "Use the identifiers with get_item_detail. Returns Found=false and no items when the repository or section is missing.",
        Parameters =
        [
            new McpToolParameterDefinition
            {
                Name = "repoId",
                Type = "string",
                Required = true,
                Description = "Non-empty, exact, case-sensitive repository identifier from list_repositories."
            },
            new McpToolParameterDefinition
            {
                Name = "section",
                Type = "string",
                Required = true,
                Description = "Non-empty, exact, case-sensitive section name from list_repo_sections, such as modules or architecture."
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

        return Task.FromResult(new McpToolResult
        {
            Succeeded = true,
            Payload = _repository.GetSectionItems(repoId!, section!),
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
