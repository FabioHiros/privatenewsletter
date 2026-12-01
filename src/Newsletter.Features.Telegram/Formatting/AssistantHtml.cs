using System.Text.RegularExpressions;

namespace Newsletter.Features.Telegram.Formatting;

internal static partial class AssistantHtml
{
    public static string Format(string text)
    {
        var html = DigestHtml.Encode(text);
        html = Link().Replace(html, "<a href=\"$2\">$1</a>");
        html = Bold().Replace(html, "<b>$1</b>");
        return Bullet().Replace(html, "• ");
    }

    [GeneratedRegex(@"\[([^\]\n]+)\]\((https?://[^\s)]+)\)")]
    private static partial Regex Link();

    [GeneratedRegex(@"\*\*([^*\n]+)\*\*")]
    private static partial Regex Bold();

    [GeneratedRegex(@"^[*-] ", RegexOptions.Multiline)]
    private static partial Regex Bullet();
}
