using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ZPingMCP.Server.Protocol.Abstractions;
using ZPingMCP.Server.Protocol;

namespace ZPingMCP.Server.Service;

public sealed class McpStdioServerHostedService : BackgroundService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IndexStartupCoordinator _indexStartup;
    private readonly IMcpRequestProcessor _requestProcessor;
    private readonly ILogger<McpStdioServerHostedService> _logger;
    private readonly IHostApplicationLifetime _applicationLifetime;

    public McpStdioServerHostedService(
        IndexStartupCoordinator indexStartup,
        IMcpRequestProcessor requestProcessor,
        ILogger<McpStdioServerHostedService> logger,
        IHostApplicationLifetime applicationLifetime)
    {
        ArgumentNullException.ThrowIfNull(indexStartup);
        ArgumentNullException.ThrowIfNull(requestProcessor);
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(applicationLifetime);

        _indexStartup = indexStartup;
        _requestProcessor = requestProcessor;
        _logger = logger;
        _applicationLifetime = applicationLifetime;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await RunAsync(stoppingToken);
        }
        finally
        {
            _applicationLifetime.StopApplication();
        }
    }

    private async Task RunAsync(CancellationToken stoppingToken)
    {
        await using var input = Console.OpenStandardInput();
        await using var output = Console.OpenStandardOutput();

        // Initialize indexes without delaying the MCP handshake.
        var indexInitializationTask = _indexStartup.InitializeAsync(stoppingToken);

        _logger.LogInformation("ZPingMCP stdio adapter started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            string? requestJson;
            try
            {
                requestJson = await McpMessageTransport.ReadAsync(input, stoppingToken);
            }
            catch (EndOfStreamException)
            {
                _logger.LogInformation("MCP client closed stdin. Stopping stdio adapter.");
                break;
            }

            if (requestJson is null)
            {
                break;
            }

            JsonRpcRequest? request;
            try
            {
                request = JsonSerializer.Deserialize<JsonRpcRequest>(requestJson, SerializerOptions);
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Failed to deserialize incoming MCP request.");
                var parseError = new JsonRpcResponse
                {
                    Result = null,
                    Error = new JsonRpcError { Code = -32700, Message = "Parse error" }
                };
                await McpMessageTransport.WriteAsync(output, parseError, SerializerOptions, stoppingToken);
                continue;
            }

            if (request is null)
            {
                continue;
            }

            if (!string.Equals(request.Method, "initialize", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    await indexInitializationTask;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Index initialization failed before handling MCP method {Method}.", request.Method);
                    var initializationError = new JsonRpcResponse
                    {
                        Id = request.Id,
                        Result = null,
                        Error = new JsonRpcError
                        {
                            Code = -32001,
                            Message = "Server initialization failed."
                        }
                    };

                    if (request.Id is not null)
                    {
                        await McpMessageTransport.WriteAsync(output, initializationError, SerializerOptions, stoppingToken);
                    }

                    continue;
                }
            }

            var response = await _requestProcessor.ProcessAsync(request, stoppingToken);
            if (response is not null)
            {
                await McpMessageTransport.WriteAsync(output, response, SerializerOptions, stoppingToken);
            }
        }
    }
}
