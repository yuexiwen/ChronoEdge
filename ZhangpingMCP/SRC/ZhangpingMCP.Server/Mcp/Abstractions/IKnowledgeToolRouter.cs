using System.Text.Json;
using ZhangpingMCP.Server.Mcp.Models;

namespace ZhangpingMCP.Server.Mcp.Abstractions;

public interface IKnowledgeToolRouter
{
    IReadOnlyList<KnowledgeToolDefinition> ListTools();

    Task<KnowledgeToolResult> InvokeAsync(string toolName, JsonElement arguments, CancellationToken cancellationToken = default);
}
