using System.Collections.Frozen;

namespace HYingAgent.Runtime.Agent.Execution;

public enum AgentExecutionMode { Direct, ReAct }

/// <summary>Immutable host authorization shared by all tasks for the lifetime of the process.</summary>
public sealed class AgentExecutionPolicy(AgentExecutionMode mode, IEnumerable<string> allowedTools)
{
    public AgentExecutionMode Mode { get; } = mode;
    private readonly FrozenSet<string> _allowedTools = allowedTools.ToFrozenSet(StringComparer.Ordinal);

    public bool Allows(string name) => Mode == AgentExecutionMode.ReAct && _allowedTools.Contains(name);
}
