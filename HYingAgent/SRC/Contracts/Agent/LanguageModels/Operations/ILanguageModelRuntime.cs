using HYingAgent.Contracts.Agent.LanguageModels.Operations.Requests;
using HYingAgent.Contracts.Agent.LanguageModels.Operations.Responses;

namespace HYingAgent.Contracts.Agent.LanguageModels.Operations;

/// <summary>Adapts provider-neutral invocations to a language model provider.</summary>
public interface ILanguageModelRuntime
{
    /// <summary>
    /// Invokes the model once without executing tools or deciding whether the task is complete.
    /// </summary>
    /// <param name="invocation">The ordered messages, tool definitions, and optional model settings.</param>
    /// <param name="cancellationToken">A token used to cancel the provider request.</param>
    /// <returns>The response with a normalized finish reason and available token usage.</returns>
    /// <remarks>Supported message types and tool capabilities depend on the provider implementation.</remarks>
    Task<ModelResponse> InvokeAsync(
        ModelInvocation invocation,
        CancellationToken cancellationToken);
}
