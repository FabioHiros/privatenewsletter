using Newsletter.Features.Sources.Domain;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Sources.Storage;

internal sealed class SourceWithFeedUrl : Specification<Source>
{
    public SourceWithFeedUrl(string feedUrl, Guid? exceptId = null)
    {
        var normalized = feedUrl.Trim();
        Where(source => source.FeedUrl == normalized && source.Id != exceptId);
    }
}
