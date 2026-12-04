using HYingAgent.Contracts.Management.Tasks.Models;

namespace HYingAgent.Contracts.Management.Tasks.Operations.Requests;

/// <summary>Requests user-input continuation guarded by the observed task version.</summary>
/// <param name="TaskId">The task waiting for user input.</param>
/// <param name="ExpectedVersion">The version the caller observed before supplying input.</param>
/// <param name="Input">The additional user input, not a replacement for the original task input.</param>
public sealed record ProvideTaskInputRequest(
    TaskId TaskId,
    long ExpectedVersion,
    string Input);
