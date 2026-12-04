using ZpMCP.Server.Snapshot.Models;

namespace ZpMCP.Server.Snapshot.Abstractions;
/// <summary>
/// Thread-safe holder of the currently active snapshot.
/// </summary>
public interface IActiveSnapshotStore
{
    LoadedSnapshot? GetActive();

    LoadedSnapshot? Swap(LoadedSnapshot nextSnapshot);
}
