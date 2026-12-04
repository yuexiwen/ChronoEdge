using System.Text.Json.Serialization;

namespace HYingAgent.Contracts.Management.Users.Models;

/// <summary>Identifies a user profile referenced by ownership fields.</summary>
public readonly record struct UserId
{
    /// <summary>Creates an identifier from a nonblank value.</summary>
    /// <param name="value">The opaque identifier, preserved without normalization.</param>
    /// <exception cref="ArgumentException">The value is null, empty, or whitespace.</exception>
    [JsonConstructor]
    public UserId(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value;
    }

    /// <summary>Gets the opaque value; a default struct has not passed constructor validation.</summary>
    public string Value { get; }
}
