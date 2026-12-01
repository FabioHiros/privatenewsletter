using Microsoft.Extensions.Options;
using Newsletter.Ai.Abstractions;
using Newsletter.Features.Articles.Contracts;
using Newsletter.Kernel.Editorial;

namespace Newsletter.Features.Summaries.Prompts;

internal sealed class SummaryPromptFactory(IOptions<SummariesOptions> options, IOptions<EditorialOptions> editorial)
{
    public AiRequest Create(ArticleDto article)
    {
        var settings = options.Value;
        return new AiRequestBuilder()
            .Instruct("You are a news editor writing a personal newsletter.")
            .Instruct($"Summarize the article in {editorial.Value.Language}, in at most {settings.MaxWords} words.")
            .Instruct("State the key facts: who, what, when, and why it matters. Do not speculate or add facts that are not in the text.")
            .Instruct("Reply with the summary only: no title, no preamble, no markdown.")
            .WithSection("Source", article.SourceName)
            .WithSection("Title", article.Title)
            .WithSection("Article", article.Content)
            .WithMaxOutputTokens(settings.MaxWords * 3)
            .Build();
    }
}
