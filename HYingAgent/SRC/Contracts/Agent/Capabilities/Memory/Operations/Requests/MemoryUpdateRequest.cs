using HYingAgent.Contracts.Agent.Capabilities.Memory.Models;

namespace HYingAgent.Contracts.Agent.Capabilities.Memory.Operations.Requests;

/// <summary>Provides a full replacement of mutable memory fields, not a partial patch.</summary>
/// <param name="Content">The replacement nonblank memory text.</param>
/// <param name="Source">The replacement nonblank provenance description.</param>
/// <param name="Confidence">A finite score from 0 through 1.</param>
/// <param name="Importance">A finite score from 0 through 1.</param>
/// <param name="Status">The replacement state.</param>
/// <param name="ExpiresAt">The replacement expiration instant; null clears expiration.</param>
public sealed record MemoryUpdateRequest(
    string Content,
    string Source,
    double Confidence,
    double Importance,
    MemoryStatus Status,
    DateTimeOffset? ExpiresAt);
