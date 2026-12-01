using Newsletter.Kernel.Results;

namespace Newsletter.Features.Articles.Feeds;

internal interface IFeedReader
{
    Task<Result<IReadOnlyList<FeedItem>>> ReadAsync(string feedUrl, CancellationToken cancellationToken);
}
