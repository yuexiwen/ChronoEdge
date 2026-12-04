namespace HYingAgent.Contracts.Agent.Capabilities.Tools.Models;

/// <summary>Distinguishes known tool outcomes from invocations whose effects cannot be confirmed.</summary>
public enum ToolCallStatus
{
    /// <summary>The tool reported success with content.</summary>
    Succeeded = 0,
    /// <summary>The tool reported a known failure.</summary>
    Failed = 1,
    /// <summary>The tool reported cancellation; this alone does not establish absence of side effects.</summary>
    Cancelled = 2,
    /// <summary>The invocation's final outcome is unknown; automatic retry may duplicate side effects.</summary>
    OutcomeUnknown = 3
}
