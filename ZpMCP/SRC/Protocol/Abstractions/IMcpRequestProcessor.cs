using ZpMCP.Server.Protocol;

namespace ZpMCP.Server.Protocol.Abstractions;

public interface IMcpRequestProcessor
{
    Task<JsonRpcResponse?> ProcessAsync(JsonRpcRequest request, CancellationToken cancellationToken = default);
}
