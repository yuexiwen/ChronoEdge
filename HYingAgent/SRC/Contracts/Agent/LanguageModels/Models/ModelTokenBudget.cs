namespace HYingAgent.Contracts.Agent.LanguageModels.Models;

/// <summary>Describes the model window and reservations used before optional context selection.</summary>
/// <param name="ModelName">The model whose limits were resolved.</param>
/// <param name="ContextWindowTokens">The total input-plus-output token capacity.</param>
/// <param name="MaxOutputTokens">The reserved output-token capacity.</param>
/// <param name="SafetyMarginTokens">Additional capacity withheld from input selection.</param>
/// <param name="IsEstimate">Whether input measurement uses an estimate rather than an exact tokenizer.</param>
public sealed record ModelTokenBudget(
    string ModelName,
    int ContextWindowTokens,
    int MaxOutputTokens,
    int SafetyMarginTokens,
    bool IsEstimate)
{
    /// <summary>Gets the input capacity after subtracting output and safety reservations.</summary>
    public long MaxInputTokens => (long)ContextWindowTokens - MaxOutputTokens - SafetyMarginTokens;
}
