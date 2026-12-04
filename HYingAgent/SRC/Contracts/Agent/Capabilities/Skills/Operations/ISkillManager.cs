using HYingAgent.Contracts.Agent.Capabilities.Skills.Models;

namespace HYingAgent.Contracts.Agent.Capabilities.Skills.Operations;

/// <summary>Discovers skills and loads their instructions without executing them.</summary>
public interface ISkillManager
{
    /// <summary>Lists skill metadata without loading instructions into model context.</summary>
    /// <param name="cancellationToken">A token used to cancel this query.</param>
    /// <returns>Available definitions ordered by name using ordinal comparison.</returns>
    Task<IReadOnlyList<SkillDefinition>> ListDefinitionsAsync(CancellationToken cancellationToken);

    /// <summary>Loads the instructions for a named skill without executing them.</summary>
    /// <param name="skillName">The exact, case-sensitive catalog name.</param>
    /// <param name="cancellationToken">A token used to cancel this operation.</param>
    /// <returns>The skill definition and its instruction body.</returns>
    /// <exception cref="KeyNotFoundException">The skill is not available.</exception>
    /// <exception cref="ArgumentException">The skill name is invalid.</exception>
    /// <exception cref="InvalidOperationException">The catalog is not initialized.</exception>
    Task<SkillDocument> LoadAsync(string skillName, CancellationToken cancellationToken);
}
