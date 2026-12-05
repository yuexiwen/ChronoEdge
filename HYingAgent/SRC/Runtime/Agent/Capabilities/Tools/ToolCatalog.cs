using System.Text.Json;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Models;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Responses;

namespace HYingAgent.Runtime.Agent.Capabilities.Tools;

internal sealed record ToolRegistration(string Name,
    Func<CancellationToken, ValueTask<ToolDefinition>> DescribeAsync,
    Func<InvokeToolRequest, CancellationToken, Task<ToolResult>> InvokeAsync)
{
    public static ToolRegistration Local(ILocalTool tool)
    {
        ArgumentNullException.ThrowIfNull(tool);
        var definition = tool.Definition;
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.Description);
        using var schema = JsonDocument.Parse(definition.InputJsonSchema);
        if (schema.RootElement.ValueKind != JsonValueKind.Object)
        {
            throw new ArgumentException("Tool input schemas must be JSON objects.", nameof(tool));
        }
        if (definition.Timeout is { } timeout &&
            (timeout <= TimeSpan.Zero || timeout.TotalMilliseconds > uint.MaxValue - 1))
        {
            throw new ArgumentException("Tool timeout must fit a positive cancellation timer.", nameof(tool));
        }
        return new(definition.Name, _ => ValueTask.FromResult(definition), tool.InvokeAsync);
    }
}

internal sealed class ToolCatalog(IEnumerable<ToolRegistration> entries)
{
    public IReadOnlyDictionary<string, ToolRegistration> Entries { get; } = Index(entries);

    private static Dictionary<string, ToolRegistration> Index(IEnumerable<ToolRegistration> entries)
    {
        var index = new Dictionary<string, ToolRegistration>(StringComparer.Ordinal);
        foreach (var entry in entries)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(entry.Name);
            if (!index.TryAdd(entry.Name, entry))
            {
                throw new ArgumentException($"Duplicate tool name: {entry.Name}.", nameof(entries));
            }
        }
        return index;
    }
}
