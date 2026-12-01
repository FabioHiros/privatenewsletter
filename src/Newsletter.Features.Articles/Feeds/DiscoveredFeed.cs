namespace Newsletter.Features.Articles.Feeds;

internal sealed record DiscoveredFeed(string FeedUrl, string SiteName, IReadOnlyList<FeedItem> Items);
