using Newsletter.Features.Sources.Contracts;
using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Sources.Slices.GetSource;

internal sealed record GetSourceQuery(Guid Id) : IQuery<SourceDto>;
