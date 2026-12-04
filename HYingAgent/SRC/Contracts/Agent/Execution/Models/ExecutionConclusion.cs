namespace HYingAgent.Contracts.Agent.Execution.Models;

/// <summary>Interprets a model response independently of task persistence and lifecycle state.</summary>
public enum ExecutionConclusion
{
    /// <summary>A normal stop produced nonblank answer text.</summary>
    Delivered = 0,
    /// <summary>The model stopped at a length limit; text may be partial.</summary>
    Incomplete = 1,
    /// <summary>The finish reason does not confirm normal completion.</summary>
    Unconfirmed = 2,
    /// <summary>The model refused the request.</summary>
    Refused = 3,
    /// <summary>Provider filtering prevented normal delivery.</summary>
    Filtered = 4,
    /// <summary>The response requested a tool action unsupported by direct execution.</summary>
    UnsupportedAction = 5
}
