using Microsoft.Extensions.Logging;

namespace ZhangpingMCP.Server.Configuration;

public static class LoggingSetup
{
    public static void ConfigureForMcp(ILoggingBuilder logging)
    {
        ArgumentNullException.ThrowIfNull(logging);

        logging.ClearProviders();
        logging.AddConsole(options =>
        {
            // Keep stdout exclusively for MCP protocol frames.
            options.LogToStandardErrorThreshold = LogLevel.Trace;
        });
    }
}
