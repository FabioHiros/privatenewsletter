using Newsletter.Features.Articles.Contracts;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Summaries.Domain;

internal sealed class ArticleSummary : Entity
{
    private ArticleSummary()
    {
    }

    public Guid ArticleId { get; private init; }

    public string SourceName { get; private init; } = string.Empty;

    public string Title { get; private init; } = string.Empty;

    public string Url { get; private init; } = string.Empty;

    public DateTimeOffset PublishedAt { get; private init; }

    public string Text { get; private init; } = string.Empty;

    public string Provider { get; private init; } = string.Empty;

    public string Model { get; private init; } = string.Empty;

    public DateTimeOffset CreatedAt { get; private init; }

    public static ArticleSummary Create(ArticleDto article, string text, string provider, string model, DateTimeOffset now) => new()
    {
        ArticleId = article.Id,
        SourceName = article.SourceName,
        Title = article.Title,
        Url = article.Url,
        PublishedAt = article.PublishedAt,
        Text = text,
        Provider = provider,
        Model = model,
        CreatedAt = now,
    };
}
