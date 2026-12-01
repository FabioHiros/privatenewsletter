using Newsletter.Features.Sources.Contracts;
using Newsletter.Features.Sources.Domain;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Sources.Slices.DeleteSource;

internal sealed class DeleteSourceHandler(IRepository<Source> sources) : IHandler<DeleteSourceCommand, Unit>
{
    public async Task<Result<Unit>> HandleAsync(DeleteSourceCommand request, CancellationToken cancellationToken)
    {
        var source = await sources.FindAsync(request.Id, cancellationToken);
        if (source is null)
        {
            return Error.NotFound<Source>(request.Id);
        }

        sources.Remove(source);
        return Unit.Value;
    }
}
