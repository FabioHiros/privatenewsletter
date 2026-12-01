using Newsletter.Features.Articles.Feeds;
using Newsletter.Kernel.Results;

namespace Newsletter.Tests.Integration;

internal sealed class StubFeedDiscoverer(StubFeedReader feed) : IFeedDiscoverer
{
    public Task<Result<DiscoveredFeed>> DiscoverAsync(Uri website, CancellationToken cancellationToken) =>
        Task.FromResult<Result<DiscoveredFeed>>(
            new DiscoveredFeed(new Uri(website, "/feed").AbsoluteUri, WebsiteAddress.SiteNameOf(website), feed.Items.ToList()));
}
