namespace Newsletter.Features.Summaries.Contracts;

public sealed record SummarizePendingReportDto(int Summarized, IReadOnlyList<string> Failures);
