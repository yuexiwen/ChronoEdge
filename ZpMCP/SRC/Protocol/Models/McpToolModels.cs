namespace ZpMCP.Server.Protocol.Models;

public sealed class McpToolDefinition
{
    public required string Name { get; set; }

    public required string Description { get; set; }

    public required IReadOnlyList<McpToolParameterDefinition> Parameters { get; set; }
}

public sealed class McpToolParameterDefinition
{
    public required string Name { get; set; }

    public required string Type { get; set; }

    public required bool Required { get; set; }

    public required string Description { get; set; }

    /// <summary>
    /// For array-typed parameters, the JSON Schema type of each element (e.g. "string").
    /// </summary>
    public string? ItemType { get; set; }
}

public sealed class McpToolResult
{
    public required bool Succeeded { get; set; }

    public bool IsError => !Succeeded;

    public object? Payload { get; set; }

    public string? ErrorMessage { get; set; }
}
