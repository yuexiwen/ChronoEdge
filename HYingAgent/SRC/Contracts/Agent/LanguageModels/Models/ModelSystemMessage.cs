using System.Text.Json.Serialization;

namespace HYingAgent.Contracts.Agent.LanguageModels.Models;

/// <summary>Represents trusted system instructions in model input.</summary>
/// <param name="Content">The instruction text.</param>
public sealed record ModelSystemMessage(
    [property: JsonRequired] string Content) : ModelMessage;
