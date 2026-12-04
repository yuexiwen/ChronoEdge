using System.Text.Json.Serialization;
using HyAgent.Contracts.Agent.Capabilities.Tools.Operations.Responses;

namespace HyAgent.Contracts.Agent.LanguageModels.Models;

public sealed record ModelToolMessage(
    [property: JsonRequired] ToolObservation Observation) : ModelMessage;
