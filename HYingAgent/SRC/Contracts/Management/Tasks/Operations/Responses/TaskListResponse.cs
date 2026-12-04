using HYingAgent.Contracts.Management.Tasks.Models;

namespace HYingAgent.Contracts.Management.Tasks.Operations.Responses;

/// <summary>Contains a newest-first page of business task snapshots.</summary>
/// <param name="Items">The matching tasks; may be empty.</param>
/// <param name="ContinuationToken">
/// The opaque token for older tasks, or null when no further page remains.
/// Reuse it unchanged with the same session and status filter.
/// </param>
public sealed record TaskListResponse(
    IReadOnlyList<TaskInfo> Items,
    string? ContinuationToken);
