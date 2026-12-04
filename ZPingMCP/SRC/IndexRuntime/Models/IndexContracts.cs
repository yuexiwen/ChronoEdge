namespace ZPingMCP.Server.IndexRuntime.Models;

/// <summary>Identifies a discovered snapshot directory whose contents may not yet be valid.</summary>
public sealed class SnapshotCandidate
{
    /// <summary>Gets or sets the discovered snapshot identifier.</summary>
    public required string SnapshotId { get; set; }

    /// <summary>Gets or sets the candidate's file-system directory path.</summary>
    public required string DirectoryPath { get; set; }
}

/// <summary>Groups loaded index data and its source identity for atomic publication.</summary>
/// <typeparam name="TData">The module-specific data; treat it as read-only after publication.</typeparam>
public sealed class IndexSnapshot<TData> where TData : class
{
    /// <summary>Gets the loaded snapshot identifier.</summary>
    public required string SnapshotId { get; init; }

    /// <summary>Gets the source directory from which the data was loaded.</summary>
    public required string SnapshotDirectoryPath { get; init; }

    /// <summary>Gets the materialized module data; this property does not enforce deep immutability.</summary>
    public required TData Data { get; init; }
}

/// <summary>Contains diagnostics from snapshot validation.</summary>
public sealed class SnapshotValidationResult
{
    /// <summary>Gets whether validation produced no errors.</summary>
    public bool IsValid => Errors.Count == 0;

    /// <summary>Gets or sets validation failures; an empty list indicates that the checks passed.</summary>
    public required List<string> Errors { get; set; }
}

/// <summary>Contains a loaded snapshot or diagnostics without activating any data.</summary>
/// <typeparam name="TData">The module-specific data produced by loading.</typeparam>
public sealed class IndexLoadResult<TData> where TData : class
{
    /// <summary>Gets or sets whether loading succeeded.</summary>
    public required bool Succeeded { get; set; }

    /// <summary>Gets or sets the loaded snapshot, which must be present on success.</summary>
    public IndexSnapshot<TData>? Snapshot { get; set; }

    /// <summary>Gets or sets diagnostic errors reported during loading.</summary>
    public required List<string> Errors { get; set; }
}

/// <summary>Reports activation state and the latest recorded refresh diagnostics.</summary>
public sealed class IndexStatus
{
    /// <summary>Gets the configured index instance identifier.</summary>
    public required string IndexId { get; init; }

    /// <summary>Gets the configured module/index type.</summary>
    public required string IndexType { get; init; }

    /// <summary>Gets whether a snapshot is currently active, not merely whether initialization was attempted.</summary>
    public required bool IsInitialized { get; init; }

    /// <summary>Gets the active snapshot identifier, or null when no snapshot is active.</summary>
    public string? ActiveSnapshotId { get; init; }

    /// <summary>Gets the UTC timestamp of the most recent successful activation, or null before activation.</summary>
    public DateTimeOffset? LastRefreshAtUtc { get; init; }

    /// <summary>Gets the latest recorded initialization/load error, cleared on successful activation.</summary>
    public string? LastError { get; init; }
}

/// <summary>Reports a snapshot switch attempt without implying that all dependency exceptions were caught.</summary>
public sealed class SnapshotSwitchResult
{
    /// <summary>Gets or sets whether the requested snapshot was activated.</summary>
    public required bool Succeeded { get; set; }

    /// <summary>Gets or sets the snapshot identifier observed before the attempt, or null if none was active.</summary>
    public string? PreviousSnapshotId { get; set; }

    /// <summary>Gets or sets the resulting identifier; a reported failure preserves the previous identifier.</summary>
    public string? ActiveSnapshotId { get; set; }

    /// <summary>Gets or sets the reported failure description, or null on success.</summary>
    public string? ErrorMessage { get; set; }
}
