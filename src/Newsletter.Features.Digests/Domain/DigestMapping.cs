using Newsletter.Features.Digests.Contracts;

namespace Newsletter.Features.Digests.Domain;

internal static class DigestMapping
{
    public static DigestDto ToDto(this Digest digest) => new(
        digest.Id,
        digest.Title,
        digest.Overview,
        digest.CreatedAt,
        digest.Items.Select(item => new DigestItemDto(item.SourceName, item.Title, item.Url, item.Summary, item.PublishedAt)).ToList());
}
