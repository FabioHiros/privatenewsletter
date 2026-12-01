using System.Globalization;
using Newsletter.Features.Articles.Contracts;

namespace Newsletter.Features.Assistant.Tools;

internal static class ToolText
{
    public static string When(DateTimeOffset? moment) =>
        moment?.ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture) ?? "unknown date";

    public static string Lines(IEnumerable<string> lines, string whenEmpty)
    {
        var text = string.Join('\n', lines);
        return text.Length == 0 ? whenEmpty : text;
    }

    public static string Preview(FeedPreviewDto preview) =>
        $"Site: {preview.SiteName}\nFeed: {preview.FeedUrl}\nLatest headlines:\n" + Lines(
            preview.Items.Select(item => $"- {item.Title} ({When(item.PublishedAt)}) {item.Url}\n  {item.Summary}"),
            "(the feed is empty)");
}
