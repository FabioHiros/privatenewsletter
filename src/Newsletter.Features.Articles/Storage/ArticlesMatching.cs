using Newsletter.Features.Articles.Domain;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Articles.Storage;

internal sealed class ArticlesMatching : Specification<Article>
{
    public ArticlesMatching(string text, DateTimeOffset since, int limit)
    {
        var term = text.Trim().ToLowerInvariant();
        Where(article => article.PublishedAt >= since
                         && (article.Title.ToLower().Contains(term)
                             || article.SourceName.ToLower().Contains(term)
                             || article.Content.ToLower().Contains(term)));
        OrderByDescending(article => article.PublishedAt);
        Take(limit);
    }
}
