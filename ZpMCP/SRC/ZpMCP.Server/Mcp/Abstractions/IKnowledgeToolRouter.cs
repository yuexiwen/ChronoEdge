using System.Text.Json;
using ZpMCP.Server.Mcp.Models;

namespace ZpMCP.Server.Mcp.Abstractions;

public interface IKnowledgeToolRouter
{
    IReadOnlyList<KnowledgeToolDefinition> ListTools();

    Task<KnowledgeToolResult> InvokeAsync(string toolName, JsonElement arguments, CancellationToken cancellationToken = default);
}
