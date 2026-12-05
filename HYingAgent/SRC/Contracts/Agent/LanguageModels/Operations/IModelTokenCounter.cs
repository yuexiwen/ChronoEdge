using HYingAgent.Contracts.Agent.LanguageModels.Models;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Models;

namespace HYingAgent.Contracts.Agent.LanguageModels.Operations;

/// <summary>Resolves model budgets and measures input with explicit estimation semantics.</summary>
public interface IModelTokenCounter
{
    /// <summary>Resolves model-specific limits and the output reservation before selecting context.</summary>
    /// <param name="options">Optional overrides; null selects configured defaults.</param>
    /// <returns>The context window, output reservation, safety margin, and estimation indicator.</returns>
    ModelTokenBudget GetBudget(ModelOptions? options);

    /// <summary>Counts or explicitly estimates the complete input, including message framing.</summary>
    /// <param name="messages">The complete ordered input, including system and reference messages.</param>
    /// <returns>The input token count or estimate, including protocol overhead.</returns>
    long CountInputTokens(IReadOnlyList<ModelMessage> messages);

    /// <summary>Measures the complete ordered messages and all advertised tool definitions.</summary>
    long CountInputTokens(IReadOnlyList<ModelMessage> messages, IReadOnlyList<ToolDefinition> tools) =>
        tools.Count == 0 ? CountInputTokens(messages) :
            throw new NotSupportedException("This counter cannot budget tool definitions.");
}
