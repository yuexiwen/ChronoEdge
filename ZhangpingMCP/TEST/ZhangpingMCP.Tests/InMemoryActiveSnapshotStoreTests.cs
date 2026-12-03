using ZhangpingMCP.Server.Snapshot;
using ZhangpingMCP.Server.Snapshot.Models;

namespace ZhangpingMCP.Tests;

[Collection(McpTestCollection.Name)]
public class InMemoryActiveSnapshotStoreTests
{
    [Fact]
    public void GetActive_ReturnsNull_WhenNoSnapshotHasBeenSet()
    {
        var store = new InMemoryActiveSnapshotStore();

        var active = store.GetActive();

        Assert.Null(active);
    }

    [Fact]
    public void Swap_ReturnsPreviousSnapshot_AndSetsNewActive()
    {
        var store = new InMemoryActiveSnapshotStore();
        var first = CreateSnapshot("2026-04-08T130320Z");
        var second = CreateSnapshot("2026-04-08T140000Z");

        var old1 = store.Swap(first);
        var old2 = store.Swap(second);

        Assert.Null(old1);
        Assert.Same(first, old2);
        Assert.Same(second, store.GetActive());
    }

    [Fact]
    public void Swap_Throws_WhenNextSnapshotIsNull()
    {
        var store = new InMemoryActiveSnapshotStore();

        Assert.Throws<ArgumentNullException>(() => store.Swap(null!));
    }

    private static LoadedSnapshot CreateSnapshot(string snapshotId)
    {
        return new LoadedSnapshot
        {
            Metadata = new SnapshotMetadata
            {
                SnapshotId = snapshotId,
                BuildTime = DateTime.UtcNow,
                RepoCount = 1,
                DocCount = 1,
                Status = "completed"
            },
            SnapshotDirectoryPath = "dummy",
            RepoCatalogById = new Dictionary<string, RepoCatalogEntry>(StringComparer.Ordinal),
            SectionItemsByRepoSection = new Dictionary<string, SectionItemsEntry>(StringComparer.Ordinal),
            ItemIndexByRepoSectionItem = new Dictionary<string, ItemIndexEntry>(StringComparer.Ordinal),
            DocForwardByDocKey = new Dictionary<string, DocForwardEntry>(StringComparer.Ordinal),
            EmbeddingByDocKeyChunkView = new Dictionary<string, EmbeddingEntry>(StringComparer.Ordinal),
            InvertedPostingsByToken = new Dictionary<string, IReadOnlyList<InvertedPosting>>(StringComparer.Ordinal),
            VectorMetadata = null
        };
    }
}
