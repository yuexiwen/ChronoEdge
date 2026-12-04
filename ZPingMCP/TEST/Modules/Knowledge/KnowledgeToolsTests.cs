using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using ZPingMCP.Server.Protocol;
using ZPingMCP.Server.Protocol.Abstractions;
using ZPingMCP.Server.Modules.Knowledge.Tools.Handlers;
using ZPingMCP.Server.Modules.Knowledge.Repository;
using ZPingMCP.Server.Modules.Knowledge.Repository.Abstractions;
using ZPingMCP.Server.IndexRuntime.Abstractions;
using ZPingMCP.Server.IndexRuntime.Models;
using ZPingMCP.Server.Modules.Knowledge.Models;
using ZPingMCP.Server.Modules.Knowledge.Tools;

namespace ZPingMCP.Tests.Modules.Knowledge;

[Collection(McpTestCollection.Name)]
public class KnowledgeToolsTests
{
    [Fact]
    public void ListTools_ReturnsRegisteredToolDefinitions()
    {
        var router = CreateRouter();

        var tools = router.ListTools();

        Assert.Equal(
            new[]
            {
                KnowledgeToolNames.ListRepositories,
                KnowledgeToolNames.ListRepoSections,
                KnowledgeToolNames.ListSectionItems,
                KnowledgeToolNames.GetItemDetail,
                KnowledgeToolNames.SearchEmbedding
            }.Order(StringComparer.Ordinal),
            tools.Select(tool => tool.Name).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task InvokeAsync_ReturnsRepositories_ForListRepositoriesTool()
    {
        var router = CreateRouter();

        using var json = JsonDocument.Parse("{}");
        var result = await router.InvokeAsync(KnowledgeToolNames.ListRepositories, json.RootElement);

        Assert.True(result.Succeeded);
        var payload = result.Payload as IReadOnlyList<global::ZPingMCP.Server.Modules.Knowledge.Repository.Models.RepositorySummary>;
        Assert.NotNull(payload);
        Assert.Single(payload);
        Assert.Equal("RepoA", payload[0].RepoId);
    }

    [Fact]
    public async Task InvokeAsync_ReturnsError_ForMissingRequiredArgument()
    {
        var router = CreateRouter();

        using var json = JsonDocument.Parse("{}");
        var result = await router.InvokeAsync(KnowledgeToolNames.ListRepoSections, json.RootElement);

        Assert.False(result.Succeeded);
        Assert.True(result.ErrorMessage?.Contains("repoId", StringComparison.Ordinal) == true);
    }

    [Fact]
    public async Task InvokeAsync_ReturnsError_ForUnknownTool()
    {
        var router = CreateRouter();

        using var json = JsonDocument.Parse("{}");
        var result = await router.InvokeAsync("unknown_tool", json.RootElement);

        Assert.False(result.Succeeded);
        Assert.Equal("Unknown tool: unknown_tool", result.ErrorMessage);
    }

    private static IMcpToolRouter CreateRouter()
    {
        IKnowledgeIndexRepository repository = new SnapshotBackedKnowledgeIndexRepository(
            new StubSnapshotManager(CreateSnapshot()),
            NullLogger<SnapshotBackedKnowledgeIndexRepository>.Instance);

        var handlers = new IMcpToolHandler[]
        {
            new ListRepositoriesToolHandler(repository),
            new ListRepoSectionsToolHandler(repository),
            new ListSectionItemsToolHandler(repository),
            new GetItemDetailToolHandler(repository),
            new SearchEmbeddingToolHandler(repository)
        };

        return new McpToolRouter(handlers, NullLogger<McpToolRouter>.Instance);
    }

    private static IndexSnapshot<KnowledgeIndexData> CreateSnapshot()
    {
        return new IndexSnapshot<KnowledgeIndexData>
        {
            SnapshotId = "2026-04-08T130320Z",
            SnapshotDirectoryPath = "dummy",
            Data = new KnowledgeIndexData
            {
                Metadata = new SnapshotMetadata
                {
                    SnapshotId = "2026-04-08T130320Z",
                    BuildTime = DateTime.UtcNow,
                    RepoCount = 1,
                    DocCount = 1,
                    Status = "completed"
                },
                RepoCatalogById = new Dictionary<string, RepoCatalogEntry>(StringComparer.Ordinal)
                {
                    ["RepoA"] = new RepoCatalogEntry
                    {
                        RepoId = "RepoA",
                        Name = "RepoA",
                        Team = "TeamA",
                        Summary = "summary",
                        Sections = new List<string> { "modules" }
                    }
                },
                SectionItemsByRepoSection = new Dictionary<string, SectionItemsEntry>(StringComparer.Ordinal)
                {
                    ["RepoA::modules"] = new SectionItemsEntry
                    {
                        RepoId = "RepoA",
                        Section = "modules",
                        Items = new List<SectionItemSummary>
                    {
                        new()
                        {
                            Id = "M1",
                            Summary = "s",
                            DocId = "doc-1",
                            DocPath = "docs/doc-1.md"
                        }
                    }
                    }
                },
                ItemIndexByRepoSectionItem = new Dictionary<string, ItemIndexEntry>(StringComparer.Ordinal)
                {
                    ["RepoA::modules::M1"] = new ItemIndexEntry
                    {
                        ItemKey = "RepoA::modules::M1",
                        RepoId = "RepoA",
                        Section = "modules",
                        ItemId = "M1",
                        Summary = "s",
                        DocId = "doc-1",
                        DocPath = "docs/doc-1.md",
                        DocKey = "RepoA::doc-1"
                    }
                },
                DocForwardByDocKey = new Dictionary<string, DocForwardEntry>(StringComparer.Ordinal)
                {
                    ["RepoA::doc-1"] = new DocForwardEntry
                    {
                        DocKey = "RepoA::doc-1",
                        RepoId = "RepoA",
                        DocId = "doc-1",
                        Section = "modules",
                        ItemId = "M1",
                        DocPath = "docs/doc-1.md",
                        Title = "Doc1",
                        Content = "hello",
                        ContentHash = "sha256:abc",
                        LastUpdated = DateTime.UtcNow
                    }
                },
                EmbeddingByDocKeyChunkView = new Dictionary<string, EmbeddingEntry>(StringComparer.Ordinal)
                {
                    ["RepoA::doc-1::summary::summary"] = new EmbeddingEntry
                    {
                        RepoId = "RepoA",
                        Section = "modules",
                        ItemId = "M1",
                        DocKey = "RepoA::doc-1",
                        DocId = "doc-1",
                        DocPath = "docs/doc-1.md",
                        ViewType = "summary",
                        ChunkId = "summary",
                        ChunkOrder = 0,
                        Heading = "summary",
                        IsLeadingSection = false,
                        SuggestedWeight = 0.45f,
                        Title = "Doc1",
                        Summary = "s",
                        Text = "hello",
                        Embedding = BuildEmbedding("hello"),
                        ContentHash = "sha256:def"
                    }
                },
                InvertedPostingsByToken = new Dictionary<string, IReadOnlyList<InvertedPosting>>(StringComparer.Ordinal),
                VectorMetadata = null
            }
        };
    }

    private static List<float> BuildEmbedding(string text)
    {
        var bytes = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(text));
        var vector = new List<float>(64);
        for (var i = 0; i < 64; i++)
        {
            vector.Add((bytes[i % bytes.Length] / 255.0f) - 0.5f);
        }

        var norm = MathF.Sqrt(vector.Sum(value => value * value));
        if (norm > 0)
        {
            for (var i = 0; i < vector.Count; i++)
            {
                vector[i] /= norm;
            }
        }

        return vector;
    }

    private sealed class StubSnapshotManager : IIndexManager<KnowledgeIndexData>
    {
        private readonly IndexSnapshot<KnowledgeIndexData> _snapshot;

        public StubSnapshotManager(IndexSnapshot<KnowledgeIndexData> snapshot)
        {
            _snapshot = snapshot;
        }

        public Task InitializeAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

        public string IndexId => "knowledge";

        public IndexSnapshot<KnowledgeIndexData> GetRequiredActiveSnapshot() => _snapshot;

        public IndexStatus GetStatus() => new()
        {
            IndexId = IndexId,
            IndexType = "knowledge",
            IsInitialized = true,
            ActiveSnapshotId = _snapshot.SnapshotId,
            LastRefreshAtUtc = DateTimeOffset.UtcNow,
            LastError = null
        };

        public IReadOnlyList<SnapshotCandidate> ListAvailableSnapshots() => [];

        public Task<SnapshotSwitchResult> TrySwitchAsync(string snapshotId, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new SnapshotSwitchResult
            {
                Succeeded = false,
                PreviousSnapshotId = _snapshot.SnapshotId,
                ActiveSnapshotId = _snapshot.SnapshotId,
                ErrorMessage = "Not supported in test stub"
            });
        }
    }
}
