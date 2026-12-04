using ZPingMCP.Server.IndexRuntime.Sources.FileSystem.Pathing;

namespace ZPingMCP.Tests.IndexRuntime.Sources;

[Collection(McpTestCollection.Name)]
public sealed class WorkspacePathResolverTests
{
    [Fact]
    public void ResolvePath_UsesApplicationDirectoryWithoutRepositoryMarkers()
    {
        var root = Path.Combine(TestDirectory.RootPath, Guid.NewGuid().ToString("N"));
        var applicationDirectory = Path.Combine(root, "deployment");
        Directory.CreateDirectory(applicationDirectory);
        File.WriteAllText(Path.Combine(root, "KnowledgeContract.sln"), string.Empty);
        var resolver = new WorkspacePathResolver(applicationDirectory);

        Assert.Equal(
            Path.Combine(applicationDirectory, "data", "snapshots"),
            resolver.ResolvePath(Path.Combine("data", "snapshots")));
    }

    [Fact]
    public void ResolvePath_PreservesAbsoluteExternalSnapshotPath()
    {
        var applicationDirectory = Path.Combine(TestDirectory.RootPath, "deployment");
        var externalSnapshots = Path.Combine(TestDirectory.RootPath, "external", "snapshots");
        var resolver = new WorkspacePathResolver(applicationDirectory);

        Assert.Equal(externalSnapshots, resolver.ResolvePath(externalSnapshots));
    }
}
