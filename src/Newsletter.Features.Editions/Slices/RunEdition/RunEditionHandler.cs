using Microsoft.Extensions.Options;
using Newsletter.Features.Articles.Contracts;
using Newsletter.Features.Digests.Contracts;
using Newsletter.Features.Editions.Contracts;
using Newsletter.Features.Editions.Scheduling;
using Newsletter.Features.Summaries.Contracts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Editions.Slices.RunEdition;

internal sealed class RunEditionHandler(ISender sender, IOptions<EditionsOptions> options, TimeProvider time)
    : IHandler<RunEditionCommand, EditionReportDto>
{
    public async Task<Result<EditionReportDto>> HandleAsync(RunEditionCommand request, CancellationToken cancellationToken)
    {
        var notes = new List<string>();

        var fetched = await sender.SendAsync(new FetchArticlesCommand(), cancellationToken);
        if (fetched.IsFailure)
        {
            return fetched.Error;
        }

        notes.AddRange(fetched.Value.Failures);
        if (fetched.Value.PromotionsSkipped > 0)
        {
            notes.Add($"Skipped {fetched.Value.PromotionsSkipped} promotional posts.");
        }

        var since = time.GetUtcNow().AddHours(-options.Value.SummarizeLookbackHours);
        var summarized = await sender.SendAsync(new SummarizePendingCommand(since), cancellationToken);
        if (summarized.IsFailure)
        {
            return summarized.Error;
        }

        notes.AddRange(summarized.Value.Failures);

        var digest = await sender.SendAsync(new PublishDigestCommand(), cancellationToken);
        if (digest.IsFailure)
        {
            notes.Add(digest.Error.Message);
        }

        return new EditionReportDto(
            fetched.Value.ArticlesAdded,
            summarized.Value.Summarized,
            digest.IsSuccess ? digest.Value : null,
            notes);
    }
}
