using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Digests.Slices.ListDigests;

internal sealed record ListDigestsQuery(int Count) : IQuery<IReadOnlyList<DigestHeadline>>;
