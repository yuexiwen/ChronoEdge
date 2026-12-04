namespace ZPingMCP.Server.Protocol.Models;

/// <summary>Describes a tool as exposed through MCP discovery.</summary>
public sealed class McpToolDefinition
{
    /// <summary>Gets or sets the unique, case-sensitive tool name used for invocation.</summary>
    public required string Name { get; set; }

    /// <summary>Gets or sets client- and model-visible usage guidance.</summary>
    public required string Description { get; set; }

    /// <summary>Gets or sets parameter definitions used to construct the input JSON Schema.</summary>
    public required IReadOnlyList<McpToolParameterDefinition> Parameters { get; set; }
}

/// <summary>Describes one tool argument in the discovery schema.</summary>
public sealed class McpToolParameterDefinition
{
    /// <summary>Gets or sets the exact JSON property name.</summary>
    public required string Name { get; set; }

    /// <summary>Gets or sets the JSON Schema type, such as <c>string</c> or <c>array</c>.</summary>
    public required string Type { get; set; }

    /// <summary>Gets or sets whether the property is included in the schema's required list.</summary>
    public required bool Required { get; set; }

    /// <summary>Gets or sets client-visible semantics, including actual defaults and constraints.</summary>
    public required string Description { get; set; }

    /// <summary>
    /// For array-typed parameters, the JSON Schema type of each element (e.g. "string").
    /// </summary>
    public string? ItemType { get; set; }
}

/// <summary>Represents a tool-level result independently of JSON-RPC errors and lookup outcomes.</summary>
public sealed class McpToolResult
{
    /// <summary>Gets or sets whether invocation succeeded; a payload may still indicate a missing item.</summary>
    public required bool Succeeded { get; set; }

    /// <summary>Gets the MCP <c>isError</c> flag derived from invocation success.</summary>
    public bool IsError => !Succeeded;

    /// <summary>Gets or sets the object serialized into structured content and successful text content.</summary>
    public object? Payload { get; set; }

    /// <summary>Gets or sets failure text emitted when invocation is unsuccessful.</summary>
    public string? ErrorMessage { get; set; }
}
