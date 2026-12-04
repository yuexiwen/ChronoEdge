using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ZpMCP.Server.IndexRuntime;
using ZpMCP.Server.IndexRuntime.Abstractions;
using ZpMCP.Server.Modules.Knowledge.Loading;
using ZpMCP.Server.Modules.Knowledge.Models;
using ZpMCP.Server.Modules.Knowledge.Repository;
using ZpMCP.Server.Modules.Knowledge.Repository.Abstractions;
using ZpMCP.Server.Modules.Knowledge.Tools.Handlers;
using ZpMCP.Server.Protocol.Abstractions;

namespace ZpMCP.Server.Modules.Knowledge;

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
