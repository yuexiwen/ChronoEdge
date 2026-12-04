namespace HYingAgent.Contracts.Agent.Capabilities.Memory.Models;

/// <summary>Describes a memory's recorded state independently of its expiration timestamp.</summary>
public enum MemoryStatus
{
    /// <summary>The memory is eligible for working-memory reads if unexpired.</summary>
    Active,
    /// <summary>The memory is confirmed and eligible for reads if unexpired.</summary>
    Confirmed,
    /// <summary>The memory has been replaced by newer information.</summary>
    Superseded,
    /// <summary>The memory conflicts with other information and is excluded from normal reads.</summary>
    Contradicted,
    /// <summary>The memory is explicitly marked expired, regardless of its expiration timestamp.</summary>
    Expired
}
