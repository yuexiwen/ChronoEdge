using HyAgent.Contracts.Agent.Capabilities.Memory.Models;

namespace HyAgent.Contracts.Agent.Capabilities.Memory.Operations.Requests;

public sealed record MemorySearchRequest(
    string Query,
    MemoryOwner Owner,
    MemoryType? Type = null,
    int TopK = 10);
