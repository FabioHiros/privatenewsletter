using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Articles.Contracts;

public sealed record GetArticleQuery(Guid Id) : IQuery<ArticleDto>;
