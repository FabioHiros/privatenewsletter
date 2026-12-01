using System.Globalization;
using Newsletter.Features.Digests.Contracts;
using Newsletter.Features.Summaries.Contracts;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Digests.Domain;

internal sealed class DigestBuilder(DateTimeOffset now, TimeZoneInfo timeZone)
{
    private readonly List<DigestItem> _items = [];
    private readonly DateTimeOffset _now = now;
    private DateTimeOffset _coveredFrom = now;
    private string _overview = string.Empty;
    private string _provider = string.Empty;

    public DigestBuilder CoveringFrom(DateTimeOffset coveredFrom)
    {
        _coveredFrom = coveredFrom;
        return this;
    }

    public DigestBuilder WithOverview(string overview, string provider)
    {
        _overview = overview.Trim();
        _provider = provider;
        return this;
    }

    public DigestBuilder AddSummaries(IEnumerable<SummaryDto> summaries)
    {
        _items.AddRange(summaries
            .OrderBy(summary => summary.SourceName, StringComparer.OrdinalIgnoreCase)
            .ThenByDescending(summary => summary.PublishedAt)
            .Select(summary => new DigestItem(summary.SourceName, summary.Title, summary.Url, summary.Text, summary.PublishedAt)));
        return this;
    }

    public Result<Digest> Build()
    {
        if (_items.Count == 0)
        {
            return DigestErrors.NothingNew(_coveredFrom);
        }

        var local = TimeZoneInfo.ConvertTime(_now, timeZone);
        var title = string.Create(CultureInfo.InvariantCulture, $"Edition of {local:dddd, dd MMMM yyyy · HH:mm}");
        return Digest.Create(title, _overview, _provider, _coveredFrom, _now, _items);
    }
}
