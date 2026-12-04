using HyAgent.Contracts.Agent.Capabilities.Tools.Models;
using HyAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;
using HyAgent.Contracts.Agent.Capabilities.Tools.Operations.Responses;

namespace HyAgent.Runtime.Agent.Capabilities.Tools;

public interface ILocalTool
{
    ToolDefinition Definition { get; }

    /// <summary>
    /// Validates arguments against this tool's declared schema before performing any action.
    /// Implementations must support concurrent calls and observe cancellation.
    /// </summary>
    Task<ToolResult> InvokeAsync(InvokeToolRequest request, CancellationToken cancellationToken);
}
