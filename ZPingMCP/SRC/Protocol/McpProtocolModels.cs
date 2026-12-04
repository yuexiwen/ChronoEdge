using System.Text.Json;
using System.Text.Json.Serialization;

namespace ZPingMCP.Server.Protocol;

/// <summary>Represents a parsed JSON-RPC request or notification.</summary>
public sealed class JsonRpcRequest
{
    /// <summary>Gets or sets the protocol version string, defaulting to <c>2.0</c>.</summary>
    [JsonPropertyName("jsonrpc")]
    public string JsonRpc { get; set; } = "2.0";

    /// <summary>Gets or sets the correlation ID; null is treated as a notification by the processor.</summary>
    [JsonPropertyName("id")]
    public JsonElement? Id { get; set; }

    /// <summary>Gets or sets the exact MCP method name.</summary>
    [JsonPropertyName("method")]
    public required string Method { get; set; }

    /// <summary>Gets or sets optional method-specific parameters.</summary>
    [JsonPropertyName("params")]
    public JsonElement? Params { get; set; }
}

/// <summary>Represents a JSON-RPC result or protocol-level error correlated with a request.</summary>
public sealed class JsonRpcResponse
{
    /// <summary>Gets or sets the protocol version string, defaulting to <c>2.0</c>.</summary>
    [JsonPropertyName("jsonrpc")]
    public string JsonRpc { get; set; } = "2.0";

    /// <summary>Gets or sets the originating request ID, when available.</summary>
    [JsonPropertyName("id")]
    public JsonElement? Id { get; set; }

    /// <summary>Gets or sets the successful protocol result; null values are omitted from serialization.</summary>
    [JsonPropertyName("result")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public object? Result { get; set; }

    /// <summary>Gets or sets the protocol error, which is distinct from a tool result's <c>isError</c>.</summary>
    [JsonPropertyName("error")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public JsonRpcError? Error { get; set; }
}

/// <summary>Contains a JSON-RPC error code and diagnostic message.</summary>
public sealed class JsonRpcError
{
    /// <summary>Gets or sets the protocol error code, such as <c>-32602</c> for invalid parameters.</summary>
    [JsonPropertyName("code")]
    public required int Code { get; set; }

    /// <summary>Gets or sets the error description returned to the client.</summary>
    [JsonPropertyName("message")]
    public required string Message { get; set; }
}
