using Newsletter.Features.Articles.Feeds;
using Newsletter.Kernel.Results;

namespace Newsletter.Tests.Integration;

internal sealed class StubFeedReader : IFeedReader
{
    public List<FeedItem> Items { get; } = [];

    public Task<Result<IReadOnlyList<FeedItem>>> ReadAsync(string feedUrl, CancellationToken cancellationToken) =>
        Task.FromResult<Result<IReadOnlyList<FeedItem>>>(Items.ToList());
}
