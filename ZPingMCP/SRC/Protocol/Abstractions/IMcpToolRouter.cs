using System.Text.Json;
using ZPingMCP.Server.Protocol.Models;

namespace ZPingMCP.Server.Protocol.Abstractions;

/// <summary>Discovers registered MCP tools and dispatches calls by exact name.</summary>
public interface IMcpToolRouter
{
    /// <summary>Lists registered tool definitions.</summary>
    /// <returns>Definitions ordered by name using ordinal comparison.</returns>
    IReadOnlyList<McpToolDefinition> ListTools();

    /// <summary>Dispatches a call to the handler registered under the supplied name.</summary>
    /// <param name="toolName">The nonblank, case-sensitive registered name.</param>
    /// <param name="arguments">The arguments passed unchanged to the handler.</param>
    /// <param name="cancellationToken">A token forwarded unchanged to the handler.</param>
    /// <returns>The handler result, or a failed tool result when the name is unknown.</returns>
    /// <remarks>Handler exceptions propagate to the caller; the router does not retry calls.</remarks>
    Task<McpToolResult> InvokeAsync(string toolName, JsonElement arguments, CancellationToken cancellationToken = default);
}
