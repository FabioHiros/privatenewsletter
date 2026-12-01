using Newsletter.Features.Sources.Contracts;
using Newsletter.Features.Sources.Domain;
using Newsletter.Features.Sources.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Sources.Slices.CreateSource;

internal sealed class CreateSourceHandler(IRepository<Source> sources, TimeProvider time) : IHandler<CreateSourceCommand, Guid>
{
    public async Task<Result<Guid>> HandleAsync(CreateSourceCommand request, CancellationToken cancellationToken)
    {
        if (await sources.AnyAsync(new SourceWithFeedUrl(request.FeedUrl), cancellationToken))
        {
            return SourceErrors.DuplicateFeed(request.FeedUrl);
        }

        var source = Source.Create(request.Name, request.FeedUrl, time.GetUtcNow());
        sources.Add(source);
        return source.Id;
    }
}
