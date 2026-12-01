using Newsletter.Ai.Abstractions;
using Newsletter.Features.Editions.Contracts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Assistant.Tools;

internal sealed class EditionStatusTool(ISender sender) : IAssistantTool
{
    public AiToolDefinition Definition { get; } = new ToolDefinitionBuilder(
        "edition_status",
        "Show whether an edition is running, when the next one is scheduled and how the last one went.").Build();

    public async Task<Result<string>> InvokeAsync(ToolArguments arguments, CancellationToken cancellationToken)
    {
        var status = await sender.SendAsync(new GetEditionStatusQuery(), cancellationToken);
        return status.Map(found =>
        {
            var last = found.LastReport is { } report
                ? $"{report.ArticlesAdded} new articles, {report.Summarized} summaries, finished {ToolText.When(found.LastFinishedAt)}"
                : "no runs yet";
            return $"State: {found.State}\nNext scheduled: {ToolText.When(found.NextScheduledAt)}\nLast run: {last}";
        });
    }
}
