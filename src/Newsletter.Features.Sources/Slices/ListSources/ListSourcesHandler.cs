using Newsletter.Features.Sources.Contracts;
using Newsletter.Features.Sources.Domain;
using Newsletter.Features.Sources.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Sources.Slices.ListSources;

internal sealed class ListSourcesHandler(IRepository<Source> sources) : IHandler<ListSourcesQuery, IReadOnlyList<SourceDto>>
{
    public async Task<Result<IReadOnlyList<SourceDto>>> HandleAsync(ListSourcesQuery request, CancellationToken cancellationToken)
    {
        var found = await sources.ListAsync(new SourcesByName(request.EnabledOnly), cancellationToken);
        return found.Select(source => source.ToDto()).ToList();
    }
}
