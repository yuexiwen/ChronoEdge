# Code and API Documentation

This guide applies to HYingAgent and ZPingMCP. Write new code documentation in English.
Document observable behavior, not intended future features. Keep comments aligned
with the implementation when behavior changes.

## What to document

- Document public contracts first: interfaces, requests, responses, models, and enums.
- Use XML documentation for developer-facing APIs and IntelliSense.
- Give implementation classes a short responsibility summary. Use `<inheritdoc />`
  on interface implementations instead of duplicating the contract.
- Document private code only when its intent or constraints are not evident.
- Use `//` comments to explain design decisions, invariants, or trade-offs, not
  to narrate individual statements.
- Do not add boilerplate to every constructor, accessor, or test.

## XML documentation

Use concise present-tense sentences such as "Lists...", "Returns...", and
"Represents...". Avoid phrases such as "This method is used to...".

| Tag | Content |
| --- | --- |
| `<summary>` | The responsibility or observable operation. |
| `<param>` | Meaning, constraints, units, defaults, and null/empty semantics. |
| `<typeparam>` | The responsibility of a generic type parameter. |
| `<returns>` | Result meaning, ordering, empty results, and failure representation. |
| `<exception>` | Actionable exception conditions verified against the implementation. |
| `<remarks>` | Side effects, ownership, consistency, retry, concurrency, and cancellation details. |
| `<inheritdoc />` | Documentation inherited from an implemented contract. |

Use `<param>` on positional records to describe their generated properties.
For ordinary properties, use `<summary>` where the semantics matter.
Use `<see cref="..."/>`, `<paramref name="..."/>`, and `<c>...</c>` for references
and literals. Escape XML special characters.

```csharp
/// <summary>
/// Loads the instructions for a named skill without executing them.
/// </summary>
/// <param name="skillName">The exact, case-sensitive catalog name.</param>
/// <param name="cancellationToken">A token used to cancel this operation.</param>
/// <returns>The skill definition and its instruction body.</returns>
/// <exception cref="KeyNotFoundException">The skill is not available.</exception>
Task<SkillDocument> LoadAsync(string skillName, CancellationToken cancellationToken);
```

### Contract details that matter

- Distinguish an operation being accepted from its execution being completed.
- Distinguish a missing object, an empty collection, and an operation failure.
- Explain whether a null update clears a field or leaves it unchanged.
- State pagination direction and whether continuation tokens must be reused unchanged.
- Describe time units and offsets; do not assume every timestamp in an imported
  snapshot has UTC semantics merely because the application uses UTC internally.
- Distinguish a known failure from an unknown outcome. Cancellation or an exception
  does not prove that a side effect did not happen.
- Do not promise that accepting a cancellation token makes an operation cancellable,
  or that a `Try` method catches every exception.
- Do not describe ownership fields as authorization checks.

## Project boundaries

### HYingAgent

- [Contracts](../HYingAgent/SRC/Contracts/Contracts.md) define caller-facing behavior.
  Keep provider and storage implementation details out of those contracts.
- Runtime store interfaces describe internal persistence boundaries, not remote APIs.
- Explain provider-specific limitations on the implementation, such as text-only
  history, process-local storage, or unsupported continuation.
- Keep model finish reasons separate from execution conclusions and task states.

### ZPingMCP

- XML comments document .NET APIs for developers.
- Tool and parameter `Description` values are runtime metadata exposed through
  `tools/list`; clients and models use them to select and call tools.
- Tool descriptions should explain when to use a tool and what it returns.
  Parameter descriptions should include actual defaults, filters, and limits.
- Distinguish `McpToolResult.Succeeded` from a successful lookup whose payload has
  `Found = false`. JSON-RPC errors are a separate protocol-level failure.
- Document current search behavior honestly: the snapshot repository uses a
  deterministic pseudo-embedding plus lexical overlap, not a model-backed query
  embedding service.
- Atomic snapshot publication does not make the snapshot's mutable data objects
  immutable. Treat published data as read-only.

## Validation

Build both projects with XML documentation enabled to check XML syntax and
symbol/parameter references:

```powershell
dotnet build .\HYingAgent\HYingAgent.csproj -p:GenerateDocumentationFile=true -p:NoWarn=1591 -warnaserror
dotnet build .\ZPingMCP\ZPingMCP.Server.csproj -p:GenerateDocumentationFile=true -p:NoWarn=1591 -warnaserror
```

These commands suppress only missing-public-documentation warnings for the
remaining implementation surface. They do not enable XML output or change warning
policy permanently. They validate documentation syntax, not the truth of a comment;
verify behavioral claims against implementation and tests.

For comment-only changes, no new behavior tests are needed. When tool descriptions
change, run the existing knowledge-tool and protocol tests to check discovery and
schema compatibility. Do not change wire names, defaults, schemas, or execution
logic as part of a documentation-only change.
