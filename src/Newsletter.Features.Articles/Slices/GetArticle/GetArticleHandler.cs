using Newsletter.Features.Articles.Contracts;
using Newsletter.Features.Articles.Domain;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Articles.Slices.GetArticle;

internal sealed class GetArticleHandler(IRepository<Article> articles) : IHandler<GetArticleQuery, ArticleDto>
{
    public async Task<Result<ArticleDto>> HandleAsync(GetArticleQuery request, CancellationToken cancellationToken)
    {
        var article = await articles.FindAsync(request.Id, cancellationToken);
        return article is null ? Error.NotFound<Article>(request.Id) : article.ToDto();
    }
}
