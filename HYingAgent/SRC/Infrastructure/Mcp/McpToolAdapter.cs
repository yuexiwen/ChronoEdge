using System.Text.Json;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Models;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Responses;
using HYingAgent.Runtime.Agent.Capabilities.Tools;
using ModelContextProtocol.Protocol;

namespace HYingAgent.Infrastructure.Mcp;

/// <summary>Adapts a fixed server/tool pair to the agent catalog without exposing MCP protocol types.</summary>
internal sealed class McpToolAdapter(McpToolClient client, string server, string remoteName, string alias)
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private ToolDefinition? _definition;

    internal static IEnumerable<ToolRegistration> Registrations(McpSettings settings, McpToolClient client)
    {
        foreach (var server in settings.Servers)
        {
            foreach (var mapping in server.Tools)
            {
                if (!server.Enabled)
                {
                    throw new ArgumentException($"Cannot map tools from disabled MCP server {server.Name}.");
                }
                ArgumentException.ThrowIfNullOrWhiteSpace(mapping.RemoteName);
                var adapter = new McpToolAdapter(client, server.Name, mapping.RemoteName, mapping.Alias);
                yield return new(mapping.Alias, adapter.DescribeAsync, adapter.InvokeAsync);
            }
        }
    }

    private async ValueTask<ToolDefinition> DescribeAsync(CancellationToken token)
    {
        await _gate.WaitAsync(token);
        try
        {
            if (_definition is not null)
            {
                return _definition;
            }
            var tools = await client.ListToolsAsync(server, token);
            var tool = tools.SingleOrDefault(item => item.Name == remoteName)
                ?? throw new KeyNotFoundException($"MCP server {server} does not advertise {remoteName}.");
            if (tool.InputSchema.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidOperationException($"Invalid input schema for MCP tool {alias}.");
            }
            return _definition = new(alias, string.IsNullOrWhiteSpace(tool.Description) ? remoteName : tool.Description,
                tool.InputSchema.GetRawText(), HasSideEffects: tool.Annotations?.ReadOnlyHint != true);
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<ToolResult> InvokeAsync(InvokeToolRequest request, CancellationToken token)
    {
        using var json = JsonDocument.Parse(request.Call.ArgumentsJson);
        var arguments = json.RootElement.EnumerateObject()
            .ToDictionary(property => property.Name, property => (object?)property.Value, StringComparer.Ordinal);
        var response = await client.CallToolAsync(server, remoteName, arguments, token);
        if (response.IsError == true)
        {
            var text = string.Join("\n", response.Content.OfType<TextContentBlock>().Select(block => block.Text));
            return new(ToolCallStatus.Failed, null, string.IsNullOrWhiteSpace(text)
                ? $"MCP tool {alias} reported an error." : text);
        }
        if (response.StructuredContent is { } structured)
        {
            return new(ToolCallStatus.Succeeded, structured.GetRawText());
        }
        if (response.Content.Any(block => block is not TextContentBlock))
        {
            throw new NotSupportedException($"MCP tool {alias} returned unsupported non-text content.");
        }
        var blocks = response.Content.Cast<TextContentBlock>().Select(block => block.Text).ToArray();
        var content = string.Join("\n", blocks);
        return new(ToolCallStatus.Succeeded, string.IsNullOrWhiteSpace(content) ? JsonSerializer.Serialize(blocks) : content);
    }
}
