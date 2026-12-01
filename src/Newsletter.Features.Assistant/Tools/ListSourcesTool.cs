using Newsletter.Ai.Abstractions;
using Newsletter.Features.Sources.Contracts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Assistant.Tools;

internal sealed class ListSourcesTool(ISender sender) : IAssistantTool
{
    public AiToolDefinition Definition { get; } = new ToolDefinitionBuilder(
        "list_sources",
        "List every news source the digest follows, with its id, feed address and whether it is enabled.").Build();

    public async Task<Result<string>> InvokeAsync(ToolArguments arguments, CancellationToken cancellationToken)
    {
        var sources = await sender.SendAsync(new ListSourcesQuery(EnabledOnly: false), cancellationToken);
        return sources.Map(found => ToolText.Lines(
            found.Select(source => $"- {source.Name} (id {source.Id}, {(source.IsEnabled ? "enabled" : "disabled")}) {source.FeedUrl}"),
            "No sources yet."));
    }
}
