namespace ZPingMCP.Server.IndexRuntime.Sources.FileSystem.Pathing;

/// <summary>Resolves file-system paths relative to a configured base directory.</summary>
public interface IWorkspacePathResolver
{
    /// <summary>Gets the absolute base directory used for relative paths.</summary>
    string WorkspaceRootPath { get; }

    /// <summary>Normalizes an absolute path or resolves a relative path against the base directory.</summary>
    /// <param name="path">A nonblank file-system path.</param>
    /// <returns>The absolute normalized path; the target need not exist.</returns>
    /// <remarks>This is path resolution, not a containment or authorization check.</remarks>
    string ResolvePath(string path);
}
