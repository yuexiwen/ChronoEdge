using System.Text.Json.Serialization;

namespace HyAgent.Contracts.Agent.LanguageModels.Models;

public sealed record ModelUserMessage(
    [property: JsonRequired] string Content) : ModelMessage;
