using Newsletter.Features.Articles.Domain;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Articles.Storage;

internal sealed class ArticlesPublishedSince : Specification<Article>
{
    public ArticlesPublishedSince(DateTimeOffset since)
    {
        Where(article => article.PublishedAt >= since);
        OrderByDescending(article => article.PublishedAt);
    }
}
