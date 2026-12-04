using HYingAgent.Contracts.Agent.Capabilities.Memory.Models;

namespace HYingAgent.Contracts.Agent.Capabilities.Memory.Operations.Requests;

/// <summary>Requests creation of an Active memory with manager-assigned identity and timestamps.</summary>
/// <param name="Owner">The exact ownership key.</param>
/// <param name="Type">The memory category.</param>
/// <param name="Content">The nonblank memory text.</param>
/// <param name="Source">The nonblank provenance description.</param>
/// <param name="Confidence">A finite score from 0 through 1.</param>
/// <param name="Importance">A finite score from 0 through 1.</param>
/// <param name="ExpiresAt">The expiration instant, or null for no expiration.</param>
public sealed record MemoryWriteRequest(
    MemoryOwner Owner,
    MemoryType Type,
    string Content,
    string Source,
    double Confidence,
    double Importance,
    DateTimeOffset? ExpiresAt = null);
