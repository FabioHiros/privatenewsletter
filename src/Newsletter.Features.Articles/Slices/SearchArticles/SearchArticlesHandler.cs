using Newsletter.Features.Articles.Contracts;
using Newsletter.Features.Articles.Domain;
using Newsletter.Features.Articles.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Articles.Slices.SearchArticles;

internal sealed class SearchArticlesHandler(IRepository<Article> articles) : IHandler<SearchArticlesQuery, IReadOnlyList<ArticleDto>>
{
    private const int MaxResults = 25;

    public async Task<Result<IReadOnlyList<ArticleDto>>> HandleAsync(SearchArticlesQuery request, CancellationToken cancellationToken)
    {
        var limit = Math.Clamp(request.Limit, 1, MaxResults);
        var found = await articles.ListAsync(new ArticlesMatching(request.Text, request.Since, limit), cancellationToken);
        return found.Select(article => article.ToDto()).ToList();
    }
}
