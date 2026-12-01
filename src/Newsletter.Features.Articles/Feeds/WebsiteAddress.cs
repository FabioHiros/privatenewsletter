using System.Diagnostics.CodeAnalysis;

namespace Newsletter.Features.Articles.Feeds;

internal static class WebsiteAddress
{
    public static bool TryParse(string? text, [NotNullWhen(true)] out Uri? website)
    {
        var trimmed = text?.Trim() ?? string.Empty;
        if (!trimmed.Contains("://", StringComparison.Ordinal))
        {
            trimmed = "https://" + trimmed;
        }

        var parsed = Uri.TryCreate(trimmed, UriKind.Absolute, out website)
                     && (website.Scheme == Uri.UriSchemeHttp || website.Scheme == Uri.UriSchemeHttps)
                     && website.Host.Contains('.', StringComparison.Ordinal);
        if (!parsed)
        {
            website = null;
        }

        return parsed;
    }

    public static string SiteNameOf(Uri website) =>
        website.Host.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? website.Host[4..] : website.Host;
}
