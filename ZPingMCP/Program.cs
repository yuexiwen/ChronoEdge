using Microsoft.Extensions.Hosting;
using ZPingMCP.Server.Host;

using var host = ApplicationHost.CreateBuilder(args).Build();
await host.RunAsync();
