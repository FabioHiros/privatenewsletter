using Newsletter.Features.Articles.Contracts;
using Newsletter.Features.Summaries.Contracts;
using Newsletter.Features.Summaries.Domain;
using Newsletter.Features.Summaries.Slices.SummarizeArticle;
using Newsletter.Features.Summaries.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Summaries.Slices.SummarizePending;

internal sealed class SummarizePendingHandler(ISender sender, IRepository<ArticleSummary> summaries)
    : IHandler<SummarizePendingCommand, SummarizePendingReportDto>
{
    public async Task<Result<SummarizePendingReportDto>> HandleAsync(SummarizePendingCommand request, CancellationToken cancellationToken)
    {
        var articles = await sender.SendAsync(new ListArticlesQuery(request.Since), cancellationToken);
        if (articles.IsFailure)
        {
            return articles.Error;
        }

        var ids = articles.Value.Select(article => article.Id).ToList();
        var done = await summaries.ListAsync(new SummariesForArticles(ids), cancellationToken);
        var doneIds = done.Select(summary => summary.ArticleId).ToHashSet();

        var summarized = 0;
        var failures = new List<string>();
        foreach (var article in articles.Value.Where(article => !doneIds.Contains(article.Id)))
        {
            var result = await sender.SendAsync(new SummarizeArticleCommand(article), cancellationToken);
            if (result.IsSuccess)
            {
                summarized++;
            }
            else
            {
                failures.Add($"{article.Title}: {result.Error.Message}");
            }
        }

        return new SummarizePendingReportDto(summarized, failures);
    }
}
