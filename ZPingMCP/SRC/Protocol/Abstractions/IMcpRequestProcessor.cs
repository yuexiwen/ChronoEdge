using ZPingMCP.Server.Protocol;

namespace ZPingMCP.Server.Protocol.Abstractions;

/// <summary>Dispatches MCP JSON-RPC requests independently of the transport.</summary>
public interface IMcpRequestProcessor
{
    /// <summary>Processes a request or notification and maps request failures to protocol responses.</summary>
    /// <param name="request">The parsed JSON-RPC message; a null ID denotes a notification.</param>
    /// <param name="cancellationToken">A token forwarded to downstream operations.</param>
    /// <returns>A response for a request, or null for a notification.</returns>
    /// <remarks>
    /// The current processor logs cancellation notifications but does not cancel in-flight calls.
    /// Exceptions during request dispatch, including cancellation exceptions, are mapped to JSON-RPC errors.
    /// </remarks>
    Task<JsonRpcResponse?> ProcessAsync(JsonRpcRequest request, CancellationToken cancellationToken = default);
}
