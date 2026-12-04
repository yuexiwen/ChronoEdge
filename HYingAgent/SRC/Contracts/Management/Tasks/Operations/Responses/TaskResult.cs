using HYingAgent.Contracts.Management.Tasks.Models;
using TaskStatus = HYingAgent.Contracts.Management.Tasks.Models.TaskStatus;

namespace HYingAgent.Contracts.Management.Tasks.Operations.Responses;

/// <summary>Represents a saved terminal task result, including failure or cancellation.</summary>
/// <param name="TaskId">The completed business task identifier.</param>
/// <param name="Status">The terminal status; a saved result does not necessarily mean success.</param>
/// <param name="FinalAnswer">The available answer text, or null when none was saved.</param>
/// <param name="Error">Failure details, or null when no error was recorded.</param>
/// <param name="CompletedAt">The terminal timestamp; the local runtime uses UTC.</param>
public sealed record TaskResult(
    TaskId TaskId,
    TaskStatus Status,
    string? FinalAnswer,
    string? Error,
    DateTimeOffset CompletedAt);
