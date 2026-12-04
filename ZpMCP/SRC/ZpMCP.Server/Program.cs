using Microsoft.Extensions.Hosting;
using ZpMCP.Server.Host;

using var host = ApplicationHost.CreateBuilder(args).Build();
await host.RunAsync();
