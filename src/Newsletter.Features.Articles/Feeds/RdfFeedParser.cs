using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Newsletter.Features.Articles.Content;

namespace Newsletter.Features.Articles.Feeds;

internal static partial class RdfFeedParser
{
    private static readonly XNamespace Rss1 = "http://purl.org/rss/1.0/";
    private static readonly XNamespace DublinCore = "http://purl.org/dc/elements/1.1/";
    private static readonly XNamespace ContentModule = "http://purl.org/rss/1.0/modules/content/";
    private static readonly string[] DateFormats = ["yyyy-MM-ddTHH:mm:sszzz", "yyyy-MM-ddTHH:mm:ssZ", "ddd, dd MMM yyyy HH:mm:ss zzz", "dd MMM yyyy HH:mm:ss zzz"];

    public static List<FeedItem> Parse(XDocument document) =>
        [.. document.Root!.Elements(Rss1 + "item").Select(ToFeedItem).OfType<FeedItem>()];

    private static FeedItem? ToFeedItem(XElement item)
    {
        var link = Text(item, Rss1 + "link");
        if (!Uri.TryCreate(link, UriKind.Absolute, out var url))
        {
            return null;
        }

        var body = Text(item, ContentModule + "encoded") ?? Text(item, Rss1 + "description") ?? string.Empty;
        var categories = item.Elements(Rss1 + "category").Concat(item.Elements(DublinCore + "subject"))
            .Select(element => element.Value.Trim())
            .Where(category => category.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new FeedItem(
            HtmlText.ToPlainText(Text(item, Rss1 + "title") ?? url.ToString()),
            url.ToString(),
            HtmlText.ToPlainText(body),
            ParseDate(Text(item, DublinCore + "date") ?? Text(item, Rss1 + "pubDate")),
            categories);
    }

    private static string? Text(XElement item, XName name) => item.Element(name)?.Value.Trim() is { Length: > 0 } text ? text : null;

    private static DateTimeOffset? ParseDate(string? text)
    {
        if (text is null)
        {
            return null;
        }

        var normalized = CompactOffset().Replace(text, "$1:$2");
        return DateTimeOffset.TryParseExact(normalized, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var date)
               || DateTimeOffset.TryParse(normalized, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out date)
            ? date
            : null;
    }

    [GeneratedRegex(@"([+-]\d{2})(\d{2})$")]
    private static partial Regex CompactOffset();
}
