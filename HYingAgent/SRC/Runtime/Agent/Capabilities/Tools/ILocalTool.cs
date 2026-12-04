using HYingAgent.Contracts.Agent.Capabilities.Tools.Models;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Responses;

namespace HYingAgent.Runtime.Agent.Capabilities.Tools;

/// <summary>Defines an in-process tool implementation registered with the local tool manager.</summary>
public interface ILocalTool
{
    /// <summary>Gets model-facing metadata and invocation constraints for this tool.</summary>
    ToolDefinition Definition { get; }

    /// <summary>
    /// Validates arguments against this tool's declared schema before performing any action.
    /// Implementations must support concurrent calls and observe cancellation.
    /// </summary>
    /// <param name="request">The task context, unique call identifier, and tool-specific JSON arguments.</param>
    /// <param name="cancellationToken">A cooperative token combining caller cancellation and any tool timeout.</param>
    /// <returns>A valid result with content on success or error details for any other status.</returns>
    Task<ToolResult> InvokeAsync(InvokeToolRequest request, CancellationToken cancellationToken);
}
