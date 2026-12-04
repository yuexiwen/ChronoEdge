using HyAgent.Contracts.Agent.LanguageModels.Models;

namespace HyAgent.Runtime.Management.Tasks;

public sealed record TaskExecutionOptions(
    string SystemInstruction,
    int MaxInputCharacters,
    int MaxHistoryTurns,
    ModelOptions ModelOptions);
