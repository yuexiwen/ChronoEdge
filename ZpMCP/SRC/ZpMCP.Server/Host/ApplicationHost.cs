using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ZpMCP.Common.Pathing;
using ZpMCP.Server.Configuration;
using ZpMCP.Server.Mcp;
using ZpMCP.Server.Mcp.Abstractions;
using ZpMCP.Server.Mcp.Handlers;
using ZpMCP.Server.Repository;
using ZpMCP.Server.Repository.Abstractions;
using ZpMCP.Server.Service;
using ZpMCP.Server.Snapshot;
using ZpMCP.Server.Snapshot.Abstractions;

namespace ZpMCP.Server.Host;

public static class ApplicationHost
{
    public static HostApplicationBuilder CreateBuilder(string[] args)
    {
        var builder = Microsoft.Extensions.Hosting.Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            Args = args,
            ContentRootPath = AppContext.BaseDirectory
        });

        LoggingSetup.ConfigureForMcp(builder.Logging);

        builder.Services.Configure<ServerOptions>(builder.Configuration.GetSection("Server"));
        builder.Services.AddSingleton<IWorkspacePathResolver, WorkspacePathResolver>();

        builder.Services.AddSingleton<ISnapshotLocator, FileSystemSnapshotLocator>();
        builder.Services.AddSingleton<ISnapshotValidator, FileSystemSnapshotValidator>();
        builder.Services.AddSingleton<ISnapshotLoader, JsonSnapshotLoader>();
        builder.Services.AddSingleton<IActiveSnapshotStore, InMemoryActiveSnapshotStore>();
        builder.Services.AddSingleton<ISnapshotManager, SnapshotManager>();

        builder.Services.AddSingleton<IKnowledgeIndexRepository, SnapshotBackedKnowledgeIndexRepository>();
        builder.Services.AddSingleton<IKnowledgeToolHandler, ListRepositoriesToolHandler>();
        builder.Services.AddSingleton<IKnowledgeToolHandler, ListRepoSectionsToolHandler>();
        builder.Services.AddSingleton<IKnowledgeToolHandler, ListSectionItemsToolHandler>();
        builder.Services.AddSingleton<IKnowledgeToolHandler, GetItemDetailToolHandler>();
        builder.Services.AddSingleton<IKnowledgeToolHandler, SearchEmbeddingToolHandler>();
        builder.Services.AddSingleton<IKnowledgeToolRouter, KnowledgeToolRouter>();
        builder.Services.AddSingleton<IMcpRequestProcessor, McpRequestProcessor>();
        builder.Services.AddHostedService<McpStdioServerHostedService>();

        return builder;
    }
}
