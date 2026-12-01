using Newsletter.Features.Digests.Domain;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Digests.Storage;

internal sealed class LatestDigests : Specification<Digest>
{
    public LatestDigests(int count)
    {
        OrderByDescending(digest => digest.CreatedAt);
        Take(count);
    }
}
