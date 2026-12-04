using HYingAgent.Contracts.Agent.Capabilities.Tools.Models;

namespace HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Responses;

/// <summary>Represents a normalized tool outcome with correlation and timing metadata.</summary>
/// <param name="CallId">The originating invocation identifier.</param>
/// <param name="ToolName">The registered tool name.</param>
/// <param name="Status">The reported outcome, including an explicit unknown outcome when applicable.</param>
/// <param name="Summary">Inline result content, or an empty string when no content was returned.</param>
/// <param name="Error">Failure details, or null on success.</param>
/// <param name="ArtifactReference">An optional out-of-line result reference; the local manager does not produce one.</param>
/// <param name="Timestamp">The observation timestamp; the local manager uses UTC.</param>
/// <param name="Duration">The elapsed tool invocation duration.</param>
public sealed record ToolObservation(
    ToolCallId CallId,
    string ToolName,
    ToolCallStatus Status,
    string Summary,
    string? Error,
    string? ArtifactReference,
    DateTimeOffset Timestamp,
    TimeSpan Duration);
