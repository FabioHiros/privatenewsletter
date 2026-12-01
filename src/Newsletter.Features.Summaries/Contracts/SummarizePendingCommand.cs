using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Summaries.Contracts;

public sealed record SummarizePendingCommand(DateTimeOffset Since) : ICommand<SummarizePendingReportDto>;
