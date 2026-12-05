using System.Diagnostics;
using System.Text.Json;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Models;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Responses;
using HYingAgent.Contracts.Management.Sessions.Models;
using HYingAgent.Contracts.Management.Tasks.Models;
using HYingAgent.Runtime.Management.Tasks;
using HYingAgent.Runtime.Agent.Execution;
using HYingAgent.Runtime.Management.Users;
using TaskStatus = HYingAgent.Contracts.Management.Tasks.Models.TaskStatus;

namespace HYingAgent.Runtime.Agent.Capabilities.Tools;

/// <summary>Authorizes calls to registered targets, prevents call-ID reuse, and normalizes bounded inline results.</summary>
public sealed class LocalToolManager : IToolManager
{
    private const int MaxOutputCharacters = 8192;
    private readonly IReadOnlyDictionary<string, ToolRegistration> _tools;
    private readonly HashSet<ToolCallId> _calls = new();
    private readonly object _gate = new();
    private readonly ITaskStore _tasks;
    private readonly LocalUserContext _identity;
    private readonly TimeProvider _clock;
    private readonly AgentExecutionPolicy _policy;

    public LocalToolManager(
        IEnumerable<ILocalTool> tools, ITaskStore tasks, LocalUserContext identity, TimeProvider clock,
        AgentExecutionPolicy policy)
        : this(new ToolCatalog(tools.Select(ToolRegistration.Local)), tasks, identity, clock, policy)
    {
    }

    internal LocalToolManager(ToolCatalog catalog, ITaskStore tasks, LocalUserContext identity, TimeProvider clock,
        AgentExecutionPolicy policy)
    {
        _tools = catalog.Entries;
        ArgumentNullException.ThrowIfNull(tasks);
        ArgumentNullException.ThrowIfNull(identity);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(policy);
        _policy = policy;
        _tasks = tasks;
        _identity = identity;
        _clock = clock;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ToolDefinition>> ListDefinitionsAsync(
        ListToolDefinitionsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        await RequireActiveTaskAsync(request.SessionId, request.TaskId, cancellationToken);
        var allowed = request.AllowedTools?.ToArray();
        if (allowed is not null)
        {
            foreach (var name in allowed)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(name);
                if (!_tools.ContainsKey(name))
                {
                    throw new KeyNotFoundException($"Tool is not registered: {name}.");
                }
            }
        }
        var definitions = new List<ToolDefinition>();
        foreach (var entry in _tools.Values.OrderBy(item => item.Name, StringComparer.Ordinal))
        {
            if (_policy.Allows(entry.Name) && (allowed is null || allowed.Contains(entry.Name, StringComparer.Ordinal)))
            {
                definitions.Add(await entry.DescribeAsync(cancellationToken));
            }
        }
        return definitions.ToArray();
    }

    /// <inheritdoc />
    public async Task<ToolObservation> InvokeAsync(
        InvokeToolRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Call);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Call.Id.Value);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Call.ToolName);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Call.ArgumentsJson);
        await RequireActiveTaskAsync(request.SessionId, request.TaskId, cancellationToken);
        if (!_tools.TryGetValue(request.Call.ToolName, out var registration))
        {
            throw new KeyNotFoundException($"Tool is not registered: {request.Call.ToolName}.");
        }
        if (!_policy.Allows(request.Call.ToolName))
        {
            throw new UnauthorizedAccessException($"Tool is not permitted by the execution policy: {request.Call.ToolName}.");
        }
        using (var arguments = JsonDocument.Parse(request.Call.ArgumentsJson))
        {
            if (arguments.RootElement.ValueKind != JsonValueKind.Object)
            {
                throw new ArgumentException("Tool arguments must be a JSON object.", nameof(request));
            }
        }
        var definition = await registration.DescribeAsync(cancellationToken);
        await RequireActiveTaskAsync(request.SessionId, request.TaskId, cancellationToken);
        lock (_gate)
        {
            if (!_calls.Add(request.Call.Id))
            {
                throw new InvalidOperationException("Tool call ID has already been used; automatic retries are not supported.");
            }
        }

        // Keep the ID reserved even on failure: an exception does not prove that no action occurred.
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        if (definition.Timeout is { } timeout)
        {
            cancellation.CancelAfter(timeout);
        }
        var started = Stopwatch.GetTimestamp();
        var result = await registration.InvokeAsync(request, cancellation.Token);
        if (result is null || !Enum.IsDefined(result.Status) ||
            (result.Status == ToolCallStatus.Succeeded &&
                (string.IsNullOrWhiteSpace(result.Content) || result.Error is not null)) ||
            (result.Status != ToolCallStatus.Succeeded && string.IsNullOrWhiteSpace(result.Error)))
        {
            throw new InvalidOperationException("The tool returned an invalid result.");
        }
        if ((long)(result.Content?.Length ?? 0) + (result.Error?.Length ?? 0) > MaxOutputCharacters)
        {
            throw new InvalidOperationException("Tool output exceeds the inline observation limit; artifact output is not implemented.");
        }
        return new ToolObservation(request.Call.Id, registration.Name, result.Status,
            result.Content ?? string.Empty, result.Error, null, _clock.GetUtcNow(), Stopwatch.GetElapsedTime(started));
    }

    private async Task RequireActiveTaskAsync(
        SessionId sessionId, TaskId taskId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId.Value);
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId.Value);
        var owner = await _identity.GetUserIdAsync(cancellationToken);
        var task = _tasks.GetTask(taskId, owner, cancellationToken)
            ?? throw new KeyNotFoundException("Task does not exist.");
        if (task.SessionId != sessionId)
        {
            throw new ArgumentException("Task does not belong to the requested session.", nameof(sessionId));
        }
        if (task.Status is not (TaskStatus.Running or TaskStatus.WaitingForModel or TaskStatus.WaitingForTool))
        {
            throw new InvalidOperationException("Task is not active for tool actions.");
        }
    }

}
