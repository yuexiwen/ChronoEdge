using System.Text.Json.Serialization;

namespace HyAgent.Contracts.Agent.LanguageModels.Models;

public sealed record ModelSystemMessage(
    [property: JsonRequired] string Content) : ModelMessage;
