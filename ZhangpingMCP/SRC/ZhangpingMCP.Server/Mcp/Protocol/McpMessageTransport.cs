using System.Text;
using System.Text.Json;

namespace ZhangpingMCP.Server.Mcp.Protocol;

internal static class McpMessageTransport
{
    internal static async Task<string?> ReadAsync(Stream input, CancellationToken cancellationToken)
    {
        var headerBuilder = new StringBuilder();
        var buffer = new byte[1];

        while (true)
        {
            var bytesRead = await input.ReadAsync(buffer, cancellationToken);
            if (bytesRead == 0)
            {
                return headerBuilder.Length == 0
                    ? null
                    : throw new EndOfStreamException("Unexpected EOF while reading MCP headers.");
            }

            if (headerBuilder.Length == 0 && char.IsWhiteSpace((char)buffer[0]))
            {
                continue;
            }

            if (headerBuilder.Length == 0 && buffer[0] == (byte)'{')
            {
                return await ReadJsonLineAsync(input, cancellationToken);
            }

            headerBuilder.Append((char)buffer[0]);
            if (headerBuilder.Length >= 4 &&
                headerBuilder.ToString(headerBuilder.Length - 4, 4) == "\r\n\r\n")
            {
                break;
            }

            if (headerBuilder.Length >= 2 &&
                headerBuilder.ToString(headerBuilder.Length - 2, 2) == "\n\n")
            {
                break;
            }
        }

        var headers = headerBuilder.ToString()
            .Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);
        var lengthHeader = headers.FirstOrDefault(
            header => header.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase));
        if (lengthHeader is null ||
            !int.TryParse(lengthHeader[(lengthHeader.IndexOf(':') + 1)..].Trim(), out var length) ||
            length < 0)
        {
            throw new InvalidOperationException("Missing or invalid Content-Length header.");
        }

        var payload = new byte[length];
        await input.ReadExactlyAsync(payload, cancellationToken);
        return Encoding.UTF8.GetString(payload);
    }

    internal static async Task WriteAsync(
        Stream output,
        JsonRpcResponse response,
        JsonSerializerOptions serializerOptions,
        CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(response, serializerOptions);
        await output.WriteAsync(Encoding.UTF8.GetBytes(json + "\n"), cancellationToken);
        await output.FlushAsync(cancellationToken);
    }

    private static async Task<string> ReadJsonLineAsync(Stream input, CancellationToken cancellationToken)
    {
        using var payload = new MemoryStream();
        payload.WriteByte((byte)'{');
        var buffer = new byte[1];
        while (await input.ReadAsync(buffer, cancellationToken) != 0)
        {
            if (buffer[0] == (byte)'\n')
            {
                break;
            }

            payload.WriteByte(buffer[0]);
        }

        return Encoding.UTF8.GetString(payload.GetBuffer(), 0, (int)payload.Length).TrimEnd('\r');
    }
}
