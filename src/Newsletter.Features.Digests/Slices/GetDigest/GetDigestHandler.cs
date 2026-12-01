using Newsletter.Features.Digests.Contracts;
using Newsletter.Features.Digests.Domain;
using Newsletter.Features.Digests.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Digests.Slices.GetDigest;

internal sealed class GetDigestHandler(IRepository<Digest> digests) : IHandler<GetDigestQuery, DigestDto>
{
    public async Task<Result<DigestDto>> HandleAsync(GetDigestQuery request, CancellationToken cancellationToken)
    {
        if (request.Id is { } id)
        {
            var digest = await digests.FindAsync(id, cancellationToken);
            return digest is null ? Error.NotFound<Digest>(id) : digest.ToDto();
        }

        var latest = await digests.FirstOrDefaultAsync(new LatestDigests(1), cancellationToken);
        return latest is null ? DigestErrors.NoneYet() : latest.ToDto();
    }
}
