namespace HYingAgent.Contracts.Management.Tasks.Models;

/// <summary>Describes a business task's lifecycle, including nonterminal cancellation requests.</summary>
public enum TaskStatus
{
    /// <summary>The task has been accepted but has not started running.</summary>
    Created = 0,
    /// <summary>Agent execution is in progress.</summary>
    Running = 1,
    /// <summary>Execution is waiting for a model response.</summary>
    WaitingForModel = 2,
    /// <summary>Execution is waiting for a tool result.</summary>
    WaitingForTool = 3,
    /// <summary>Execution requires additional user input; local continuation is not implemented.</summary>
    WaitingForUser = 4,
    /// <summary>Cancellation has been requested, but execution has not reached a terminal state.</summary>
    Cancelling = 5,
    /// <summary>The task finished successfully and its result was saved.</summary>
    Completed = 6,
    /// <summary>The task terminated without a successfully delivered answer.</summary>
    Failed = 7,
    /// <summary>The task reached its terminal cancelled state.</summary>
    Cancelled = 8
}
