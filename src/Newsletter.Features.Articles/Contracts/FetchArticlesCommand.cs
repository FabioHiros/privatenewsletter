using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Articles.Contracts;

public sealed record FetchArticlesCommand : ICommand<FetchArticlesReportDto>;
