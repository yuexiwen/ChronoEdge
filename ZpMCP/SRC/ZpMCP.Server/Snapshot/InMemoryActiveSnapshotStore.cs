using System.Threading;
using ZpMCP.Server.Snapshot.Abstractions;
using ZpMCP.Server.Snapshot.Models;

namespace ZpMCP.Server.Snapshot;
/// <summary>
/// Thread-safe in-memory holder for the currently active snapshot.
/// Uses atomic reference operations so readers never see a partially updated view.
/// </summary>
public sealed class InMemoryActiveSnapshotStore : IActiveSnapshotStore
{
    private LoadedSnapshot? _active;

    public LoadedSnapshot? GetActive()
    {
        return Volatile.Read(ref _active);
    }

    public LoadedSnapshot? Swap(LoadedSnapshot nextSnapshot)
    {
        ArgumentNullException.ThrowIfNull(nextSnapshot);

        return Interlocked.Exchange(ref _active, nextSnapshot);
    }
}
