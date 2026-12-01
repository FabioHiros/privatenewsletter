using Newsletter.Features.Summaries.Contracts;
using Newsletter.Features.Summaries.Domain;
using Newsletter.Features.Summaries.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Summaries.Slices.ListSummaries;

internal sealed class ListSummariesHandler(IRepository<ArticleSummary> summaries)
    : IHandler<ListSummariesQuery, IReadOnlyList<SummaryDto>>
{
    public async Task<Result<IReadOnlyList<SummaryDto>>> HandleAsync(ListSummariesQuery request, CancellationToken cancellationToken)
    {
        var found = await summaries.ListAsync(new SummariesCreatedAfter(request.CreatedAfter, request.Limit), cancellationToken);
        return found.Select(summary => summary.ToDto()).ToList();
    }
}
