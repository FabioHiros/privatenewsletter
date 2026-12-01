using Newsletter.Ai.Abstractions;
using Newsletter.Features.Sources.Contracts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Assistant.Tools;

internal sealed class RemoveSourceTool(ISender sender) : IAssistantTool
{
    public AiToolDefinition Definition { get; } = new ToolDefinitionBuilder(
            "remove_source",
            "Stop following a news source. Get its id from list_sources first.")
        .RequiredText("source_id", "The id of the source to remove")
        .Build();

    public async Task<Result<string>> InvokeAsync(ToolArguments arguments, CancellationToken cancellationToken)
    {
        if (arguments.Id("source_id") is not { } id)
        {
            return Error.Validation("Assistant.SourceId", "source_id must be a source id from list_sources.");
        }

        var sources = await sender.SendAsync(new ListSourcesQuery(EnabledOnly: false), cancellationToken);
        var name = sources.IsSuccess ? sources.Value.FirstOrDefault(source => source.Id == id)?.Name : null;
        var removed = await sender.SendAsync(new DeleteSourceCommand(id), cancellationToken);
        return removed.Map(_ => $"Removed '{name ?? id.ToString()}'.");
    }
}
