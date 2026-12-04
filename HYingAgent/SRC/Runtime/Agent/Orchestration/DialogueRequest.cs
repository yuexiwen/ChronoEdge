using HYingAgent.Contracts.Agent.LanguageModels.Models;
using HYingAgent.Contracts.Management.Sessions.Models;

namespace HYingAgent.Runtime.Agent.Orchestration;

public sealed record DialogueRequest(
    SessionId SessionId,
    string Input,
    string SystemInstruction,
    int MaxInputCharacters,
    int MaxHistoryTurns,
    ModelOptions? Options = null);
