namespace HYingAgent.Contracts.Management.Sessions.Models;

/// <summary>Describes session availability independently of individual task outcomes.</summary>
public enum SessionStatus
{
    /// <summary>The session has no active task or turn and can accept new work.</summary>
    Idle = 0,
    /// <summary>The session has an active task or turn.</summary>
    Active = 1,
    /// <summary>The session retains its history but no longer accepts new work.</summary>
    Closed = 2
}
