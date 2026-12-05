using HYingAgent.Runtime.Agent.Capabilities.Memory;
using HYingAgent.Runtime.Agent.Capabilities.Tools;
using HYingAgent.Runtime.Agent.Capabilities.Tools.Implementations;
using HYingAgent.Infrastructure.Mcp;
using HYingAgent.Contracts.Agent.Capabilities.Tools.Operations;
using HYingAgent.Contracts.Agent.Context.Operations;
using HYingAgent.Contracts.Agent.LanguageModels.Operations;
using HYingAgent.Contracts.Agent.Capabilities.Memory.Operations;
using HYingAgent.Host.Configuration;
using HYingAgent.Infrastructure.LanguageModels;
using HYingAgent.Infrastructure.Persistence;
using HYingAgent.Runtime.Agent.Context;
using HYingAgent.Runtime.Agent.Execution;
using HYingAgent.Contracts.Management.Users.Operations;
using HYingAgent.Contracts.Management.Sessions.Operations;
using HYingAgent.Contracts.Agent.Capabilities.Conversation.Operations;
using HYingAgent.Runtime.Management.Users;
using HYingAgent.Runtime.Management.Sessions;
using HYingAgent.Runtime.Agent.Capabilities.Conversation;
using HYingAgent.Runtime.Agent.Orchestration;
using HYingAgent.Runtime.Management.Tasks;
using HYingAgent.Contracts.Management.Tasks.Operations;
using HYingAgent.Contracts.Agent.LanguageModels.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using Microsoft.Extensions.Options;
using HYingAgent.Host.Console;
using HYingAgent.Contracts.Agent.Capabilities.Skills.Operations;
using HYingAgent.Runtime.Agent.Capabilities.Skills;
using HYingAgent.Contracts.Agent.Capabilities.Prompts.Operations;
using HYingAgent.Runtime.Agent.Capabilities.Prompts;

namespace HYingAgent.Host;

public static class ApplicationHost
{
    public static HostApplicationBuilder CreateBuilder(string[] args)
    {
        var builder = Microsoft.Extensions.Hosting.Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            Args = args,
            ContentRootPath = AppContext.BaseDirectory
        });
        builder.Logging.ClearProviders();
        var consoleLogs = new ConsoleLogControl();
        builder.Services.AddSingleton(consoleLogs);
        builder.Services.PostConfigure<LoggerFilterOptions>(consoleLogs.ApplyTo);
        builder.Logging.AddSimpleConsole(options =>
        {
            options.IncludeScopes = true;
            options.SingleLine = true;
            options.TimestampFormat = "HH:mm:ss ";
        });
        builder.Services.Configure<ConsoleLoggerOptions>(
            options => options.LogToStandardErrorThreshold = LogLevel.Trace);

        builder.Services.AddOptions<OllamaSettings>()
            .Bind(builder.Configuration.GetSection(OllamaSettings.SectionName))
            .Validate(settings => OllamaSettings.IsValidAddress(settings.BaseAddress),
                "Ollama:BaseAddress must be an absolute HTTP(S) URL ending in '/', without credentials, query or fragment.")
            .Validate(settings => !string.IsNullOrWhiteSpace(settings.ModelName),
                "Ollama:ModelName must not be blank.")
            .Validate(settings => settings.ContextWindowTokens > 0,
                "Ollama:ContextWindowTokens must be positive.")
            .Validate(settings => settings.TimeoutSeconds > 0 && settings.TimeoutSeconds <= int.MaxValue / 1000,
                "Ollama:TimeoutSeconds must fit a positive HttpClient timeout.")
            .ValidateOnStart();
        builder.Services.AddOptions<AgentSettings>()
            .Bind(builder.Configuration.GetSection(AgentSettings.SectionName))
            .Validate(settings => !string.IsNullOrWhiteSpace(settings.SystemInstruction),
                "Agent:SystemInstruction must not be blank.")
            .Validate(settings => settings.MaxInputCharacters > 0,
                "Agent:MaxInputCharacters must be positive.")
            .Validate(settings => settings.MaxOutputTokens > 0,
                "Agent:MaxOutputTokens must be positive.")
            .Validate(settings => double.IsFinite(settings.Temperature) && settings.Temperature >= 0,
                "Agent:Temperature must be finite and nonnegative.")
            .Validate(settings => settings.MaxHistoryTurns is > 0 and <= 100,
                "Agent:MaxHistoryTurns must be between 1 and 100.")
            .Validate(settings => settings.HistoryBudgetPercent is > 0 and < 100,
                "Agent:HistoryBudgetPercent must be between 1 and 99.")
            .Validate(settings => settings.TokenSafetyMargin >= 0,
                "Agent:TokenSafetyMargin must be nonnegative.")
            .Validate<IOptions<OllamaSettings>>((settings, model) =>
                (long)settings.MaxOutputTokens + settings.TokenSafetyMargin < model.Value.ContextWindowTokens,
                "Agent:MaxOutputTokens + Agent:TokenSafetyMargin must be smaller than Ollama:ContextWindowTokens.")
            .ValidateOnStart();

        builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);
        builder.Services.AddOptions<SkillSettings>()
            .Bind(builder.Configuration.GetSection(SkillSettings.SectionName))
            .Validate(settings => settings.Directory is null || !string.IsNullOrWhiteSpace(settings.Directory),
                "Skills:Directory must be null or a nonblank path.")
            .Validate(settings => settings.MaxFileBytes > 0 && settings.MaxFileBytes < int.MaxValue,
                "Skills:MaxFileBytes must be positive and less than Int32.MaxValue.")
            .Validate(settings => settings.MaxSkillCount > 0, "Skills:MaxSkillCount must be positive.")
            .ValidateOnStart();
        builder.Services.AddSingleton(services =>
        {
            var settings = services.GetRequiredService<IOptions<SkillSettings>>().Value;
            var directory = settings.Directory is null ? null :
                Path.GetFullPath(settings.Directory, builder.Environment.ContentRootPath);
            return new LocalSkillManager(directory, settings.MaxFileBytes, settings.MaxSkillCount,
                services.GetRequiredService<ILogger<LocalSkillManager>>());
        });
        builder.Services.AddSingleton<ISkillManager>(services => services.GetRequiredService<LocalSkillManager>());
        builder.Services.AddHostedService<SkillInitializationService>();
        builder.Services.AddOptions<PromptSettings>()
            .Bind(builder.Configuration.GetSection(PromptSettings.SectionName))
            .Validate(settings => settings.Directory is null || !string.IsNullOrWhiteSpace(settings.Directory),
                "Prompts:Directory must be null or a nonblank path.")
            .Validate(settings => settings.MaxFileBytes > 0 && settings.MaxFileBytes < int.MaxValue,
                "Prompts:MaxFileBytes must be positive and less than Int32.MaxValue.")
            .Validate(settings => settings.MaxPromptCount > 0, "Prompts:MaxPromptCount must be positive.")
            .Validate(settings => settings.MaxOutputCharacters > 0, "Prompts:MaxOutputCharacters must be positive.")
            .ValidateOnStart();
        builder.Services.AddSingleton(services =>
        {
            var settings = services.GetRequiredService<IOptions<PromptSettings>>().Value;
            var directory = settings.Directory is null ? null :
                Path.GetFullPath(settings.Directory, builder.Environment.ContentRootPath);
            return new LocalPromptManager(directory, settings.MaxFileBytes, settings.MaxPromptCount,
                settings.MaxOutputCharacters, services.GetRequiredService<ILogger<LocalPromptManager>>());
        });
        builder.Services.AddSingleton<IPromptManager>(services => services.GetRequiredService<LocalPromptManager>());
        builder.Services.AddHostedService<PromptInitializationService>();
        builder.Services.AddOptions<McpSettings>()
            .Bind(builder.Configuration.GetSection(McpSettings.SectionName));
        builder.Services.AddSingleton<McpConnectionManager>();
        builder.Services.AddSingleton<McpToolClient>();
        builder.Services.AddHostedService(services => services.GetRequiredService<McpConnectionManager>());
        builder.Services.AddSingleton<ILocalTool, GetCurrentTimeTool>();
        builder.Services.AddSingleton(services => new ToolCatalog(
            services.GetServices<ILocalTool>().Select(ToolRegistration.Local)
                .Concat(McpToolAdapter.Registrations(services.GetRequiredService<IOptions<McpSettings>>().Value,
                    services.GetRequiredService<McpToolClient>()))));
        var executionSection = builder.Configuration.GetSection(AgentExecutionSettings.SectionName);
        builder.Services.AddOptions<AgentExecutionSettings>()
            .Bind(executionSection)
            .Validate(settings => Enum.GetNames<AgentExecutionMode>().Contains(settings.Mode, StringComparer.OrdinalIgnoreCase),
                "Agent:Execution:Mode must be Direct or ReAct.")
            .Validate<ToolCatalog>((settings, catalog) =>
            {
                var configured = executionSection.GetSection(nameof(settings.AllowedTools));
                return string.IsNullOrEmpty(configured.Value) &&
                    configured.GetChildren().All(child => int.TryParse(child.Key, out int index) && index >= 0) &&
                    settings.AllowedTools is { } names &&
                    names.All(name => !string.IsNullOrWhiteSpace(name) && catalog.Entries.ContainsKey(name)) &&
                    names.Distinct(StringComparer.Ordinal).Count() == names.Length;
            }, "Agent:Execution:AllowedTools must be an array of distinct, nonblank, exact registered tool names.")
            .ValidateOnStart();
        builder.Services.AddSingleton(services =>
        {
            var settings = services.GetRequiredService<IOptions<AgentExecutionSettings>>().Value;
            return new AgentExecutionPolicy(Enum.Parse<AgentExecutionMode>(settings.Mode, ignoreCase: true), settings.AllowedTools);
        });
        builder.Services.AddSingleton<IToolManager>(services => new LocalToolManager(
            services.GetRequiredService<ToolCatalog>(), services.GetRequiredService<ITaskStore>(),
            services.GetRequiredService<LocalUserContext>(), services.GetRequiredService<TimeProvider>(),
            services.GetRequiredService<AgentExecutionPolicy>()));
        builder.Services.AddSingleton<IWorkingMemoryStore, InMemoryWorkingMemoryStore>();
        builder.Services.AddSingleton<IWorkingMemoryManager, LocalWorkingMemoryManager>();
        builder.Services.AddSingleton<IModelTokenCounter>(services =>
        {
            var model = services.GetRequiredService<IOptions<OllamaSettings>>().Value;
            var agent = services.GetRequiredService<IOptions<AgentSettings>>().Value;
            return new ConservativeModelTokenCounter(model.ModelName, model.ContextWindowTokens,
                agent.MaxOutputTokens, agent.TokenSafetyMargin);
        });
        builder.Services.AddSingleton<IContextBuilder>(services => new LocalContextBuilder(
            services.GetRequiredService<IModelTokenCounter>(),
            services.GetRequiredService<IOptions<AgentSettings>>().Value.MaxInputCharacters,
            services.GetRequiredService<ILogger<LocalContextBuilder>>(),
            services.GetRequiredService<IOptions<AgentSettings>>().Value.HistoryBudgetPercent));
        builder.Services.AddHttpClient("Ollama", (services, client) =>
        {
            var settings = services.GetRequiredService<IOptions<OllamaSettings>>().Value;
            client.BaseAddress = new Uri(settings.BaseAddress);
            client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
        }).AddTypedClient<ILanguageModelRuntime>((client, services) =>
        {
            var settings = services.GetRequiredService<IOptions<OllamaSettings>>().Value;
            return new OllamaLanguageModelRuntime(
                client, settings.ModelName, settings.ContextWindowTokens,
                services.GetRequiredService<ILogger<OllamaLanguageModelRuntime>>());
        });
        builder.Services.AddTransient<DirectExecutor>();
        builder.Services.AddTransient<ReactExecutor>();
        builder.Services.AddTransient<ITaskExecutor>(services =>
            services.GetRequiredService<AgentExecutionPolicy>().Mode == AgentExecutionMode.ReAct
                ? services.GetRequiredService<ReactExecutor>() : services.GetRequiredService<DirectExecutor>());
        builder.Services.AddSingleton(_ => new InMemoryAgentState());
        builder.Services.AddSingleton<IUserStore>(services =>
            new InMemoryUserStore(services.GetRequiredService<InMemoryAgentState>()));
        builder.Services.AddSingleton<ISessionStore>(services =>
            new InMemorySessionStore(services.GetRequiredService<InMemoryAgentState>()));
        builder.Services.AddSingleton<IConversationStore>(services =>
            new InMemoryConversationStore(services.GetRequiredService<InMemoryAgentState>()));
        builder.Services.AddSingleton<ITaskStore>(services =>
            new InMemoryTaskStore(services.GetRequiredService<InMemoryAgentState>()));
        builder.Services.AddSingleton<IUserManager, LocalUserManager>();
        builder.Services.AddSingleton<LocalUserContext>();
        builder.Services.AddSingleton<LocalSessionManager>();
        builder.Services.AddSingleton<ISessionManager>(services => services.GetRequiredService<LocalSessionManager>());
        builder.Services.AddSingleton<IConversationManager, LocalConversationManager>();
        builder.Services.AddSingleton<ConversationWindow>();
        builder.Services.AddSingleton<ConversationHistoryReader>();
        builder.Services.AddTransient<DialogueOrchestrator>();
        builder.Services.AddSingleton(services =>
        {
            var settings = services.GetRequiredService<IOptions<AgentSettings>>().Value;
            return new TaskExecutionOptions(settings.SystemInstruction, settings.MaxInputCharacters,
                settings.MaxHistoryTurns,
                new ModelOptions(Temperature: settings.Temperature, MaxOutputTokens: settings.MaxOutputTokens));
        });
        builder.Services.AddSingleton<LocalTaskManager>();
        builder.Services.AddSingleton<ITaskManager>(services => services.GetRequiredService<LocalTaskManager>());
        builder.Services.AddHostedService(services => services.GetRequiredService<LocalTaskManager>());
        builder.Services.AddSingleton<TextReader>(System.Console.In);
        builder.Services.AddSingleton<TextWriter>(System.Console.Out);
        builder.Services.AddSingleton<ConsoleApplication>();
        builder.Services.AddHostedService<ToolRegistrationValidator>();
        return builder;
    }

    private sealed class PromptInitializationService(LocalPromptManager prompts) : IHostedService
    {
        public Task StartAsync(CancellationToken cancellationToken) => prompts.InitializeAsync(cancellationToken);

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class SkillInitializationService(LocalSkillManager skills) : IHostedService
    {
        public Task StartAsync(CancellationToken cancellationToken) => skills.InitializeAsync(cancellationToken);

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class ToolRegistrationValidator(IToolManager tools) : IHostedService
    {
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _ = tools;
            cancellationToken.ThrowIfCancellationRequested();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
