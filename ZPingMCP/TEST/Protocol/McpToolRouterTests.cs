using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using ZPingMCP.Server.Protocol;

namespace ZPingMCP.Tests.Protocol;

public class McpToolRouterTests
{
    [Fact]
    public async Task InvokeAsync_DispatchesIndependentTools_WithArgumentsAndCancellation()
    {
        var first = new EchoToolHandler("first");
        var second = new EchoToolHandler("second");
        var router = new McpToolRouter([second, first], NullLogger<McpToolRouter>.Instance);
        using var arguments = JsonDocument.Parse("""{"value":"document text"}""");
        using var cancellation = new CancellationTokenSource();

        var result = await router.InvokeAsync("second", arguments.RootElement, cancellation.Token);

        Assert.Equal(new[] { "first", "second" }, router.ListTools().Select(tool => tool.Name));
        Assert.True(result.Succeeded);
        Assert.Equal("document text",
            JsonSerializer.SerializeToElement(result.Payload).GetProperty("value").GetString());
        Assert.Equal(cancellation.Token, second.ReceivedCancellationToken);
        Assert.Equal(default, first.ReceivedCancellationToken);
    }

    [Fact]
    public void Constructor_RejectsConflictingTools_FromDifferentHandlers()
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            new McpToolRouter(
                [new EchoToolHandler("same"), new EchoToolHandler("same")],
                NullLogger<McpToolRouter>.Instance));

        Assert.Contains("same", exception.Message, StringComparison.Ordinal);
    }
}
