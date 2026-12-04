namespace ZPingMCP.Server.IndexRuntime.Sources.FileSystem.Pathing;

/// <summary>Normalizes paths against an explicit base directory, defaulting to the application base.</summary>
public sealed class WorkspacePathResolver : IWorkspacePathResolver
{
    public WorkspacePathResolver()
        : this(AppContext.BaseDirectory)
    {
    }

    public WorkspacePathResolver(string baseDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseDirectory);
        WorkspaceRootPath = Path.GetFullPath(baseDirectory);
    }

    /// <inheritdoc />
    public string WorkspaceRootPath { get; }

    /// <inheritdoc />
    public string ResolvePath(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return Path.GetFullPath(path, WorkspaceRootPath);
    }
}
