using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using ZPingMCP.Server.IndexRuntime.Sources.FileSystem.Pathing;
using ZPingMCP.Server.IndexRuntime.Abstractions;
using ZPingMCP.Server.IndexRuntime.Models;

namespace ZPingMCP.Server.IndexRuntime.Sources.FileSystem;

/// <summary>Discovers snapshot directories named with the <c>yyyy-MM-ddTHHmmssZ</c> pattern.</summary>
/// <remarks>Directory-name matching does not validate timestamps or snapshot contents.</remarks>
public sealed class FileSystemSnapshotLocator : ISnapshotLocator
{
    // This file-system strategy selects timestamp-named snapshot directories.
    private static readonly Regex SnapshotIdPattern =
        new(@"^\d{4}-\d{2}-\d{2}T\d{6}Z$", RegexOptions.Compiled);

    private readonly IWorkspacePathResolver _pathResolver;
    private readonly ILogger<FileSystemSnapshotLocator> _logger;

    public FileSystemSnapshotLocator(
        IWorkspacePathResolver pathResolver,
        ILogger<FileSystemSnapshotLocator> logger)
    {
        ArgumentNullException.ThrowIfNull(pathResolver);
        ArgumentNullException.ThrowIfNull(logger);

        _pathResolver = pathResolver;
        _logger = logger;
    }

    /// <inheritdoc />
    public IReadOnlyList<SnapshotCandidate> ListCandidates(string snapshotRootPath)
    {
        var resolvedRoot = _pathResolver.ResolvePath(snapshotRootPath);

        if (!Directory.Exists(resolvedRoot))
        {
            _logger.LogWarning("Snapshot root directory does not exist: {Path}", resolvedRoot);
            return [];
        }

        var candidates = Directory
            .GetDirectories(resolvedRoot)
            .Select(dir => new { Dir = dir, Name = Path.GetFileName(dir) })
            .Where(x => SnapshotIdPattern.IsMatch(x.Name))
            .OrderByDescending(x => x.Name) // lexicographic descending == newest first
            .Select(x => new SnapshotCandidate
            {
                SnapshotId = x.Name,
                DirectoryPath = x.Dir
            })
            .ToList();

        _logger.LogDebug("Found {Count} snapshot candidate(s) under {Root}", candidates.Count, resolvedRoot);

        return candidates;
    }

    /// <inheritdoc />
    public SnapshotCandidate? ResolveLatest(string snapshotRootPath)
    {
        var candidates = ListCandidates(snapshotRootPath);

        if (candidates.Count == 0)
        {
            _logger.LogWarning("No snapshot candidates found under '{Path}'.", snapshotRootPath);
            return null;
        }

        var latest = candidates[0];
        _logger.LogInformation("Resolved latest snapshot: {SnapshotId}", latest.SnapshotId);
        return latest;
    }
}
