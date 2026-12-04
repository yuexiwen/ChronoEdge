using System.Text.Json.Serialization;

namespace HYingAgent.Contracts.Management.Sessions.Models;

/// <summary>Identifies a session independently of its display name.</summary>
public readonly record struct SessionId
{
    /// <summary>Creates an identifier from a nonblank value.</summary>
    /// <param name="value">The opaque identifier, preserved without normalization.</param>
    /// <exception cref="ArgumentException">The value is null, empty, or whitespace.</exception>
    [JsonConstructor]
    public SessionId(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value;
    }

    /// <summary>Gets the opaque value; a default struct has not passed constructor validation.</summary>
    public string Value { get; }
}
