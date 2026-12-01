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

        foreach (var group in digest.Items.GroupBy(item => item.SourceName))
        {
            html.Append("\n\n<u>").Append(Encode(group.Key)).Append("</u>");
            foreach (var item in group)
            {
                html.Append("\n\n• <a href=\"").Append(Encode(item.Url)).Append("\">").Append(Encode(item.Title)).Append("</a>\n")
                    .Append(Encode(item.Summary));
            }
        }

        return html.ToString();
    }

    public static string Encode(string text) => WebUtility.HtmlEncode(text);
}
