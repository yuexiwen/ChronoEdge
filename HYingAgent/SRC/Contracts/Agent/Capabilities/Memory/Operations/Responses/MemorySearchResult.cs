using HYingAgent.Contracts.Agent.Capabilities.Memory.Models;

namespace HYingAgent.Contracts.Agent.Capabilities.Memory.Operations.Responses;

/// <summary>Pairs a retrieved memory with its relevance score.</summary>
/// <param name="Item">The matching memory record.</param>
/// <param name="Score">The implementation-specific search score, not the memory's confidence.</param>
public sealed record MemorySearchResult(
    MemoryItem Item,
    double Score);
