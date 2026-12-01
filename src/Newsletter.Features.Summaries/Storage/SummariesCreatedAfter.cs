using Newsletter.Features.Summaries.Domain;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Summaries.Storage;

internal sealed class SummariesCreatedAfter : Specification<ArticleSummary>
{
    public SummariesCreatedAfter(DateTimeOffset createdAfter, int limit)
    {
        Where(summary => summary.CreatedAt > createdAfter);
        OrderByDescending(summary => summary.PublishedAt);
        Take(limit);
    }
}
