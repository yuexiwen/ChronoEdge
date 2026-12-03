namespace ZhangpingMCP.Common.Pathing;

public interface IWorkspacePathResolver
{
    string WorkspaceRootPath { get; }

    string ResolvePath(string path);
}
