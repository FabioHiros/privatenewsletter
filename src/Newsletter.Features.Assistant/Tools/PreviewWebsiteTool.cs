using Newsletter.Ai.Abstractions;
using Newsletter.Features.Articles.Contracts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Assistant.Tools;

internal sealed class PreviewWebsiteTool(ISender sender) : IAssistantTool
{
    public AiToolDefinition Definition { get; } = new ToolDefinitionBuilder(
            "preview_website",
            "Find a website's news feed and show its latest headlines, without following it.")
        .RequiredText("url", "The website or feed address, for example theguardian.com")
        .Build();

    public async Task<Result<string>> InvokeAsync(ToolArguments arguments, CancellationToken cancellationToken)
    {
        var preview = await sender.SendAsync(new DiscoverFeedQuery(arguments.Text("url") ?? string.Empty), cancellationToken);
        return preview.Map(ToolText.Preview);
    }
}
