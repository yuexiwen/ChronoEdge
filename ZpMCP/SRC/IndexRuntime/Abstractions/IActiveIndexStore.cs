using ZpMCP.Server.IndexRuntime.Models;

namespace ZpMCP.Server.IndexRuntime.Abstractions;
/// <summary>
/// Thread-safe holder of the currently active snapshot.
/// </summary>
public interface IActiveIndexStore<TData> where TData : class
{
    IndexSnapshot<TData>? GetActive();

    IndexSnapshot<TData>? Swap(IndexSnapshot<TData> nextSnapshot);
}
