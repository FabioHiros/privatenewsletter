using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newsletter.Ai.Abstractions;
using Newsletter.Features.Digests.Contracts;
using Newsletter.Features.Digests.Domain;
using Newsletter.Features.Digests.Prompts;
using Newsletter.Features.Digests.Selection;
using Newsletter.Features.Digests.Storage;
using Newsletter.Features.Summaries.Contracts;
using Newsletter.Kernel.Editorial;
using Newsletter.Kernel.Events;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Digests.Slices.PublishDigest;

internal sealed partial class PublishDigestHandler(
    ISender sender,
    IRepository<Digest> digests,
    [FromKeyedServices(AiPurposes.Summaries)] IAiProvider ai,
    OverviewPromptFactory prompts,
    StoryEditor editor,
    IEventCollector events,
    IOptions<DigestsOptions> options,
    IOptions<EditorialOptions> editorial,
    TimeProvider time,
    ILogger<PublishDigestHandler> logger)
    : IHandler<PublishDigestCommand, Guid>
{
    public async Task<Result<Guid>> HandleAsync(PublishDigestCommand request, CancellationToken cancellationToken)
    {
        var now = time.GetUtcNow();
        var previous = await digests.FirstOrDefaultAsync(new LatestDigests(1), cancellationToken);
        var since = previous?.CreatedAt ?? now.AddHours(-options.Value.FirstDigestLookbackHours);

        var summaries = await sender.SendAsync(new ListSummariesQuery(since, options.Value.CandidateLimit), cancellationToken);
        if (summaries.IsFailure)
        {
            return summaries.Error;
        }

        if (summaries.Value.Count == 0)
        {
            return DigestErrors.NothingNew(since);
        }

        var stories = await editor.PickAsync(summaries.Value, cancellationToken);
        var builder = new DigestBuilder(now, TimeZoneInfo.FindSystemTimeZoneById(editorial.Value.TimeZone))
            .CoveringFrom(since)
            .AddSummaries(stories);

        var overview = await ai.CompleteAsync(prompts.Create(stories), cancellationToken);
        if (overview.IsSuccess)
        {
            builder.WithOverview(overview.Value.Text, overview.Value.Provider);
        }
        else
        {
            LogOverviewSkipped(logger, overview.Error.Message);
        }

        var digest = builder.Build();
        if (digest.IsFailure)
        {
            return digest.Error;
        }

        digests.Add(digest.Value);
        events.Raise(new DigestPublishedEvent(digest.Value.Id));
        return digest.Value.Id;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Publishing the digest without an overview: {Reason}")]
    private static partial void LogOverviewSkipped(ILogger logger, string reason);
}
