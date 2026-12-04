using System.Text.Json;
using ZpMCP.Server.Mcp.Abstractions;
using ZpMCP.Server.Mcp.Models;
using ZpMCP.Server.Repository.Abstractions;

namespace ZpMCP.Server.Mcp.Handlers;

public sealed class ListRepositoriesToolHandler : IKnowledgeToolHandler
{
    private readonly IKnowledgeIndexRepository _repository;

    public ListRepositoriesToolHandler(IKnowledgeIndexRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public KnowledgeToolDefinition Definition => new()
    {
        Name = KnowledgeToolNames.ListRepositories,
        Description = "List all repositories visible in the active knowledge snapshot.",
        Parameters = []
    };

    public Task<KnowledgeToolResult> InvokeAsync(JsonElement arguments, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new KnowledgeToolResult
        {
            Succeeded = true,
            Payload = _repository.GetRepositories(),
            ErrorMessage = null
        });
    }
}
