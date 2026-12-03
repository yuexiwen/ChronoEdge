using System.Text.Json;
using Microsoft.Extensions.Logging;
using ZhangpingMCP.Server.Mcp.Abstractions;
using ZhangpingMCP.Server.Mcp.Models;

namespace ZhangpingMCP.Server.Mcp;

public sealed class KnowledgeToolRouter : IKnowledgeToolRouter
{
    private readonly IReadOnlyDictionary<string, IKnowledgeToolHandler> _handlersByName;
    private readonly ILogger<KnowledgeToolRouter> _logger;

    public KnowledgeToolRouter(IEnumerable<IKnowledgeToolHandler> handlers, ILogger<KnowledgeToolRouter> logger)
    {
        ArgumentNullException.ThrowIfNull(handlers);
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;

        var map = new Dictionary<string, IKnowledgeToolHandler>(StringComparer.Ordinal);
        foreach (var handler in handlers)
        {
            if (!map.TryAdd(handler.Definition.Name, handler))
            {
                throw new InvalidOperationException($"Duplicate MCP tool handler registered: {handler.Definition.Name}");
            }
        }

        _handlersByName = map;
    }

    public IReadOnlyList<KnowledgeToolDefinition> ListTools()
    {
        return _handlersByName.Values
            .Select(handler => handler.Definition)
            .OrderBy(definition => definition.Name, StringComparer.Ordinal)
            .ToList();
    }

    public async Task<KnowledgeToolResult> InvokeAsync(string toolName, JsonElement arguments, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toolName);

        if (!_handlersByName.TryGetValue(toolName, out var handler))
        {
            _logger.LogWarning("Unknown MCP tool requested: {ToolName}", toolName);
            return new KnowledgeToolResult
            {
                Succeeded = false,
                Payload = null,
                ErrorMessage = $"Unknown tool: {toolName}"
            };
        }

        return await handler.InvokeAsync(arguments, cancellationToken);
    }
}
