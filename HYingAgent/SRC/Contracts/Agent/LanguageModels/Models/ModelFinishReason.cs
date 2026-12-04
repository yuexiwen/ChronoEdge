namespace HYingAgent.Contracts.Agent.LanguageModels.Models;

/// <summary>Normalizes provider termination reasons without implying business-task success.</summary>
public enum ModelFinishReason
{
    /// <summary>The provider reported a normal stop.</summary>
    Stop = 0,
    /// <summary>The model requested tool execution rather than a final answer.</summary>
    ToolCalls = 1,
    /// <summary>Generation reached a length limit.</summary>
    Length = 2,
    /// <summary>Content filtering interrupted or prevented the response.</summary>
    ContentFiltered = 3,
    /// <summary>The model refused the request.</summary>
    Refused = 4,
    /// <summary>The provider did not supply a recognized completion reason.</summary>
    Unknown = 5
}
