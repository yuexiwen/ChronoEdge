using HYingAgent.Contracts.Agent.Context.Operations.Requests;
using HYingAgent.Contracts.Agent.LanguageModels.Operations.Requests;

namespace HYingAgent.Contracts.Agent.Context.Operations;

/// <summary>Assembles supplied conversation and memory candidates within model input limits.</summary>
public interface IContextBuilder
{
    /// <summary>
    /// Builds a budgeted text-only invocation from trusted instructions, candidate history and memories.
    /// Preserves the current input and selects complete optional items under one model input budget.
    /// Validates and formats the supplied data without reading memory or conversation services,
    /// calling the model, or modifying conversation, task or memory state.
    /// </summary>
    /// <param name="request">Trusted instructions, candidate messages and memories, and optional limits.</param>
    /// <param name="cancellationToken">A token used to cancel context selection.</param>
    /// <returns>A text-only model invocation containing the complete current input.</returns>
    /// <exception cref="InvalidOperationException">
    /// Mandatory input exceeds the budget or the token counter returns invalid limits.
    /// </exception>
    Task<ModelInvocation> BuildAsync(
        BuildContextRequest request,
        CancellationToken cancellationToken);
}
