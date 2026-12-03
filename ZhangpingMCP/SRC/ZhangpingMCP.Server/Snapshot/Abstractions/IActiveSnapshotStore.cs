using ZhangpingMCP.Server.Snapshot.Models;

namespace ZhangpingMCP.Server.Snapshot.Abstractions;
/// <summary>
/// Thread-safe holder of the currently active snapshot.
/// </summary>
public interface IActiveSnapshotStore
{
    LoadedSnapshot? GetActive();

    LoadedSnapshot? Swap(LoadedSnapshot nextSnapshot);
}
