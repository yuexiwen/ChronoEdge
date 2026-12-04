using ZpMCP.Server.Mcp.Protocol;

namespace ZpMCP.Server.Mcp.Abstractions;

public interface IMcpRequestProcessor
{
    Task<JsonRpcResponse?> ProcessAsync(JsonRpcRequest request, CancellationToken cancellationToken = default);
}
