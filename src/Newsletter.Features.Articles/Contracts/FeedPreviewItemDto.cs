namespace Newsletter.Features.Articles.Contracts;

public sealed record FeedPreviewItemDto(string Title, string Url, string Summary, DateTimeOffset? PublishedAt);
