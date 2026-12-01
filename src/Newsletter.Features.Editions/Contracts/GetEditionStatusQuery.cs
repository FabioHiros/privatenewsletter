using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Editions.Contracts;

public sealed record GetEditionStatusQuery : IQuery<EditionStatusDto>;
