using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Articles.Domain;

internal sealed class Article : Entity
{
    public const int TitleMaxLength = 500;
    public const int UrlMaxLength = 1000;

    private Article()
    {
    }

    public Guid SourceId { get; private init; }

    public string SourceName { get; private init; } = string.Empty;

    public string Title { get; private init; } = string.Empty;

    public string Url { get; private init; } = string.Empty;

    public string Content { get; private init; } = string.Empty;

    public DateTimeOffset PublishedAt { get; private init; }

    public DateTimeOffset FetchedAt { get; private init; }

    public static Article Create(Guid sourceId, string sourceName, string title, string url, string content, DateTimeOffset publishedAt, DateTimeOffset now) => new()
    {
        SourceId = sourceId,
        SourceName = sourceName,
        Title = Truncate(title, TitleMaxLength),
        Url = url,
        Content = content,
        PublishedAt = publishedAt,
        FetchedAt = now,
    };

    private static string Truncate(string value, int length) => value.Length <= length ? value : value[..length];
}
