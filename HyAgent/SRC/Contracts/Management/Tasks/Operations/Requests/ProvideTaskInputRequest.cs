using HyAgent.Contracts.Management.Tasks.Models;

namespace HyAgent.Contracts.Management.Tasks.Operations.Requests;

public sealed record ProvideTaskInputRequest(
    TaskId TaskId,
    long ExpectedVersion,
    string Input);
