using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Digests.Contracts;

public sealed record PublishDigestCommand : ICommand<Guid>;
