using System.Text.Json;
using ZpMCP.Server.Protocol.Models;

namespace ZpMCP.Server.Protocol.Abstractions;

public interface IMcpToolHandler
{
    McpToolDefinition Definition { get; }

    Task<McpToolResult> InvokeAsync(JsonElement arguments, CancellationToken cancellationToken = default);
}
