using HYingAgent.Contracts.Management.Tasks.Models;
using HYingAgent.Contracts.Management.Tasks.Operations.Requests;
using HYingAgent.Contracts.Management.Tasks.Operations.Responses;
using HYingAgent.Contracts.Management.Users.Models;

namespace HYingAgent.Runtime.Management.Tasks;

/// <summary>Defines owner-scoped business-task persistence and local lifecycle transitions.</summary>
/// <remarks>Transition methods record state; they do not themselves invoke a model or signal execution tokens.</remarks>
public interface ITaskStore
{
    /// <summary>Creates an accepted task and reserves its session against competing work.</summary>
    TaskInfo CreateTask(SubmitTaskRequest request, UserId owner, DateTimeOffset now, CancellationToken token);
    /// <summary>Returns an accessible task snapshot, or null if the identifier is unknown.</summary>
    TaskInfo? GetTask(TaskId id, UserId owner, CancellationToken token);
    /// <summary>Returns a newest-first task page scoped to the requested session and optional status.</summary>
    TaskListResponse ListTasks(ListSessionTasksRequest request, UserId owner, CancellationToken token);
    /// <summary>Returns the saved terminal result, or null while unfinished; unknown tasks are rejected.</summary>
    TaskResult? GetTaskResult(TaskId id, UserId owner, CancellationToken token);
    /// <summary>Transitions an accepted task into execution unless cancellation is already pending.</summary>
    TaskInfo StartTask(TaskId id, UserId owner, DateTimeOffset now);
    /// <summary>Records that execution is waiting for a model, preserving pending cancellation.</summary>
    TaskInfo WaitForModel(TaskId id, UserId owner, DateTimeOffset now);
    /// <summary>Records that the model requested a tool, preserving pending cancellation.</summary>
    TaskInfo WaitForTool(TaskId id, UserId owner, DateTimeOffset now);
    /// <summary>Records a cancellation request without waiting for execution to stop.</summary>
    TaskInfo RequestCancellation(TaskId id, UserId owner, DateTimeOffset now, CancellationToken token);
    /// <summary>Saves a terminal result and releases the session; an existing terminal result is preserved.</summary>
    /// <param name="id">The task to finish.</param>
    /// <param name="owner">The caller whose access must be checked.</param>
    /// <param name="answer">The available answer text, or null.</param>
    /// <param name="error">Failure details, or null when no failure is reported.</param>
    /// <param name="cancelled">Whether execution observed cancellation.</param>
    /// <param name="now">The completion timestamp.</param>
    /// <returns>The saved terminal result.</returns>
    TaskResult FinishTask(TaskId id, UserId owner, string? answer, string? error,
        bool cancelled, DateTimeOffset now);
}
