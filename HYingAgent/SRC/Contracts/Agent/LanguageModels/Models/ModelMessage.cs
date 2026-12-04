using System.Text.Json.Serialization;

namespace HYingAgent.Contracts.Agent.LanguageModels.Models;

/// <summary>Represents provider-neutral model input discriminated by its serialized role.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "role")]
[JsonDerivedType(typeof(ModelSystemMessage), "system")]
[JsonDerivedType(typeof(ModelUserMessage), "user")]
[JsonDerivedType(typeof(ModelAssistantMessage), "assistant")]
[JsonDerivedType(typeof(ModelToolMessage), "tool")]
public abstract record ModelMessage;
