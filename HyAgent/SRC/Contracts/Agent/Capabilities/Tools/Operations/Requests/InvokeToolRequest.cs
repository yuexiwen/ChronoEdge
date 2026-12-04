using HyAgent.Contracts.Management.Sessions.Models;
using HyAgent.Contracts.Management.Tasks.Models;

namespace HyAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;

public sealed record InvokeToolRequest(
    SessionId SessionId,
    TaskId TaskId,
    ToolCallRequest Call);
