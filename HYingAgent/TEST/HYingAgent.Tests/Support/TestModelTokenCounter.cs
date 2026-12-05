using HYingAgent.Contracts.Agent.LanguageModels.Models;
using HYingAgent.Contracts.Agent.LanguageModels.Operations;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Models;
using System.Text.Json;

namespace HYingAgent.Tests.Support;

internal sealed class TestModelTokenCounter(
    int contextWindowTokens = int.MaxValue,
    int defaultMaxOutputTokens = 256,
    int safetyMarginTokens = 0) : IModelTokenCounter
{
    public ModelTokenBudget GetBudget(ModelOptions? options) =>
        new(options?.ModelName ?? "test-model", contextWindowTokens,
            options?.MaxOutputTokens ?? defaultMaxOutputTokens, safetyMarginTokens, IsEstimate: false);

    public long CountInputTokens(IReadOnlyList<ModelMessage> messages) =>
        messages.Sum(message => (long)(message switch
        {
            ModelSystemMessage system => system.Content.Length,
            ModelUserMessage user => user.Content.Length,
            ModelAssistantMessage { ToolCalls.Count: 0 } assistant => assistant.Text!.Length,
            ModelAssistantMessage or ModelToolMessage => JsonSerializer.Serialize(message).Length,
            _ => throw new NotSupportedException()
        }));

    public long CountInputTokens(IReadOnlyList<ModelMessage> messages, IReadOnlyList<ToolDefinition> tools) =>
        CountInputTokens(messages) + tools.Sum(tool => (long)JsonSerializer.Serialize(tool).Length);
}
