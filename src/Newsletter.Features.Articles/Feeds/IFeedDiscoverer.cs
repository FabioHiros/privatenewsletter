using Newsletter.Kernel.Results;

namespace Newsletter.Features.Articles.Feeds;

internal interface IFeedDiscoverer
{
    Task<Result<DiscoveredFeed>> DiscoverAsync(Uri website, CancellationToken cancellationToken);
}
