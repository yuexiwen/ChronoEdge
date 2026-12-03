using System.Text.Json;
using ZhangpingMCP.Server.Mcp.Abstractions;
using ZhangpingMCP.Server.Mcp.Models;
using ZhangpingMCP.Server.Repository.Abstractions;

namespace ZhangpingMCP.Server.Mcp.Handlers;

public sealed class GetItemDetailToolHandler : IKnowledgeToolHandler
{
    private readonly IKnowledgeIndexRepository _repository;

    public GetItemDetailToolHandler(IKnowledgeIndexRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public KnowledgeToolDefinition Definition => new()
    {
        Name = KnowledgeToolNames.GetItemDetail,
        Description = "Get the full detail of one knowledge item by repoId, section, and itemId.",
        Parameters =
        [
            new KnowledgeToolParameterDefinition
            {
                Name = "repoId",
                Type = "string",
                Required = true,
                Description = "Repository identifier."
            },
            new KnowledgeToolParameterDefinition
            {
                Name = "section",
                Type = "string",
                Required = true,
                Description = "Knowledge section name."
            },
            new KnowledgeToolParameterDefinition
            {
                Name = "itemId",
                Type = "string",
                Required = true,
                Description = "Knowledge item identifier under the given section."
            }
        ]
    };

    public Task<KnowledgeToolResult> InvokeAsync(JsonElement arguments, CancellationToken cancellationToken = default)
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

        return Task.FromResult(new KnowledgeToolResult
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
