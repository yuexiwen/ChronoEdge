using System.Text.Json;
using ZhangpingMCP.Server.Mcp.Models;

namespace ZhangpingMCP.Server.Mcp.Abstractions;

public interface IKnowledgeToolHandler
{
    KnowledgeToolDefinition Definition { get; }

    Task<KnowledgeToolResult> InvokeAsync(JsonElement arguments, CancellationToken cancellationToken = default);
}
