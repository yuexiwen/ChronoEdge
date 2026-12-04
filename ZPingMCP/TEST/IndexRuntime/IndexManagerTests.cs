using Microsoft.Extensions.Logging.Abstractions;
using ZPingMCP.Server.IndexRuntime;
using ZPingMCP.Server.IndexRuntime.Abstractions;
using ZPingMCP.Server.IndexRuntime.Models;

namespace ZPingMCP.Tests.IndexRuntime;

public class IndexManagerTests
{
    [Theory]
    [InlineData("Latest", null, "second")]
    [InlineData("ActiveId", "first", "first")]
    public async Task InitializeAsync_LoadsTypedData_UsingConfiguredSelection(
        string loadMode, string? activeSnapshotId, string expectedSnapshotId)
    {
        var source = new DocumentSource("documents");
        var manager = CreateManager(source, "documents", loadMode, activeSnapshotId);
        using var cancellation = new CancellationTokenSource();

        await manager.InitializeAsync(cancellation.Token);

        var snapshot = manager.GetRequiredActiveSnapshot();
        var path = Path.Combine("documents", expectedSnapshotId);
        Assert.Equal(expectedSnapshotId, snapshot.SnapshotId);
        Assert.Equal($"documents/{expectedSnapshotId}", snapshot.Data.Title);
        Assert.Equal(new[] { $"validate:{path}", $"load:{path}" }, source.Events);
        Assert.Equal(cancellation.Token, source.ValidationToken);
        Assert.Equal(cancellation.Token, source.LoadToken);
        Assert.True(manager.GetStatus().IsInitialized);
        Assert.Equal(expectedSnapshotId, manager.GetStatus().ActiveSnapshotId);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task InitializeAsync_RespectsFailFast_WhenNoSnapshotIsAvailable(bool failFast)
    {
        var source = new DocumentSource();
        var manager = CreateManager(source, "empty", failFast: failFast);

        if (failFast)
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => manager.InitializeAsync());
        }
        else
        {
            await manager.InitializeAsync();
        }

        Assert.False(manager.GetStatus().IsInitialized);
        Assert.NotNull(manager.GetStatus().LastError);
        Assert.Empty(source.Events);
        Assert.Throws<InvalidOperationException>(() => manager.GetRequiredActiveSnapshot());
    }

    [Fact]
    public async Task TrySwitchAsync_ValidatesBeforeLoading_AndPublishesOnlySuccessfulSnapshots()
    {
        var source = new DocumentSource("documents");
        var manager = CreateManager(source, "documents", "ActiveId", "first");
        await manager.InitializeAsync();
        var original = manager.GetRequiredActiveSnapshot();
        var nextPath = Path.Combine("documents", "second");
        source.InvalidPaths.Add(nextPath);
        source.Events.Clear();

        var failed = await manager.TrySwitchAsync("second");

        Assert.False(failed.Succeeded);
        Assert.Equal("first", failed.PreviousSnapshotId);
        Assert.Equal("first", failed.ActiveSnapshotId);
        Assert.Same(original, manager.GetRequiredActiveSnapshot());
        Assert.Equal(new[] { $"validate:{nextPath}" }, source.Events);
        Assert.NotNull(manager.GetStatus().LastError);

        source.InvalidPaths.Clear();
        var succeeded = await manager.TrySwitchAsync("second");

        Assert.True(succeeded.Succeeded);
        Assert.Equal("first", succeeded.PreviousSnapshotId);
        Assert.Equal("second", succeeded.ActiveSnapshotId);
        Assert.Equal("documents/second", manager.GetRequiredActiveSnapshot().Data.Title);
        Assert.Null(manager.GetStatus().LastError);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TrySwitchAsync_KeepsActiveSnapshot_WhenLoadingFailsOrReturnsNoSnapshot(bool reportsSuccess)
    {
        var source = new DocumentSource("documents");
        var manager = CreateManager(source, "documents", "ActiveId", "first");
        await manager.InitializeAsync();
        var original = manager.GetRequiredActiveSnapshot();
        var refreshedAt = manager.GetStatus().LastRefreshAtUtc;
        source.Results[Path.Combine("documents", "second")] = new IndexLoadResult<DocumentData>
        {
            Succeeded = reportsSuccess,
            Snapshot = null,
            Errors = reportsSuccess ? [] : ["Unable to load documents."]
        };

        var result = await manager.TrySwitchAsync("second");

        Assert.False(result.Succeeded);
        Assert.Same(original, manager.GetRequiredActiveSnapshot());
        Assert.Equal(refreshedAt, manager.GetStatus().LastRefreshAtUtc);
        Assert.NotNull(manager.GetStatus().LastError);
    }

    [Fact]
    public async Task TrySwitchAsync_DoesNotLoad_WhenRequestedSnapshotDoesNotExist()
    {
        var source = new DocumentSource("documents");
        var manager = CreateManager(source, "documents");
        await manager.InitializeAsync();
        var original = manager.GetRequiredActiveSnapshot();
        source.Events.Clear();

        var result = await manager.TrySwitchAsync("missing");

        Assert.False(result.Succeeded);
        Assert.Same(original, manager.GetRequiredActiveSnapshot());
        Assert.Empty(source.Events);
    }

    [Fact]
    public async Task Managers_KeepSameTypeInstancesIsolated_WhenOneInstanceSwitchesSnapshots()
    {
        var source = new DocumentSource("left", "right");
        var left = CreateManager(source, "left", "ActiveId", "first");
        var right = CreateManager(source, "right", "ActiveId", "first");
        await left.InitializeAsync();
        await right.InitializeAsync();
        var rightSnapshot = right.GetRequiredActiveSnapshot();

        var result = await left.TrySwitchAsync("second");

        Assert.True(result.Succeeded);
        Assert.Equal("left/second", left.GetRequiredActiveSnapshot().Data.Title);
        Assert.Same(rightSnapshot, right.GetRequiredActiveSnapshot());
        Assert.Equal("right/first", right.GetRequiredActiveSnapshot().Data.Title);
        Assert.Equal("left", left.GetStatus().IndexId);
        Assert.Equal("right", right.GetStatus().IndexId);
        Assert.Equal("first", right.GetStatus().ActiveSnapshotId);
    }

    private static IndexManager<DocumentData> CreateManager(
        DocumentSource source,
        string indexId,
        string loadMode = "Latest",
        string? activeSnapshotId = null,
        bool failFast = true)
    {
        return new IndexManager<DocumentData>(
            source,
            source,
            source,
            new InMemoryActiveIndexStore<DocumentData>(),
            new IndexOptions
            {
                IndexId = indexId,
                IndexType = "documents",
                SnapshotRootPath = indexId,
                LoadMode = loadMode,
                ActiveSnapshotId = activeSnapshotId,
                StartupFailFast = failFast
            },
            NullLogger<IndexManager<DocumentData>>.Instance);
    }

    private sealed record DocumentData(string Title);

    private sealed class DocumentSource : ISnapshotLocator, ISnapshotValidator, IIndexLoader<DocumentData>
    {
        private readonly Dictionary<string, IReadOnlyList<SnapshotCandidate>> _candidates = new(StringComparer.Ordinal);

        public DocumentSource(params string[] roots)
        {
            foreach (var root in roots)
            {
                var candidates = new List<SnapshotCandidate>();
                foreach (var id in new[] { "first", "second" })
                {
                    var path = Path.Combine(root, id);
                    candidates.Add(new SnapshotCandidate { SnapshotId = id, DirectoryPath = path });
                    Results[path] = new IndexLoadResult<DocumentData>
                    {
                        Succeeded = true,
                        Snapshot = new IndexSnapshot<DocumentData>
                        {
                            SnapshotId = id,
                            SnapshotDirectoryPath = path,
                            Data = new DocumentData($"{root}/{id}")
                        },
                        Errors = []
                    };
                }

                _candidates[root] = candidates;
            }
        }

        public Dictionary<string, IndexLoadResult<DocumentData>> Results { get; } = new(StringComparer.Ordinal);

        public HashSet<string> InvalidPaths { get; } = new(StringComparer.Ordinal);

        public List<string> Events { get; } = [];

        public CancellationToken ValidationToken { get; private set; }

        public CancellationToken LoadToken { get; private set; }

        public IReadOnlyList<SnapshotCandidate> ListCandidates(string snapshotRootPath) =>
            _candidates.GetValueOrDefault(snapshotRootPath) ?? [];

        public SnapshotCandidate? ResolveLatest(string snapshotRootPath) =>
            ListCandidates(snapshotRootPath).LastOrDefault();

        public Task<SnapshotValidationResult> ValidateAsync(string path, CancellationToken cancellationToken = default)
        {
            ValidationToken = cancellationToken;
            Events.Add($"validate:{path}");
            return Task.FromResult(new SnapshotValidationResult
            {
                Errors = InvalidPaths.Contains(path) ? ["Invalid document snapshot."] : []
            });
        }

        public Task<IndexLoadResult<DocumentData>> LoadAsync(string path, CancellationToken cancellationToken = default)
        {
            LoadToken = cancellationToken;
            Events.Add($"load:{path}");
            return Task.FromResult(Results[path]);
        }
    }
}
