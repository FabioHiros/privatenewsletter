using System.Net;
using System.Text;
using Newsletter.Features.Digests.Contracts;

namespace Newsletter.Features.Telegram.Formatting;

internal static class DigestHtml
{
    public static string Format(DigestDto digest)
    {
        var html = new StringBuilder();
        html.Append("<b>").Append(Encode(digest.Title)).Append("</b>");

        if (!string.IsNullOrWhiteSpace(digest.Overview))
        {
            html.Append("\n\n<i>").Append(Encode(digest.Overview)).Append("</i>");
        }

        var number = 0;
        foreach (var item in digest.Items)
        {
            number++;
            html.Append("\n\n").Append(number).Append(". <a href=\"").Append(Encode(item.Url)).Append("\">").Append(Encode(item.Title)).Append("</a>")
                .Append(" — <i>").Append(Encode(item.SourceName)).Append("</i>\n")
                .Append(Encode(item.Summary));
        }

        return html.ToString();
    }

    public static string Encode(string text) => WebUtility.HtmlEncode(text);
}
