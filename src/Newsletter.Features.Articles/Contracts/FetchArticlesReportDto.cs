namespace Newsletter.Features.Articles.Contracts;

public sealed record FetchArticlesReportDto(int SourcesRead, int ArticlesAdded, IReadOnlyList<string> Failures);
