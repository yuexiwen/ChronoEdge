using System.Text.Json;
using ZpMCP.Server.Protocol.Abstractions;
using ZpMCP.Server.Protocol.Models;
using ZpMCP.Server.Modules.Knowledge.Repository.Abstractions;

namespace ZpMCP.Server.Modules.Knowledge.Tools.Handlers;

/// <summary>Exposes repository discovery for the active knowledge snapshot.</summary>
public sealed class ListRepositoriesToolHandler : IMcpToolHandler
{
    private readonly IKnowledgeIndexRepository _repository;

    public ListRepositoriesToolHandler(IKnowledgeIndexRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    /// <inheritdoc />
    public McpToolDefinition Definition => new()
    {
        Name = KnowledgeToolNames.ListRepositories,
        Description = "Discover repository identifiers and summaries in the active knowledge snapshot before browsing sections. " +
            "Takes no arguments and returns repositories ordered by identifier using ordinal comparison.",
        Parameters = []
    };

    /// <inheritdoc />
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
