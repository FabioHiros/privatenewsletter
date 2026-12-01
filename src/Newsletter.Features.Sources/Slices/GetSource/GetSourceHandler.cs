using Newsletter.Features.Sources.Contracts;
using Newsletter.Features.Sources.Domain;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Sources.Slices.GetSource;

internal sealed class GetSourceHandler(IRepository<Source> sources) : IHandler<GetSourceQuery, SourceDto>
{
    public async Task<Result<SourceDto>> HandleAsync(GetSourceQuery request, CancellationToken cancellationToken)
    {
        var source = await sources.FindAsync(request.Id, cancellationToken);
        return source is null ? Error.NotFound<Source>(request.Id) : source.ToDto();
    }
}
