using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Articles.Contracts;

public sealed record DiscoverFeedQuery(string WebsiteUrl) : IQuery<FeedPreviewDto>;
