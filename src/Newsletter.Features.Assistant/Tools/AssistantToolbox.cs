using Newsletter.Ai.Abstractions;

namespace Newsletter.Features.Assistant.Tools;

internal sealed class AssistantToolbox(IEnumerable<IAssistantTool> tools)
{
    private readonly Dictionary<string, IAssistantTool> _tools =
        tools.ToDictionary(tool => tool.Definition.Name, StringComparer.Ordinal);

    public IReadOnlyList<AiToolDefinition> Definitions =>
        [.. _tools.Values.Select(tool => tool.Definition).OrderBy(definition => definition.Name, StringComparer.Ordinal)];

    public async Task<string> InvokeAsync(AiToolCall call, CancellationToken cancellationToken)
    {
        if (!_tools.TryGetValue(call.Name, out var tool))
        {
            return $"Error: there is no tool named '{call.Name}'.";
        }

        var result = await tool.InvokeAsync(ToolArguments.Parse(call.Arguments), cancellationToken);
        return result.Match(text => text, error => "Error: " + error.Message);
    }
}
