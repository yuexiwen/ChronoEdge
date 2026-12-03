using Microsoft.Extensions.Hosting;
using ZhangpingMCP.Server.Host;

using var host = ApplicationHost.CreateBuilder(args).Build();
await host.RunAsync();
