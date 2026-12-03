using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using ZhangpingMCP.Server.Configuration;
using ZhangpingMCP.Server.Mcp;
using ZhangpingMCP.Server.Mcp.Abstractions;
using ZhangpingMCP.Server.Mcp.Handlers;
using ZhangpingMCP.Server.Mcp.Protocol;
using ZhangpingMCP.Server.Repository;
using ZhangpingMCP.Server.Repository.Abstractions;
using ZhangpingMCP.Server.Snapshot.Abstractions;
using ZhangpingMCP.Server.Snapshot.Models;

namespace ZhangpingMCP.Tests.Mcp;

[Collection(McpTestCollection.Name)]
public class McpRequestProcessorTests
{
    [Fact]
    public async Task ProcessAsync_ReturnsInitializeResult()
    {
        var processor = CreateProcessor();
        var request = new JsonRpcRequest
        {
            Id = JsonDocument.Parse("1").RootElement,
            Method = "initialize",
            Params = JsonDocument.Parse("{}").RootElement
        };

        var response = await processor.ProcessAsync(request);

        Assert.NotNull(response);
        Assert.Null(response.Error);
        Assert.NotNull(response.Result);
    }

    [Fact]
    public async Task ProcessAsync_ReturnsToolsList()
    {
        var processor = CreateProcessor();
        var request = new JsonRpcRequest
        {
            Id = JsonDocument.Parse("1").RootElement,
            Method = "tools/list",
            Params = JsonDocument.Parse("{}").RootElement
        };

        var response = await processor.ProcessAsync(request);

        Assert.NotNull(response);
        var json = JsonSerializer.Serialize(response.Result);
        Assert.True(json.Contains("list_repositories", StringComparison.Ordinal));
        Assert.True(json.Contains("get_item_detail", StringComparison.Ordinal));
    }

    [Fact]
    public async Task ProcessAsync_ReturnsToolCallResult()
    {
        var processor = CreateProcessor();
        var request = new JsonRpcRequest
        {
            Id = JsonDocument.Parse("1").RootElement,
            Method = "tools/call",
            Params = JsonDocument.Parse("""
            {
              "name": "list_repositories",
              "arguments": {}
            }
            """).RootElement
        };

        var response = await processor.ProcessAsync(request);

        Assert.NotNull(response);
        Assert.Null(response.Error);
        var json = JsonSerializer.Serialize(response.Result);
        Assert.True(json.Contains("structuredContent", StringComparison.Ordinal));
        Assert.True(json.Contains("RepoA", StringComparison.Ordinal));
    }

    [Fact]
    public async Task ProcessAsync_ReturnsMethodNotFound_ForUnknownMethod()
    {
        var processor = CreateProcessor();
        var request = new JsonRpcRequest
        {
            Id = JsonDocument.Parse("1").RootElement,
            Method = "unknown/method",
            Params = JsonDocument.Parse("{}").RootElement
        };

        var response = await processor.ProcessAsync(request);

        Assert.NotNull(response);
        Assert.NotNull(response.Error);
        Assert.Equal(-32601, response.Error.Code);
    }

    private static IMcpRequestProcessor CreateProcessor()
    {
        IKnowledgeIndexRepository repository = new SnapshotBackedKnowledgeIndexRepository(
            new StubSnapshotManager(CreateSnapshot()),
            NullLogger<SnapshotBackedKnowledgeIndexRepository>.Instance);

        var handlers = new IKnowledgeToolHandler[]
        {
            new ListRepositoriesToolHandler(repository),
            new ListRepoSectionsToolHandler(repository),
            new ListSectionItemsToolHandler(repository),
            new GetItemDetailToolHandler(repository),
            new SearchEmbeddingToolHandler(repository)
        };

        var router = new KnowledgeToolRouter(handlers, NullLogger<KnowledgeToolRouter>.Instance);
        var options = Options.Create(new ServerOptions
        {
            McpServerName = "ZhangpingMCP",
            McpServerVersion = "1.0.0",
            SnapshotRootPath = "data/snapshots"
        });

        return new McpRequestProcessor(
            router,
            new StubSnapshotManager(CreateSnapshot()),
            options,
            NullLogger<McpRequestProcessor>.Instance);
    }

    private static LoadedSnapshot CreateSnapshot()
    {
        return new LoadedSnapshot
        {
            Metadata = new SnapshotMetadata
            {
                SnapshotId = "2026-04-08T130320Z",
                BuildTime = DateTime.UtcNow,
                RepoCount = 1,
                DocCount = 1,
                Status = "completed"
            },
            SnapshotDirectoryPath = "dummy",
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
            SectionItemsByRepoSection = new Dictionary<string, SectionItemsEntry>(StringComparer.Ordinal),
            ItemIndexByRepoSectionItem = new Dictionary<string, ItemIndexEntry>(StringComparer.Ordinal),
            DocForwardByDocKey = new Dictionary<string, DocForwardEntry>(StringComparer.Ordinal),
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
                    Summary = "summary",
                    Text = "repo module summary",
                    Embedding = BuildEmbedding("repo module summary"),
                    ContentHash = "sha256:emb"
                }
            },
            InvertedPostingsByToken = new Dictionary<string, IReadOnlyList<InvertedPosting>>(StringComparer.Ordinal),
            VectorMetadata = null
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

    private sealed class StubSnapshotManager : ISnapshotManager
    {
        private readonly LoadedSnapshot _snapshot;

        public StubSnapshotManager(LoadedSnapshot snapshot)
        {
            _snapshot = snapshot;
        }

        public Task InitializeAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public LoadedSnapshot GetRequiredActiveSnapshot() => _snapshot;
        public SnapshotManagerStatus GetStatus() => new() { IsInitialized = true, ActiveSnapshotId = _snapshot.Metadata.SnapshotId, LastRefreshAtUtc = DateTimeOffset.UtcNow, LastError = null };
        public IReadOnlyList<SnapshotCandidate> ListAvailableSnapshots() => [];
        public Task<SnapshotSwitchResult> TrySwitchAsync(string snapshotId, CancellationToken cancellationToken = default) => Task.FromResult(new SnapshotSwitchResult { Succeeded = false, PreviousSnapshotId = _snapshot.Metadata.SnapshotId, ActiveSnapshotId = _snapshot.Metadata.SnapshotId, ErrorMessage = "Not supported" });
    }
}
