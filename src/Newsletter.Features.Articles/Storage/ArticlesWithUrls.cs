using Newsletter.Features.Articles.Domain;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Articles.Storage;

internal sealed class ArticlesWithUrls : Specification<Article>
{
    public ArticlesWithUrls(IReadOnlyCollection<string> urls) => Where(article => urls.Contains(article.Url));
}
