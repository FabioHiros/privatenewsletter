using Newsletter.Ai.Abstractions;
using Newsletter.Features.Articles.Contracts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Assistant.Tools;

internal sealed class SearchArticlesTool(ISender sender, TimeProvider time) : IAssistantTool
{
    private const int DefaultDays = 3;
    private const int DefaultLimit = 10;

    public AiToolDefinition Definition { get; } = new ToolDefinitionBuilder(
            "search_articles",
            "Search the articles collected from the sources. Returns ids, titles, sources, dates and links, newest first.")
        .OptionalText("query", "One keyword or short phrase found in the title, source name or text; leave empty for the latest articles")
        .OptionalNumber("days", "How many days back to search (default 3)")
        .OptionalNumber("limit", "Maximum number of results (default 10)")
        .Build();

    public async Task<Result<string>> InvokeAsync(ToolArguments arguments, CancellationToken cancellationToken)
    {
        var since = time.GetUtcNow().AddDays(-Math.Max(1, arguments.Number("days", DefaultDays)));
        var query = new SearchArticlesQuery(arguments.Text("query") ?? string.Empty, since, arguments.Number("limit", DefaultLimit));
        var articles = await sender.SendAsync(query, cancellationToken);
        return articles.Map(found => ToolText.Lines(
            found.Select(article => $"- [{article.Id}] {article.Title} — {article.SourceName}, {ToolText.When(article.PublishedAt)}\n  {article.Url}"),
            "No matching articles. Try another keyword or more days."));
    }
}
