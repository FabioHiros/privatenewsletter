namespace Newsletter.Features.Articles.Contracts;

public sealed record FetchArticlesReportDto(int SourcesRead, int ArticlesAdded, int PromotionsSkipped, IReadOnlyList<string> Failures);
