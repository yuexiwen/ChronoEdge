using HYingAgent.Contracts.Agent.Capabilities.Memory.Models;

namespace HYingAgent.Contracts.Agent.Capabilities.Memory.Operations.Requests;

/// <summary>Requests recent readable working memories without relevance scoring.</summary>
/// <param name="Owner">The exact owner; broader or narrower scopes are not implicitly included.</param>
/// <param name="Type">An optional category filter; null includes all categories.</param>
/// <param name="Limit">The positive maximum result count; defaults to 20.</param>
public sealed record MemoryReadRequest(
    MemoryOwner Owner,
    MemoryType? Type = null,
    int Limit = 20);
