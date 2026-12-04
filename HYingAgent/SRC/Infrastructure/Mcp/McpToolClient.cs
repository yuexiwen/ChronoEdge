using ModelContextProtocol.Protocol;

namespace HYingAgent.Infrastructure.Mcp;

/// <summary>Discovers and invokes tools on configured MCP servers through reusable stdio connections.</summary>
public sealed class McpToolClient
{
    private readonly McpConnectionManager _connections;

    public McpToolClient(McpConnectionManager connections)
    {
        ArgumentNullException.ThrowIfNull(connections);
        _connections = connections;
    }

    /// <summary>Collects all discovery pages from a server advertising tool support.</summary>
    /// <param name="serverName">The exact configured server name.</param>
    /// <param name="cancellationToken">A token used to cancel connection acquisition and discovery.</param>
    /// <returns>Tools in server page order.</returns>
    /// <exception cref="NotSupportedException">The server does not advertise tool support.</exception>
    /// <exception cref="InvalidOperationException">The server repeats a pagination cursor.</exception>
    public Task<IReadOnlyList<Tool>> ListToolsAsync(string serverName, CancellationToken cancellationToken) =>
        _connections.ExecuteAsync<IReadOnlyList<Tool>>(serverName, async (client, token) =>
        {
            if (client.ServerCapabilities.Tools is null)
            {
                throw new NotSupportedException($"MCP server {serverName} does not advertise tools.");
            }
            List<Tool> tools = [];
            HashSet<string> cursors = new(StringComparer.Ordinal);
            string? cursor = null;
            do
            {
                var page = await client.ListToolsAsync(new ListToolsRequestParams { Cursor = cursor }, token);
                tools.AddRange(page.Tools);
                cursor = page.NextCursor;
                if (cursor is not null && !cursors.Add(cursor))
                {
                    throw new InvalidOperationException($"MCP server {serverName} returned a repeated tools cursor.");
                }
            } while (cursor is not null);
            return tools.ToArray();
        }, cancellationToken);

    /// <summary>Invokes a remote tool once without automatically retrying failures.</summary>
    /// <param name="serverName">The exact configured server name.</param>
    /// <param name="toolName">The nonblank remote tool name.</param>
    /// <param name="arguments">Optional JSON-serializable arguments; the outer dictionary is copied before use.</param>
    /// <param name="cancellationToken">A token used for cooperative cancellation of the request.</param>
    /// <returns>The server's MCP result, including tool-level errors without conversion to success.</returns>
    public Task<CallToolResult> CallToolAsync(
        string serverName, string toolName, IReadOnlyDictionary<string, object?>? arguments,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toolName);
        var snapshot = arguments is null ? null : new Dictionary<string, object?>(arguments);
        return _connections.ExecuteAsync(serverName, async (client, token) =>
        {
            if (client.ServerCapabilities.Tools is null)
            {
                throw new NotSupportedException($"MCP server {serverName} does not advertise tools.");
            }
            return await client.CallToolAsync(toolName, snapshot, cancellationToken: token);
        }, cancellationToken);
    }
}
