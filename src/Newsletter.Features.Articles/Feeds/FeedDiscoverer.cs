using AngleSharp.Html.Parser;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Articles.Feeds;

internal sealed class FeedDiscoverer(HttpClient http, IFeedReader feeds) : IFeedDiscoverer
{
    private const int MaxCandidates = 8;
    private static readonly string[] FeedTypes = ["rss", "atom"];
    private static readonly string[] CommonPaths = ["/feed", "/rss", "/feed.xml", "/rss.xml", "/atom.xml", "/index.xml"];

    public async Task<Result<DiscoveredFeed>> DiscoverAsync(Uri website, CancellationToken cancellationToken)
    {
        var page = await ReadPageAsync(website, cancellationToken);
        var candidates = page.AdvertisedFeeds
            .Append(website)
            .Concat(CommonPaths.Select(path => new Uri(website, path)))
            .DistinctBy(candidate => candidate.AbsoluteUri)
            .Take(MaxCandidates);

        foreach (var candidate in candidates)
        {
            var items = await feeds.ReadAsync(candidate.AbsoluteUri, cancellationToken);
            if (items.IsSuccess && items.Value.Count > 0)
            {
                return new DiscoveredFeed(candidate.AbsoluteUri, page.SiteName ?? WebsiteAddress.SiteNameOf(website), items.Value);
            }
        }

        return Error.NotFound(
            "Feed.NotFound",
            $"No RSS or Atom feed was found at '{website}'. The site may not publish one, or it may refuse automated readers.");
    }

    private async Task<WebsitePage> ReadPageAsync(Uri website, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await http.GetAsync(website, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return WebsitePage.Unreadable;
            }

            var html = await response.Content.ReadAsStringAsync(cancellationToken);
            var baseUri = response.RequestMessage?.RequestUri ?? website;
            using var document = await new HtmlParser().ParseDocumentAsync(html, cancellationToken);

            var siteName = document.QuerySelector("meta[property='og:site_name']")?.GetAttribute("content")
                           ?? document.Title;
            var advertised = document.QuerySelectorAll("link[rel~='alternate'][href]")
                .Where(link => FeedTypes.Any(type => link.GetAttribute("type")?.Contains(type, StringComparison.OrdinalIgnoreCase) == true))
                .Select(link => Uri.TryCreate(baseUri, link.GetAttribute("href"), out var feed) ? feed : null)
                .OfType<Uri>()
                .ToList();

            return new WebsitePage(string.IsNullOrWhiteSpace(siteName) ? null : siteName.Trim(), advertised);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
        {
            return WebsitePage.Unreadable;
        }
    }
}
