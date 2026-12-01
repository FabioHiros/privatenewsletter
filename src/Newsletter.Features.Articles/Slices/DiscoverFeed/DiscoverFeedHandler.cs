using Newsletter.Features.Articles.Contracts;
using Newsletter.Features.Articles.Feeds;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Articles.Slices.DiscoverFeed;

internal sealed class DiscoverFeedHandler(IFeedDiscoverer discoverer) : IHandler<DiscoverFeedQuery, FeedPreviewDto>
{
    private const int PreviewSize = 8;
    private const int SummaryLength = 280;

    public async Task<Result<FeedPreviewDto>> HandleAsync(DiscoverFeedQuery request, CancellationToken cancellationToken)
    {
        if (!WebsiteAddress.TryParse(request.WebsiteUrl, out var website))
        {
            return Error.Validation("Feed.InvalidAddress", $"'{request.WebsiteUrl}' is not a website address.");
        }

        var feed = await discoverer.DiscoverAsync(website, cancellationToken);
        return feed.Map(found => new FeedPreviewDto(
            found.FeedUrl,
            found.SiteName,
            found.Items.Take(PreviewSize).Select(item => new FeedPreviewItemDto(item.Title, item.Url, Shorten(item.Summary), item.PublishedAt)).ToList()));
    }

    private static string Shorten(string text) => text.Length <= SummaryLength ? text : text[..SummaryLength] + "…";
}
