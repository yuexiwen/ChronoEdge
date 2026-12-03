namespace ZhangpingMCP.Tests;

public sealed class TestDirectory : IDisposable
{
    internal static string RootPath { get; } = Path.Combine(
        Path.GetTempPath(), $"ZhangpingMCP.Tests-{Guid.NewGuid():N}");

    public void Dispose()
    {
        if (Directory.Exists(RootPath))
        {
            Directory.Delete(RootPath, recursive: true);
        }
    }
}

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class McpTestCollection : ICollectionFixture<TestDirectory>
{
    public const string Name = "ZhangpingMCP";
}
