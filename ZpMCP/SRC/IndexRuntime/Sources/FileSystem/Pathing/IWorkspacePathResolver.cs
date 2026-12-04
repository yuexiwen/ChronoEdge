namespace ZpMCP.Server.IndexRuntime.Sources.FileSystem.Pathing;

public interface IWorkspacePathResolver
{
    string WorkspaceRootPath { get; }

    string ResolvePath(string path);
}
