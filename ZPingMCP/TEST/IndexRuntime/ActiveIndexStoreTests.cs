using ZPingMCP.Server.IndexRuntime;
using ZPingMCP.Server.IndexRuntime.Models;

namespace ZPingMCP.Tests.IndexRuntime;

public class ActiveIndexStoreTests
{
    [Fact]
    public void GetActive_ReturnsNull_WhenNoSnapshotHasBeenSet()
    {
        var store = new InMemoryActiveIndexStore<string>();

        Assert.Null(store.GetActive());
    }

    [Fact]
    public void Swap_ReturnsPreviousSnapshot_AndSetsNewActive()
    {
        var store = new InMemoryActiveIndexStore<string>();
        var first = CreateSnapshot("first");
        var second = CreateSnapshot("second");

        var old1 = store.Swap(first);
        var old2 = store.Swap(second);

        Assert.Null(old1);
        Assert.Same(first, old2);
        Assert.Same(second, store.GetActive());
    }

    [Fact]
    public void Swap_Throws_WhenNextSnapshotIsNull()
    {
        var store = new InMemoryActiveIndexStore<string>();

        Assert.Throws<ArgumentNullException>(() => store.Swap(null!));
    }

    private static IndexSnapshot<string> CreateSnapshot(string snapshotId)
    {
        return new IndexSnapshot<string>
        {
            SnapshotId = snapshotId,
            SnapshotDirectoryPath = "snapshots",
            Data = snapshotId
        };
    }
}
