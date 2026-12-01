using Newsletter.Features.Articles.Contracts;

namespace Newsletter.Features.Articles.Domain;

internal static class ArticleMapping
{
    public static ArticleDto ToDto(this Article article) =>
        new(article.Id, article.SourceName, article.Title, article.Url, article.Content, article.PublishedAt);
}
