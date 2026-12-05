# ChronoEdge

| Application | Purpose | Required to run the application |
| --- | --- | --- |
| [HYingAgent](HYingAgent/HYingAgent.md) | Interactive console agent for local, text-based conversations and background tasks. | A running Ollama service and the model configured in [appsettings.json](HYingAgent/appsettings.json). |
| [ZPingMCP](ZPingMCP/ZPingMCP.md) | Stdio MCP server for browsing a knowledge index snapshot. | A snapshot root containing at least one compatible timestamp-named snapshot directory. |

## SDK

Run the PowerShell commands below from the repository root. Install the stable
.NET SDK **10.0.404** or a later patch in the **10.0.4xx** feature band.
`dotnet --version` shows the version selected by [global.json](global.json).
Installing .NET 11 alone does not satisfy this policy.

## Run the applications

For HYingAgent, start Ollama first. With the default configuration:

```powershell
ollama pull qwen2.5:1.5b
dotnet run --project .\HYingAgent\HYingAgent.csproj
```

To enable one authorized local tool per task, restart the same console with:

```powershell
dotnet run --project .\HYingAgent\HYingAgent.csproj -- --Agent:Execution:Mode=ReAct --Agent:Execution:AllowedTools:0=get_current_time
```

Ask it to use the tool to report the current UTC time. Without this configuration,
tasks use Direct (one model request, no tools). See the [execution guide](HYingAgent/SRC/Runtime/Agent/Execution/Execution.md).

For ZPingMCP, generate or obtain a Knowledge snapshot first. If you keep
snapshots in the local layout described in the [server guide](ZPingMCP/ZPingMCP.md):

```powershell
$root = (Resolve-Path '.\.data\Knowledge').Path
dotnet run --project .\ZPingMCP\ZPingMCP.Server.csproj -- "--Server:SnapshotRootPath=$root"
```

The server expects MCP messages on stdin, not interactive questions.
Local snapshot data is not included in a fresh clone.

## Run the same checks as CI

No Ollama service, downloaded model, external MCP server, or private snapshot
is needed for the regression suites. Restore may require network access to
download packages. Tests use local fixtures and child processes after restore.

```powershell
foreach ($solution in '.\HYingAgent\HYingAgent.slnx', '.\ZPingMCP\ZPingMCP.slnx') {
    dotnet restore $solution
    if ($LASTEXITCODE) { throw "Restore failed: $solution" }
    dotnet test $solution -c Release --no-restore -warnaserror
    if ($LASTEXITCODE) { throw "Release tests failed: $solution" }
    dotnet format whitespace $solution --no-restore --verify-no-changes
    if ($LASTEXITCODE) { throw "Formatting check failed: $solution" }
}
```

[GitHub Actions](.github/workflows/solutions.yml) runs these checks independently
for each solution on Windows for pushes to `develop` and PRs targeting `develop`
or `main`.
