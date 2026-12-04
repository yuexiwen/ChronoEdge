using Microsoft.Extensions.Logging.Abstractions;
using ZPingMCP.Server.Modules.Knowledge.Repository;
using ZPingMCP.Server.IndexRuntime.Abstractions;
using ZPingMCP.Server.IndexRuntime.Models;
using ZPingMCP.Server.Modules.Knowledge.Models;

namespace ZPingMCP.Tests.Modules.Knowledge;

[Collection(McpTestCollection.Name)]
public class SnapshotBackedKnowledgeIndexRepositoryTests
{
    [Fact]
    public void GetRepositories_ReturnsAllRepositories()
    {
        var snapshotManager = new StubSnapshotManager(CreateSnapshot());
        var repository = new SnapshotBackedKnowledgeIndexRepository(
            snapshotManager,
            NullLogger<SnapshotBackedKnowledgeIndexRepository>.Instance);

        var repos = repository.GetRepositories();

        Assert.Single(repos);
        Assert.Equal("RepoA", repos[0].RepoId);
    }

    [Fact]
    public void GetSections_ReturnsSections_WhenRepositoryExists()
    {
        var snapshotManager = new StubSnapshotManager(CreateSnapshot());
        var repository = new SnapshotBackedKnowledgeIndexRepository(
            snapshotManager,
            NullLogger<SnapshotBackedKnowledgeIndexRepository>.Instance);

        var sections = repository.GetSections("RepoA");

        Assert.Equal(new[] { "modules" }, sections.ToArray());
    }

    [Fact]
    public void GetSectionItems_ReturnsFoundFalse_WhenSectionMissing()
    {
        var snapshotManager = new StubSnapshotManager(CreateSnapshot());
        var repository = new SnapshotBackedKnowledgeIndexRepository(
            snapshotManager,
            NullLogger<SnapshotBackedKnowledgeIndexRepository>.Instance);

        var result = repository.GetSectionItems("RepoA", "architecture");

        Assert.False(result.Found);
        Assert.Empty(result.Items);
    }

    [Fact]
    public void GetItemDetail_ReturnsFoundTrue_WhenItemAndDocExist()
    {
        var snapshotManager = new StubSnapshotManager(CreateSnapshot());
        var repository = new SnapshotBackedKnowledgeIndexRepository(
            snapshotManager,
            NullLogger<SnapshotBackedKnowledgeIndexRepository>.Instance);

        var result = repository.GetItemDetail("RepoA", "modules", "M1");

        Assert.True(result.Found);
        Assert.Equal("RepoA", result.RepoId);
        Assert.Equal("M1", result.ItemId);
        Assert.Equal("Doc1", result.Title);
        Assert.Equal("hello", result.Content);
    }

    [Fact]
    public void GetItemDetail_ReturnsFoundFalse_WhenItemMissing()
    {
        var snapshotManager = new StubSnapshotManager(CreateSnapshot());
        var repository = new SnapshotBackedKnowledgeIndexRepository(
            snapshotManager,
            NullLogger<SnapshotBackedKnowledgeIndexRepository>.Instance);

        var result = repository.GetItemDetail("RepoA", "modules", "M2");

        Assert.False(result.Found);
        Assert.Null(result.Content);
    }

    [Fact]
    public void SearchByEmbedding_ReturnsRankedHits_WhenEmbeddingEntriesExist()
    {
        var snapshotManager = new StubSnapshotManager(CreateSnapshot());
        var repository = new SnapshotBackedKnowledgeIndexRepository(
            snapshotManager,
            NullLogger<SnapshotBackedKnowledgeIndexRepository>.Instance);

        var result = repository.SearchByEmbedding("rollback module", topK: 3, section: "modules");

        Assert.Equal("rollback module", result.Query);
        Assert.True(result.CandidateCount > 0);
        Assert.True(result.Items.Count > 0);
        Assert.Equal(1, result.Items[0].Rank);
        Assert.Equal("RepoA", result.Items[0].RepoId);
        Assert.Equal("modules", result.Items[0].Section);
    }

    private static IndexSnapshot<KnowledgeIndexData> CreateSnapshot()
    {
        var repoCatalogById = new Dictionary<string, RepoCatalogEntry>(StringComparer.Ordinal)
        {
            ["RepoA"] = new RepoCatalogEntry
            {
                RepoId = "RepoA",
                Name = "RepoA",
                Team = "TeamA",
                Summary = "summary",
                Sections = new List<string> { "modules" }
            }
        };

        var sectionItemsByRepoSection = new Dictionary<string, SectionItemsEntry>(StringComparer.Ordinal)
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
        };

        var itemIndexByRepoSectionItem = new Dictionary<string, ItemIndexEntry>(StringComparer.Ordinal)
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
        };

        var docForwardByDocKey = new Dictionary<string, DocForwardEntry>(StringComparer.Ordinal)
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
        };

        var embeddingByDocKeyChunkView = new Dictionary<string, EmbeddingEntry>(StringComparer.Ordinal)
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
                Summary = "rollback module",
                Text = "rollback module",
                Embedding = BuildEmbedding("rollback module"),
                ContentHash = "sha256:summary"
            },
            ["RepoA::doc-1::content-0::content"] = new EmbeddingEntry
            {
                RepoId = "RepoA",
                Section = "modules",
                ItemId = "M1",
                DocKey = "RepoA::doc-1",
                DocId = "doc-1",
                DocPath = "docs/doc-1.md",
                ViewType = "content",
                ChunkId = "content-0",
                ChunkOrder = 0,
                Heading = "Flow",
                IsLeadingSection = true,
                SuggestedWeight = 0.42f,
                Title = "Doc1",
                Summary = "rollback module",
                Text = "vm status control plane",
                Embedding = BuildEmbedding("vm status control plane"),
                ContentHash = "sha256:content"
            }
        };

        var invertedPostingsByToken = new Dictionary<string, IReadOnlyList<InvertedPosting>>(StringComparer.Ordinal)
        {
            ["rollback"] =
            [
                new InvertedPosting
                {
                    RepoId = "RepoA",
                    Section = "modules",
                    ItemId = "M1",
                    DocKey = "RepoA::doc-1",
                    ViewType = "summary",
                    ChunkId = "summary",
                    TermFrequency = 1
                }
            ]
        };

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
                RepoCatalogById = repoCatalogById,
                SectionItemsByRepoSection = sectionItemsByRepoSection,
                ItemIndexByRepoSectionItem = itemIndexByRepoSectionItem,
                DocForwardByDocKey = docForwardByDocKey,
                EmbeddingByDocKeyChunkView = embeddingByDocKeyChunkView,
                InvertedPostingsByToken = invertedPostingsByToken,
                VectorMetadata = new VectorMetadata
                {
                    SnapshotId = "2026-04-08T130320Z",
                    GeneratedAtUtc = DateTime.UtcNow,
                    EmbeddingModel = "hash-token-v1",
                    EmbeddingDimensions = 64,
                    DistanceMetric = "cosine",
                    Normalized = true,
                    ScenarioCount = 2,
                    NameViewCount = 0,
                    SummaryViewCount = 1,
                    ContentViewCount = 1,
                    ContentLeadingSectionCount = 1
                }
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

        public Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public string IndexId => "knowledge";

        public IndexSnapshot<KnowledgeIndexData> GetRequiredActiveSnapshot()
        {
            return _snapshot;
        }

        public IndexStatus GetStatus()
        {
            return new IndexStatus
            {
                IndexId = IndexId,
                IndexType = "knowledge",
                IsInitialized = true,
                ActiveSnapshotId = _snapshot.SnapshotId,
                LastRefreshAtUtc = DateTimeOffset.UtcNow,
                LastError = null
            };
        }

        public IReadOnlyList<SnapshotCandidate> ListAvailableSnapshots()
        {
            return [];
        }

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
