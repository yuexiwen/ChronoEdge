namespace ZpMCP.Server.IndexRuntime.Sources.FileSystem.Pathing;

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

    public string WorkspaceRootPath { get; }

    public string ResolvePath(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return Path.GetFullPath(path, WorkspaceRootPath);
    }
}
