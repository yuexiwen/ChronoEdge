using System.Text;
using ZhangpingMCP.Server.Mcp.Protocol;

namespace ZhangpingMCP.Tests.Mcp;

[Collection(McpTestCollection.Name)]
public sealed class McpMessageTransportTests
{
    [Fact]
    public async Task ReadAsync_PreservesUtf8AcrossConsecutiveJsonLines()
    {
        const string first = "{\"query\":\"\u67b6\u6784\u6a21\u5757 \ud83d\ude80\"}";
        const string second = "{\"query\":\"next\"}";
        using var input = new MemoryStream(Encoding.UTF8.GetBytes($"  {first}\r\n{second}\n"));

        Assert.Equal(first, await McpMessageTransport.ReadAsync(input, default));
        Assert.Equal(second, await McpMessageTransport.ReadAsync(input, default));
        Assert.Null(await McpMessageTransport.ReadAsync(input, default));
    }

    [Theory]
    [InlineData("\r\n")]
    [InlineData("\n")]
    public async Task ReadAsync_PreservesLengthFramedUtf8(string newline)
    {
        const string json = "{\"query\":\"\u77e5\u8bc6\"}";
        var length = Encoding.UTF8.GetByteCount(json);
        using var input = new MemoryStream(Encoding.UTF8.GetBytes(
            $"Content-Length: {length}{newline}{newline}{json}"));

        Assert.Equal(json, await McpMessageTransport.ReadAsync(input, default));
    }

    [Fact]
    public async Task ReadAsync_ThrowsForTruncatedFramedPayload()
    {
        using var input = new MemoryStream(Encoding.UTF8.GetBytes("Content-Length: 20\r\n\r\n{}"));

        await Assert.ThrowsAsync<EndOfStreamException>(
            () => McpMessageTransport.ReadAsync(input, default));
    }
}
