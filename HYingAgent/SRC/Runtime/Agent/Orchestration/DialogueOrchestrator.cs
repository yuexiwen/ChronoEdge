using System.Text.Json;
using HYingAgent.Contracts.Agent.Context.Operations.Requests;
using HYingAgent.Contracts.Agent.Capabilities.Conversation.Models;
using HYingAgent.Contracts.Agent.Capabilities.Conversation.Operations;
using HYingAgent.Contracts.Agent.Capabilities.Conversation.Operations.Requests;
using HYingAgent.Contracts.Agent.Execution.Models;
using HYingAgent.Diagnostics;
using HYingAgent.Runtime.Agent.Context;
using HYingAgent.Runtime.Agent.Execution;
using HYingAgent.Runtime.Management.Sessions;
using HYingAgent.Contracts.Management.Tasks.Models;
using HYingAgent.Contracts.Agent.Capabilities.Memory.Models;
using HYingAgent.Contracts.Agent.Capabilities.Memory.Operations;
using HYingAgent.Contracts.Agent.Capabilities.Memory.Operations.Requests;
using HYingAgent.Contracts.Agent.LanguageModels.Models;
using HYingAgent.Contracts.Management.Sessions.Models;
using HYingAgent.Runtime.Management.Users;
using Microsoft.Extensions.Logging;

namespace HYingAgent.Runtime.Agent.Orchestration;

/// <summary>Prepares a turn and records its final assistant output without persisting intermediate tool messages.</summary>
/// <param name="sessions">The local session manager used for standalone turn exclusion.</param>
/// <param name="conversations">The owner-scoped conversation history.</param>
/// <param name="window">The history candidate selector.</param>
/// <param name="memory">The working-memory reader for the current user.</param>
/// <param name="executor">The single-invocation execution strategy.</param>
/// <param name="identity">The current trusted local caller.</param>
/// <param name="logger">The dialogue lifecycle logger.</param>
public sealed class DialogueOrchestrator(
    LocalSessionManager sessions,
    IConversationManager conversations,
    ConversationWindow window,
    IWorkingMemoryManager memory,
    DirectExecutor executor,
    LocalUserContext identity,
    ILogger<DialogueOrchestrator> logger)
{
    private readonly ITaskExecutor _taskExecutor = executor;

    public DialogueOrchestrator(LocalSessionManager sessions, IConversationManager conversations,
        ConversationWindow window, IWorkingMemoryManager memory, DirectExecutor executor,
        LocalUserContext identity, ILogger<DialogueOrchestrator> logger, ITaskExecutor taskExecutor)
        : this(sessions, conversations, window, memory, executor, identity, logger) =>
        _taskExecutor = taskExecutor;

    /// <summary>Runs a standalone turn while holding the session's execution lease.</summary>
    /// <param name="request">The session, user input, trusted instructions, and context limits.</param>
    /// <param name="cancellationToken">A token used to cancel reads, execution, and history writes.</param>
    /// <returns>The interpreted execution outcome after recording supported assistant content.</returns>
    /// <remarks>
    /// User input can remain recorded if a later phase fails. A history-write failure does not
    /// trigger a second model invocation, and unsupported tool actions are not saved as text history.
    /// </remarks>
    public async Task<ExecutionOutcome> RespondAsync(
        DialogueRequest request, CancellationToken cancellationToken) =>
        await RespondCoreAsync(request, null, cancellationToken);

    internal Task<ExecutionOutcome> RespondTaskAsync(
        DialogueRequest request, TaskId taskId, Action waitingForModel, Action waitingForTool,
        CancellationToken cancellationToken) =>
        RespondCoreAsync(request, new TaskTurn(taskId, waitingForModel, waitingForTool), cancellationToken);

    private async Task<ExecutionOutcome> RespondCoreAsync(
        DialogueRequest request, TaskTurn? task, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Input);
        var sessionId = request.SessionId;
        var taskId = task?.Id;
        var phase = "AcquireSession";
        try
        {
            using var lease = taskId is null ? await sessions.BeginTurnAsync(sessionId, cancellationToken) : null;
            using var scope = taskId is null ? logger.BeginScope("SessionId:{SessionId}", sessionId.Value) : null;
            phase = "SaveUser";
            var current = await SaveUserAsync(request, taskId, cancellationToken);
            phase = "SelectHistory";
            var messages = await SelectHistoryAsync(current, request, cancellationToken);
            phase = "ReadMemory";
            var memories = await ReadMemoryAsync(cancellationToken);
            phase = "Execute";
            var candidates = new BuildContextRequest(
                request.SystemInstruction, messages, memories, request.Options, request.MaxInputCharacters);
            var outcome = task is null
                ? await executor.ExecuteAsync(candidates, cancellationToken)
                : await _taskExecutor.ExecuteTaskAsync(candidates, sessionId, task.Id,
                    task.WaitingForModel, task.WaitingForTool, cancellationToken);
            phase = "SaveAssistant";
            await SaveAssistantAsync(sessionId, taskId, outcome, cancellationToken);
            return outcome;
        }
        catch (OperationCanceledException) when (phase != "Execute")
        {
            logger.LogInformation(LogEvents.DialogueCancelled,
                "Dialogue cancelled during {Phase} for session {SessionId}", phase, sessionId.Value);
            throw;
        }
        catch (Exception exception) when (phase != "Execute" && exception is
            (ArgumentException or InvalidOperationException or KeyNotFoundException or
             UnauthorizedAccessException or NotSupportedException or JsonException or IOException))
        {
            logger.LogError(LogEvents.DialogueFailed, exception,
                "Dialogue failed during {Phase} for session {SessionId}. No automatic retry.", phase, sessionId.Value);
            throw;
        }
    }

    private async Task<ConversationMessage> SaveUserAsync(
        DialogueRequest request, TaskId? taskId, CancellationToken cancellationToken)
    {
        var current = await conversations.AppendAsync(new AppendConversationMessageRequest(
            new MessageId(Guid.NewGuid().ToString("N")), request.SessionId, taskId,
            new UserConversationContent(request.Input)), cancellationToken);
        logger.LogInformation(LogEvents.DialogueInputRecorded,
            "Dialogue input recorded: {MessageId}, sequence {Sequence}", current.Id.Value, current.Sequence);
        return current;
    }

    private sealed record TaskTurn(TaskId Id, Action WaitingForModel, Action WaitingForTool);

    private Task<IReadOnlyList<ModelMessage>> SelectHistoryAsync(
        ConversationMessage current, DialogueRequest request, CancellationToken cancellationToken) =>
        window.SelectAsync(current, request.MaxHistoryTurns, cancellationToken);

    private async Task<IReadOnlyList<MemoryItem>> ReadMemoryAsync(CancellationToken cancellationToken)
    {
        var userId = await identity.GetUserIdAsync(cancellationToken);
        var owner = new MemoryOwner(MemoryScope.User, userId: userId);
        var memories = await memory.ListRecentAsync(new MemoryReadRequest(owner, Limit: 20), cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        if (memories is null || memories.Any(item => item is null || item.Owner != owner))
        {
            throw new InvalidOperationException("Working memory returned invalid data or a different owner.");
        }
        return memories;
    }

    private async Task SaveAssistantAsync(
        SessionId sessionId, TaskId? taskId, ExecutionOutcome outcome, CancellationToken cancellationToken)
    {
        if (outcome.Conclusion == ExecutionConclusion.UnsupportedAction)
        {
            logger.LogWarning(LogEvents.DialogueResponseNotRecorded,
                "Unsupported action was not recorded as text-only assistant history");
            return;
        }
        // A response already exists. Saving failure must not trigger a second model invocation.
        var assistant = await conversations.AppendAsync(new AppendConversationMessageRequest(
            new MessageId(Guid.NewGuid().ToString("N")), sessionId, taskId,
            new AssistantConversationContent(outcome.Text, [], outcome.FinishReason, outcome.ProviderFinishReason)),
            cancellationToken);
        logger.LogInformation(LogEvents.DialogueResponseRecorded,
            "Dialogue response recorded: {MessageId}, sequence {Sequence}, {Conclusion}",
            assistant.Id.Value, assistant.Sequence, outcome.Conclusion);
    }
}
