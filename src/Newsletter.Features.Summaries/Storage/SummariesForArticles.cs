using Newsletter.Features.Summaries.Domain;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Summaries.Storage;

internal sealed class SummariesForArticles : Specification<ArticleSummary>
{
    public SummariesForArticles(IReadOnlyCollection<Guid> articleIds) => Where(summary => articleIds.Contains(summary.ArticleId));
}
