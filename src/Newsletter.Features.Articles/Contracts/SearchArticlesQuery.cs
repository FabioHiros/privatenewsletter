using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Articles.Contracts;

public sealed record SearchArticlesQuery(string Text, DateTimeOffset Since, int Limit) : IQuery<IReadOnlyList<ArticleDto>>;
