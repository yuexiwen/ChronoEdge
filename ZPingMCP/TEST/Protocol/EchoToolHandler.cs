using System.Text.Json;
using ZPingMCP.Server.Protocol.Abstractions;
using ZPingMCP.Server.Protocol.Models;

namespace ZPingMCP.Tests.Protocol;

internal sealed class EchoToolHandler : IMcpToolHandler
{
    private readonly string _name;

    public EchoToolHandler(string name)
    {
        _name = name;
    }

    public CancellationToken ReceivedCancellationToken { get; private set; }

    public McpToolDefinition Definition => new()
    {
        Name = _name,
        Description = "Echo a text value.",
        Parameters =
        [
            new McpToolParameterDefinition
            {
                Name = "value",
                Type = "string",
                Required = true,
                Description = "Text to echo."
            }
        ]
    };

    public Task<McpToolResult> InvokeAsync(JsonElement arguments, CancellationToken cancellationToken = default)
    {
        ReceivedCancellationToken = cancellationToken;
        return Task.FromResult(new McpToolResult
        {
            Succeeded = true,
            Payload = new { value = arguments.GetProperty("value").GetString() }
        });
    }
}
