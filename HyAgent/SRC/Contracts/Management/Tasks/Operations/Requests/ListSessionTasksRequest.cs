using HyAgent.Contracts.Management.Sessions.Models;
using TaskStatus = HyAgent.Contracts.Management.Tasks.Models.TaskStatus;

namespace HyAgent.Contracts.Management.Tasks.Operations.Requests;

public sealed record ListSessionTasksRequest(
    SessionId SessionId,
    TaskStatus? Status = null,
    int PageSize = 20,
    string? ContinuationToken = null);
