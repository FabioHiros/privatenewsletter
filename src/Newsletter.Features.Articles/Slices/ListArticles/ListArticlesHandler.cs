using Newsletter.Features.Articles.Contracts;
using Newsletter.Features.Articles.Domain;
using Newsletter.Features.Articles.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Articles.Slices.ListArticles;

internal sealed class ListArticlesHandler(IRepository<Article> articles) : IHandler<ListArticlesQuery, IReadOnlyList<ArticleDto>>
{
    public async Task<Result<IReadOnlyList<ArticleDto>>> HandleAsync(ListArticlesQuery request, CancellationToken cancellationToken)
    {
        var found = await articles.ListAsync(new ArticlesPublishedSince(request.Since), cancellationToken);
        return found.Select(article => article.ToDto()).ToList();
    }
}
