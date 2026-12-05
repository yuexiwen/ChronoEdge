using System.Net.Http.Json;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Models;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;
using HYingAgent.Contracts.Agent.LanguageModels.Models;
using HYingAgent.Contracts.Agent.LanguageModels.Operations;
using HYingAgent.Contracts.Agent.LanguageModels.Operations.Requests;
using HYingAgent.Contracts.Agent.LanguageModels.Operations.Responses;
using HYingAgent.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace HYingAgent.Infrastructure.LanguageModels;

/// <summary>Invokes Ollama's native chat endpoint with non-streaming text and tool requests.</summary>
/// <remarks>Does not execute tools, retry requests, start Ollama, or download models.</remarks>
public sealed class OllamaLanguageModelRuntime : ILanguageModelRuntime
{
    internal static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _client;
    private readonly Uri _endpoint;
    private readonly string _defaultModelName;
    private readonly int _contextWindowTokens;
    private readonly ILogger<OllamaLanguageModelRuntime> _logger;

    public OllamaLanguageModelRuntime(
        HttpClient client,
        string defaultModelName,
        int contextWindowTokens = 4096,
        ILogger<OllamaLanguageModelRuntime>? logger = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(defaultModelName);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(contextWindowTokens);
        if (client.BaseAddress is not { IsAbsoluteUri: true } address ||
            (address.Scheme != Uri.UriSchemeHttp && address.Scheme != Uri.UriSchemeHttps) ||
            address.Query.Length != 0 || address.Fragment.Length != 0 ||
            !address.AbsolutePath.EndsWith('/'))
        {
            throw new ArgumentException(
                "HttpClient.BaseAddress must be an absolute HTTP(S) URL ending in '/' without a query or fragment.",
                nameof(client));
        }

        _client = client;
        _endpoint = new Uri(address, "api/chat");
        _defaultModelName = defaultModelName;
        _contextWindowTokens = contextWindowTokens;
        _logger = logger ?? NullLogger<OllamaLanguageModelRuntime>.Instance;
    }

    /// <inheritdoc />
    public async Task<ModelResponse> InvokeAsync(
        ModelInvocation invocation,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(invocation);
        ArgumentNullException.ThrowIfNull(invocation.Messages);
        ArgumentNullException.ThrowIfNull(invocation.Tools);
        var tools = invocation.Tools.ToArray();
        if (tools.Any(tool => tool is null))
        {
            throw new ArgumentException("Tools must not contain null entries.", nameof(invocation));
        }
        if (tools.DistinctBy(tool => tool.Name, StringComparer.Ordinal).Count() != tools.Length)
        {
            throw new ArgumentException("Tool names must be unique.", nameof(invocation));
        }
        var source = invocation.Messages.ToArray();
        if (source.Length == 0)
        {
            throw new ArgumentException("At least one model message is required.", nameof(invocation));
        }
        ModelToolExchange.Validate(source);
        var messages = source.Select(ToOllamaMessage).ToArray();
        var options = invocation.Options;
        var modelName = options?.ModelName ?? _defaultModelName;
        ArgumentException.ThrowIfNullOrWhiteSpace(modelName);
        if (options?.Temperature is { } temperature && (!double.IsFinite(temperature) || temperature < 0))
        {
            throw new ArgumentOutOfRangeException(nameof(invocation), "Temperature must be finite and nonnegative.");
        }
        if (options?.MaxOutputTokens is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(invocation), "MaxOutputTokens must be positive.");
        }

        var payload = new OllamaChatRequest(modelName, messages, false,
            new OllamaOptions(_contextWindowTokens, options?.Temperature, options?.MaxOutputTokens),
            tools.Length == 0 ? null : tools.Select(ToOllamaTool).ToArray());
        using var request = new HttpRequestMessage(HttpMethod.Post, _endpoint)
        {
            Content = JsonContent.Create(payload, options: SerializerOptions)
        };
        var started = Stopwatch.GetTimestamp();
        _logger.LogInformation(LogEvents.ModelInvocationStarted, "Model invocation started: {ModelName}, {MessageCount} messages",
            modelName, messages.Length);
        using var response = await _client.SendAsync(
            request, HttpCompletionOption.ResponseContentRead, cancellationToken);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(
            SerializerOptions, cancellationToken);
        if (result is null)
        {
            throw new InvalidOperationException("Ollama returned a null response.");
        }
        if (result.Error is not null)
        {
            throw new InvalidOperationException("Ollama reported a generation error.");
        }
        if (result.Done is not true)
        {
            throw new InvalidOperationException("Ollama did not return a completed non-streaming response.");
        }
        if (result.Message is not { Role: "assistant" } message)
        {
            throw new InvalidOperationException("Ollama returned an invalid assistant message.");
        }

        RejectUnsupportedOutput(message.Images, "images");
        var calls = ParseCalls(message.ToolCalls, tools.Length != 0);
        var content = message.Content;
        if (result.DoneReason == "tool_calls" && calls.Length == 0)
        {
            if (tools.Length == 0)
            {
                throw new NotSupportedException("Ollama requested tools without tool definitions.");
            }
            throw new InvalidOperationException("Ollama returned tool_calls without a call.");
        }
        if (calls.Length == 0 && content is null)
        {
            throw new InvalidOperationException("Ollama returned no assistant content or tool calls.");
        }
        var finishReason = result.DoneReason switch
        {
            "stop" or "tool_calls" or null when calls.Length != 0 => ModelFinishReason.ToolCalls,
            "stop" => ModelFinishReason.Stop,
            "length" => ModelFinishReason.Length,
            _ => ModelFinishReason.Unknown
        };
        if (calls.Length != 0 && finishReason != ModelFinishReason.ToolCalls)
        {
            throw new InvalidOperationException("Ollama returned tool calls with an incomplete or unknown finish reason.");
        }
        if (finishReason == ModelFinishReason.Stop && string.IsNullOrWhiteSpace(content))
        {
            throw new InvalidOperationException("Ollama reported Stop without nonblank assistant text.");
        }
        if (result.PromptEvalCount is < 0 || result.EvalCount is < 0)
        {
            throw new InvalidOperationException("Ollama returned a negative token count.");
        }

        var usage = result.PromptEvalCount is null && result.EvalCount is null
            ? null
            : new ModelUsage(result.PromptEvalCount, result.EvalCount);
        _logger.LogInformation(
            LogEvents.ModelInvocationReturned,
            "Model invocation returned: {FinishReason}, input tokens {InputTokens}, output tokens {OutputTokens}, {ElapsedMs} ms",
            finishReason, result.PromptEvalCount, result.EvalCount, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
        return new ModelResponse(
            string.IsNullOrWhiteSpace(content) ? null : content, calls, finishReason, usage, result.DoneReason);
    }

    internal static OllamaTool ToOllamaTool(ToolDefinition tool)
    {
        ArgumentNullException.ThrowIfNull(tool);
        ArgumentException.ThrowIfNullOrWhiteSpace(tool.Name);
        ArgumentNullException.ThrowIfNull(tool.Description);
        return new("function", new(tool.Name, tool.Description, ParseObject(tool.InputJsonSchema)));
    }

    private static JsonElement ParseObject(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object)
        {
            throw new ArgumentException("Expected a JSON object.", nameof(json));
        }
        return doc.RootElement.Clone();
    }

    private static ToolCallRequest[] ParseCalls(JsonElement? value, bool enabled)
    {
        if (value is not { } calls)
        {
            return [];
        }
        if (calls.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException("Ollama returned an invalid tool_calls field.");
        }
        if (!enabled && calls.GetArrayLength() != 0)
        {
            throw new NotSupportedException("Ollama requested tools without tool definitions.");
        }
        var result = new List<ToolCallRequest>();
        var ids = new HashSet<ToolCallId>();
        foreach (var call in calls.EnumerateArray())
        {
            if (call.ValueKind != JsonValueKind.Object ||
                !call.TryGetProperty("function", out var function) || function.ValueKind != JsonValueKind.Object ||
                !function.TryGetProperty("name", out var name) || name.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(name.GetString()) ||
                !function.TryGetProperty("arguments", out var args) || args.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidOperationException("Ollama returned a malformed function call.");
            }
            var hasId = call.TryGetProperty("id", out var rawId);
            if (hasId && (rawId.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(rawId.GetString())))
            {
                throw new InvalidOperationException("Ollama returned an invalid call ID.");
            }
            var id = new ToolCallId(hasId ? rawId.GetString()! : $"call_{Guid.NewGuid():N}");
            if (!ids.Add(id))
            {
                throw new InvalidOperationException("Ollama returned duplicate call IDs.");
            }
            result.Add(new ToolCallRequest(id, name.GetString()!, args.GetRawText()));
        }
        return result.ToArray();
    }

    internal static OllamaMessage ToOllamaMessage(ModelMessage message)
    {
        switch (message)
        {
            case null:
                throw new ArgumentException("Messages must not contain null entries.", nameof(message));
            case ModelSystemMessage system:
                ArgumentException.ThrowIfNullOrWhiteSpace(system.Content);
                return new OllamaMessage("system", system.Content);
            case ModelUserMessage user:
                ArgumentException.ThrowIfNullOrWhiteSpace(user.Content);
                return new OllamaMessage("user", user.Content);
            case ModelAssistantMessage assistant:
                ArgumentNullException.ThrowIfNull(assistant.ToolCalls);
                if (assistant.ToolCalls.Count != 0)
                {
                    return new OllamaMessage("assistant", assistant.Text ?? "", assistant.ToolCalls.Select((call, i) =>
                        new OllamaCall(call.Id.Value, new(i, call.ToolName, ParseObject(call.ArgumentsJson)))).ToArray());
                }
                ArgumentException.ThrowIfNullOrWhiteSpace(assistant.Text);
                return new OllamaMessage("assistant", assistant.Text);
            case ModelToolMessage { Observation: { } observation }:
                var content = observation.Status == ToolCallStatus.Succeeded &&
                    observation.Error is null && observation.ArtifactReference is null
                    ? observation.Summary
                    : JsonSerializer.Serialize(new
                    {
                        status = observation.Status.ToString(),
                        observation.Summary,
                        observation.Error,
                        observation.ArtifactReference
                    }, SerializerOptions);
                return new OllamaMessage("tool", content, ToolName: observation.ToolName,
                    ToolCallId: observation.CallId.Value);
            default:
                throw new NotSupportedException("Unsupported Ollama message type.");
        }
    }

    private static void RejectUnsupportedOutput(JsonElement? value, string feature)
    {
        if (value is not { } element)
        {
            return;
        }
        if (element.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException($"Ollama returned an invalid {feature} field.");
        }
        if (element.GetArrayLength() != 0)
        {
            throw new NotSupportedException($"The Ollama adapter cannot return {feature}.");
        }
    }

    private sealed record OllamaChatRequest(
        string Model, IReadOnlyList<OllamaMessage> Messages, bool Stream, OllamaOptions Options, OllamaTool[]? Tools);

    internal sealed record OllamaTool(string Type, OllamaDefinition Function);
    internal sealed record OllamaDefinition(string Name, string Description, JsonElement Parameters);
    internal sealed record OllamaMessage(string Role, string Content, OllamaCall[]? ToolCalls = null,
        string? ToolName = null, string? ToolCallId = null);
    internal sealed record OllamaCall(string Id, OllamaFunction Function);
    internal sealed record OllamaFunction(int Index, string Name, JsonElement Arguments);

    private sealed record OllamaOptions(int NumCtx, double? Temperature, int? NumPredict);

    private sealed record OllamaChatResponse
    {
        public OllamaAssistantMessage? Message { get; init; }
        public bool? Done { get; init; }
        public string? DoneReason { get; init; }
        public int? PromptEvalCount { get; init; }
        public int? EvalCount { get; init; }
        public string? Error { get; init; }
    }

    private sealed record OllamaAssistantMessage
    {
        public string? Role { get; init; }
        public string? Content { get; init; }
        public JsonElement? ToolCalls { get; init; }
        public JsonElement? Images { get; init; }
    }
}
