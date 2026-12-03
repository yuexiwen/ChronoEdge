using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ZhangpingMCP.Common.Pathing;
using ZhangpingMCP.Server.Configuration;
using ZhangpingMCP.Server.Mcp;
using ZhangpingMCP.Server.Mcp.Abstractions;
using ZhangpingMCP.Server.Mcp.Handlers;
using ZhangpingMCP.Server.Repository;
using ZhangpingMCP.Server.Repository.Abstractions;
using ZhangpingMCP.Server.Service;
using ZhangpingMCP.Server.Snapshot;
using ZhangpingMCP.Server.Snapshot.Abstractions;

namespace ZhangpingMCP.Server.Host;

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
