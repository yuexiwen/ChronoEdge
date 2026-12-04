using HYingAgent.Contracts.Agent.Capabilities.Memory.Models;

namespace HYingAgent.Contracts.Agent.Capabilities.Memory.Operations.Requests;

/// <summary>Requests relevance-based retrieval from a long-term memory implementation.</summary>
/// <param name="Query">The search text.</param>
/// <param name="Owner">The ownership boundary to search.</param>
/// <param name="Type">An optional category filter.</param>
/// <param name="TopK">The requested maximum number of matches; defaults to 10.</param>
public sealed record MemorySearchRequest(
    string Query,
    MemoryOwner Owner,
    MemoryType? Type = null,
    int TopK = 10);
