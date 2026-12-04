using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ZPingMCP.Server.Configuration;
using ZPingMCP.Server.IndexRuntime.Abstractions;
using ZPingMCP.Server.IndexRuntime.Sources.FileSystem;
using ZPingMCP.Server.IndexRuntime.Sources.FileSystem.Pathing;
using ZPingMCP.Server.Modules.Knowledge;
using ZPingMCP.Server.Protocol;
using ZPingMCP.Server.Protocol.Abstractions;
using ZPingMCP.Server.Service;

namespace ZPingMCP.Server.Host;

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
        builder.Services.AddKnowledgeIndex(builder.Configuration.GetSection("Server"));
        builder.Services.AddSingleton<IMcpToolRouter, McpToolRouter>();
        builder.Services.AddSingleton<IMcpRequestProcessor, McpRequestProcessor>();
        builder.Services.AddSingleton<IndexStartupCoordinator>();
        builder.Services.AddHostedService<McpStdioServerHostedService>();

        return builder;
    }
}
