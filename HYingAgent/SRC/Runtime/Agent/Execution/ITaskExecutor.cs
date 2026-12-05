using HYingAgent.Contracts.Agent.Context.Operations.Requests;
using HYingAgent.Contracts.Agent.Execution.Models;
using HYingAgent.Contracts.Management.Sessions.Models;
using HYingAgent.Contracts.Management.Tasks.Models;

namespace HYingAgent.Runtime.Agent.Execution;

/// <summary>Runs a configured strategy within an existing task; the caller owns task state and history.</summary>
public interface ITaskExecutor
{
    /// <summary>Runs the turn and reports each model or tool wait before invoking that dependency.</summary>
    Task<ExecutionOutcome> ExecuteTaskAsync(BuildContextRequest request, SessionId sessionId, TaskId taskId,
        Action waitingForModel, Action waitingForTool, CancellationToken cancellationToken);
}
