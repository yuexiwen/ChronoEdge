using HYingAgent.Contracts.Agent.Capabilities.Tools.Models;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations;
using HYingAgent.Contracts.Agent.Context.Operations;
using HYingAgent.Contracts.Agent.Context.Operations.Requests;
using HYingAgent.Contracts.Agent.Execution.Models;
using HYingAgent.Contracts.Agent.LanguageModels.Models;
using HYingAgent.Contracts.Agent.LanguageModels.Operations;
using HYingAgent.Contracts.Agent.LanguageModels.Operations.Responses;
using HYingAgent.Contracts.Management.Sessions.Models;
using HYingAgent.Contracts.Management.Tasks.Models;

namespace HYingAgent.Runtime.Agent.Execution;

/// <summary>Allows one authorized tool observation and at most two model invocations within one deadline.</summary>
public sealed class ReactExecutor(IContextBuilder context, ILanguageModelRuntime model, IToolManager tools)
    : ITaskExecutor
{
    /// <inheritdoc />
    public async Task<ExecutionOutcome> ExecuteTaskAsync(BuildContextRequest request, SessionId sessionId,
        TaskId taskId, Action waitingForModel, Action waitingForTool, CancellationToken cancellationToken)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(TimeSpan.FromMinutes(2));
        var token = deadline.Token;
        var definitions = await tools.ListDefinitionsAsync(new(sessionId, taskId), token);
        var first = await InvokeModelAsync(request with { Tools = definitions });
        var outcome = DirectExecutor.InterpretResponse(first);
        if (outcome.Conclusion != ExecutionConclusion.UnsupportedAction)
        {
            return outcome;
        }
        if (first.FinishReason != ModelFinishReason.ToolCalls || first.ToolCalls.Count != 1)
        {
            throw new InvalidOperationException("Expected exactly one complete tool call; no tools were invoked.");
        }

        var call = first.ToolCalls[0];
        if (!definitions.Any(tool => tool.Name == call.ToolName))
        {
            throw new UnauthorizedAccessException("The requested tool was not offered to this task.");
        }
        waitingForTool();
        token.ThrowIfCancellationRequested();
        var observation = await tools.InvokeAsync(new(sessionId, taskId, call), token);
        token.ThrowIfCancellationRequested();
        if (observation.CallId != call.Id || observation.ToolName != call.ToolName ||
            observation.Status != ToolCallStatus.Succeeded)
        {
            throw new InvalidOperationException("The tool did not return a matching successful observation.");
        }
        var final = await InvokeModelAsync(request with
        {
            Tools = [],
            Continuation = [new ModelAssistantMessage(first.Text, [call]), new ModelToolMessage(observation)]
        });
        outcome = DirectExecutor.InterpretResponse(final);
        if (outcome.Conclusion == ExecutionConclusion.UnsupportedAction)
        {
            throw new InvalidOperationException("The model requested another tool after the task's tool budget was exhausted.");
        }
        return outcome;

        async Task<ModelResponse> InvokeModelAsync(BuildContextRequest candidates)
        {
            token.ThrowIfCancellationRequested();
            var invocation = await context.BuildAsync(candidates, token);
            token.ThrowIfCancellationRequested();
            waitingForModel();
            token.ThrowIfCancellationRequested();
            var response = await model.InvokeAsync(invocation, token);
            token.ThrowIfCancellationRequested();
            return response;
        }
    }
}
