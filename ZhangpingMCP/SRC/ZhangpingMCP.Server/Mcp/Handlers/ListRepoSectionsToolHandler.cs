using System.Text.Json;
using ZhangpingMCP.Server.Mcp.Abstractions;
using ZhangpingMCP.Server.Mcp.Models;
using ZhangpingMCP.Server.Repository.Abstractions;

namespace ZhangpingMCP.Server.Mcp.Handlers;

public sealed class ListRepoSectionsToolHandler : IKnowledgeToolHandler
{
    private readonly IKnowledgeIndexRepository _repository;

    public ListRepoSectionsToolHandler(IKnowledgeIndexRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public KnowledgeToolDefinition Definition => new()
    {
        Name = KnowledgeToolNames.ListRepoSections,
        Description = "List all knowledge sections available under one repository.",
        Parameters =
        [
            new KnowledgeToolParameterDefinition
            {
                Name = "repoId",
                Type = "string",
                Required = true,
                Description = "Repository identifier."
            }
        ]
    };

    public Task<KnowledgeToolResult> InvokeAsync(JsonElement arguments, CancellationToken cancellationToken = default)
    {
        if (!TryGetRequiredString(arguments, "repoId", out var repoId, out var error))
        {
            return Task.FromResult(Failed(error));
        }

        return Task.FromResult(new KnowledgeToolResult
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

    private static KnowledgeToolResult Failed(string? error)
    {
        return new KnowledgeToolResult
        {
            Succeeded = false,
            Payload = null,
            ErrorMessage = error
        };
    }
}
