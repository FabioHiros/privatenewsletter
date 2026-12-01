using Newsletter.Ai.Abstractions;
using Newsletter.Features.Articles.Contracts;
using Newsletter.Features.Sources.Contracts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Assistant.Tools;

internal sealed class AddSourceTool(ISender sender) : IAssistantTool
{
    private const int NameMaxLength = 80;

    public AiToolDefinition Definition { get; } = new ToolDefinitionBuilder(
            "add_source",
            "Follow a new website: find its news feed and add it to the digest's sources.")
        .RequiredText("url", "The website or feed address the user gave, for example theguardian.com")
        .OptionalText("name", "A short display name for the source; defaults to the site's own name")
        .Build();

    public async Task<Result<string>> InvokeAsync(ToolArguments arguments, CancellationToken cancellationToken)
    {
        var preview = await sender.SendAsync(new DiscoverFeedQuery(arguments.Text("url") ?? string.Empty), cancellationToken);
        if (preview.IsFailure)
        {
            return preview.Error;
        }

        var name = Shorten(string.IsNullOrWhiteSpace(arguments.Text("name")) ? preview.Value.SiteName : arguments.Text("name")!);
        var created = await sender.SendAsync(new CreateSourceCommand(name, preview.Value.FeedUrl), cancellationToken);
        return created.Map(_ =>
            $"Added '{name}'. Its articles will be included from the next edition.\n" + ToolText.Preview(preview.Value));
    }

    private static string Shorten(string name) => name.Trim().Length <= NameMaxLength ? name.Trim() : name.Trim()[..NameMaxLength];
}
