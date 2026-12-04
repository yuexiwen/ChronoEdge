using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ZPingMCP.Server.IndexRuntime;
using ZPingMCP.Server.IndexRuntime.Abstractions;
using ZPingMCP.Server.Modules.Knowledge.Loading;
using ZPingMCP.Server.Modules.Knowledge.Models;
using ZPingMCP.Server.Modules.Knowledge.Repository;
using ZPingMCP.Server.Modules.Knowledge.Repository.Abstractions;
using ZPingMCP.Server.Modules.Knowledge.Tools.Handlers;
using ZPingMCP.Server.Protocol.Abstractions;

namespace ZPingMCP.Server.Modules.Knowledge;

public static class KnowledgeModule
{
    public static IServiceCollection AddKnowledgeIndex(this IServiceCollection services, IConfigurationSection configuration)
    {
        services.Configure<KnowledgeIndexOptions>(configuration);
        services.AddSingleton<KnowledgeSnapshotValidator>();
        services.AddSingleton<IIndexLoader<KnowledgeIndexData>, KnowledgeSnapshotLoader>();
        services.AddSingleton<IIndexManager<KnowledgeIndexData>>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<KnowledgeIndexOptions>>().Value;
            return new IndexManager<KnowledgeIndexData>(
                provider.GetRequiredService<ISnapshotLocator>(),
                provider.GetRequiredService<KnowledgeSnapshotValidator>(),
                provider.GetRequiredService<IIndexLoader<KnowledgeIndexData>>(),
                new InMemoryActiveIndexStore<KnowledgeIndexData>(),
                new IndexOptions
                {
                    IndexId = "knowledge",
                    IndexType = "knowledge",
                    SnapshotRootPath = options.SnapshotRootPath,
                    LoadMode = options.LoadMode,
                    ActiveSnapshotId = options.ActiveSnapshotId,
                    StartupFailFast = options.StartupFailFast
                },
                provider.GetRequiredService<ILogger<IndexManager<KnowledgeIndexData>>>());
        });
        services.AddSingleton<IIndexRuntime>(provider => provider.GetRequiredService<IIndexManager<KnowledgeIndexData>>());
        services.AddSingleton<IKnowledgeIndexRepository, SnapshotBackedKnowledgeIndexRepository>();
        services.AddSingleton<IMcpToolHandler, ListRepositoriesToolHandler>();
        services.AddSingleton<IMcpToolHandler, ListRepoSectionsToolHandler>();
        services.AddSingleton<IMcpToolHandler, ListSectionItemsToolHandler>();
        services.AddSingleton<IMcpToolHandler, GetItemDetailToolHandler>();
        services.AddSingleton<IMcpToolHandler, SearchEmbeddingToolHandler>();
        return services;
    }
}
