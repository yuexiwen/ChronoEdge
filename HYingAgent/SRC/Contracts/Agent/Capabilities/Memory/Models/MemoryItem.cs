namespace HYingAgent.Contracts.Agent.Capabilities.Memory.Models;

/// <summary>Represents a memory record with explicit ownership, provenance, and retention metadata.</summary>
/// <param name="Id">The stable memory identifier.</param>
/// <param name="Owner">The exact ownership boundary, not an authorization grant.</param>
/// <param name="Type">The semantic category.</param>
/// <param name="Content">The nonblank memory text.</param>
/// <param name="Source">The nonblank provenance description.</param>
/// <param name="Confidence">The finite confidence score from 0 through 1.</param>
/// <param name="Importance">The finite importance score from 0 through 1, not a search score.</param>
/// <param name="Status">The recorded state; working-memory reads include only Active and Confirmed items.</param>
/// <param name="CreatedAt">The creation timestamp; the local manager uses UTC.</param>
/// <param name="UpdatedAt">The latest update timestamp used for recency ordering.</param>
/// <param name="ExpiresAt">The expiration instant, or null for no expiration.</param>
public sealed record MemoryItem(
    MemoryId Id,
    MemoryOwner Owner,
    MemoryType Type,
    string Content,
    string Source,
    double Confidence,
    double Importance,
    MemoryStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset? ExpiresAt);
