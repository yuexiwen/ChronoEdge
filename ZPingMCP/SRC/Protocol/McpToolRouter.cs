using System.Text.Json;
using Microsoft.Extensions.Logging;
using ZPingMCP.Server.Protocol.Abstractions;
using ZPingMCP.Server.Protocol.Models;

namespace ZPingMCP.Server.Protocol;

/// <summary>Routes calls by exact tool name and rejects duplicate registrations at construction.</summary>
public sealed class McpToolRouter : IMcpToolRouter
{
    private readonly IReadOnlyDictionary<string, IMcpToolHandler> _handlersByName;
    private readonly ILogger<McpToolRouter> _logger;

    public McpToolRouter(IEnumerable<IMcpToolHandler> handlers, ILogger<McpToolRouter> logger)
    {
        ArgumentNullException.ThrowIfNull(handlers);
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;

        var map = new Dictionary<string, IMcpToolHandler>(StringComparer.Ordinal);
        foreach (var handler in handlers)
        {
            if (!map.TryAdd(handler.Definition.Name, handler))
            {
                throw new InvalidOperationException($"Duplicate MCP tool handler registered: {handler.Definition.Name}");
            }
        }

        _handlersByName = map;
    }

    /// <inheritdoc />
    public IReadOnlyList<McpToolDefinition> ListTools()
    {
        return _handlersByName.Values
            .Select(handler => handler.Definition)
            .OrderBy(definition => definition.Name, StringComparer.Ordinal)
            .ToList();
    }

    /// <inheritdoc />
    public async Task<McpToolResult> InvokeAsync(string toolName, JsonElement arguments, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toolName);

        if (!_handlersByName.TryGetValue(toolName, out var handler))
        {
            _logger.LogWarning("Unknown MCP tool requested: {ToolName}", toolName);
            return new McpToolResult
            {
                Succeeded = false,
                Payload = null,
                ErrorMessage = $"Unknown tool: {toolName}"
            };
        }

        return await handler.InvokeAsync(arguments, cancellationToken);
    }
}
