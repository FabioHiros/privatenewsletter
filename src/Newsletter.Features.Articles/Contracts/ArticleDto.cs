namespace Newsletter.Features.Articles.Contracts;

public sealed record ArticleDto(Guid Id, string SourceName, string Title, string Url, string Content, DateTimeOffset PublishedAt);
