using Microsoft.Extensions.Logging.Abstractions;
using ZPingMCP.Server.Modules.Knowledge.Loading;

namespace ZPingMCP.Tests.Modules.Knowledge;

[Collection(McpTestCollection.Name)]
public class KnowledgeSnapshotLoaderTests
{
    [Fact]
    public async Task LoadAsync_ReturnsLoadedSnapshot_WhenSnapshotIsValid()
    {
        var snapshotPath = CreateValidSnapshotDirectory();
        var loader = new KnowledgeSnapshotLoader(NullLogger<KnowledgeSnapshotLoader>.Instance);

        var result = await loader.LoadAsync(snapshotPath);

        Assert.True(result.Succeeded);
        Assert.NotNull(result.Snapshot);
        Assert.Equal("2026-04-08T130320Z", result.Snapshot.SnapshotId);
        Assert.Single(result.Snapshot.Data.RepoCatalogById);
        Assert.Single(result.Snapshot.Data.SectionItemsByRepoSection);
        Assert.Single(result.Snapshot.Data.ItemIndexByRepoSectionItem);
        Assert.Single(result.Snapshot.Data.DocForwardByDocKey);
        Assert.Single(result.Snapshot.Data.EmbeddingByDocKeyChunkView);
        Assert.NotNull(result.Snapshot.Data.VectorMetadata);
    }

    [Fact]
    public async Task LoadAsync_ReturnsFailed_WhenItemIndexHasDuplicateKeys()
    {
        var snapshotPath = CreateValidSnapshotDirectory();

        File.WriteAllText(
            Path.Combine(snapshotPath, "item-index.json"),
            """
            [
              {
                "itemKey": "RepoA::modules::M1",
                "repoId": "RepoA",
                "section": "modules",
                "itemId": "M1",
                "summary": "s1",
                "docId": "doc-1",
                "docPath": "docs/doc-1.md",
                "docKey": "RepoA::doc-1"
              },
              {
                "itemKey": "RepoA::modules::M1-duplicate",
                "repoId": "RepoA",
                "section": "modules",
                "itemId": "M1",
                "summary": "s2",
                "docId": "doc-1",
                "docPath": "docs/doc-1.md",
                "docKey": "RepoA::doc-1"
              }
            ]
            """);

        var loader = new KnowledgeSnapshotLoader(NullLogger<KnowledgeSnapshotLoader>.Instance);
        var result = await loader.LoadAsync(snapshotPath);

        Assert.False(result.Succeeded);
        Assert.Null(result.Snapshot);
        Assert.Contains(result.Errors, e => e.Contains("item-index contains duplicate key", StringComparison.Ordinal));
    }

    private static string CreateValidSnapshotDirectory()
    {
        var snapshotPath = Path.Combine(TestDirectory.RootPath, $"SnapshotLoader-{Guid.NewGuid():N}");
        Directory.CreateDirectory(snapshotPath);

        File.WriteAllText(
            Path.Combine(snapshotPath, "metadata.json"),
            """
            {
              "snapshotId": "2026-04-08T130320Z",
              "buildTime": "2026-04-08T13:03:20.7522029Z",
              "repoCount": 1,
              "docCount": 1,
              "status": "completed"
            }
            """);

        File.WriteAllText(
            Path.Combine(snapshotPath, "repo-catalog.json"),
            """
            [
              {
                "repoId": "RepoA",
                "name": "RepoA",
                "team": "TeamA",
                "summary": "summary",
                "sections": ["modules"]
              }
            ]
            """);

        File.WriteAllText(
            Path.Combine(snapshotPath, "section-items.json"),
            """
            [
              {
                "repoId": "RepoA",
                "section": "modules",
                "items": [
                  {
                    "id": "M1",
                    "summary": "s",
                    "docId": "doc-1",
                    "docPath": "docs/doc-1.md"
                  }
                ]
              }
            ]
            """);

        File.WriteAllText(
            Path.Combine(snapshotPath, "item-index.json"),
            """
            [
              {
                "itemKey": "RepoA::modules::M1",
                "repoId": "RepoA",
                "section": "modules",
                "itemId": "M1",
                "summary": "s",
                "docId": "doc-1",
                "docPath": "docs/doc-1.md",
                "docKey": "RepoA::doc-1"
              }
            ]
            """);

        File.WriteAllText(
            Path.Combine(snapshotPath, "doc-forward.json"),
            """
            [
              {
                "docKey": "RepoA::doc-1",
                "repoId": "RepoA",
                "docId": "doc-1",
                "section": "modules",
                "itemId": "M1",
                "docPath": "docs/doc-1.md",
                "title": "Doc1",
                "content": "Hello",
                "contentHash": "sha256:abc",
                "lastUpdated": "2026-04-08T13:03:02.6002761Z"
              }
            ]
            """);

        File.WriteAllText(
            Path.Combine(snapshotPath, "scenario-embeddings.jsonl"),
            """
            {"repoId":"RepoA","section":"modules","itemId":"M1","docKey":"RepoA::doc-1","docId":"doc-1","docPath":"docs/doc-1.md","viewType":"summary","chunkId":"summary","chunkOrder":0,"heading":"summary","isLeadingSection":false,"suggestedWeight":0.45,"title":"Doc1","summary":"s","text":"Hello","embedding":[0.1,0.2,0.3],"contentHash":"sha256:emb"}
            """);

        File.WriteAllText(
            Path.Combine(snapshotPath, "scenario-vector-metadata.json"),
            """
            {
              "snapshotId": "2026-04-08T130320Z",
              "generatedAtUtc": "2026-04-08T13:03:20.7522029Z",
              "embeddingModel": "hash-token-v1",
              "embeddingDimensions": 64,
              "distanceMetric": "cosine",
              "normalized": true,
              "scenarioCount": 1,
              "nameViewCount": 0,
              "summaryViewCount": 1,
              "contentViewCount": 0,
              "contentLeadingSectionCount": 0
            }
            """);

        File.WriteAllText(
            Path.Combine(snapshotPath, "scenario-inverted-index.json"),
            """
            {
              "snapshotId": "2026-04-08T130320Z",
              "generatedAtUtc": "2026-04-08T13:03:20.7522029Z",
              "tokenCount": 1,
              "entries": [
                {
                  "token": "hello",
                  "postings": [
                    {
                      "repoId": "RepoA",
                      "section": "modules",
                      "itemId": "M1",
                      "docKey": "RepoA::doc-1",
                      "viewType": "summary",
                      "chunkId": "summary",
                      "termFrequency": 1
                    }
                  ]
                }
              ]
            }
            """);

        return snapshotPath;
    }
}
