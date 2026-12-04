namespace HYingAgent.Contracts.Agent.Capabilities.Memory.Models;

/// <summary>
/// Defines ownership, not retention duration or storage technology.
/// </summary>
public enum MemoryScope
{
    /// <summary>Owned by the exact session and task pair.</summary>
    Task = 0,
    /// <summary>Owned by a session, independently of any one task.</summary>
    Session = 1,
    /// <summary>Owned by a user and usable across that user's sessions.</summary>
    User = 2,
    /// <summary>Has no owner identifiers; this does not bypass access policy.</summary>
    Global = 3
}
