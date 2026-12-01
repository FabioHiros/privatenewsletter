using Newsletter.Ai.Abstractions;
using Newsletter.Features.Digests.Contracts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Assistant.Tools;

internal sealed class LatestDigestTool(ISender sender) : IAssistantTool
{
    public AiToolDefinition Definition { get; } = new ToolDefinitionBuilder(
        "latest_digest",
        "Show the most recently published digest: its overview and every story's summary and link.").Build();

    public async Task<Result<string>> InvokeAsync(ToolArguments arguments, CancellationToken cancellationToken)
    {
        var digest = await sender.SendAsync(GetDigestQuery.Latest, cancellationToken);
        return digest.Map(found => $"{found.Title} (published {ToolText.When(found.CreatedAt)})\n{found.Overview}\n\n" + ToolText.Lines(
            found.Items.Select(item => $"- {item.Title} — {item.SourceName}\n  {item.Url}\n  {item.Summary}"),
            "(no stories)"));
    }
}
