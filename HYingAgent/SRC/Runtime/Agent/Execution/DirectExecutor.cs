using System.Diagnostics;
using System.Text.Json;
using HYingAgent.Contracts.Agent.Context.Operations;
using HYingAgent.Contracts.Agent.Context.Operations.Requests;
using HYingAgent.Contracts.Agent.Execution.Models;
using HYingAgent.Contracts.Agent.LanguageModels.Models;
using HYingAgent.Contracts.Agent.LanguageModels.Operations;
using HYingAgent.Contracts.Agent.LanguageModels.Operations.Responses;
using HYingAgent.Diagnostics;
using HYingAgent.Contracts.Management.Sessions.Models;
using HYingAgent.Contracts.Management.Tasks.Models;
using Microsoft.Extensions.Logging;

namespace HYingAgent.Runtime.Agent.Execution;

/// <summary>Builds context and interprets one model response without a tool loop or automatic retry.</summary>
public sealed class DirectExecutor : ITaskExecutor
{
    private readonly IContextBuilder _contextBuilder;
    private readonly ILanguageModelRuntime _model;
    private readonly ILogger<DirectExecutor> _logger;

    public DirectExecutor(
        IContextBuilder contextBuilder,
        ILanguageModelRuntime model,
        ILogger<DirectExecutor> logger)
    {
        ArgumentNullException.ThrowIfNull(contextBuilder);
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(logger);
        _contextBuilder = contextBuilder;
        _model = model;
        _logger = logger;
    }

    /// <summary>Executes one model request without persisting a terminal business-task result.</summary>
    /// <param name="request">The context candidates and limits for this execution.</param>
    /// <param name="cancellationToken">A token used to cancel context building and model invocation.</param>
    /// <param name="waitingForModel">An optional callback invoked after context building, before the model call.</param>
    /// <returns>An interpreted outcome that may represent incomplete, refused, or unsupported output.</returns>
    /// <remarks>Dependency failures and cancellation propagate to the caller rather than becoming delivered answers.</remarks>
    public async Task<ExecutionOutcome> ExecuteAsync(
        BuildContextRequest request,
        CancellationToken cancellationToken,
        Action? waitingForModel = null)
    {
        ArgumentNullException.ThrowIfNull(request);
        using var scope = _logger.BeginScope("ExecutionId:{ExecutionId}", Guid.NewGuid().ToString("N"));
        var started = Stopwatch.GetTimestamp();
        _logger.LogInformation(LogEvents.ExecutionStarted, "Execution started");
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            var invocation = await _contextBuilder.BuildAsync(request, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            waitingForModel?.Invoke();
            cancellationToken.ThrowIfCancellationRequested();
            var response = await _model.InvokeAsync(invocation, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            var outcome = InterpretResponse(response);
            _logger.Log(
                outcome.Conclusion == ExecutionConclusion.Delivered ? LogLevel.Information : LogLevel.Warning,
                LogEvents.ExecutionReturned,
                "Execution returned with {Conclusion}, model finish reason {FinishReason} after {ElapsedMs} ms",
                outcome.Conclusion, outcome.FinishReason, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            return outcome;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation(LogEvents.ExecutionCancelled, "Execution cancelled after {ElapsedMs} ms",
                Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            throw;
        }
        catch (OperationCanceledException exception)
        {
            _logger.LogWarning(LogEvents.ExecutionTimedOutOrDependencyCancelled, exception,
                "Execution timed out or dependency cancelled after {ElapsedMs} ms",
                Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            throw;
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or
            ArgumentException or InvalidOperationException or NotSupportedException or IOException or
            KeyNotFoundException or UnauthorizedAccessException)
        {
            _logger.LogError(LogEvents.ExecutionFailed, exception, "Execution failed after {ElapsedMs} ms",
                Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            throw;
        }
    }

    Task<ExecutionOutcome> ITaskExecutor.ExecuteTaskAsync(BuildContextRequest request, SessionId sessionId,
        TaskId taskId, Action waitingForModel, Action waitingForTool, CancellationToken cancellationToken) =>
        ExecuteAsync(request, cancellationToken, waitingForModel);

    internal static ExecutionOutcome InterpretResponse(ModelResponse response)
    {
        if (response is null || response.ToolCalls is null || !Enum.IsDefined(response.FinishReason))
        {
            throw new InvalidOperationException("The model returned an invalid response.");
        }

        var conclusion = response.ToolCalls.Count != 0 || response.FinishReason == ModelFinishReason.ToolCalls
            ? ExecutionConclusion.UnsupportedAction
            : response.FinishReason switch
            {
                ModelFinishReason.Stop when !string.IsNullOrWhiteSpace(response.Text) => ExecutionConclusion.Delivered,
                ModelFinishReason.Stop => throw new InvalidOperationException("The model reported Stop without nonblank text."),
                ModelFinishReason.Length => ExecutionConclusion.Incomplete,
                ModelFinishReason.Unknown => ExecutionConclusion.Unconfirmed,
                ModelFinishReason.Refused => ExecutionConclusion.Refused,
                ModelFinishReason.ContentFiltered => ExecutionConclusion.Filtered,
                _ => throw new InvalidOperationException("The model returned an unsupported finish reason.")
            };

        return new ExecutionOutcome(
            conclusion, response.Text, response.FinishReason, response.Usage, response.ProviderFinishReason);
    }
}
