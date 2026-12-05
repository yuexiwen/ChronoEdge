namespace HYingAgent.Infrastructure.Mcp;

public sealed class McpSettings
{
    public const string SectionName = "Mcp";
    public List<McpServerOptions> Servers { get; set; } = [];
}

public sealed class McpServerOptions
{
    public string Name { get; set; } = "";
    public bool Enabled { get; set; } = true;
    public int ConnectionTimeoutSeconds { get; set; } = 30;
    public int RequestTimeoutSeconds { get; set; } = 60;
    public McpStdioOptions Stdio { get; set; } = new();
    /// <summary>Explicit agent-visible names and their remote tool names. Registration does not grant permission.</summary>
    public List<McpToolMapping> Tools { get; set; } = [];
}

public sealed class McpToolMapping
{
    public string Alias { get; set; } = "";
    public string RemoteName { get; set; } = "";
}

public sealed class McpStdioOptions
{
    public string Command { get; set; } = "";
    public List<string> Arguments { get; set; } = [];
    public string? WorkingDirectory { get; set; }
    public Dictionary<string, string> Environment { get; set; } = [];
}
