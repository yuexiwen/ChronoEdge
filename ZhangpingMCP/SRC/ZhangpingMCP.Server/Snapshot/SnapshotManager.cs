using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ZhangpingMCP.Server.Configuration;
using ZhangpingMCP.Server.Snapshot.Abstractions;
using ZhangpingMCP.Server.Snapshot.Models;

namespace ZhangpingMCP.Server.Snapshot;

public sealed class SnapshotManager : ISnapshotManager
{
    private readonly ISnapshotLocator _locator;
    private readonly ISnapshotValidator _validator;
    private readonly ISnapshotLoader _loader;
    private readonly IActiveSnapshotStore _store;
    private readonly ServerOptions _options;
    private readonly ILogger<SnapshotManager> _logger;

    private bool _initialized = false;
    private DateTimeOffset? _lastRefreshAtUtc;
    private string? _lastError;

    public SnapshotManager(
        ISnapshotLocator locator,
        ISnapshotValidator validator,
        ISnapshotLoader loader,
        IActiveSnapshotStore store,
        IOptions<ServerOptions> options,
        ILogger<SnapshotManager> logger)
    {
        ArgumentNullException.ThrowIfNull(locator);
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(loader);
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(options.Value, nameof(options));
        ArgumentNullException.ThrowIfNull(logger);

        _locator = locator;
        _validator = validator;
        _loader = loader;
        _store = store;
        _options = options.Value;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Initializing SnapshotManager. LoadMode={LoadMode}, SnapshotRootPath={RootPath}",
            _options.LoadMode, _options.SnapshotRootPath);

        var candidate = ResolveStartupCandidate();

        if (candidate is null)
        {
            var message = $"No valid snapshot candidate found under '{_options.SnapshotRootPath}' with LoadMode={_options.LoadMode}.";
            _lastError = message;

            if (_options.StartupFailFast)
            {
                throw new InvalidOperationException(message);
            }

            _logger.LogWarning("{Message}", message);
            return;
        }

        _logger.LogInformation("Loading snapshot {SnapshotId} from {Path}", candidate.SnapshotId, candidate.DirectoryPath);

        var loadResult = await LoadAndValidateCandidateAsync(candidate, cancellationToken);

        if (!loadResult.Succeeded)
        {
            var message = $"Failed to load snapshot '{candidate.SnapshotId}': {string.Join("; ", loadResult.Errors)}";
            _lastError = message;

            if (_options.StartupFailFast)
            {
                throw new InvalidOperationException(message);
            }

            _logger.LogWarning("{Message}", message);
            return;
        }

        _store.Swap(loadResult.Snapshot!);
        _initialized = true;
        _lastRefreshAtUtc = DateTimeOffset.UtcNow;
        _lastError = null;

        _logger.LogInformation(
            "Snapshot activated. SnapshotId={SnapshotId}, Repos={RepoCount}, Docs={DocCount}",
            loadResult.Snapshot!.Metadata.SnapshotId,
            loadResult.Snapshot.Metadata.RepoCount,
            loadResult.Snapshot.Metadata.DocCount);
    }

    public LoadedSnapshot GetRequiredActiveSnapshot()
    {
        var snapshot = _store.GetActive();

        if (snapshot is null)
        {
            throw new InvalidOperationException("No active snapshot is loaded. Call InitializeAsync first.");
        }

        return snapshot;
    }

    public SnapshotManagerStatus GetStatus()
    {
        return new SnapshotManagerStatus
        {
            IsInitialized = _initialized,
            ActiveSnapshotId = _store.GetActive()?.Metadata.SnapshotId,
            LastRefreshAtUtc = _lastRefreshAtUtc,
            LastError = _lastError
        };
    }

    public IReadOnlyList<SnapshotCandidate> ListAvailableSnapshots()
    {
        return _locator.ListCandidates(_options.SnapshotRootPath);
    }

    public async Task<SnapshotSwitchResult> TrySwitchAsync(string snapshotId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(snapshotId);

        var previousSnapshotId = _store.GetActive()?.Metadata.SnapshotId;

        _logger.LogInformation("Switching snapshot from {Previous} to {Next}", previousSnapshotId ?? "(none)", snapshotId);

        var candidates = _locator.ListCandidates(_options.SnapshotRootPath);
        var candidate = candidates.FirstOrDefault(c => c.SnapshotId == snapshotId);

        if (candidate is null)
        {
            var message = $"Snapshot '{snapshotId}' not found under '{_options.SnapshotRootPath}'.";
            _logger.LogWarning("{Message}", message);
            return new SnapshotSwitchResult
            {
                Succeeded = false,
                PreviousSnapshotId = previousSnapshotId,
                ActiveSnapshotId = previousSnapshotId,
                ErrorMessage = message
            };
        }

        var loadResult = await LoadAndValidateCandidateAsync(candidate, cancellationToken);

        if (!loadResult.Succeeded)
        {
            var message = $"Failed to load snapshot '{snapshotId}': {string.Join("; ", loadResult.Errors)}";
            _lastError = message;
            _logger.LogWarning("{Message}", message);
            return new SnapshotSwitchResult
            {
                Succeeded = false,
                PreviousSnapshotId = previousSnapshotId,
                ActiveSnapshotId = previousSnapshotId,
                ErrorMessage = message
            };
        }

        _store.Swap(loadResult.Snapshot!);
        _initialized = true;
        _lastRefreshAtUtc = DateTimeOffset.UtcNow;
        _lastError = null;

        _logger.LogInformation("Snapshot switch completed. ActiveSnapshotId={SnapshotId}", snapshotId);

        return new SnapshotSwitchResult
        {
            Succeeded = true,
            PreviousSnapshotId = previousSnapshotId,
            ActiveSnapshotId = snapshotId,
            ErrorMessage = null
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

            var candidates = _locator.ListCandidates(_options.SnapshotRootPath);
            var match = candidates.FirstOrDefault(c => c.SnapshotId == _options.ActiveSnapshotId);

            if (match is null)
            {
                _logger.LogWarning("Specified ActiveSnapshotId '{Id}' not found.", _options.ActiveSnapshotId);
            }

            return match;
        }

        return _locator.ResolveLatest(_options.SnapshotRootPath);
    }

    private async Task<SnapshotLoadResult> LoadAndValidateCandidateAsync(
        SnapshotCandidate candidate,
        CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(candidate.DirectoryPath, cancellationToken);

        if (!validationResult.IsValid)
        {
            _logger.LogWarning(
                "Snapshot {SnapshotId} failed validation: {Errors}",
                candidate.SnapshotId,
                string.Join("; ", validationResult.Errors));

            return new SnapshotLoadResult
            {
                Succeeded = false,
                Snapshot = null,
                Errors = validationResult.Errors
            };
        }

        return await _loader.LoadAsync(candidate.DirectoryPath, cancellationToken);
    }
}
