using System.Text.Json;
using ZpMCP.Server.Protocol.Abstractions;
using ZpMCP.Server.Protocol.Models;
using ZpMCP.Server.Modules.Knowledge.Repository.Abstractions;

namespace ZpMCP.Server.Modules.Knowledge.Tools.Handlers;

public sealed class ListRepositoriesToolHandler : IMcpToolHandler
{
    private readonly IKnowledgeIndexRepository _repository;

    public ListRepositoriesToolHandler(IKnowledgeIndexRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public McpToolDefinition Definition => new()
    {
        Name = KnowledgeToolNames.ListRepositories,
        Description = "List all repositories visible in the active knowledge snapshot.",
        Parameters = []
    };

    public Task<McpToolResult> InvokeAsync(JsonElement arguments, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new McpToolResult
        {
            Succeeded = true,
            Payload = _repository.GetRepositories(),
            ErrorMessage = null
        });
    }
}
