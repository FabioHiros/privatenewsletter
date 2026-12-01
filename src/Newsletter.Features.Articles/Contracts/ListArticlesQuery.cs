using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Articles.Contracts;

public sealed record ListArticlesQuery(DateTimeOffset Since) : IQuery<IReadOnlyList<ArticleDto>>;
