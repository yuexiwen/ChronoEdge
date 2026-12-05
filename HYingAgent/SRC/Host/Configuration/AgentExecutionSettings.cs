using HYingAgent.Runtime.Agent.Execution;

namespace HYingAgent.Host.Configuration;

public sealed class AgentExecutionSettings
{
    public const string SectionName = "Agent:Execution";

    public string Mode { get; set; } = nameof(AgentExecutionMode.Direct);
    public string[] AllowedTools { get; set; } = [];
}
