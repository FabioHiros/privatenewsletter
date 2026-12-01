using Newsletter.Ai.Abstractions;
using Newsletter.Features.Articles.Contracts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Assistant.Tools;

internal sealed class ReadArticleTool(ISender sender) : IAssistantTool
{
    public AiToolDefinition Definition { get; } = new ToolDefinitionBuilder(
            "read_article",
            "Read the saved text of one article. Get its id from search_articles first.")
        .RequiredText("article_id", "The id of the article")
        .Build();

    public async Task<Result<string>> InvokeAsync(ToolArguments arguments, CancellationToken cancellationToken)
    {
        if (arguments.Id("article_id") is not { } id)
        {
            return Error.Validation("Assistant.ArticleId", "article_id must be an article id from search_articles.");
        }

        var article = await sender.SendAsync(new GetArticleQuery(id), cancellationToken);
        return article.Map(found =>
            $"Title: {found.Title}\nSource: {found.SourceName}\nPublished: {ToolText.When(found.PublishedAt)}\nLink: {found.Url}\n\n{found.Content}");
    }
}
