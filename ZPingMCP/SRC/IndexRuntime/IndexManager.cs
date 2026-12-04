using Microsoft.Extensions.Logging;
using ZPingMCP.Server.IndexRuntime.Abstractions;
using ZPingMCP.Server.IndexRuntime.Models;

namespace ZPingMCP.Server.IndexRuntime;

/// <summary>Validates and loads candidates before publishing complete active snapshots.</summary>
/// <typeparam name="TData">The module-specific data loaded and published as one unit.</typeparam>
public sealed class IndexManager<TData> : IIndexManager<TData> where TData : class
{
    private readonly ISnapshotLocator _locator;
    private readonly ISnapshotValidator _validator;
    private readonly IIndexLoader<TData> _loader;
    private readonly IActiveIndexStore<TData> _store;
    private readonly IndexOptions _options;
    private readonly ILogger<IndexManager<TData>> _logger;
    private DateTimeOffset? _lastRefreshAtUtc;
    private string? _lastError;

    public IndexManager(
        ISnapshotLocator locator,
        ISnapshotValidator validator,
        IIndexLoader<TData> loader,
        IActiveIndexStore<TData> store,
        IndexOptions options,
        ILogger<IndexManager<TData>> logger)
    {
        ArgumentNullException.ThrowIfNull(locator);
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(loader);
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentException.ThrowIfNullOrWhiteSpace(options.IndexId);
        ArgumentException.ThrowIfNullOrWhiteSpace(options.IndexType);
        ArgumentException.ThrowIfNullOrWhiteSpace(options.SnapshotRootPath);

        _locator = locator;
        _validator = validator;
        _loader = loader;
        _store = store;
        _options = options;
        _logger = logger;
    }

    /// <inheritdoc />
    public string IndexId => _options.IndexId;

    /// <inheritdoc />
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Initializing index {IndexId}. Type={IndexType}, LoadMode={LoadMode}, SnapshotRootPath={RootPath}",
            IndexId, _options.IndexType, _options.LoadMode, _options.SnapshotRootPath);

        var candidate = ResolveStartupCandidate();
        if (candidate is null)
        {
            HandleStartupFailure(
                $"No valid snapshot candidate found under '{_options.SnapshotRootPath}' with LoadMode={_options.LoadMode}.");
            return;
        }

        var result = await LoadAndValidateCandidateAsync(candidate, cancellationToken);
        if (!result.Succeeded)
        {
            HandleStartupFailure(
                $"Failed to load snapshot '{candidate.SnapshotId}': {string.Join("; ", result.Errors)}");
            return;
        }

        Activate(result.Snapshot!);
    }

    /// <inheritdoc />
    public IndexSnapshot<TData> GetRequiredActiveSnapshot()
    {
        return _store.GetActive()
            ?? throw new InvalidOperationException($"No active snapshot is loaded for index '{IndexId}'. Call InitializeAsync first.");
    }

    /// <inheritdoc />
    public IndexStatus GetStatus()
    {
        var snapshot = _store.GetActive();
        return new IndexStatus
        {
            IndexId = IndexId,
            IndexType = _options.IndexType,
            IsInitialized = snapshot is not null,
            ActiveSnapshotId = snapshot?.SnapshotId,
            LastRefreshAtUtc = _lastRefreshAtUtc,
            LastError = _lastError
        };
    }

    /// <inheritdoc />
    public IReadOnlyList<SnapshotCandidate> ListAvailableSnapshots()
    {
        return _locator.ListCandidates(_options.SnapshotRootPath);
    }

    /// <inheritdoc />
    public async Task<SnapshotSwitchResult> TrySwitchAsync(string snapshotId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(snapshotId);

        var previousSnapshotId = _store.GetActive()?.SnapshotId;
        var candidate = ListAvailableSnapshots().FirstOrDefault(candidate => candidate.SnapshotId == snapshotId);
        if (candidate is null)
        {
            return FailedSwitch(previousSnapshotId,
                $"Snapshot '{snapshotId}' not found under '{_options.SnapshotRootPath}'.");
        }

        var result = await LoadAndValidateCandidateAsync(candidate, cancellationToken);
        if (!result.Succeeded)
        {
            _lastError = $"Failed to load snapshot '{snapshotId}': {string.Join("; ", result.Errors)}";
            return FailedSwitch(previousSnapshotId, _lastError);
        }

        Activate(result.Snapshot!);
        return new SnapshotSwitchResult
        {
            Succeeded = true,
            PreviousSnapshotId = previousSnapshotId,
            ActiveSnapshotId = result.Snapshot!.SnapshotId
        };
    }

    private SnapshotCandidate? ResolveStartupCandidate()
    {
        if (_options.LoadMode.Equals("ActiveId", StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(_options.ActiveSnapshotId))
            {
                throw new InvalidOperationException("LoadMode is 'ActiveId' but ActiveSnapshotId is not configured.");
            }

            return ListAvailableSnapshots()
                .FirstOrDefault(candidate => candidate.SnapshotId == _options.ActiveSnapshotId);
        }

        return _locator.ResolveLatest(_options.SnapshotRootPath);
    }

    private async Task<IndexLoadResult<TData>> LoadAndValidateCandidateAsync(
        SnapshotCandidate candidate,
        CancellationToken cancellationToken)
    {
        var validation = await _validator.ValidateAsync(candidate.DirectoryPath, cancellationToken);
        if (!validation.IsValid)
        {
            return new IndexLoadResult<TData>
            {
                Succeeded = false,
                Errors = validation.Errors
            };
        }

        var result = await _loader.LoadAsync(candidate.DirectoryPath, cancellationToken);
        if (result.Succeeded && result.Snapshot is null)
        {
            return new IndexLoadResult<TData>
            {
                Succeeded = false,
                Errors = ["Index loader returned success without a snapshot."]
            };
        }

        return result;
    }

    private void Activate(IndexSnapshot<TData> snapshot)
    {
        _store.Swap(snapshot);
        _lastRefreshAtUtc = DateTimeOffset.UtcNow;
        _lastError = null;
        _logger.LogInformation(
            "Index {IndexId} activated snapshot {SnapshotId}.", IndexId, snapshot.SnapshotId);
    }

    private void HandleStartupFailure(string message)
    {
        _lastError = message;
        if (_options.StartupFailFast)
        {
            throw new InvalidOperationException(message);
        }

        _logger.LogWarning("Index {IndexId} initialization failed: {Message}", IndexId, message);
    }

    private SnapshotSwitchResult FailedSwitch(string? previousSnapshotId, string message)
    {
        _logger.LogWarning("Index {IndexId} snapshot switch failed: {Message}", IndexId, message);
        return new SnapshotSwitchResult
        {
            Succeeded = false,
            PreviousSnapshotId = previousSnapshotId,
            ActiveSnapshotId = previousSnapshotId,
            ErrorMessage = message
        };
    }
}
