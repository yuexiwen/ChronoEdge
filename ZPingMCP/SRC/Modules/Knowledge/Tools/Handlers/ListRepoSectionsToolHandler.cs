using System.Text.Json;
using ZPingMCP.Server.Protocol.Abstractions;
using ZPingMCP.Server.Protocol.Models;
using ZPingMCP.Server.Modules.Knowledge.Repository.Abstractions;

namespace ZPingMCP.Server.Modules.Knowledge.Tools.Handlers;

/// <summary>Exposes section discovery for a repository in the active snapshot.</summary>
public sealed class ListRepoSectionsToolHandler : IMcpToolHandler
{
    private readonly IKnowledgeIndexRepository _repository;

    public ListRepoSectionsToolHandler(IKnowledgeIndexRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    /// <inheritdoc />
    public McpToolDefinition Definition => new()
    {
        Name = KnowledgeToolNames.ListRepoSections,
        Description = "Discover section names for a repository before calling list_section_items. " +
            "Returns names in ordinal order, or an empty list when the repository is missing.",
        Parameters =
        [
            new McpToolParameterDefinition
            {
                Name = "repoId",
                Type = "string",
                Required = true,
                Description = "Non-empty, exact, case-sensitive repository identifier from list_repositories."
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

        return Task.FromResult(new McpToolResult
        {
            Succeeded = true,
            Payload = _repository.GetSections(repoId!),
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
