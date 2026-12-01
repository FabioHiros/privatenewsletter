using Newsletter.Features.Sources.Contracts;

namespace Newsletter.Features.Sources.Domain;

internal static class SourceMapping
{
    public static SourceDto ToDto(this Source source) => new(source.Id, source.Name, source.FeedUrl, source.IsEnabled);
}
