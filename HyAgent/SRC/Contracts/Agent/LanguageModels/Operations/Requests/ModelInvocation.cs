using System.Text.Json.Serialization;
using HyAgent.Contracts.Agent.LanguageModels.Models;
using HyAgent.Contracts.Agent.Capabilities.Tools.Models;

namespace HyAgent.Contracts.Agent.LanguageModels.Operations.Requests;

public sealed record ModelInvocation(
    [property: JsonRequired] IReadOnlyList<ModelMessage> Messages,
    [property: JsonRequired] IReadOnlyList<ToolDefinition> Tools,
    ModelOptions? Options = null);
