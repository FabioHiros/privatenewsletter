namespace Newsletter.Features.Editions.Contracts;

public sealed record EditionStatusDto(
    EditionState State,
    DateTimeOffset? NextScheduledAt,
    DateTimeOffset? LastFinishedAt,
    EditionReportDto? LastReport);
