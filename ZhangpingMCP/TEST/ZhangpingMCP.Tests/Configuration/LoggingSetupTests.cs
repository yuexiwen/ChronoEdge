using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ZhangpingMCP.Server.Configuration;

namespace ZhangpingMCP.Tests.Configuration;

[Collection(McpTestCollection.Name)]
public sealed class LoggingSetupTests
{
    private static readonly object ConsoleLock = new();

    [Fact]
    public void ConfigureForMcp_WritesConsoleLogsToStandardError()
    {
        lock (ConsoleLock)
        {
            var originalOut = Console.Out;
            var originalError = Console.Error;
            using var outWriter = new StringWriter();
            using var errorWriter = new StringWriter();

            Console.SetOut(outWriter);
            Console.SetError(errorWriter);

            try
            {
                var services = new ServiceCollection();
                services.AddLogging(LoggingSetup.ConfigureForMcp);

                using var provider = services.BuildServiceProvider();
                var logger = provider.GetRequiredService<ILogger<LoggingSetupTests>>();

                const string message = "mcp-startup-selfcheck";
                logger.LogInformation(message);
            }
            finally
            {
                Console.SetOut(originalOut);
                Console.SetError(originalError);
            }

            var stdout = outWriter.ToString();
            var stderr = errorWriter.ToString();

            Assert.False(stdout.Contains("mcp-startup-selfcheck", StringComparison.Ordinal), "Expected no MCP log message on stdout.");
            Assert.Contains("mcp-startup-selfcheck", stderr, StringComparison.Ordinal);
        }
    }
}
