namespace Newsletter.Features.Editions.Contracts;

public sealed record EditionReportDto(int ArticlesAdded, int Summarized, Guid? DigestId, IReadOnlyList<string> Notes);
