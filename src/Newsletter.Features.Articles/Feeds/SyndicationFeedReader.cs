using System.ServiceModel.Syndication;
using System.Xml;
using Newsletter.Features.Articles.Content;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Articles.Feeds;

internal sealed class SyndicationFeedReader(HttpClient http) : IFeedReader
{
    private const string ContentModuleNamespace = "http://purl.org/rss/1.0/modules/content/";

    public async Task<Result<IReadOnlyList<FeedItem>>> ReadAsync(string feedUrl, CancellationToken cancellationToken)
    {
        try
        {
            await using var stream = await http.GetStreamAsync(new Uri(feedUrl), cancellationToken);
            using var reader = XmlReader.Create(stream, new XmlReaderSettings { Async = true, DtdProcessing = DtdProcessing.Ignore });
            var feed = SyndicationFeed.Load(reader);
            return feed.Items.Select(ToFeedItem).Where(item => item is not null).Select(item => item!).ToList();
        }
        catch (Exception exception) when (exception is HttpRequestException or XmlException or TaskCanceledException)
        {
            return Error.Unavailable("Feed.Unreadable", $"Could not read '{feedUrl}': {exception.Message}");
        }
    }

    private static FeedItem? ToFeedItem(SyndicationItem item)
    {
        var url = item.Links.FirstOrDefault(link => link.RelationshipType is null or "alternate")?.Uri
                  ?? item.Links.FirstOrDefault()?.Uri;
        if (url is null || !url.IsAbsoluteUri)
        {
            return null;
        }

        var summary = TextCandidates(item).MaxBy(text => text.Length) ?? string.Empty;
        var published = item.PublishDate != default ? item.PublishDate : item.LastUpdatedTime;
        return new FeedItem(
            HtmlText.ToPlainText(item.Title?.Text ?? url.ToString()),
            url.ToString(),
            HtmlText.ToPlainText(summary),
            published == default ? null : published);
    }

    private static IEnumerable<string> TextCandidates(SyndicationItem item)
    {
        yield return item.Summary?.Text ?? string.Empty;
        yield return (item.Content as TextSyndicationContent)?.Text ?? string.Empty;
        foreach (var encoded in item.ElementExtensions.ReadElementExtensions<string>("encoded", ContentModuleNamespace))
        {
            yield return encoded;
        }
    }
}
