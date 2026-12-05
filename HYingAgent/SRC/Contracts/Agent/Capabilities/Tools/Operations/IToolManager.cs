using HYingAgent.Contracts.Agent.Capabilities.Tools.Models;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Responses;

namespace HYingAgent.Contracts.Agent.Capabilities.Tools.Operations;

/// <summary>Discovers and invokes registered tools for active tasks.</summary>
public interface IToolManager
{
    /// <summary>
    /// Lists definitions permitted for the task, optionally narrowed by the requested names.
    /// </summary>
    /// <param name="request">The session, active task, and optional allowed tool names.</param>
    /// <param name="cancellationToken">A token used to cancel this operation.</param>
    /// <returns>Matching definitions ordered by name using ordinal comparison.</returns>
    /// <exception cref="KeyNotFoundException">The task or a requested tool does not exist.</exception>
    /// <exception cref="InvalidOperationException">The task is not active for tool actions.</exception>
    Task<IReadOnlyList<ToolDefinition>> ListDefinitionsAsync(
        ListToolDefinitionsRequest request,
        CancellationToken cancellationToken);

    /// <summary>
    /// Waits for this invocation and returns a normalized observation, including unknown outcomes.
    /// </summary>
    /// <param name="request">The session, active task, and uniquely identified call with JSON arguments.</param>
    /// <param name="cancellationToken">A token passed to the tool for cooperative cancellation.</param>
    /// <returns>The tool result with its call identity, completion timestamp, and elapsed duration.</returns>
    /// <remarks>
    /// Calls are not automatically retried. Once execution is admitted, the local manager reserves
    /// the call ID even if the tool throws; failure does not prove that no side effect occurred.
    /// Tool exceptions propagate instead of being converted into successful observations.
    /// </remarks>
    /// <exception cref="KeyNotFoundException">The task or tool does not exist.</exception>
    /// <exception cref="UnauthorizedAccessException">The execution policy does not permit the tool.</exception>
    /// <exception cref="InvalidOperationException">
    /// The task is inactive, the call ID was used, or the tool result is invalid or too large.
    /// </exception>
    Task<ToolObservation> InvokeAsync(
        InvokeToolRequest request,
        CancellationToken cancellationToken);
}
