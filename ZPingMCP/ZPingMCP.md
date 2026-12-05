# ZPingMCP

ZPingMCP is a stdio MCP server that exposes knowledge queries over an active,
file-backed index snapshot.

## Code and API documentation

Follow the shared [documentation guide](../.docs/Documentation.md).

- [Protocol abstractions](SRC/Protocol/Abstractions) define request processing,
  tool discovery, and invocation.
- [Index runtime abstractions](SRC/IndexRuntime/Abstractions) define snapshot
  discovery, validation, loading, activation, and status reporting.
- [Knowledge repository](SRC/Modules/Knowledge/Repository/Abstractions/IKnowledgeIndexRepository.cs)
  defines read operations over the active knowledge snapshot.
- [Tool handlers](SRC/Modules/Knowledge/Tools/Handlers) expose runtime descriptions
  and parameters through `tools/list`. XML comments are developer documentation,
  not a replacement for that metadata.

## Tool workflow

1. Use `list_repositories` to discover repository identifiers.
2. Use `list_repo_sections` and `list_section_items` to browse the index.
3. Use `get_item_detail` to retrieve a selected item's backing document.
4. Use `search_embedding` for ranked chunk candidates, optionally filtered by
   repository, section, and view type.

Lookups can succeed at the tool level while returning an empty list or a payload
with `Found = false`. Invalid required arguments produce tool failures; repository
argument errors can become JSON-RPC errors at the request-processing boundary.
The current search implementation uses a local deterministic pseudo-embedding and
lexical overlap, not an external query embedding model. Search scores are weighted
ranking values, not probabilities.

## Snapshot lifecycle

### Try the documentation fixture

Store local snapshots under `.data/<index-module>/<snapshot-id>/`
at the repository root. `.data` is ignored by Git; a fresh clone must generate
or obtain a snapshot before running this example. Set `SnapshotRootPath` to the
module directory, not to `.data` or the snapshot itself.

The local Knowledge test snapshot `2026-12-05T025439Z` contains three
heading-level excerpts from `.docs`, not complete source documents. `docPath`
is relative to the repository root; `contentHash` is SHA-256 of the stored
UTF-8 excerpt with LF line endings. Timestamps identify the fixture capture,
not the original publication dates. The roadmap excerpt describes planned work.
No embeddings are included: this fixture tests browsing and citations, not search quality.

From the repository root, point a stdio MCP client at the following server command
(or run it directly to accept JSON-RPC messages on stdin):

```powershell
$root = (Resolve-Path '.\.data\Knowledge').Path
dotnet run --no-launch-profile --project .\ZPingMCP\ZPingMCP.Server.csproj -- "--Server:SnapshotRootPath=$root" --Server:LoadMode=ActiveId --Server:ActiveSnapshotId=2026-12-05T025439Z
```

For example, ask which module manages task lifecycles. Browse `ChronoEdge` →
`architecture` → `module-boundaries` and call `get_item_detail`. The excerpt
identifies `Runtime/Management` and cites `.docs/disign/HYingAgent 模块职责与运行流程.md`.
An unknown item in that section should instead return `Found = false`.

### Activation

The index manager validates and loads a candidate before publishing its snapshot.
A rejected switch leaves the existing snapshot active. Exceptions from dependencies
are not universally converted into switch-result errors. The in-memory active store
atomically replaces a reference; consumers must not mutate published snapshot data.
File-system discovery recognizes timestamp-shaped directory names and lists newest
names first; discovery alone does not validate snapshot contents.
