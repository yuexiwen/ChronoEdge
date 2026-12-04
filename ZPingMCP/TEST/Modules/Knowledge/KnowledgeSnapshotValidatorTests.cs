using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using ZPingMCP.Server.Modules.Knowledge;
using ZPingMCP.Server.Modules.Knowledge.Loading;

namespace ZPingMCP.Tests.Modules.Knowledge;

[Collection(McpTestCollection.Name)]
public class KnowledgeSnapshotValidatorTests
{
    [Fact]
    public async Task ValidateAsync_ReturnsValid_WhenSnapshotIsConsistent()
    {
        var snapshotPath = CreateValidSnapshotDirectory(status: "completed");
        var validator = CreateValidator(requireCompletedStatus: true);

        var result = await validator.ValidateAsync(snapshotPath);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task ValidateAsync_ReturnsInvalid_WhenRequiredFileMissing()
    {
        var snapshotPath = CreateValidSnapshotDirectory(status: "completed");
        File.Delete(Path.Combine(snapshotPath, "item-index.json"));

        var validator = CreateValidator(requireCompletedStatus: true);
        var result = await validator.ValidateAsync(snapshotPath);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("Missing required snapshot file: item-index.json", StringComparison.Ordinal));
    }

    [Fact]
    public async Task ValidateAsync_ReturnsInvalid_WhenStatusIsNotCompleted_AndRequired()
    {
        var snapshotPath = CreateValidSnapshotDirectory(status: "building");
        var validator = CreateValidator(requireCompletedStatus: true);

        var result = await validator.ValidateAsync(snapshotPath);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("status' must be 'completed'", StringComparison.Ordinal));
    }

    [Fact]
    public async Task ValidateAsync_ReturnsInvalid_WhenItemReferencesMissingDocKey()
    {
        var snapshotPath = CreateValidSnapshotDirectory(status: "completed");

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
                "docKey": "RepoA::doc-missing"
              }
            ]
            """);

        var validator = CreateValidator(requireCompletedStatus: true);
        var result = await validator.ValidateAsync(snapshotPath);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("not found in doc-forward", StringComparison.Ordinal));
    }

    private static KnowledgeSnapshotValidator CreateValidator(bool requireCompletedStatus)
    {
        var options = Options.Create(new KnowledgeIndexOptions
        {
            SnapshotRootPath = "data/snapshots",
            RequireCompletedStatus = requireCompletedStatus
        });

        return new KnowledgeSnapshotValidator(options, NullLogger<KnowledgeSnapshotValidator>.Instance);
    }

    private static string CreateValidSnapshotDirectory(string status)
    {
        var snapshotPath = Path.Combine(TestDirectory.RootPath, $"SnapshotValidator-{Guid.NewGuid():N}");
        Directory.CreateDirectory(snapshotPath);

        File.WriteAllText(
            Path.Combine(snapshotPath, "metadata.json"),
            $$"""
            {
              "snapshotId": "2026-04-08T130320Z",
              "buildTime": "2026-04-08T13:03:20.7522029Z",
              "repoCount": 1,
              "docCount": 1,
              "status": "{{status}}"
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
            $$"""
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
            """
        );

        File.WriteAllText(
            Path.Combine(snapshotPath, "scenario-inverted-index.json"),
            """
            {
              "snapshotId": "2026-04-08T130320Z",
              "generatedAtUtc": "2026-04-08T13:03:20.7522029Z",
              "tokenCount": 1,
              "entries": []
            }
            """);

        return snapshotPath;
    }
}
