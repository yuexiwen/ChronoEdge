using HyAgent.Contracts.Management.Sessions.Models;
using HyAgent.Contracts.Management.Tasks.Models;

namespace HyAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;

public sealed record ListToolDefinitionsRequest(
    SessionId SessionId,
    TaskId TaskId,
    IReadOnlyList<string>? AllowedTools = null);
