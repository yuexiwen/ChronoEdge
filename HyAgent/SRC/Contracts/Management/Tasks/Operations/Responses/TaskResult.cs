using HyAgent.Contracts.Management.Tasks.Models;
using TaskStatus = HyAgent.Contracts.Management.Tasks.Models.TaskStatus;

namespace HyAgent.Contracts.Management.Tasks.Operations.Responses;

public sealed record TaskResult(
    TaskId TaskId,
    TaskStatus Status,
    string? FinalAnswer,
    string? Error,
    DateTimeOffset CompletedAt);
