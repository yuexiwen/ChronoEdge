using System.Text;
using System.Text.Json;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Models;
using HYingAgent.Contracts.Agent.LanguageModels.Models;
using HYingAgent.Contracts.Agent.LanguageModels.Operations;

namespace HYingAgent.Infrastructure.LanguageModels;

/// <summary>
/// Estimates one token per UTF-8 byte plus framing allowances. This is not a model tokenizer
/// or a guarantee for arbitrary chat templates; the safety margin reserves additional headroom.
/// </summary>
public sealed class ConservativeModelTokenCounter : IModelTokenCounter
{
    private readonly string _modelName;
    private readonly int _contextWindowTokens;
    private readonly int _defaultMaxOutputTokens;
    private readonly int _safetyMarginTokens;

    public ConservativeModelTokenCounter(
        string modelName, int contextWindowTokens, int defaultMaxOutputTokens, int safetyMarginTokens = 128)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(modelName);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(contextWindowTokens);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(defaultMaxOutputTokens);
        ArgumentOutOfRangeException.ThrowIfNegative(safetyMarginTokens);
        if ((long)defaultMaxOutputTokens + safetyMarginTokens >= contextWindowTokens)
        {
            throw new ArgumentException("Output reservation and safety margin must leave room for model input.");
        }
        _modelName = modelName;
        _contextWindowTokens = contextWindowTokens;
        _defaultMaxOutputTokens = defaultMaxOutputTokens;
        _safetyMarginTokens = safetyMarginTokens;
    }

    /// <inheritdoc />
    public ModelTokenBudget GetBudget(ModelOptions? options)
    {
        var modelName = options?.ModelName ?? _modelName;
        if (!string.Equals(modelName, _modelName, StringComparison.Ordinal))
        {
            throw new NotSupportedException("The requested model has no configured context budget.");
        }
        var output = options?.MaxOutputTokens ?? _defaultMaxOutputTokens;
        if (output <= 0 || (long)output + _safetyMarginTokens >= _contextWindowTokens)
        {
            throw new ArgumentOutOfRangeException(nameof(options),
                "Output reservation and safety margin must leave room for model input.");
        }
        return new ModelTokenBudget(modelName, _contextWindowTokens, output, _safetyMarginTokens, IsEstimate: true);
    }

    /// <inheritdoc />
    public long CountInputTokens(IReadOnlyList<ModelMessage> messages) => CountInputTokens(messages, []);

    /// <inheritdoc />
    public long CountInputTokens(IReadOnlyList<ModelMessage> messages, IReadOnlyList<ToolDefinition> tools)
    {
        ArgumentNullException.ThrowIfNull(messages);
        ArgumentNullException.ThrowIfNull(tools);
        long tokens = 8;
        if (tools.Count > 0)
        {
            tokens += 8L + JsonSerializer.SerializeToUtf8Bytes(tools.Select(OllamaLanguageModelRuntime.ToOllamaTool),
                OllamaLanguageModelRuntime.SerializerOptions).Length;
        }
        foreach (var message in messages)
        {
            tokens += 8L + (message switch
            {
                ModelSystemMessage system => Encoding.UTF8.GetByteCount(system.Content),
                ModelUserMessage user => Encoding.UTF8.GetByteCount(user.Content),
                ModelAssistantMessage { ToolCalls.Count: 0, Text: { } text } => Encoding.UTF8.GetByteCount(text),
                ModelAssistantMessage or ModelToolMessage => JsonSerializer.SerializeToUtf8Bytes(
                    OllamaLanguageModelRuntime.ToOllamaMessage(message), OllamaLanguageModelRuntime.SerializerOptions).Length,
                _ => throw new NotSupportedException("Cannot estimate an unsupported message.")
            });
        }
        return tokens;
    }
}
