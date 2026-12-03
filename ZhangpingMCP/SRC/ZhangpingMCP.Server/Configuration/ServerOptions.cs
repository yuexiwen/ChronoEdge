namespace ZhangpingMCP.Server.Configuration;

public sealed class ServerOptions
{
    public string McpServerName { get; set; } = "ZhangpingMCP";

    public string McpServerVersion { get; set; } = "1.0.0";

    /// <summary>
    /// Root directory that contains versioned snapshot sub-directories.
    /// Relative paths are resolved from the server binary directory.
    /// </summary>
    public required string SnapshotRootPath { get; set; }

    /// <summary>
    /// Snapshot load mode on startup.
    /// "Latest" selects the newest snapshot by snapshotId (lexicographic descending).
    /// "ActiveId" loads the exact snapshot specified by <see cref="ActiveSnapshotId"/>.
    /// </summary>
    public string LoadMode { get; set; } = "Latest";

    /// <summary>
    /// Target snapshotId when <see cref="LoadMode"/> is "ActiveId".
    /// Ignored in "Latest" mode.
    /// </summary>
    public string? ActiveSnapshotId { get; set; }

    /// <summary>
    /// When true, the server fails to start if no valid snapshot can be loaded.
    /// Recommended to keep true in production.
    /// </summary>
    public bool StartupFailFast { get; set; } = true;

    /// <summary>
    /// Whether the snapshot manager should require metadata.status == "completed"
    /// before accepting a snapshot as valid.
    /// </summary>
    public bool RequireCompletedStatus { get; set; } = true;
}
