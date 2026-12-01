namespace Newsletter.Features.Articles.Feeds;

internal sealed record FeedItem(string Title, string Url, string Summary, DateTimeOffset? PublishedAt, IReadOnlyList<string> Categories);
