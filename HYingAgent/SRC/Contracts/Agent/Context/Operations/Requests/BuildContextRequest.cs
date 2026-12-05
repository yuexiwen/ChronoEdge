using System.Text.Json.Serialization;
using HYingAgent.Contracts.Agent.LanguageModels.Models;
using HYingAgent.Contracts.Agent.Capabilities.Memory.Models;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Models;

namespace HYingAgent.Contracts.Agent.Context.Operations.Requests;

/// <summary>Supplies context candidates without asking the builder to read external state.</summary>
/// <param name="SystemInstruction">Trusted, nonblank instructions that must be preserved in full.</param>
/// <param name="Messages">Candidate user/assistant turns ending with the current user input, which must be preserved.</param>
/// <param name="Memories">Caller-selected memory candidates, formatted as untrusted reference data.</param>
/// <param name="Options">Optional model and output-budget overrides.</param>
/// <param name="MaxInputCharacters">
/// An optional positive UTF-16 code-unit limit that can tighten, but not relax, the builder's configured limit.
/// </param>
public sealed record BuildContextRequest(
    [property: JsonRequired] string SystemInstruction,
    [property: JsonRequired] IReadOnlyList<ModelMessage> Messages,
    [property: JsonRequired] IReadOnlyList<MemoryItem> Memories,
    ModelOptions? Options = null,
    int? MaxInputCharacters = null)
{
    /// <summary>Tool definitions to advertise and reserve in full for this invocation.</summary>
    public IReadOnlyList<ToolDefinition> Tools { get; init; } = [];

    /// <summary>Mandatory assistant tool calls and matching observations following the current input.</summary>
    public IReadOnlyList<ModelMessage> Continuation { get; init; } = [];
}
