using HYingAgent.Contracts.Agent.LanguageModels.Models;

namespace HYingAgent.Runtime.Management.Tasks;

public sealed record TaskExecutionOptions(
    string SystemInstruction,
    int MaxInputCharacters,
    int MaxHistoryTurns,
    ModelOptions ModelOptions);
