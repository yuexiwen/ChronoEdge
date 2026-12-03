using ZhangpingMCP.Server.Mcp.Protocol;

namespace ZhangpingMCP.Server.Mcp.Abstractions;

public interface IMcpRequestProcessor
{
    Task<JsonRpcResponse?> ProcessAsync(JsonRpcRequest request, CancellationToken cancellationToken = default);
}
