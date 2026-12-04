using System.Text.Json;
using ZPingMCP.Server.Protocol.Models;

namespace ZPingMCP.Server.Protocol.Abstractions;

/// <summary>Exposes discovery metadata and invocation for one MCP tool.</summary>
public interface IMcpToolHandler
{
    /// <summary>Gets the definition exposed to clients through <c>tools/list</c>.</summary>
    McpToolDefinition Definition { get; }

    /// <summary>Invokes the tool with its JSON arguments.</summary>
    /// <param name="arguments">The tool-specific arguments, normally a JSON object.</param>
    /// <param name="cancellationToken">A token available to implementations that support cancellation.</param>
    /// <returns>The tool outcome and optional structured payload.</returns>
    /// <remarks>
    /// A successful tool result can contain a not-found payload. Handlers may also throw;
    /// the request processor maps those exceptions separately from tool-result failures.
    /// The current knowledge handlers execute synchronous repository reads and do not observe cancellation.
    /// </remarks>
    Task<McpToolResult> InvokeAsync(JsonElement arguments, CancellationToken cancellationToken = default);
}
