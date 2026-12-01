using Newsletter.Kernel.Events;

namespace Newsletter.Features.Digests.Contracts;

public sealed record DigestPublishedEvent(Guid DigestId) : IIntegrationEvent;
