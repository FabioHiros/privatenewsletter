using AngleSharp.Html.Parser;

namespace Newsletter.Features.Articles.Content;

internal static class HtmlText
{
    private static readonly HtmlParser Parser = new();

    public static string ToPlainText(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return string.Empty;
        }

        using var document = Parser.ParseDocument(html);
        return Collapse(document.Body?.TextContent ?? string.Empty);
    }

    public static string Collapse(string text) =>
        string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}
