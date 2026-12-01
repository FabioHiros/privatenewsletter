using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Digests.Contracts;

public sealed record GetDigestQuery(Guid? Id) : IQuery<DigestDto>
{
    public static GetDigestQuery Latest { get; } = new(Id: null);
}
