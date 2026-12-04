using HyAgent.Contracts.Agent.Capabilities.Memory.Models;

namespace HyAgent.Contracts.Agent.Capabilities.Memory.Operations.Responses;

public sealed record MemorySearchResult(
    MemoryItem Item,
    double Score);
