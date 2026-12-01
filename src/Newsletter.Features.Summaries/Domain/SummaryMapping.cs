using Newsletter.Features.Summaries.Contracts;

namespace Newsletter.Features.Summaries.Domain;

internal static class SummaryMapping
{
    public static SummaryDto ToDto(this ArticleSummary summary) =>
        new(summary.ArticleId, summary.SourceName, summary.Title, summary.Url, summary.PublishedAt, summary.Text);
}
