using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Sources.Contracts;

public sealed record ListSourcesQuery(bool EnabledOnly) : IQuery<IReadOnlyList<SourceDto>>;
