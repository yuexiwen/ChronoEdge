using Microsoft.Extensions.Logging.Abstractions;
using ZPingMCP.Server.IndexRuntime.Sources.FileSystem.Pathing;
using ZPingMCP.Server.IndexRuntime.Sources.FileSystem;

namespace ZPingMCP.Tests.IndexRuntime.Sources;

[Collection(McpTestCollection.Name)]
public class FileSystemSnapshotLocatorTests
{
    [Fact]
    public void ListCandidates_ReturnsOnlyValidSnapshotIds_InDescendingOrder()
    {
        var workspaceRoot = CreateTemporaryDirectory();
        var snapshotsRoot = Path.Combine(workspaceRoot, "data", "snapshots");
        Directory.CreateDirectory(snapshotsRoot);

        Directory.CreateDirectory(Path.Combine(snapshotsRoot, "2026-04-08T130320Z"));
        Directory.CreateDirectory(Path.Combine(snapshotsRoot, "2026-04-07T235959Z"));
        Directory.CreateDirectory(Path.Combine(snapshotsRoot, "invalid-name"));

        var resolver = new WorkspacePathResolver(workspaceRoot);
        var locator = new FileSystemSnapshotLocator(resolver, NullLogger<FileSystemSnapshotLocator>.Instance);

        var candidates = locator.ListCandidates("data/snapshots");

        Assert.Equal(2, candidates.Count);
        Assert.Equal("2026-04-08T130320Z", candidates[0].SnapshotId);
        Assert.Equal("2026-04-07T235959Z", candidates[1].SnapshotId);
    }

    [Fact]
    public void ResolveLatest_ReturnsNull_WhenNoValidCandidates()
    {
        var workspaceRoot = CreateTemporaryDirectory();
        var snapshotsRoot = Path.Combine(workspaceRoot, "data", "snapshots");
        Directory.CreateDirectory(snapshotsRoot);
        Directory.CreateDirectory(Path.Combine(snapshotsRoot, "not-a-snapshot"));

        var resolver = new WorkspacePathResolver(workspaceRoot);
        var locator = new FileSystemSnapshotLocator(resolver, NullLogger<FileSystemSnapshotLocator>.Instance);

        var latest = locator.ResolveLatest("data/snapshots");

        Assert.Null(latest);
    }

    private static string CreateTemporaryDirectory()
    {
        var path = Path.Combine(TestDirectory.RootPath, $"SnapshotLocator-{Guid.NewGuid():N}");
        Directory.CreateDirectory(path);
        return path;
    }
}
