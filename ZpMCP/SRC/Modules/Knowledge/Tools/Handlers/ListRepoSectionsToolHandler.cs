using System.Text.Json;
using ZpMCP.Server.Protocol.Abstractions;
using ZpMCP.Server.Protocol.Models;
using ZpMCP.Server.Modules.Knowledge.Repository.Abstractions;

namespace ZpMCP.Server.Modules.Knowledge.Tools.Handlers;

public sealed class ListRepoSectionsToolHandler : IMcpToolHandler
{
    private readonly IKnowledgeIndexRepository _repository;

    public ListRepoSectionsToolHandler(IKnowledgeIndexRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public McpToolDefinition Definition => new()
    {
        Name = KnowledgeToolNames.ListRepoSections,
        Description = "List all knowledge sections available under one repository.",
        Parameters =
        [
            new McpToolParameterDefinition
            {
                Name = "repoId",
                Type = "string",
                Required = true,
                Description = "Repository identifier."
            }
        ]
    };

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
