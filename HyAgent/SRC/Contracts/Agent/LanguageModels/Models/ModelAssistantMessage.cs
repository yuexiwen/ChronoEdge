using System.Text.Json.Serialization;
using HyAgent.Contracts.Agent.Capabilities.Tools.Operations.Requests;

namespace HyAgent.Contracts.Agent.LanguageModels.Models;

public sealed record ModelAssistantMessage(
    string? Text,
    [property: JsonRequired] IReadOnlyList<ToolCallRequest> ToolCalls) : ModelMessage;
