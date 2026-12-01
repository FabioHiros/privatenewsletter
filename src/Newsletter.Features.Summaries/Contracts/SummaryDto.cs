namespace Newsletter.Features.Summaries.Contracts;

public sealed record SummaryDto(Guid ArticleId, string SourceName, string Title, string Url, DateTimeOffset PublishedAt, string Text);
