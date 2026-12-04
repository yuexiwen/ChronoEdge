using HyAgent.Contracts.Management.Tasks.Models;

namespace HyAgent.Contracts.Management.Tasks.Operations.Responses;

public sealed record TaskListResponse(
    IReadOnlyList<TaskInfo> Items,
    string? ContinuationToken);
