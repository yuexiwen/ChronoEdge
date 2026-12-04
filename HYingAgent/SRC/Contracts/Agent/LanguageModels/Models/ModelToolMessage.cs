using System.Text.Json.Serialization;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations.Responses;

namespace HYingAgent.Contracts.Agent.LanguageModels.Models;

/// <summary>Represents a tool observation in model input; text-only adapters may reject it.</summary>
/// <param name="Observation">The normalized result of the corresponding tool invocation.</param>
public sealed record ModelToolMessage(
    [property: JsonRequired] ToolObservation Observation) : ModelMessage;
