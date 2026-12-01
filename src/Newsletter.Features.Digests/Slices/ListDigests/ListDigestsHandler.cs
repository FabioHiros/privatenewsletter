using Newsletter.Features.Digests.Domain;
using Newsletter.Features.Digests.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Digests.Slices.ListDigests;

internal sealed class ListDigestsHandler(IRepository<Digest> digests) : IHandler<ListDigestsQuery, IReadOnlyList<DigestHeadline>>
{
    public async Task<Result<IReadOnlyList<DigestHeadline>>> HandleAsync(ListDigestsQuery request, CancellationToken cancellationToken)
    {
        var found = await digests.ListAsync(new LatestDigests(request.Count), cancellationToken);
        return found.Select(digest => new DigestHeadline(digest.Id, digest.Title, digest.Items.Count)).ToList();
    }
}
