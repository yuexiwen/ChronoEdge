using System.Text.Json.Serialization;

namespace HYingAgent.Contracts.Agent.Capabilities.Conversation.Models;

/// <summary>Identifies a conversation message independently of its session sequence.</summary>
public readonly record struct MessageId
{
    /// <summary>Creates an identifier from a nonblank value.</summary>
    /// <param name="value">The opaque identifier, preserved without normalization.</param>
    /// <exception cref="ArgumentException">The value is null, empty, or whitespace.</exception>
    [JsonConstructor]
    public MessageId(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value;
    }

    /// <summary>Gets the opaque value; a default struct has not passed constructor validation.</summary>
    public string Value { get; }
}
