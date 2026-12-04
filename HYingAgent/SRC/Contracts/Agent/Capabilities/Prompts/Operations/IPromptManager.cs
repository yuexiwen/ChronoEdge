using HYingAgent.Contracts.Agent.Capabilities.Prompts.Models;

namespace HYingAgent.Contracts.Agent.Capabilities.Prompts.Operations;

/// <summary>Discovers prompt templates and renders them without invoking a language model.</summary>
public interface IPromptManager
{
    /// <summary>Lists prompt definitions without rendering their bodies.</summary>
    /// <param name="cancellationToken">A token used to cancel this query.</param>
    /// <returns>Available definitions ordered by name using ordinal comparison.</returns>
    Task<IReadOnlyList<PromptDefinition>> ListDefinitionsAsync(CancellationToken cancellationToken);

    /// <summary>Renders a named template by substituting its declared arguments.</summary>
    /// <param name="promptName">The exact, case-sensitive catalog name.</param>
    /// <param name="arguments">Exactly the declared argument names with non-null string values.</param>
    /// <param name="cancellationToken">A token used to cancel rendering.</param>
    /// <returns>The prompt name and rendered text; substituted values are not evaluated as templates.</returns>
    /// <exception cref="KeyNotFoundException">The prompt is not available.</exception>
    /// <exception cref="ArgumentException">The name or argument set is invalid.</exception>
    /// <exception cref="InvalidOperationException">
    /// The catalog is not initialized or the rendered text exceeds the configured limit.
    /// </exception>
    Task<RenderedPrompt> RenderAsync(
        string promptName, IReadOnlyDictionary<string, string> arguments, CancellationToken cancellationToken);
}
