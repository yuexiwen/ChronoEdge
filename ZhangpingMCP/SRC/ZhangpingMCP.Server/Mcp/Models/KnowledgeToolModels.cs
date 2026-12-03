namespace ZhangpingMCP.Server.Mcp.Models;

public sealed class KnowledgeToolDefinition
{
    public required string Name { get; set; }

    public required string Description { get; set; }

    public required IReadOnlyList<KnowledgeToolParameterDefinition> Parameters { get; set; }
}

public sealed class KnowledgeToolParameterDefinition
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

public sealed class KnowledgeToolResult
{
    public required bool Succeeded { get; set; }

    public bool IsError => !Succeeded;

    public object? Payload { get; set; }

    public string? ErrorMessage { get; set; }
}
