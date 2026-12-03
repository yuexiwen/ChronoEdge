using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ZhangpingMCP.Server.Configuration;
using ZhangpingMCP.Server.Mcp.Abstractions;
using ZhangpingMCP.Server.Mcp.Models;
using ZhangpingMCP.Server.Mcp.Protocol;
using ZhangpingMCP.Server.Snapshot.Abstractions;

namespace ZhangpingMCP.Server.Mcp;

public sealed class McpRequestProcessor : IMcpRequestProcessor
{
    private const string ProtocolVersion = "2024-11-05";
    private readonly IKnowledgeToolRouter _toolRouter;
    private readonly ISnapshotManager _snapshotManager;
    private readonly ServerOptions _options;
    private readonly ILogger<McpRequestProcessor> _logger;

    public McpRequestProcessor(
        IKnowledgeToolRouter toolRouter,
        ISnapshotManager snapshotManager,
        IOptions<ServerOptions> options,
        ILogger<McpRequestProcessor> logger)
    {
        ArgumentNullException.ThrowIfNull(toolRouter);
        ArgumentNullException.ThrowIfNull(snapshotManager);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(options.Value, nameof(options));
        ArgumentNullException.ThrowIfNull(logger);

        _toolRouter = toolRouter;
        _snapshotManager = snapshotManager;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<JsonRpcResponse?> ProcessAsync(JsonRpcRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Id is null)
        {
            await HandleNotificationAsync(request, cancellationToken);
            return null;
        }

        try
        {
            return request.Method switch
            {
                "initialize" => CreateResponse(request.Id, new
                {
                    protocolVersion = ProtocolVersion,
                    serverInfo = new
                    {
                        name = _options.McpServerName,
                        version = _options.McpServerVersion
                    },
                    capabilities = new
                    {
                        tools = new { listChanged = false }
                    }
                }),

                "ping" => CreateResponse(request.Id, new { }),

                "tools/list" => CreateResponse(request.Id, new
                {
                    tools = _toolRouter.ListTools().Select(MapToolDefinition).ToList()
                }),

                "tools/call" => await HandleToolCallAsync(request, cancellationToken),

                _ => CreateError(request.Id, -32601, $"Method not found: {request.Method}")
            };
        }
        catch (ArgumentException ex)
        {
            return CreateError(request.Id, -32602, ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return CreateError(request.Id, -32000, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled MCP request processing failure. Method={Method}", request.Method);
            return CreateError(request.Id, -32603, "Internal error");
        }
    }

    private async Task HandleNotificationAsync(JsonRpcRequest request, CancellationToken cancellationToken)
    {
        if (string.Equals(request.Method, "notifications/initialized", StringComparison.Ordinal))
        {
            _logger.LogInformation("MCP client initialization notification received.");
            return;
        }

        if (string.Equals(request.Method, "notifications/cancelled", StringComparison.Ordinal))
        {
            _logger.LogInformation("MCP cancelled notification received.");
            return;
        }

        await Task.CompletedTask;
    }

    private async Task<JsonRpcResponse> HandleToolCallAsync(JsonRpcRequest request, CancellationToken cancellationToken)
    {
        if (request.Params is null || request.Params.Value.ValueKind != JsonValueKind.Object)
        {
            throw new ArgumentException("tools/call requires params object.");
        }

        var @params = request.Params.Value;

        if (!@params.TryGetProperty("name", out var nameElement) ||
            nameElement.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(nameElement.GetString()))
        {
            throw new ArgumentException("tools/call requires string param 'name'.");
        }

        var toolName = nameElement.GetString()!;
        var arguments = @params.TryGetProperty("arguments", out var argsElement)
            ? argsElement
            : JsonDocument.Parse("{}").RootElement;

        var toolResult = await _toolRouter.InvokeAsync(toolName, arguments, cancellationToken);
        var payloadJson = JsonSerializer.Serialize(toolResult.Payload, new JsonSerializerOptions { WriteIndented = true });

        return CreateResponse(request.Id, new
        {
            content = new object[]
            {
                new
                {
                    type = "text",
                    text = toolResult.Succeeded ? payloadJson : toolResult.ErrorMessage
                }
            },
            structuredContent = toolResult.Payload,
            isError = toolResult.IsError
        });
    }

    private static object MapToolDefinition(KnowledgeToolDefinition definition)
    {
        var required = definition.Parameters.Where(p => p.Required).Select(p => p.Name).ToArray();
        var properties = definition.Parameters.ToDictionary(
            parameter => parameter.Name,
            parameter => BuildParameterSchema(parameter),

            StringComparer.Ordinal);

        return new
        {
            name = definition.Name,
            description = definition.Description,
            inputSchema = new
            {
                type = "object",
                properties,
                required
            }
        };
    }

    private static object BuildParameterSchema(KnowledgeToolParameterDefinition parameter)
    {
        if (string.Equals(parameter.Type, "array", StringComparison.Ordinal) && parameter.ItemType is not null)
        {
            return new
            {
                type = parameter.Type,
                description = parameter.Description,
                items = new { type = parameter.ItemType }
            };
        }

        return new
        {
            type = parameter.Type,
            description = parameter.Description
        };
    }

    private static JsonRpcResponse CreateResponse(JsonElement? id, object result)
    {
        return new JsonRpcResponse
        {
            Id = id,
            Result = result,
            Error = null
        };
    }

    private static JsonRpcResponse CreateError(JsonElement? id, int code, string message)
    {
        return new JsonRpcResponse
        {
            Id = id,
            Result = null,
            Error = new JsonRpcError
            {
                Code = code,
                Message = message
            }
        };
    }
}
