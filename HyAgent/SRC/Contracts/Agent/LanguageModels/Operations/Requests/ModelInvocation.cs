using System.Text.Json.Serialization;
using HyAgent.Contracts.Agent.LanguageModels.Models;
using HyAgent.Contracts.Agent.Capabilities.Tools.Models;

namespace HyAgent.Contracts.Agent.LanguageModels.Operations.Requests;

/// <summary>Describes a single provider-neutral model request.</summary>
/// <param name="Messages">The complete input messages in provider submission order.</param>
/// <param name="Tools">Available tool definitions; an empty list disables tool discovery in this request.</param>
/// <param name="Options">Optional per-invocation model settings.</param>
public sealed record ModelInvocation(
    [property: JsonRequired] IReadOnlyList<ModelMessage> Messages,
    [property: JsonRequired] IReadOnlyList<ToolDefinition> Tools,
    ModelOptions? Options = null);
