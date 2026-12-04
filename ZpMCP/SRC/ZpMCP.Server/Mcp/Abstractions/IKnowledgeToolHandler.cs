using System.Text.Json;
using ZpMCP.Server.Mcp.Models;

namespace ZpMCP.Server.Mcp.Abstractions;

public interface IKnowledgeToolHandler
{
    KnowledgeToolDefinition Definition { get; }

    Task<KnowledgeToolResult> InvokeAsync(JsonElement arguments, CancellationToken cancellationToken = default);
}
