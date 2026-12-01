using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Articles.Content;

internal sealed class HtmlArticleContentExtractor(HttpClient http) : IArticleContentExtractor
{
    private const int MinimumParagraphLength = 60;
    private static readonly string[] ContainerSelectors = ["article", "main", "[role=main]", "body"];

    public async Task<Result<string>> ExtractAsync(string url, CancellationToken cancellationToken)
    {
        try
        {
            var html = await http.GetStringAsync(new Uri(url), cancellationToken);
            using var document = await new HtmlParser().ParseDocumentAsync(html, cancellationToken);
            var text = ContainerSelectors
                .Select(selector => document.QuerySelector(selector))
                .Where(container => container is not null)
                .Select(container => ParagraphsOf(container!))
                .FirstOrDefault(paragraphs => paragraphs.Length > 0);

            return string.IsNullOrEmpty(text)
                ? Error.NotFound("Article.NoContent", $"No readable paragraphs at '{url}'.")
                : text;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            return Error.Unavailable("Article.Unreachable", $"Could not download '{url}': {exception.Message}");
        }
    }

    private static string ParagraphsOf(IElement container) =>
        string.Join("\n\n", container.QuerySelectorAll("p")
            .Select(paragraph => HtmlText.Collapse(paragraph.TextContent))
            .Where(paragraph => paragraph.Length >= MinimumParagraphLength));
}
