using Microsoft.Extensions.DependencyInjection;
using Newsletter.Ai.Abstractions;
using Newsletter.Features.Summaries.Domain;
using Newsletter.Features.Summaries.Prompts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Summaries.Slices.SummarizeArticle;

internal sealed class SummarizeArticleHandler(
    [FromKeyedServices(AiPurposes.Summaries)] IAiProvider ai,
    SummaryPromptFactory prompts,
    IRepository<ArticleSummary> summaries,
    TimeProvider time)
    : IHandler<SummarizeArticleCommand, Guid>
{
    public async Task<Result<Guid>> HandleAsync(SummarizeArticleCommand request, CancellationToken cancellationToken)
    {
        var completion = await ai.CompleteAsync(prompts.Create(request.Article), cancellationToken);
        if (completion.IsFailure)
        {
            return completion.Error;
        }

        var summary = ArticleSummary.Create(request.Article, completion.Value.Text, completion.Value.Provider, completion.Value.Model, time.GetUtcNow());
        summaries.Add(summary);
        return summary.Id;
    }
}
