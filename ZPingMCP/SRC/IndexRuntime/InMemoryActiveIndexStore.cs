using System.Threading;
using ZPingMCP.Server.IndexRuntime.Abstractions;
using ZPingMCP.Server.IndexRuntime.Models;

namespace ZPingMCP.Server.IndexRuntime;
/// <summary>
/// Thread-safe in-memory holder for the currently active snapshot.
/// Uses atomic reference operations so readers never see a partially updated view.
/// </summary>
/// <typeparam name="TData">The module data, treated as read-only after publication.</typeparam>
public sealed class InMemoryActiveIndexStore<TData> : IActiveIndexStore<TData> where TData : class
{
    private IndexSnapshot<TData>? _active;

    /// <inheritdoc />
    public IndexSnapshot<TData>? GetActive()
    {
        return Volatile.Read(ref _active);
    }

    /// <inheritdoc />
    public IndexSnapshot<TData>? Swap(IndexSnapshot<TData> nextSnapshot)
    {
        ArgumentNullException.ThrowIfNull(nextSnapshot);

        return Interlocked.Exchange(ref _active, nextSnapshot);
    }
}
