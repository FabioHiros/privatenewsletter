using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Summaries.Contracts;

public sealed record ListSummariesQuery(DateTimeOffset CreatedAfter, int Limit) : IQuery<IReadOnlyList<SummaryDto>>;
