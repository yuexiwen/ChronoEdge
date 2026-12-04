using System.Text.Json;
using ZpMCP.Server.Protocol.Models;

namespace ZpMCP.Server.Protocol.Abstractions;

public interface IMcpToolRouter
{
    IReadOnlyList<McpToolDefinition> ListTools();

    Task<McpToolResult> InvokeAsync(string toolName, JsonElement arguments, CancellationToken cancellationToken = default);
}
