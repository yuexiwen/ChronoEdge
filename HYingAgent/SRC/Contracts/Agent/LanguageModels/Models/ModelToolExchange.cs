using HYingAgent.Contracts.Agent.Capabilities.Tools.Models;

namespace HYingAgent.Contracts.Agent.LanguageModels.Models;

internal static class ModelToolExchange
{
    // Results must immediately follow their assistant message, with one result per call.
    internal static void Validate(IReadOnlyList<ModelMessage> messages, bool continuationOnly = false)
    {
        var pending = new Dictionary<ToolCallId, string>();
        var seen = new HashSet<ToolCallId>();
        foreach (var message in messages)
        {
            if (message is ModelToolMessage tool)
            {
                var result = tool.Observation;
                ArgumentNullException.ThrowIfNull(result);
                if (!pending.Remove(result.CallId, out var name) || name != result.ToolName)
                {
                    throw new ArgumentException("The tool result does not match a pending call ID and name.");
                }
                ArgumentNullException.ThrowIfNull(result.Summary);
                continue;
            }
            if (pending.Count != 0)
            {
                throw new ArgumentException("Missing tool result before the next message.");
            }
            if (message is ModelAssistantMessage { ToolCalls.Count: > 0 } assistant)
            {
                foreach (var call in assistant.ToolCalls)
                {
                    ArgumentNullException.ThrowIfNull(call);
                    ArgumentException.ThrowIfNullOrWhiteSpace(call.Id.Value);
                    ArgumentException.ThrowIfNullOrWhiteSpace(call.ToolName);
                    ArgumentException.ThrowIfNullOrWhiteSpace(call.ArgumentsJson);
                    if (!seen.Add(call.Id))
                    {
                        throw new ArgumentException("Tool call IDs must be unique in the transcript.");
                    }
                    pending.Add(call.Id, call.ToolName);
                }
            }
            else if (continuationOnly)
            {
                throw new ArgumentException("A continuation must consist of assistant tool calls and their results.");
            }
        }
        if (pending.Count != 0)
        {
            throw new ArgumentException("Missing tool result at the end of the transcript.");
        }
    }
}
