using System.Diagnostics;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace ZPingMCP.Tests.Service;

[Collection(McpTestCollection.Name)]
public sealed class McpServerProcessTests
{
    private static readonly JsonSerializerOptions RequestOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    [Theory]
    [InlineData("Latest")]
    [InlineData("ActiveId")]
    public async Task Server_ServesAllToolsFromExternalSnapshot_AndExitsOnClosedInput(string loadMode)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var token = timeout.Token;
        var workingDirectory = Path.Combine(TestDirectory.RootPath, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workingDirectory);
        var snapshotRoot = Path.Combine(workingDirectory, "snapshots");
        CreateSnapshot(snapshotRoot);
        var serverDirectory = Path.Combine(AppContext.BaseDirectory, "Server");
        var startInfo = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(false)
        };
        startInfo.ArgumentList.Add(Path.Combine(serverDirectory, "ZPingMCP.Server.dll"));
        startInfo.ArgumentList.Add(
            $"--Server:SnapshotRootPath={Path.GetRelativePath(serverDirectory, snapshotRoot)}");
        startInfo.ArgumentList.Add($"--Server:LoadMode={loadMode}");
        startInfo.ArgumentList.Add("--Server:ActiveSnapshotId=2026-04-08T130320Z");
        using var process = Process.Start(startInfo)!;
        var stderr = process.StandardError.ReadToEndAsync(token);
        try
        {
            var initialized = await SendAsync(process, 1, "initialize", new
            {
                protocolVersion = "2024-11-05",
                capabilities = new { },
                clientInfo = new { name = "ZPingMCP.Tests", version = "1.0.0" }
            }, token);
            Assert.Equal("ZPingMCP",
                initialized.GetProperty("serverInfo").GetProperty("name").GetString());
            await process.StandardInput.WriteLineAsync(
                "{\"jsonrpc\":\"2.0\",\"method\":\"notifications/initialized\"}".AsMemory(), token);

            var tools = await SendAsync(process, 2, "tools/list", new { }, token);
            Assert.Equal(5, tools.GetProperty("tools").GetArrayLength());

            var repositories = ReadPayload(await SendToolAsync(process, 3, "list_repositories", new { }, token));
            Assert.Equal("RepoA", repositories[0].GetProperty("RepoId").GetString());
            var sections = ReadPayload(await SendToolAsync(process, 4, "list_repo_sections",
                new { repoId = "RepoA" }, token));
            Assert.Equal("modules", sections[0].GetString());
            var items = ReadPayload(await SendToolAsync(process, 5, "list_section_items",
                new { repoId = "RepoA", section = "modules" }, token));
            Assert.Equal("M1", items.GetProperty("Items")[0].GetProperty("Id").GetString());
            var detail = ReadPayload(await SendToolAsync(process, 6, "get_item_detail",
                new { repoId = "RepoA", section = "modules", itemId = "M1" }, token));
            Assert.Equal("# \u67b6\u6784", detail.GetProperty("Content").GetString());
            const string query = "\u67b6\u6784\u6a21\u5757 \ud83d\ude80";
            var search = ReadPayload(await SendToolAsync(process, 7, "search_embedding",
                new { query, topK = 1 }, token));
            Assert.Equal(query, search.GetProperty("Query").GetString());

            process.StandardInput.Close();
            await process.WaitForExitAsync(token);
            Assert.True(process.ExitCode == 0, await stderr);
        }
        finally
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                await process.WaitForExitAsync(CancellationToken.None);
            }
        }
    }

    private static Task<JsonElement> SendToolAsync(
        Process process, int id, string name, object arguments, CancellationToken token) =>
        SendAsync(process, id, "tools/call", new { name, arguments }, token);

    private static async Task<JsonElement> SendAsync(
        Process process, int id, string method, object parameters, CancellationToken token)
    {
        var request = JsonSerializer.Serialize(
            new { jsonrpc = "2.0", id, method, @params = parameters }, RequestOptions);
        await process.StandardInput.WriteLineAsync(request.AsMemory(), token);
        var line = await process.StandardOutput.ReadLineAsync(token);
        Assert.NotNull(line);
        using var document = JsonDocument.Parse(line);
        var response = document.RootElement;
        Assert.Equal(id, response.GetProperty("id").GetInt32());
        Assert.False(response.TryGetProperty("error", out _), line);
        return response.GetProperty("result").Clone();
    }

    private static JsonElement ReadPayload(JsonElement result)
    {
        Assert.False(result.GetProperty("isError").GetBoolean(), result.ToString());
        using var document = JsonDocument.Parse(result.GetProperty("content")[0].GetProperty("text").GetString()!);
        return document.RootElement.Clone();
    }

    private static void CreateSnapshot(string root)
    {
        const string snapshotId = "2026-04-08T130320Z";
        var directory = Path.Combine(root, snapshotId);
        Directory.CreateDirectory(directory);
        Write("metadata.json", new
        {
            snapshotId,
            buildTime = DateTime.UtcNow,
            repoCount = 1,
            docCount = 1,
            status = "completed"
        });
        Write("repo-catalog.json", new[]
        {
            new { repoId = "RepoA", name = "Repo A", team = "Test", summary = "Fixture", sections = new[] { "modules" } }
        });
        Write("section-items.json", new[]
        {
            new { repoId = "RepoA", section = "modules", items = new[]
            {
                new { id = "M1", summary = "Fixture", docId = "module", docPath = "docs/module.md" }
            } }
        });
        Write("item-index.json", new[]
        {
            new
            {
                itemKey = "RepoA::modules::M1", repoId = "RepoA", section = "modules", itemId = "M1",
                summary = "Fixture", docId = "module", docPath = "docs/module.md", docKey = "RepoA::module"
            }
        });
        Write("doc-forward.json", new[]
        {
            new
            {
                docKey = "RepoA::module", repoId = "RepoA", docId = "module", section = "modules",
                itemId = "M1", docPath = "docs/module.md", title = "\u67b6\u6784", content = "# \u67b6\u6784",
                contentHash = "sha256:fixture", lastUpdated = DateTime.UtcNow
            }
        });
        void Write(string name, object value) =>
            File.WriteAllText(Path.Combine(directory, name), JsonSerializer.Serialize(value));
    }
}
