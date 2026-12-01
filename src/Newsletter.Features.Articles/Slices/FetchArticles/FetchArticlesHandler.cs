using Newsletter.Features.Articles.Contracts;
using Newsletter.Features.Sources.Contracts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Articles.Slices.FetchArticles;

internal sealed class FetchArticlesHandler(ISender sender, SourceIngestor ingestor) : IHandler<FetchArticlesCommand, FetchArticlesReportDto>
{
    public async Task<Result<FetchArticlesReportDto>> HandleAsync(FetchArticlesCommand request, CancellationToken cancellationToken)
    {
        var sources = await sender.SendAsync(new ListSourcesQuery(EnabledOnly: true), cancellationToken);
        if (sources.IsFailure)
        {
            return sources.Error;
        }

        var added = 0;
        var skipped = 0;
        var failures = new List<string>();
        var claimedUrls = new HashSet<string>(StringComparer.Ordinal);
        foreach (var source in sources.Value)
        {
            var ingested = await ingestor.IngestAsync(source, claimedUrls, cancellationToken);
            if (ingested.IsSuccess)
            {
                added += ingested.Value.Added;
                skipped += ingested.Value.PromotionsSkipped;
            }
            else
            {
                failures.Add($"{source.Name}: {ingested.Error.Message}");
            }
        }

        return new FetchArticlesReportDto(sources.Value.Count, added, skipped, failures);
    }
}
