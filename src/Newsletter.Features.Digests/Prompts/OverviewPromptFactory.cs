using Microsoft.Extensions.Options;
using Newsletter.Ai.Abstractions;
using Newsletter.Features.Summaries.Contracts;
using Newsletter.Kernel.Editorial;

namespace Newsletter.Features.Digests.Prompts;

internal sealed class OverviewPromptFactory(IOptions<DigestsOptions> options, IOptions<EditorialOptions> editorial)
{
    public AiRequest Create(IReadOnlyList<SummaryDto> summaries)
    {
        var maxWords = options.Value.OverviewMaxWords;
        var headlines = string.Join('\n', summaries.Select(summary => $"- [{summary.SourceName}] {summary.Title}: {summary.Text}"));

        return new AiRequestBuilder()
            .Instruct("You are the editor of a short personal newsletter.")
            .Instruct($"Write an opening overview in {editorial.Value.Language}, in at most {maxWords} words, that tells the reader the main themes of this edition.")
            .Instruct("Group related stories, lead with the most important one, and never invent facts that are not in the summaries.")
            .Instruct("Reply with plain prose only: no title, no bullet points, no markdown.")
            .WithSection("Summaries", headlines)
            .WithMaxOutputTokens(maxWords * 3)
            .WithTemperature(0.4f)
            .Build();
    }
}
