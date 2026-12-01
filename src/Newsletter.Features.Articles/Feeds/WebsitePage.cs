namespace Newsletter.Features.Articles.Feeds;

internal sealed record WebsitePage(string? SiteName, IReadOnlyList<Uri> AdvertisedFeeds)
{
    public static WebsitePage Unreadable { get; } = new(null, []);
}
