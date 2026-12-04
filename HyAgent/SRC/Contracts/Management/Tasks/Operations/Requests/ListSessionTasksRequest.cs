using HyAgent.Contracts.Management.Sessions.Models;
using TaskStatus = HyAgent.Contracts.Management.Tasks.Models.TaskStatus;

namespace HyAgent.Contracts.Management.Tasks.Operations.Requests;

/// <summary>Requests a newest-first page of tasks in one session.</summary>
/// <param name="SessionId">The session accessible to the caller.</param>
/// <param name="Status">An exact status filter, or null for all statuses.</param>
/// <param name="PageSize">The page size from 1 through 200; defaults to 20.</param>
/// <param name="ContinuationToken">An opaque token for older tasks; null starts at the newest page.</param>
public sealed record ListSessionTasksRequest(
    SessionId SessionId,
    TaskStatus? Status = null,
    int PageSize = 20,
    string? ContinuationToken = null);
