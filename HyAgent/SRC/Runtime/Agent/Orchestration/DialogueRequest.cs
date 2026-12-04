using HyAgent.Contracts.Agent.LanguageModels.Models;
using HyAgent.Contracts.Management.Sessions.Models;

namespace HyAgent.Runtime.Agent.Orchestration;

public sealed record DialogueRequest(
    SessionId SessionId,
    string Input,
    string SystemInstruction,
    int MaxInputCharacters,
    int MaxHistoryTurns,
    ModelOptions? Options = null);
