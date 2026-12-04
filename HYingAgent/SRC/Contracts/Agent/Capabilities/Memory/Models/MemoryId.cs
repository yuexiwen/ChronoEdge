using System.Text.Json.Serialization;

namespace HYingAgent.Contracts.Agent.Capabilities.Memory.Models;

/// <summary>Identifies a memory record independently of its owner or storage technology.</summary>
public readonly record struct MemoryId
{
    /// <summary>Creates an identifier from a nonblank value.</summary>
    /// <param name="value">The opaque identifier, preserved without normalization.</param>
    /// <exception cref="ArgumentException">The value is null, empty, or whitespace.</exception>
    [JsonConstructor]
    public MemoryId(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value;
    }

    /// <summary>Gets the opaque value; a default struct has not passed constructor validation.</summary>
    public string Value { get; }
}
