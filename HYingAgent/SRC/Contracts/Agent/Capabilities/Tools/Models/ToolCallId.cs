using System.Text.Json.Serialization;

namespace HYingAgent.Contracts.Agent.Capabilities.Tools.Models;

/// <summary>Identifies a tool invocation so repeated execution can be detected.</summary>
public readonly record struct ToolCallId
{
    /// <summary>Creates an identifier from a nonblank value.</summary>
    /// <param name="value">The opaque identifier, preserved without normalization.</param>
    /// <exception cref="ArgumentException">The value is null, empty, or whitespace.</exception>
    [JsonConstructor]
    public ToolCallId(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value;
    }

    /// <summary>Gets the opaque value; a default struct has not passed constructor validation.</summary>
    public string Value { get; }
}
