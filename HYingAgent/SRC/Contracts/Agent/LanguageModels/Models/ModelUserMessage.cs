using System.Text.Json.Serialization;

namespace HYingAgent.Contracts.Agent.LanguageModels.Models;

/// <summary>Represents user-role content, which may also contain explicitly labeled reference data.</summary>
/// <param name="Content">The message text.</param>
public sealed record ModelUserMessage(
    [property: JsonRequired] string Content) : ModelMessage;
