using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using ZPingMCP.Server.Configuration;
using ZPingMCP.Server.Protocol;

namespace ZPingMCP.Tests.Protocol;

public class RequestProcessorTests
{
    [Fact]
    public async Task ProcessAsync_ReturnsInitializeResult()
    {
        var response = await CreateProcessor().ProcessAsync(CreateRequest("initialize", "{}"));

        Assert.NotNull(response);
        Assert.Null(response.Error);
        var result = JsonSerializer.SerializeToElement(response.Result);
        Assert.Equal("ZPingMCP", result.GetProperty("serverInfo").GetProperty("name").GetString());
    }

    [Fact]
    public async Task ProcessAsync_ReturnsToolsList()
    {
        var response = await CreateProcessor().ProcessAsync(CreateRequest("tools/list", "{}"));

        Assert.NotNull(response);
        var result = JsonSerializer.SerializeToElement(response.Result);
        var tool = Assert.Single(result.GetProperty("tools").EnumerateArray());
        Assert.Equal("echo_text", tool.GetProperty("name").GetString());
        Assert.Equal("string",
            tool.GetProperty("inputSchema").GetProperty("properties").GetProperty("value").GetProperty("type").GetString());
    }

    [Fact]
    public async Task ProcessAsync_ReturnsToolCallResult()
    {
        var response = await CreateProcessor().ProcessAsync(CreateRequest("tools/call",
            """{"name":"echo_text","arguments":{"value":"hello"}}"""));

        Assert.NotNull(response);
        Assert.Null(response.Error);
        var result = JsonSerializer.SerializeToElement(response.Result);
        Assert.False(result.GetProperty("isError").GetBoolean());
        Assert.Equal("hello", result.GetProperty("structuredContent").GetProperty("value").GetString());
        using var content = JsonDocument.Parse(
            result.GetProperty("content")[0].GetProperty("text").GetString()!);
        Assert.Equal("hello", content.RootElement.GetProperty("value").GetString());
    }

    [Fact]
    public async Task ProcessAsync_ReturnsMethodNotFound_ForUnknownMethod()
    {
        var response = await CreateProcessor().ProcessAsync(CreateRequest("unknown/method", "{}"));

        Assert.NotNull(response);
        Assert.NotNull(response.Error);
        Assert.Equal(-32601, response.Error.Code);
    }

    private static McpRequestProcessor CreateProcessor()
    {
        var router = new McpToolRouter([new EchoToolHandler("echo_text")], NullLogger<McpToolRouter>.Instance);
        return new McpRequestProcessor(
            router,
            Options.Create(new ServerOptions()),
            NullLogger<McpRequestProcessor>.Instance);
    }

    private static JsonRpcRequest CreateRequest(string method, string arguments)
    {
        using var json = JsonDocument.Parse(arguments);
        return new JsonRpcRequest
        {
            Id = JsonSerializer.SerializeToElement(1),
            Method = method,
            Params = json.RootElement.Clone()
        };
    }
}
