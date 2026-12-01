using Newsletter.Features.Sources.Domain;
using Newsletter.Features.Sources.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Sources.Slices.UpdateSource;

internal sealed class UpdateSourceHandler(IRepository<Source> sources) : IHandler<UpdateSourceCommand, Unit>
{
    public async Task<Result<Unit>> HandleAsync(UpdateSourceCommand request, CancellationToken cancellationToken)
    {
        var source = await sources.FindAsync(request.Id, cancellationToken);
        if (source is null)
        {
            return Error.NotFound<Source>(request.Id);
        }

        if (await sources.AnyAsync(new SourceWithFeedUrl(request.FeedUrl, request.Id), cancellationToken))
        {
            return SourceErrors.DuplicateFeed(request.FeedUrl);
        }

        source.Update(request.Name, request.FeedUrl, request.IsEnabled);
        return Unit.Value;
    }
}
