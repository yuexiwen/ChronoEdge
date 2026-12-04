namespace HYingAgent.Contracts.Agent.Capabilities.Memory.Models;

/// <summary>Classifies memory content without selecting its owner or storage lifetime.</summary>
public enum MemoryType
{
    /// <summary>A recorded factual assertion.</summary>
    Fact,
    /// <summary>A stated preference or convention.</summary>
    Preference,
    /// <summary>A recorded choice and its context.</summary>
    Decision,
    /// <summary>A lesson or observation from prior work.</summary>
    Experience,
    /// <summary>A tentative assertion requiring confirmation.</summary>
    Hypothesis,
    /// <summary>A condensed account of other information.</summary>
    Summary
}
